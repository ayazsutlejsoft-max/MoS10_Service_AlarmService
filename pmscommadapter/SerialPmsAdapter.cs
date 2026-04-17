// Version update - Build 1.24
using System;
using System.IO;
using System.Threading;
using System.IO.Ports;
using System.Net.Sockets;
using static FlexiBarStub4.flexibar.pmscommadapter.PmsConfig;
using FlexiBarStub4.flexibar.pmscommadapter.pmsmonitor;
using System.Drawing;
using FlexiBarStub4.barcommadapter;
using System.Security.Policy;
using S5NTP.ResourcesBsnsOps;
using System.Text;
using System.Net.Mail;
using System.Diagnostics;
using FlexiBarStub4.utility;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// <summary>
    /// PMS Communicator. Sends and receives byte stream messages via
    /// serial link.

    public class SerialPmsAdapter : PmsAdapter //SerialPortEventListener, PmsAdapter
    {

        public enum State
        {
            IDLE,
            SENDING,
            RECEIVING,
            SENDING_FINAL

        }
        //private static Logger //ourLogger = Logger.getLogger("com.minibar.mcs.pmscommadapter.SerialAdapter");
        //private static Logger ourDataLogger = Logger.getLogger("pms_data");
        //private static Logger ourEventLogger = Logger.getLogger("pms_event");

        public virtual bool isOffline
        {
            get { return false; }
        }

        protected static internal PmsCommQueue myCommQueue;
        protected internal static SerialPort mySerialPort = null;

        protected static internal NetworkStream myInputStream = null;

        protected static internal NetworkStream myOutputStream = null; 
        
        static readonly object eventLock = new object();


        protected internal static int myRetryCount = 0;

        //	private volatile int failedWriteCount = 0; 

        public const int RETRY_MAX = 3;

        protected static internal bool myRunning;

        protected internal long myAckTime;

        protected internal long myNakTime;

        protected static internal long myRecTime;

        // Fixed input buffer for serialEvent.
        protected internal const int READ_BUFFER_SIZE = 256;

       // protected internal sbyte[] myReadBuffer = new sbyte[READ_BUFFER_SIZE]; commented as its used internally 
       // in recievemessage - -RD 17/02/2023

        protected internal sbyte[] myWriteBuffer = new sbyte[READ_BUFFER_SIZE];

        protected static internal sbyte myReceivedFrame;

        protected static internal int myReceivedMessageCount = 0;

        protected static internal long myReceivingTimeout;

        /// <summary>
        /// Can be IDLE, SENDING, or RECEIVING.
        /// </summary>
        protected static internal State myState;

        protected static internal int readMessageWaitTime = 1000;

        protected static internal int waitTime = 100;

        Thread myRunninginThread;

        private static bool killed;
        /// <summary>
        /// Can be System 7 full duplex (FDX = 2), System 7 half duplex (HDX = 1), or MCS (MCS = 0).
        /// Both System 7 and MCS were protocols developed for  Minibar by a third party for the 
        /// Robobar and MCS products, respectively. 
        /// </summary>
        protected static internal Protocol myMode;

        private PmsConfig myPmsConfig; // PmsConfiguration associated with this serial adapter.

        public const sbyte STX = 0x02;

        public const sbyte ETX = 0x03;

        public const sbyte EOT = 0x04;

        public const sbyte ENQ = 0x05;

        public const sbyte ACK = 0x06;

        public const sbyte NAK = 0x15; 
        
        protected internal SerialPort mysrlportconfg;
        public virtual PmsConfig Config
        {
            get
            {
                return myPmsConfig;
            }
            set
            {
                myPmsConfig = value;
            }
        }

        public MinibarConfig getConfig()
        {
            return myPmsConfig;
        }
        public virtual SerialPort SrlPrtCnfg
        {
            get
            {
                return mysrlportconfg;
            }
            set
            {
                mysrlportconfg = value;
            }
        }
        /// <param name="commQueue"> Where to put received messages. </param>
        ///   //     * <seealso cref= McsSerialPmsControlImpl#put(PmsMesg) </seealso>
        //protected internal SerialPmsAdapter(PmsCommQueue commQueue)
        //{
        //    myCommQueue = commQueue;
        //    openPort();
        //}

        private static System.Threading.Timer enqTimer;
        public SerialPmsAdapter(PmsCommQueue commQueue) : base()
        {
            myCommQueue = commQueue;
            openPort();
            //myRunninginThread = new Thread(CallSrlRecieve);
            //myRunninginThread.Start();
        }

        static async Task taskEnqTimer()
        {
            await Task.Run(() => 
            { 
                runEnqTimer();
                Thread.Sleep(100);
            }
            );
        }

        static void runEnqTimer()
        {

            // KRTK - 24/05/2023
            // This timer is created to check if PMS is online/offline
            if (PmsStartupIntf.cfgPmsDev.Dev_Protocol != Protocol.ONQ.ToString())
            {
                var autoEvent = new AutoResetEvent(false);

                enqTimer = new System.Threading.Timer(EnqHndShk, autoEvent, 0, PmsStartupIntf.cfgPmsDev.Dev_PollFreq);

                autoEvent.WaitOne();
            }


        }

        // KRTK - 24/05/2023 - This method needs relooking
        // as the check in, check out and sales data
        // that which are being sent and received should not clash with this call
        public static void EnqHndShk(Object stateInfo)
        {
            //myCommQueue.webPut(null);
            if (PmsCommQueue.myInnerState != PmsCommQueue.UPDATING)
            {
                PmsCommQueue.LinkDown = false;
                myCommQueue.ResendSaleInFlight = false;
                writeByte((sbyte)ENQ);
            }
        }

        public PmsCommQueue PmsComQue
        {
            set
            {
                lock (this)
                {
                    if (!myRunning)
                    {
                        myCommQueue = value;
                    }
                }
            }
            get
            {
                return myCommQueue;
            }
        }

        internal ThreadStart CallSrlRecieve = () =>
        {
            while (!killed)
            {
                try
                {
                    mySerialPort.DataReceived += HandShakeSrl;
                    //readMessage();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                    Console.Write(e.StackTrace);
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": " + "[BarCommQueue : sender Thread] Exception " + e.Message, helper_repository.TracePath);
                }
                Thread.Yield();
            }

        };

        public static void HandShakeSrl(object source, SerialDataReceivedEventArgs e)
        {
            lock (eventLock)
            {
                if (!myRunning)
                    myRunning = true;
                readMessage();
            }
        }

        /// <summary>
        /// Tries to send a message to PMS at maximum 3 times (if not success).
        /// </summary>
        /// <param name="msg">
        ///            the PmsMesg to send. </param>
        /// <returns> true if sending succeeded. </returns>

        public bool sendMessage(PmsMesg msg)
        {
            lock (this)
            {
                checkReceiveTimeout();
                //start();              

                if (!myRunning || (msg == null))
                {
                    ////ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - Cannot send message. " + whatTypeOfMessageIsThis(msg));
                    return false;
                }
                if (myState == State.RECEIVING)
                {
                    //ourLogger.info("Waiting. State: " + myState);
                    waitForAck(myRecTime); // wait and retry
                    if (myState == State.RECEIVING)
                    {
                        ////ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - Cannot send message. " + whatTypeOfMessageIsThis(msg));
                        return false;
                    }
                }
                if (myMode != Protocol.FDX)
                {
                    myState = State.SENDING;
                    ////ourLogger.debug(myState);
                }                
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + "[PMSDEBUG] SerialPmsAdapter - Sending message: . " + whatTypeOfMessageIsThis(msg), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                if (!whatTypeOfMessageIsThis(msg).Equals("PmsRestartMesg"))
                {
                    myRetryCount = 0;
                }
                while (myRunning)
                {
                    myReceivedFrame = 0;
                    if (myMode == Protocol.FDX)
                    {
                        if (sendInSENDING(msg))
                        {
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + "[PMSDEBUG] SerialPmsAdapter - Message sent. " + whatTypeOfMessageIsThis(msg), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                            return true;
                        }
                        else
                        {                            
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + "[PMSDEBUG] SerialPmsAdapter - Sending not succeeded. " + whatTypeOfMessageIsThis(msg), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                        }
                    }
                    else
                    {
                        writeByte(ENQ);
                        switch (waitForAck(myAckTime))
                        {
                            case ACK:
                                if (myMode == Protocol.HDX)
                                {
                                    myState = State.SENDING_FINAL;
                                    ////ourLogger.debug("[PMSDEBUG] SerialPmsAdapter :: sendMessage - " + myMode + " : " + myState);
                                }
                                if (sendInSENDING(msg))
                                { // success
                                    if (myMode == Protocol.MCS)
                                    {
                                        writeByte(EOT);
                                    }
                                    if (myState != State.RECEIVING)
                                    {
                                        myState = State.IDLE;
                                        ////ourLogger.debug(myState);
                                    }
                                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + "[PMSDEBUG] SerialPmsAdapter - Message sent. " + whatTypeOfMessageIsThis(msg), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                                    return true;
                                }
                                else
                                { // some error
                                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + "[PMSDEBUG] SerialPmsAdapter - Sending not succeeded. " + whatTypeOfMessageIsThis(msg), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                                    if (myMode == Protocol.MCS)
                                    {
                                        writeByte(EOT);
                                    }
                                    break;
                                }
                            case NAK: // same as in case of timeout
                                ////ourLogger.debug("[PMSDEBUG] NAK in SEND. State: " + myState + " Message: " + whatTypeOfMessageIsThis(msg));
                                break;
                            default: // timeout
                                //ourLogger.info("[PMSDEBUG] Timeout in SEND. " + whatTypeOfMessageIsThis(msg));
                                break;
                        } // end switch
                    }
                    if ((++myRetryCount >= RETRY_MAX) || (msg is PmsRestartMesg))
                    { // Do not resend restart message.
                        if (myMode == Protocol.MCS)
                        {
                            writeByte(EOT);
                        }
                        if (myState != State.RECEIVING)
                        {
                            myState = State.IDLE;
                            ////ourLogger.debug(myState);
                        }
                        // if we are less than the retry count
                        // to address PHH PMS issues. TODO determine to change this or keep this - dev cya
                        ////ourLogger.debug("SerialPmsAdapter - sendMessage() : myRetryCount = " + myRetryCount);
                        if (myRetryCount == RETRY_MAX)
                        { //meaning we sent the message 3 times

                            if(!(msg is McsPmsRestartMesg || msg is PmsRestartMesg || msg is OnQPmsDataSwapRequest))
                            {
                                Constants.PMSLogger.Error(": [PMSDEBUG] SerialPmsAdapter - Failed to send sale");
                                PmsCommQueue.handleFailedSale(msg);
                            }

                            myRetryCount = 0;
                            ////ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - Message attempted to be sent: " + whatTypeOfMessageIsThis(msg));
                            ////ourLogger.debug("SerialPmsAdapter - sendMessage() : MESSAGE NOT ACKNOWLEDGED. MOVING ON. Return False. ");
                            return false;
                        }
                        else
                        {
                            //==================Original logic===========================
                            ////ourLogger.debug(myState);
                            //ourLogger.info("[PMSDEBUG] SerialPmsAdapter - Sending given up.");
                            return false;
                            //==================Original logic===========================
                        }
                    }
                    else
                    {
                        //ourLogger.info("[PMSDEBUG] Waiting.");
                        waitForAck(myNakTime); // wait and retry
                    }
                } // end while
                if (myState != State.RECEIVING)
                {
                    myState = State.IDLE;
                    ////ourLogger.debug(myState);
                }
                ////ourLogger.debug("Stopped.");
                return false;
            }
        }

        /// <summary>
        /// Tries to send message when the state is SENDING (After <ENQ><ACK>), or
        /// in FDX mode. If sending not succeed, it tries to send 2 more times,
        /// except PmsRestartMesg.
        /// </summary>
        /// <param name="msg">
        ///            the PmsMesg to send. </param>
        /// <returns> true if sending succeeded (ACK arrived). </returns>
        protected internal bool sendInSENDING(PmsMesg msg)
        {
            // ////ourLogger.debug("start of sendInSENDING().");
            while (msg != null)
            {
                myReceivedFrame = 0;
                try
                {
                    writeMessage(msg);
                    /* Temporary as SSPMS takes a while to respond RD 08/04/2023
                     Start */
                    Thread.Sleep(2000);
                    /*End*/
                }
                catch (Exception e)
                {
                    PmsCommQueue.LinkDown = true;
                    //ourLogger.fatal("[PMSDEBUG] Exception in writeMessage(PmsMesg)", e);
                    throw new Exception("Exception in writeMessage(PmsMesg)", e);
                }
                switch (waitForAck(myAckTime ))
                {
                    case ACK:
                        ////ourLogger.debug("[PMSDEBUG] Message Sent: " + whatTypeOfMessageIsThis(msg));
                        return true;
                    case NAK: // retry immediately
                        if ((++myRetryCount >= RETRY_MAX) || (msg is PmsRestartMesg))
                        { // Do not resend restart
                          // message.
                            --myRetryCount;
                            return false;
                        }
                        else
                        {
                            //ourLogger.info("Retry sending.");
                            break;
                        }
                    default: // timeout
                        return false;
                }
            }
            return true;
        }

        public static string whatTypeOfMessageIsThis(PmsMesg msg)
        {
            if (msg is McsPmsCheckInMesg)
            {
                return "McsPmsCheckInMesg";
            }
            else if (msg is McsPmsCheckOutMesg)
            {
                return "McsPmsCheckOutMesg";
            }
            else if (msg is McsPmsSaleMesg)
            {
                return "McsPmsSaleMesg";
            }
            else if (msg is McsPmsRestartMesg)
            {
                return "McsPmsRestartMesg";
            }
            else if (msg is MarriottPmsStartupMesg)
            {
                return "MarriottPmsStartupMesg";
            }
            else if (msg is PmsAllowanceMesg)
            {
                return "PmsAllowanceMesg";
            }
            else if (msg is PmsGuestProfileMesg)
            {
                return "PmsGuestProfileMesg";
            }
            else if (msg is PmsPriceCodeMesg)
            {
                return "PmsPriceCodeMesg";
            }
            else if (msg is PmsRestartMesg)
            {
                return "PmsRestartMesg";
            }
            else if (msg is PmsSaleMesg)
            {
                return "PmsSaleMesg";
            }
            else if (msg is PmsStartupMesg)
            {
                return "PmsStartupMesg";
            }
            else if (msg is PmsUpdateOrChangeMesg)
            {
                return "PmsUpdateOrChangeMesg";
            }
            else if (msg is PmsVoidSaleMesg)
            {
                return "PmsVoidSaleMesg";
            }
            else if (msg is PmsAckPostedCheck)
            {
                return "PmsAckPostedCheck";
            }
            else if (msg is PmsAckVoidedCheck)
            {
                return "PmsAckVoidedCheck";
            }
            else if (msg is PmsUpdateSaleCounterMesg)
            {
                return "PmsUpdateSaleCounterMesg";
            }
            else if (msg is PmsWebMessageQuery)
            {
                return "PmsWebMessageQuery";
            }
            else if (msg is PmsNullResponseToWebMessageQuery)
            {
                return "PmsNullResponseToWebMessageQuery";
            }
            else if (msg is PmsWebFirstMessageQuery)
            {
                return "PmsWebFirstMessageQuery";
            }
            else if (msg is PmsWebMessageUpdateMonitorQuery)
            {
                return "PmsWebMessageUpdateMonitorQuery";
            }
            else
            {
                return "Unknown Msg Sent.";
            }
        }

        /// <summary>
        /// After sending message waits for answer from PMS. In case of stop() call
        /// returns 0 immediately.
        /// </summary>
        /// <param name="timeout">
        ///            maximum time to wait. </param>
        /// <returns> the answer from PMS (ACK/NAK), or 0 if no answer arrived. </returns>
        protected internal virtual sbyte waitForAck(long timeout)
        {
            lock (this)
            {
                long endTime = DateTimeHelper.CurrentUnixTimeMillis() + timeout;
                while (DateTimeHelper.CurrentUnixTimeMillis() < endTime || timeout == 0)
                {
                    try
                    {
                        Monitor.Wait(this, TimeSpan.FromMilliseconds(endTime - DateTimeHelper.CurrentUnixTimeMillis()));
                    }
                    catch (Exception ex)
                    {
                        //ourLogger.warn("Interrupted in wait().");
                    }
                    // KRTK - 12/07/2023 - Added to create delay
                    Thread.Sleep(1000);
                    if (!myRunning)
                    {
                        ////ourLogger.debug("Stop signal founded.");
                        return 0;
                    }
                    if (myReceivedFrame > 0)
                    {
                        return myReceivedFrame;
                    }
                }
                //ourLogger.info("[PMSDEBUG] SerialPmsAdapter - waitForAck() timed out. Remaining time: " + (endTime - DateTimeHelper.CurrentUnixTimeMillis()) + " , End Time: " + endTime);
                return myReceivedFrame;
            }
        }

        /// <summary>
        /// The mode can be set before starting.
        /// </summary>
        /// <param name="mode">
        ///            the new communication mode </param>
        /// <seealso cref= #myMode </seealso>
        public virtual Protocol Mode
        {
            set
            {
                lock (this)
                {
                    if (!myRunning)
                    {
                        myMode = value;
                        //RD 03/21/2023 Need to add this here as this dosent get fired untill a message is recieved -- and this method is fired HandshakeSrl --                         
                        myRunning = true;
                    }
                }
            }
            get
            {
                return myMode;
            }
        }

        //public virtual PmsConfig Config
        //{
        //    get
        //    {
        //        return myPmsConfig;
        //    }
        //    set
        //    {
        //        myPmsConfig = value;
        //    }
        //}
  
        public void setConfig(PmsConfig pPmsConfig)
        {
            myPmsConfig = pPmsConfig;
            myAckTime = myPmsConfig.AckTime;
            myNakTime = myPmsConfig.NakTime;
            myRecTime = myPmsConfig.RecTime;
        }
        /// <summary>
        /// Starts receiving PMS messages. sendMessage(PmsMesg) automatically starts
        /// it. openPort() required before.
        /// </summary>

        public virtual void start()
        {
            lock (this)
            {
                if (myInputStream == null)
                {
                    //ourLogger.warn("Open a port for me, please!");
                    return;
                }
                if (!myRunning)
                {
                    ////ourLogger.debug("[PMSDEBUG] - start() - Started.");
                    myRunning = true;
                }
            }
        }

        /// <summary>
        /// Stops communication with PMS.
        /// </summary>

        public virtual void stop()
        {
            lock (this)
            {
                if (myRunning)
                {
                    myRunning = false;
                    Monitor.PulseAll(this);
                    ////ourLogger.debug("[PMSDEBUG] - stop() - Stopped.");
                }
            }
        }



        public virtual void closePort()
        {

            if (mySerialPort.IsOpen == true)
            {
                mySerialPort.Close();
            }
        }

        public virtual void openPort()
        {
            //In S4, gets data from Db need to change that..
            //SerialPortConfig portConfig = (SerialPortConfig)myPmsConfig.getPortConfig();
            mySerialPort = new();
            //taskEnqTimer();
            //mySerialPort = mysrlportconfg;
            mySerialPort.PortName = PmsStartupIntf.cfgPmsDev.Dev_Name;
            mySerialPort.BaudRate = PmsStartupIntf.cfgPmsDev.Dev_DataRate;
            mySerialPort.DataBits = PmsStartupIntf.cfgPmsDev.Dev_DataBits;
            mySerialPort.StopBits = (StopBits)PmsStartupIntf.cfgPmsDev.Dev_StpBits;
            mySerialPort.Handshake = (Handshake)Enum.Parse(typeof(Handshake), PmsStartupIntf.cfgPmsDev.Dev_Handshake);
            mySerialPort.Parity = (Parity)Enum.Parse(typeof(Parity), PmsStartupIntf.cfgPmsDev.Dev_Parity);
            mySerialPort.ReceivedBytesThreshold = 1;         
            killed = false;            
            if (mySerialPort.IsOpen == false)
            {
                //myRunning = true;
                mySerialPort.Open();
            }


            //myRunninginThread = new Thread(mySerialPort.DataReceived += HandShakeSrl);
            //myRunninginThread.Start();
            //mySerialPort.DataReceived += HandShakeSrl;// new System.IO.Ports.SerialDataReceivedEventHandler(HandShakeSrl);
            mySerialPort.DataReceived += HandShakeSrl;
       
        }
        public virtual void openPort(SerialPortConfig portConfig)
        {
            //In S4, gets data from Db need to change that..
            //SerialPortConfig portConfig = (SerialPortConfig)myPmsConfig.getPortConfig();
            myAckTime = myPmsConfig.AckTime;
            myNakTime = myPmsConfig.NakTime;
            myRecTime = myPmsConfig.RecTime;

            killed = false;
            if (mySerialPort.IsOpen == false)
            {
                mySerialPort.Open();
            }

        }
        /// <summary>
        /// Opens a serial port for PMS communication.
        /// </summary>
        /// <exception cref="PortOpenException">
        ///             when opening port is not success from any reason. </exception>



        ////ORIGINAL LINE: public synchronized void openPort() throws com.minibar.mcs.exceptions.PortOpenException
        //public virtual void openPort()
        //{
        //    lock (this)
        //    {
        //        if (myPmsConfig == null)
        //        {
        //            throw new PortOpenException("PmsConfigIsNull");
        //        }
        //        myAckTime = myPmsConfig.AckTime;
        //        myNakTime = myPmsConfig.NakTime;
        //        myRecTime = myPmsConfig.RecTime;
        //        SerialPortConfig portConfig = (SerialPortConfig)myPmsConfig.PortConfig;
        //        if (portConfig == null)
        //        {
        //            throw new PortOpenException("PortConfigIsNull");
        //        }
        //        CommPortIdentifier cpi;
        //        try
        //        {
        //            cpi = CommPortIdentifier.getPortIdentifier(portConfig.Name);
        //            CommPort cp = cpi.open(myPmsConfig.Name, 10000);
        //            if (cpi.PortType != CommPortIdentifier.PORT_SERIAL)
        //            {
        //                cp.close();

        //                throw new PortOpenException("PortIsNotSerial");
        //            }
        //            mySerialPort = (SerialPort)cp;
        //            mySerialPort.setSerialPortParams(portConfig.BaudRate, portConfig.DataBits, portConfig.StopBits, portConfig.Parity);
        //            mySerialPort.FlowControlMode = portConfig.FlowControl;

        //            // This is needed for driving the Digi One SP device - it causes the
        //            // device to make a TCP connection to the server (DTR on this end
        //            // must be
        //            // connected to DCD at the SP end).
        //            mySerialPort.DTR = true;
        //            mySerialPort.addEventListener(this);
        //            myOutputStream = mySerialPort.OutputStream;
        //            myInputStream = mySerialPort.InputStream;
        //            mySerialPort.notifyOnDataAvailable(true);

        //            ////ourLogger.debug("port " + portConfig.Name + " opened.");
        //        }
        //        //catch (NoSuchPortException e)
        //        //{
        //        //    //ourLogger.error("No port: " + ((SerialPortConfig)myPmsConfig.PortConfig).Name + " for app: " + myPmsConfig.Name);
        //        //    //ourLogger.error("Available ports : ");
        //        //    System.Collections.IEnumerator allPorts = CommPortIdentifier.PortIdentifiers;
        //        //    CommPortIdentifier currentPort = null;
        //        //    while (allPorts.MoveNext())
        //        //    {
        //        //        currentPort = (CommPortIdentifier)allPorts.Current;
        //        //        //ourLogger.error("Port : " + currentPort.Name + " type: " + currentPort.PortType);
        //        //    }
        //        //    throw new PortOpenException("NoSuchPortException", e);
        //        //}
        //        //catch (PortInUseException e)
        //        //{
        //        //    throw new PortOpenException("PortInUseException", e);
        //        //}
        //        //catch (System.InvalidCastException e)
        //        //{
        //        //    throw new PortOpenException("ClassCastException", e);
        //        //}
        //        //catch (UnsupportedCommOperationException e)
        //        //{
        //        //    throw new PortOpenException("UnsupportedCommOperationException", e);
        //        //}
        //        //catch (TooManyListenersException e)
        //        //{
        //        //    throw new PortOpenException("TooManyListenersException", e);
        //        //}
        //        catch (Exception e)
        //        {
        //            //throw new PortOpenException("IOException", e);
        //        }
        //    }
        //}

        ///// <summary>
        ///// Closes the serial port, and input/output streams. Before closing the port
        ///// stop() required.
        ///// </summary>
        //public virtual void closePort()
        //{
        //    lock (this)
        //    {
        //        if (myRunning)
        //        {
        //            //ourLogger.warn("Stop the listener before closing the port!");
        //            return;
        //        }
        //        if (mySerialPort != null)
        //        {
        //            mySerialPort.close();
        //        }
        //        try
        //        {
        //            if (myInputStream != null)
        //            {
        //                myInputStream.Close();
        //            }
        //            if (myOutputStream != null)
        //            {
        //                myOutputStream.Close();
        //            }
        //        }
        //        catch (IOException e)
        //        {
        //            //ourLogger.warn("Exception when closing port", e);
        //        }
        //        myInputStream = null;
        //        myOutputStream = null;
        //        mySerialPort = null;
        //        ////ourLogger.debug("Port closed.");
        //    }
        //}

        /// <summary>
        /// This is called by the native thread that is the serial event listener
        /// within the OS. It guarantees not to call it while it is being called -
        /// but it is still synchronized, because if it isn't an IllegalMonitorStateException
        /// will occur when the thread listening to the serial port calls this method. 
        /// 
        /// Why?  It turns out that this method will call other methods that call notifyAll(), 
        /// and that method can only legally be called by the thread that owns the monitor. The
        /// thread takes ownership of the monitor by a few well defined tasks, and in this case it does
        /// so by executing a synchronized instance method.  If this does not happen, ownership of the monitor
        /// will not be taken and an IllegalMonitorStateException will be generated.         
        
        //public virtual void serialEvent(SerialPortEvent @event)
        //{
        //    lock (this)
        //    {
        //        //        System.out.println("PMSDEBUG - Entered serialEvent. A PMS message just came in!");
        //        switch (@event.EventType)
        //        {
        //            case SerialPortEvent.BI:
        //                ////ourLogger.debug("Serial port event: Break interrupt.");
        //                break;
        //            case SerialPortEvent.OE:
        //                ////ourLogger.debug("Serial port event: Overrun error.");
        //                break;
        //            case SerialPortEvent.FE:
        //                ////ourLogger.debug("Serial port event: Framing error.");
        //                break;
        //            case SerialPortEvent.PE:
        //                ////ourLogger.debug("Serial port event: Parity error.");
        //                break;
        //            case SerialPortEvent.CD:
        //                ////ourLogger.debug("Serial port event: Carrier detect.");
        //                break;
        //            case SerialPortEvent.CTS:
        //                ////ourLogger.debug("Serial port event: Clear to send.");
        //                break;
        //            case SerialPortEvent.DSR:
        //                ////ourLogger.debug("Serial port event: Data set ready.");
        //                break;
        //            case SerialPortEvent.RI:
        //                ////ourLogger.debug("Serial port event: Ring indicator.");
        //                break;
        //            case SerialPortEvent.OUTPUT_BUFFER_EMPTY:
        //                ////ourLogger.debug("Serial port event: Data available at the serial port.");
        //                // TODO: Surda. Wait for this event before writing new data
        //                break;
        //            case SerialPortEvent.DATA_AVAILABLE:
        //                ////ourLogger.debug("Serial port event: Data available at the serial port.  Calling readMessage()");
        //                readMessage();
        //                // receiveMessage();
        //                break;
        //            default:
        //                //ourLogger.warn("Unknown Serial port event: " + @event.EventType);
        //                break;
        //        }
        //    }
        //} // end method serialEvent

        /// <summary>
        /// Reads from myInputStream all available. If the state is stopped
        /// (myRunning), or the size available bytes exceeds the buffer size, the
        /// remaining data is discarded.
        /// </summary>
        /// <param name="offset">
        ///            start point in myReadBuffer where to write data. </param>
        /// <returns> the number of bytes read succesfully. </returns>
        /// <exception cref="IOException">
        ///             if stream function fails. </exception>
        //protected internal virtual int readStream(int offset)
        //{
        //    //        System.out.println("PMSDEBUG - Entered readStream. We are now going to read the byte stream!");
        //    if (!myRunning)
        //    {
        //        myInputStream.skip(myInputStream.available());
        //        return 0;
        //    }
        //    int size = 0;
        //    int discard = 0;
        //    size = myInputStream.available();
        //    if (size <= 0)
        //    {
        //        return 0;
        //    }
        //    if (offset + size > READ_BUFFER_SIZE)
        //    {
        //        discard = offset + size - READ_BUFFER_SIZE;
        //        size = READ_BUFFER_SIZE - offset;
        //    }
        //    size = myInputStream.Read(myReadBuffer, offset, size);
        //    if (discard > 0)
        //    {
        //        //ourLogger.warn("Buffer overflow. discarding " + discard + " bytes.");
        //        myInputStream.skip(discard);
        //    }
        //    return size;
        //}
        protected internal static int readStream(int offset, sbyte[] myReadBuffer)
        {
            //        System.out.println("PMSDEBUG - Entered readStream. We are now going to read the byte stream!");
            if (!myRunning)
            {
                //myInputStream.skip(myInputStream.available());
                return 0;
            }
            int size = 0;
            int discard = 0;
            size = myReadBuffer.Length;
            if (size <= 0)
            {
                return 0;
            }
            if (offset + size > READ_BUFFER_SIZE)
            {
                discard = offset + size - READ_BUFFER_SIZE;
                size = READ_BUFFER_SIZE - offset;
            }
            //size = myInputStream.Read((byte[])(Array)myReadBuffer, offset, size);
            //commented discard RD 06/03/2023
            //if (discard > 0)
            //{
            //    //ourLogger.warn("Buffer overflow. discarding " + discard + " bytes.");
            //    //myInputStream.skip(discard);
            //    myInputStream.Position += discard;
            //}
            return size;
        }
        /// <summary>
        /// Reads answers (ACK/NAK) for sent messages, sends answer for received
        /// messages. Tries to read full message (PmsMesg), and/or control frame(s),
        /// but does not wait more then 1 second for the remaining part of a message,
        /// if it arrives in pieces. The received messages are put in myCommQueue.
        /// </summary>
        protected internal static  void readMessage()
        {
            //        System.out.println("PMSDEBUG - Entered readMessage. We are now formulating the message...");
            checkReceiveTimeout();
            int bytes = 0;
            PMSDBConnector PMSdbcnntr;
            try
            {
                //string RxedData = mySerialPort.ReadLine();
                //sbyte[] myReadBuffer =new sbyte[READ_BUFFER_SIZE];
                byte[] bytearry = new byte[READ_BUFFER_SIZE];
                //mySerialPort.Read(bytearry, 0, bytearry.Length);
                sbyte[] myReadBuffer = new sbyte[0];
                //sbyte[] myReadBuffer = (sbyte[])(Array)Encoding.ASCII.GetBytes(RxedData);
                int size = 0;
                if (!myRunning)
                {
                    return;
                }
                bool bErr = false;
                bool bAck = false;
                bool bNak = false;
                bool bEnq = false;
                bool bEot = false;
                bool bMsg = false;
                PmsMesg msg = null;
                int offset = 0;
                // Enter the listening loop.
             
                while (true)
                {
                    Task.Delay(300).ConfigureAwait(continueOnCapturedContext: false);;  //9600baud = 1200byte/s = 1024byte/1200byte = 0.85
                    bytearry = Encoding.ASCII.GetBytes(mySerialPort.ReadExisting());
                    myReadBuffer = Array.ConvertAll(bytearry, b => unchecked((sbyte)b));
                    size = readStream(0, myReadBuffer);
                    //while (!bErr && (offset < size && myReadBuffer[0] != 0) && bMsg == false)// && (DateTimeHelper.CurrentUnixTimeMillis() < timeOut)) //commented for now Rd 03/06/2023
                    if (myReadBuffer != null && myReadBuffer.Length > 0)
                    {
                        sbyte b = myReadBuffer[offset++];
                        switch (b)
                        {
                            case ACK:
                                if (bAck || bNak)
                                {
                                    //ourLogger.warn("More than one answer arrived.");
                                }
                                else
                                {
                                    bAck = true;
                                }
                                break;
                            case NAK:
                                if (bAck || bNak)
                                {
                                    //ourLogger.warn("More than one answer arrived.");
                                }
                                else
                                {
                                    bNak = true;
                                }
                                break;
                            case ENQ:
                                if (!bEnq)
                                {
                                    bEnq = true;
                                }
                                break;
                            case EOT:
                                if (!bEot)
                                {
                                    bEot = true;
                                    //myCommQueue.BytesData = PmsCommMonitor<PmsCommData>.rawMonitor(myReadBuffer, size, false);
                                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " SerialPmsAdapter [PMSDEBUG] recvd: <eot> " , System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                                }
                                break;
                            case STX:
                                if (bMsg)
                                {
                                    //ourLogger.warn("More than one data frame arrived.");
                                    bErr = true;// CurSw breaking here - -do we need to? Rd 01/21/2023 commented for now!
                                    break;
                                }
                                bMsg = true;
                                int i = 0;
                                while (i < size - 1)
                                {
                                    if (myReadBuffer[i] == ETX)
                                    {
                                        //if (!PmsMesg.bccOK(myReadBuffer, offset, i - offset + 2))
                                        //{                                            
                                        //    Helper.WriteToFile(DateTime.Now.ToLocalTime() + "bit consistency check (bcc) error.", System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
                                        //}
                                        //else
                                        //{
                                            msg = PmsMesg.fromBytes(myReadBuffer, 1, i - 1);
                                            if (msg == null)
                                            {                                                
                                                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + "Unrecognized data frame.", System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
                                            }
                                        //}
                                        offset = i + 2;
                                        break;
                                    }
                                    i++;
                                }
                                if (i > offset)
                                { // End of message(<ETX><bcc>) cannot be recognized
                                  //RD commented  07/03/2023 not sure if its required
                                  // in the buffer.
                                    //Try to read more data from the InputStream.
                                  try
                                    {
                                        Thread.Sleep(100);
                                    }
                                    catch (Exception ex)
                                    {
                                    }
                                    bMsg = false;
                                    offset--;
                                    size = size + readStream(size, myReadBuffer);
                                }
                                break;
                            default:
                                //ourLogger.warn("Unrecognized frame.");
                                myCommQueue.serialLinkError();
                                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " SerialPmsAdapter [PMSDEBUG] recvd: " + b.ToString(), System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
                                bErr = true;
                                break;
                        }
                        ////}

                        //if (myReadBuffer != null && myReadBuffer.Length > 0)
                        //{
                        if (bEot == false)
                        {
                            myCommQueue.BytesData = PmsCommMonitor<PmsCommData>.rawMonitor(myReadBuffer, size, false);
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " SerialPmsAdapter [PMSDEBUG] recvd: " + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                        }
                        myReadBuffer = new sbyte[0];//new addition to remove existing bytes -- 08/03/2023
                        PMSdbcnntr = new();
                        PMSdbcnntr.PMSLogSave(myCommQueue.BytesData, "PMS: ");
                        if (offset < size)
                        {
                            //ourLogger.warn("Data frame error.");
                            //Helper.WriteToFile(DateTime.Now.ToLocalTime() + "Data frame error." , System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                        }

                        ////  This is a hack to test synchronization.  Needs to be replaced with proper wait/notify
                        ////RD commented yield and sleep time 07/03/2023 not sure if its required
                        //try
                        //{
                        //    Thread.Yield();                            
                        //    Thread.Sleep(waitTime);
                        //}
                        //catch (Exception ex)
                        //{
                        //    //ourLogger.debug("[PMSDEBUG] Exception in processReadMessage() while tring to let PMSCommQuue process.");
                        //    Helper.WriteToFile(DateTime.Now.ToLocalTime() + " [PMSDEBUG] Exception in processReadMessage() while tring to let PMSCommQuue process." + myReadBuffer[0].ToString() + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
                        //}0
                        processReadMessage(bErr, bAck, bNak, bEnq, bEot, bMsg, msg);

                        //RD commented yield and sleep time 07/03/2023 not sure if its required
                        //try
                        //{
                        //    Thread.Yield();
                        //    //Thread.CurrentThread.sleep(waitTime);
                        //    Thread.Sleep(waitTime);
                        //}
                        //catch (Exception ex)
                        //{
                        //    //ourLogger.debug("[PMSDEBUG] Exception in processReadMessage() while tring to let PMSCommQuue process.");
                        //    Helper.WriteToFile(DateTime.Now.ToLocalTime() + "[PMSDEBUG] Exception in processReadMessage() while tring to let PMSCommQuue process." + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
                        //}
                        //Monitor.PulseAll(readMessage);
                        //Thread.Yield();
                        ////Thread.CurrentThread.sleep(waitTime);

                        //commented for now Rd 01/23/2023 start
                        //Monitor.PulseAll(mySerialPort);
                        //end
                    }
                    //else
                    //    Helper.WriteToFile(DateTime.Now.ToLocalTime() + " myReadBuffer[0] null or 0" , System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

                    msg = null;                   
                    bErr = false;
                    bAck = false;
                    bNak = false;
                    bEnq = false;
                    bEot = false;
                    bMsg = false;
                    offset = 0; //new addition as offset for some reason is > 1 few times RD 06/03/2023
                    size = 0; //new addition as offset for some reason is > 1 few times RD 06/03/2023
                }
            }
            catch (IOException e)
            {
                //ourLogger.error("IOException in readMessage().", e);
            }
        }

        /// <param name="bErr"> </param>
        /// <param name="bAck"> </param>
        /// <param name="bNak"> </param>
        /// <param name="bEnq"> </param>
        /// <param name="bEot"> </param>
        /// <param name="bMsg"> </param>
        /// <param name="msg"> </param>
        /// 

        // KRTK 26/05/2023 - Commented existing one and copied same method from TcpIpAdapter
        //protected static internal  void processReadMessage(bool bErr, bool bAck, bool bNak, bool bEnq, bool bEot, bool bMsg, PmsMesg msg)
        //{
        //    //        System.out.println("PMSDEBUG - Entered processReadMessage. We are now going to process the message sent from the PMS...");
        //    if (bErr)
        //    {
        //        writeByte(NAK);
        //        Helper.WriteToFile(DateTime.Now.ToLocalTime() + "[PMSDEBUG] received message is not processed" , System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
        //        return;
        //    }
        //    if (bAck && ((myState == State.SENDING) || (myState == State.SENDING_FINAL) || (myMode == Protocol.FDX)))
        //    {
        //        bAck = false;
        //        myReceivedFrame = ACK;
        //        if (!whatTypeOfMessageIsThis(msg).Equals("PmsRestartMesg"))
        //        {
        //            myRetryCount = 0;
        //        }
        //    }
        //    if (bNak && ((myState == State.SENDING) || (myState == State.SENDING_FINAL) || (myMode == Protocol.FDX)))
        //    {
        //        bNak = false;
        //        myReceivedFrame = NAK;
        //        myCommQueue.serialLinkError();
        //    }
        //    if (bMsg && ((myState == State.RECEIVING) || (myMode == Protocol.FDX)))
        //    {
        //        bMsg = false;
        //        if (msg == null)
        //        {
        //            writeByte(NAK);
        //            myCommQueue.serialLinkError();
        //        }
        //        else
        //        {
        //            writeByte(ACK);                    
        //            Helper.WriteToFile(DateTime.Now.ToLocalTime() + "Message arrived: " + whatTypeOfMessageIsThis(msg) , System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
        //            myCommQueue.put(msg);
        //            //if (myCommQueue.myIncomingMessagesFromPMS_Queue.size() > 1)
        //            if (PmsCommQueue.myIncomingMessagesFromPMS_Queue.Count > 1)
        //            {
        //                Thread.Yield();
        //            }
        //            //commented for now RD 01/23/2023
        //            myReceivingTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myRecTime;
        //        }
        //        if (myMode == Protocol.HDX)
        //        {
        //            myState = State.IDLE;
        //            ////ourLogger.debug(myState);
        //            Helper.WriteToFile(DateTime.Now.ToLocalTime() + myState.ToString(), System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
        //        }
        //        if (myMode == Protocol.MCS)
        //        {
        //            myReceivedMessageCount++;
        //        }
        //    }
        //    if (bMsg && myMode == Protocol.MCS && myState == State.IDLE) 
        //    {
        //        writeByte(NAK);
        //        Helper.WriteToFile(DateTime.Now.ToLocalTime() + "Message received in IDLE", System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
        //        myCommQueue.serialLinkError();
        //    }
        //    //if (msg is McsPmsCheckOutMesg || msg is McsPmsCheckInMesg)
        //    //{
        //    //    writeByte(ACK);
        //    //    myState = State.RECEIVING;
        //    //}
        //    //else
        //    //{
        //    //    writeByte(NAK);
        //    //    myCommQueue.serialLinkError();
        //    //}
        //    //myCommQueue.serialLinkError();

        //    if (bEot && (myMode == Protocol.MCS) && myState == State.RECEIVING)
        //    {
        //        bEot = false;
        //        myState = State.IDLE;
        //        Helper.WriteToFile(DateTime.Now.ToLocalTime() + myState.ToString(), System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
        //        if (myReceivedMessageCount > 1)
        //        {
        //            myCommQueue.put(McsPmsRestartMesg.RESTART);
        //        }
        //        if (myReceivedMessageCount == 0)
        //        {
        //            myCommQueue.put(null); // Polling
        //        }
        //        myReceivedMessageCount = 0;
        //    }
        //    if (bEnq && (myMode != Protocol.FDX))
        //    {
        //        bEnq = false;
        //        if (myState != State.SENDING)
        //        {
        //            myState = State.RECEIVING;
        //            Helper.WriteToFile(DateTime.Now.ToLocalTime() + myState.ToString(), System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
        //            writeByte(ACK);
        //            myReceivingTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myRecTime;
        //            ////ourLogger.debug("Receiving. myReceivingTimeout: " + myReceivingTimeout);
        //            Helper.WriteToFile(DateTime.Now.ToLocalTime() + "Receiving. myReceivingTimeout: " + myReceivingTimeout, System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
        //        }
        //        else
        //        {
        //            writeByte(NAK);
        //        }
        //    }
        //    if (bAck || bNak || bMsg || bEot || bEnq)
        //    {
        //        //ourLogger.warn("Unexpected frame. " + bAck + ", " + bNak + ", " + bMsg + ", " + bEot + ", " + bEnq);
        //    }
        //}

        protected static void processReadMessage(bool bErr, bool bAck, bool bNak, bool bEnq, bool bEot, bool bMsg, PmsMesg msg)
        {
            if (bErr)
            {   //RD 01/29/2023 commented for now -- to be handled later in reat time pms
                //writeByte((byte)NAK);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " SerialPmsAdapter::writeByte - sent: <nak> -- to be handled later in reat time pms", System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
                //ourLogger.warn("received message is not processed");
                return;
            }
            if (bMsg && myMode == Protocol.ONQ)
            {
                McsPmsSaleMesg saleInFlight = myCommQueue.SaleInFlight;
                if (saleInFlight != null) // this check nneds to be verified with the sale id/Posting Sequence Number -- 
                {
                    //ccommented for now as need to figure out where the bool credit is coming from  RD 09/02/2023
                    //if (!saleInFlight.Credit)
                    //{
                    OnQPmsPstAnsMsg msg2 = (OnQPmsPstAnsMsg)msg;
                    myCommQueue.put(msg2);
                    //               }
                    //else
                    //{
                    //	PmsAckVoidedCheck ackMsg = new PmsAckVoidedCheck(saleInFlight.SaleNumber, saleInFlight.VoidSaleNumber);
                    //                   myCommQueue.put(ackMsg);
                    //               }
                    //Thread.Yield() causes thread to stop/pause to be revieved later 01/26/2023-
                    if ((msg == null) && (PmsCommQueue.myIncomingMessagesFromPMS_Queue.Count > 1))
                    {
                        Thread.Yield();
                    }

                }
                else
                {
                    myCommQueue.put(msg);
                }
            }
            else
            {
                if (bAck && ((myState == State.SENDING) || (myState == State.SENDING_FINAL) || (myMode == Protocol.FDX)))
                {
                    bAck = false;
                    myReceivedFrame = ACK;
                    myRetryCount = 0;
                    McsPmsSaleMesg saleInFlight = myCommQueue.SaleInFlight;
                    if (saleInFlight != null)
                    {
                        //ccommented for now as need to figure out where the bool credit is coming from  RD 09/02/2023
                        //if (!saleInFlight.Credit)
                        //{
                        PmsAckPostedCheck ackMsg = new PmsAckPostedCheck(saleInFlight.SaleNumber);
                        myCommQueue.put(ackMsg);
                        //if (myMode == Protocol.FDX)
                        //    myCommQueue.SaleInFlight = null;

                        //               }
                        //else
                        //{
                        //	PmsAckVoidedCheck ackMsg = new PmsAckVoidedCheck(saleInFlight.SaleNumber, saleInFlight.VoidSaleNumber);
                        //                   myCommQueue.put(ackMsg);
                        //               }
                        //Thread.Yield() causes thread to stop/pause to be revieved later 01/26/2023-
                        if ((msg == null) && (PmsCommQueue.myIncomingMessagesFromPMS_Queue.Count > 1))
                        {
                            Thread.Yield();
                        }

                    }
                    //temp code RD 01/24/2023
                    //else
                    //{
                    //    Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIpAdapter:: recvd: " + ACK, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    //    Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIpAdapter:: recvd: " + "saleInFlight", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString()); 
                    //}
                }
                if (bNak && ((myState == State.SENDING) || (myState == State.SENDING_FINAL) || (myMode == Protocol.FDX)))
                {
                    bNak = false;
                    myReceivedFrame = NAK;
                    myCommQueue.serialLinkError();
                }
                if (bMsg && ((myState == State.RECEIVING) || (myMode == Protocol.FDX)))
                {
                    bMsg = false;
                    if (msg == null)
                    {
                        //RD 01/29/2023 commented for now -- to be handled later in reat time pms
                        //writeByte((byte)NAK);
                        myCommQueue.serialLinkError();
                    }
                    else
                    {
                        writeByte((sbyte)ACK);
                        //ourLogger.debug("Message arrived.");
                        myCommQueue.put(msg);
                        //Thread.Yield(); //causes thread to stop/ pause to be revieved later 01 / 26 / 2023 -
                        if (PmsCommQueue.myIncomingMessagesFromPMS_Queue.Count > 1)
                        {
                            Thread.Yield();
                        }
                        //commented for now Rd 01/23/2023                                                
                        myReceivingTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myRecTime;
                    }
                    if (myMode == Protocol.HDX)
                    {
                        myState = State.IDLE;
                        //ourLogger.debug(myState);
                    }
                    if (myMode == Protocol.MCS)
                    {
                        myReceivedMessageCount++;
                    }
                }
                if (bMsg && myMode == Protocol.MCS && myState == State.IDLE)
                {
                    //RD 01/29/2023 commented for now -- to be handled later in reat time pms
                    //writeByte((byte)NAK);
                    //ourLogger.warn("Message received in IDLE");
                    //RD 02/22/2023  this if/else is written to ensure
                    //that Data swap input has a corresponding ack -- 
                    if (msg is McsPmsCheckOutMesg || msg is McsPmsCheckInMesg)
                    {
                        writeByte((sbyte)ACK);
                        myState = State.RECEIVING;
                    }
                    else if (msg is McsPmsRestartMesg)
                    {
                        writeByte((sbyte)ACK);
                        myState = State.RECEIVING;
                        myCommQueue.put(msg);
                    }
                    else
                    {
                        writeByte((sbyte)NAK);
                        myCommQueue.serialLinkError();
                    }
                }
                if (bEot && (myMode == Protocol.MCS) && myState == State.RECEIVING)
                {
                    bEot = false;
                    myState = State.IDLE;
                    //ourLogger.debug(myState);
                    if (myReceivedMessageCount > 1)
                    {
                        myCommQueue.put(McsPmsRestartMesg.RESTART);
                    }
                    if (myReceivedMessageCount == 0)
                    {
                        myCommQueue.put(null); // Polling
                    }
                    myReceivedMessageCount = 0;
                }
                if (bEnq && (myMode != Protocol.FDX))
                {
                    bEnq = false;
                    if (myState != State.SENDING)
                    {
                        myState = State.RECEIVING;
                        //ourLogger.debug(myState);
                        writeByte((sbyte)ACK);
                        //ourLogger.debug("Receiving.");
                        //commented for now Rd 01/23/2023
                        //myReceivingTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myRecTime;
                    }
                    else
                    {
                        //RD 01/29/2023 commented for now -- to be handled later in reat time pms
                        writeByte((sbyte)NAK);
                    }
                }
            }
            if (bAck || bNak || bMsg || bEot || bEnq)
            {
                //ourLogger.warn("Unexpected frame. " + bAck + ", " + bNak + ", " + bMsg + ", " + bEot + ", " + bEnq);
            }
        }

        /// <summary>
        /// Switches to IDLE if timed out in RECEIVING state.
        /// </summary>
        protected static  void checkReceiveTimeout()
        {
            if (myState == State.RECEIVING && DateTimeHelper.CurrentUnixTimeMillis() > myReceivingTimeout)
            {
                myState = State.IDLE;
                ////ourLogger.debug(myState);
                //ourLogger.info("timeout in RECV");
                myReceivedMessageCount = 0;
            }
        }

        /// <summary>
        /// Writes the control frame to myOutputStream, and logs it.
        /// </summary>
        /// <param name="control"> </param>
        protected static internal void writeByte(sbyte control)
        {

            PMSDBConnector PMSdbcnntr;
            if (!mySerialPort.DsrHolding)
            {
                ////ourLogger.debug("PMS DSR is low");
            }
            if (true)
            {
                try
                {
                    byte[] bytary = new byte[1];
                    bytary[0] = (byte) control;
                    mySerialPort.Write(bytary, 0, 1);

                   
                    myCommQueue.BytesData = PmsCommMonitor<PmsCommData>.rawMonitor(new sbyte[] { (sbyte)control }, 1, true);

                    //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " SerialPmsAdapter:: sent: " + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    PMSdbcnntr = new();
                    PMSdbcnntr.PMSLogSave(myCommQueue.BytesData, "BS: ");

                    //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " SerialPmsAdapter:: sent: " + myCommQueue.BytesData + " - " + control.ToString(), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " SerialPmsAdapter:: sent: " + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

                    myCommQueue.BytesData = "";
                    ////ourLogger.debug("SerialPmsAdapter::writeByte::sent: " + PmsCommMonitor.rawMonitor(data, 1, true));
                }
                catch (IOException e)
                {
                    ////ourLogger.debug("IOException in sendMessage(byte): ", e);
                    //			myCommQueue.setLinkDown(true);			
                    //			failedWriteCount++;
                }
            }
            else
            {
                //ourLogger.warn("No receiving device on " + mySerialPort.Name);
            }
        }

        //protected internal virtual void writeMessage(PmsMesg msg)
        //{
        //    ////ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - writeMessage() - Writing message ' " + whatTypeOfMessageIsThis(msg) + " ' to OutputStream");
        //    if (mySerialPort.FlowControlMode != SerialPort.FLOWCONTROL_NONE && !mySerialPort.CTS)
        //    {
        //        // Flow control is enabled, but remote end is not ready!
        //        //ourLogger.warn("BCM DSR is low for " + mySerialPort.Name + " on " + mySerialPort.Name);
        //        // We discard message to avoid blocking the current thread in myOutputStream.write(..)
        //        //ourLogger.warn("SerialPmsAdapter - Message discarded.");
        //        return;
        //    }
        //    try
        //    {
        //        int size;
        //        myOutputStream.Write(myWriteBuffer, 0, size = msg.encode(myWriteBuffer));
        //        myOutputStream.Flush();
        //        string messageString = PmsCommMonitor<PmsCommData>.rawMonitor(myWriteBuffer, size, true);
        //        Helper.WriteToFile(DateTime.Now.ToLocalTime() + " SerialPmsAdapter::writeMessage::sent: " + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
        //          ////ourLogger.debug("SerialPmsAdapter::writeMessage::sent: " + messageString);              
               
        //    }
        //    catch (IOException e)
        //    {
        //        ////ourLogger.debug("IOException in writeMessage(PmsMesg): ", e);
        //        //			myCommQueue.setLinkDown(true);			
        //        //			failedWriteCount++;
        //    }
        //}

        /// <summary>
        /// Writes the message to myOutputStream, and logs it.
        /// </summary>
        /// <param name="msg"> </param>
        protected internal void writeMessage(PmsMesg msg)
        {
            PMSDBConnector PMSdbcnntr;
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG] SerialPmsAdapter - writeMessage() - Writing message ' " + whatTypeOfMessageIsThis(msg) + " ' ", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

            //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " [PMSDEBUG] SerialPmsAdapter - writeMessage() - Writing message ' " + whatTypeOfMessageIsThis(msg) + " ' ", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

            
            if (!mySerialPort.CtsHolding)//mySerialPort.FlowControlMode != SerialPort.FLOWCONTROL_NONE && !mySerialPort.CtsHolding) Need to complete this
                //RD 02/15/2023
            {
                // Flow control is enabled, but remote end is not ready!
                //ourLogger.warn("BCM DSR is low for " + mySerialPort.Name + " on " + mySerialPort.Name);
                // We discard message to avoid blocking the current thread in myOutputStream.write(..)
                //ourLogger.warn("SerialPmsAdapter - Message discarded.");
                //return;
            }
            try
            {
                int size;
                mySerialPort.Write((byte[])(Array)myWriteBuffer, 0, size = msg.encode(myWriteBuffer));
                myCommQueue.BytesData = PmsCommMonitor<PmsCommData>.rawMonitor(myWriteBuffer, size, true);
                //string messageString = PmsCommMonitor.rawMonitor(myWriteBuffer, size, true);
                //ourEventLogger.debug("SerialPmsAdapter::writeMessage::sent: " + messageString);

                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " SerialPmsAdapter::writeMessage::sent: " + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                PMSdbcnntr = new();
                PMSdbcnntr.PMSLogSave(myCommQueue.BytesData, "BS: ");

                //Helper.WriteToFile(DateTime.Now.ToLocalTime() + "SerialPmsAdapter::writeMessage::sent: " + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
               

            }
            catch (IOException e)
            {
                //ourLogger.debug("IOException in writeMessage(PmsMesg): ", e);
                //			myCommQueue.setLinkDown(true);			
                //			failedWriteCount++;
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " SerialPmsAdapter::writeMessage::sent: " + "IOException in writeMessage(PmsMesg): " + e.Message, System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
            }
        }

        public virtual bool Offline
        {
            get
            {
                //		return 	myOffline; 
                return false;
            }
        }
    }
}