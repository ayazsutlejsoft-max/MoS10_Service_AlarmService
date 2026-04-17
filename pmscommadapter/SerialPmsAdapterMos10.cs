// Version update - Build 1.24
using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.flexibar.pmscommadapter.pmsmonitor;
using FlexiBarStub4.utility;
using System;
using System.Collections;
using System.IO.Ports;
using System.Net.Sockets;
using static FlexiBarStub4.flexibar.pmscommadapter.PmsConfig;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public class SerialPmsAdapterMos10 : PmsAdapter
    {
        public enum State
        {
            IDLE,
            SENDING,
            RECEIVING,
            SENDING_FINAL

        }
        private PmsConfig myPmsConfig;
        /// <summary>
		/// Can be System 7 full duplex (FDX = 2), System 7 half duplex (HDX = 1), or MCS (MCS = 0).
		/// Both System 7 and MCS were protocols developed for  Minibar by a third party for the 
		/// Robobar and MCS products, respectively. 
		/// </summary>
		protected internal Protocol myMode;
        public virtual bool isOffline
        {
            get { return false; }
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
        public virtual Protocol Mode
        {
            set
            {
                //lock (this)
                //{
                //    if (!myRunning)
                //    {
                        myMode = value;
                //    }
                //}
            }
            get
            {
                return myMode;
            }
        }
        public virtual PmsCommQueue PmsComQue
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
        //}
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
        //public virtual MinibarConfig Config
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
        public MinibarConfig getConfig()
        {
            return myPmsConfig;
        }
        //public bool isOffline { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public void setConfig(PmsConfig pPmsConfig)
        {
            myPmsConfig = pPmsConfig;
        }
        void Adapter<PmsMesg, PmsConfig>.stop()
        {
            //lock (this)
            //{
            //    if (myRunning)
            //    {
            //        myRunning = false;
                    Monitor.PulseAll(this);
                    ////ourLogger.debug("Stopped.");
                //}
           // }
        }

        public virtual void start()
        {
            lock (this)
            {
                if (myInputStream == null)
                {
                    ////ourLogger.warn("Open a port for me, please!");
                    return;
                }
                if (!myRunning)
                {
                    ////ourLogger.debug("Started.");
                    //myListenerThread = new Thread(this, "McsPmsTcpListener");
                    //myListenerThread.Start();
                    //myRunning = true;
                }
            }
        }

        bool blnret = false;
        protected internal PmsCommQueue myCommQueue;

        protected internal NetworkStream myInputStream = null;
        protected internal SerialPort mySerialPort = null;
        // Fixed input buffer for serialEvent.
        protected internal const int READ_BUFFER_SIZE = 256;

        protected internal sbyte[]? myReadBuffer = new sbyte[READ_BUFFER_SIZE];

        protected internal sbyte[]? myWriteBuffer = new sbyte[READ_BUFFER_SIZE];

        protected internal sbyte myReceivedFrame;

        protected internal Stream myOutputStream = null;

        protected internal static int myRetryCount = 0;

        //	private volatile int failedWriteCount = 0; 

        public const int RETRY_MAX = 3;

        protected internal bool myRunning;

        protected internal long myAckTime;

        protected internal long myNakTime;

        protected internal long myRecTime;


        protected internal int myReceivedMessageCount = 0;

        protected internal long myReceivingTimeout;

        /// <summary>
        /// Can be IDLE, SENDING, or RECEIVING.
        /// </summary>
        protected internal State myState;

        protected internal int readMessageWaitTime = 1000;

        protected internal int waitTime = 100;

        public const sbyte STX = 0x02;

        public const sbyte ETX = 0x03;

        public const sbyte EOT = 0x04;

        public const sbyte ENQ = 0x05;

        public const sbyte ACK = 0x06;

        public const sbyte NAK = 0x15;

        protected internal SerialPort mysrlportconfg;

        /// <param name="commQueue">
        ///            Where to put received messages. </param>
        /// <seealso cref= McsSerialPmsControlImpl#put(PmsMesg) </seealso>
        protected internal SerialPmsAdapterMos10(PmsCommQueue commQueue)
        {
            myCommQueue = commQueue;
        }

        public SerialPmsAdapterMos10()
        {

        }
        public SerialPmsAdapterMos10(SerialPort srp)
        {
            mySerialPort = srp;
        }
        protected internal virtual void readMessage()
        {
            //        System.out.println("PMSDEBUG - Entered readMessage. We are now formulating the message...");
            //checkReceiveTimeout();
            PMSDBConnector PMSdbcnntr;
            long timeOut = DateTimeHelper.CurrentUnixTimeMillis() + readMessageWaitTime;
            try
            {
                int size = readStream(0);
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
                while (!bErr && (offset < size) && (DateTimeHelper.CurrentUnixTimeMillis() < timeOut))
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
                            }
                            break;
                        case STX:
                            if (bMsg)
                            {
                                //ourLogger.warn("More than one data frame arrived.");
                                bErr = true;
                                break;
                            }
                            bMsg = true;
                            int i = offset;
                            while (i < size - 1)
                            {
                                if (myReadBuffer[i] == ETX)
                                {
                                    if (!PmsMesg.bccOK(myReadBuffer, offset, i - offset + 2))
                                    {
                                        //ourLogger.warn("bit consistency check (bcc) error.");
                                    }
                                    else
                                    {
                                        msg = PmsMesg.fromBytes(myReadBuffer, offset, i - offset);
                                        if (msg == null)
                                        {
                                            //ourLogger.info("Unrecognized data frame.");
                                        }
                                    }
                                    offset = i + 2;
                                    break;
                                }
                                i++;
                            }
                            if (i > offset)
                            { // End of message(<ETX><bcc>) cannot be recognized
                              // in the buffer.
                              // Try to read more data from the InputStream.
                                try
                                {
                                    Thread.Sleep(100);
                                }
                                catch (Exception Ex)
                                {
                                }
                                bMsg = false;
                                offset--;
                                size = size + readStream(size);
                            }
                            break;
                        default:
                            //ourLogger.warn("Unrecognized frame.");
                            myCommQueue.serialLinkError();
                            bErr = true;
                            break;
                    }
                }
                myCommQueue.BytesData = PmsCommMonitor<PmsCommData>.rawMonitor(myReadBuffer, size, false);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " SerialPmsAdapter [PMSDEBUG] recvd:" + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                PMSdbcnntr = new();
                PMSdbcnntr.PMSLogSave(myCommQueue.BytesData, "PMS: ");
                //ourLogger.debug("SerialPmsAdapter [PMSDEBUG] recvd: " + PmsCommMonitor.rawMonitor(myReadBuffer, size, false));
                //ourDataLogger.debug("SerialPmsAdapter [PMSDEBUG] recvd: " + PmsCommMonitor.rawMonitor(myReadBuffer, size, false));
                if (offset < size)
                {
                    //ourLogger.warn("Data frame error.");
                }

                //// MGR : This is a hack to test synchronization.  Needs to be replaced with proper wait/notify
                //try
                //{
                //    Thread.yield();
                //    Thread.CurrentThread.sleep(waitTime);
                //}
                //catch (Exception e)
                //{
                //    Console.WriteLine(e.ToString());
                //    Console.Write(e.StackTrace);
                //    //ourLogger.debug("[PMSDEBUG] Exception in processReadMessage() while tring to let PMSCommQuue process.");
                //}
                processReadMessage(bErr, bAck, bNak, bEnq, bEot, bMsg, msg);
                //try
                //{
                //    Thread.yield();
                //    Thread.CurrentThread.sleep(waitTime);
                //}
                //catch (Exception e)
                //{
                //    Console.WriteLine(e.ToString());
                //    Console.Write(e.StackTrace);
                //    //ourLogger.debug("[PMSDEBUG] Exception in processReadMessage() while tring to let PMSCommQuue process.");
                //}
                //Monitor.PulseAll(this);
            }
            catch (IOException e)
            {
                //ourLogger.error("IOException in readMessage().", e);
            }
        }
        protected internal virtual int readStream(int offset)
        {
            //        System.out.println("PMSDEBUG - Entered readStream. We are now going to read the byte stream!");
            if (!myRunning)
            {
                //myInputStream.skip(myInputStream.available());
                return 0;
            }
            int size = 0;
            int discard = 0;
            //size = myInputStream
            if (size <= 0)
            {
                return 0;
            }
            if (offset + size > READ_BUFFER_SIZE)
            {
                discard = offset + size - READ_BUFFER_SIZE;
                size = READ_BUFFER_SIZE - offset;
            }
            size = myInputStream.Read((byte[])(Array)myReadBuffer, offset, size);
            if (discard > 0)
            {
                //ourLogger.warn("Buffer overflow. discarding " + discard + " bytes.");
                //myInputStream.skip(discard);
                myInputStream.Position += discard;
            }
            return size;
        }

        protected internal virtual void processReadMessage(bool bErr, bool bAck, bool bNak, bool bEnq, bool bEot, bool bMsg, PmsMesg msg)
        {
            //        System.out.println("PMSDEBUG - Entered processReadMessage. We are now going to process the message sent from the PMS...");
            if (bErr)
            {
                writeByte(NAK);
                //ourLogger.debug("[PMSDEBUG] received message is not processed");
                return;
            }
            if (bAck && ((myState == State.SENDING) || (myState == State.SENDING_FINAL) || (myMode == Protocol.FDX)))
            {
                bAck = false;
                myReceivedFrame = ACK;
                if (!whatTypeOfMessageIsThis(msg).Equals("PmsRestartMesg"))
                {
                    myRetryCount = 0;
                }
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
                    writeByte(NAK);
                    myCommQueue.serialLinkError();
                }
                else
                {
                    writeByte(ACK);
                    //ourLogger.debug(" [PMSDEBUG] Message arrived: " + whatTypeOfMessageIsThis(msg));
                    //myCommQueue.put(msg);
                    //if (myCommQueue.myIncomingMessagesFromPMS_Queue.size() > 1)
                    //{
                    //    Thread.yield();
                    //}
                    //myReceivingTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myRecTime;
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
                writeByte(NAK);
                //ourLogger.warn("Message received in IDLE");
                myCommQueue.serialLinkError();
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
                    writeByte(ACK);
                    myReceivingTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myRecTime;
                    //ourLogger.debug("Receiving. myReceivingTimeout: " + myReceivingTimeout);
                }
                else
                {
                    writeByte(NAK);
                }
            }
            if (bAck || bNak || bMsg || bEot || bEnq)
            {
                //ourLogger.warn("Unexpected frame. " + bAck + ", " + bNak + ", " + bMsg + ", " + bEot + ", " + bEnq);
            }
        }
        protected internal virtual void writeByte(sbyte control)
        {
            PMSDBConnector PMSdbcnntr;
            //if (!mySerialPort.DSR)
            //{
            //    //ourLogger.debug("PMS DSR is low");
            //}
            if (true)
            {
                try
                {
                    myOutputStream.WriteByte((byte)control);
                    myOutputStream.Flush();
                    sbyte[] data = new sbyte[] { control };
                    myCommQueue.BytesData = PmsCommMonitor<PmsCommData>.rawMonitor(new sbyte[] { (sbyte)control }, 1, true);
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " SerialPmsAdapter::writeByte::sent: " + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    PMSdbcnntr = new();
                    PMSdbcnntr.PMSLogSave(myCommQueue.BytesData, "BS: ");
                    //ourEventLogger.debug("SerialPmsAdapter::writeByte::sent: " + PmsCommMonitor.rawMonitor(data, 1, true));
                    //ourLogger.debug("SerialPmsAdapter::writeByte::sent: " + PmsCommMonitor.rawMonitor(data, 1, true));
                }
                catch (IOException e)
                {
                    //ourLogger.debug("IOException in sendMessage(byte): ", e);
                    //			myCommQueue.setLinkDown(true);			
                    //			failedWriteCount++;
                }
            }
            else
            {
                //ourLogger.warn("No receiving device on " + mySerialPort.Name);
            }
        }
        public virtual bool sendMessage(sbyte[] buffer)
        {
            bool blretval=false;
            try
            {
                //closePort();
                //openPort();
                mySerialPort.Write((byte[])(Array)buffer,0, buffer.Count());
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + System.Text.Encoding.UTF8.GetString((byte[])(Array)buffer) + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());                
                //closePort();
                blretval = true; // Later need to put into required conditions satifying enq.ack etc

            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine("ArgumentNullException: {0}", e);
            }
            catch (Exception e)
            {
                Console.WriteLine("SocketException: {0}", e);
            }
            return blretval;
        }

        public virtual void openPort()
        {
            //In S4, gets data from Db need to change that..
            //SerialPortConfig portConfig = (SerialPortConfig)myPmsConfig.getPortConfig();
            mySerialPort = new();
            mySerialPort = mysrlportconfg;
            //mySerialPort.BaudRate = mysrlportconfg.BaudRate;
            //mySerialPort.PortName = mysrlportconfg.PortName;
            //mySerialPort.DataBits = mysrlportconfg.DataBits;
            //mySerialPort.StopBits = mySerialPort.StopBits;
            //mySerialPort.Handshake = mySerialPort.Handshake;
            //mySerialPort.Parity = mySerialPort.Parity;
            if (mySerialPort.IsOpen == false)
                mySerialPort.Open();
            

        }
        public virtual void openPort(SerialPortConfig portConfig)
        {
            //In S4, gets data from Db need to change that..
            //SerialPortConfig portConfig = (SerialPortConfig)myPmsConfig.getPortConfig();
            if (mySerialPort.IsOpen == false)
            {
                mySerialPort.Open();
            }

        }

        public virtual void closePort()
        {

            if (mySerialPort.IsOpen == true)
            {
                mySerialPort.Close();
            }
        }

        public virtual bool sendMessage(PmsMesg msg)
        {
            bool blretval = false;
            sbyte[] ourData = new sbyte[256];
            try
            {
                //closePort();
                //openPort();
                // Send the message to the connected Serial port.
                msg.encode(ourData);
                //mySerialPort.Write((byte[])(Array)myWriteBuffer, 0, myWriteBuffer.Count());
                mySerialPort.WriteLine(System.Text.Encoding.UTF8.GetString((byte[])(Array)ourData));
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + System.Text.Encoding.UTF8.GetString((byte[])(Array)ourData) + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());
                //mySerialPort.DiscardOutBuffer();
                //closePort();
                blretval = true; // Later need to put into required conditions satifying enq.ack etc
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine("ArgumentNullException: {0}", e);
            }
            catch (Exception e)
            {
                Console.WriteLine("SocketException: {0}", e);
            }
            //    lock (this)
            //{
            //    checkReceiveTimeout();
            //    start();
            //    if (!myRunning || (msg == null))
            //    {
            //        //ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - Cannot send message. " + whatTypeOfMessageIsThis(msg));
            //        return false;
            //    }
            //    if (myState == State.RECEIVING)
            //    {
            //        //ourLogger.info("Waiting. State: " + myState);
            //        waitForAck(myRecTime); // wait and retry
            //        if (myState == State.RECEIVING)
            //        {
            //            //ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - Cannot send message. " + whatTypeOfMessageIsThis(msg));
            //            return false;
            //        }
            //    }
            //    if (myMode != Protocol.FDX)
            //    {
            //        myState = State.SENDING;
            //        //ourLogger.debug(myState);
            //    }
            //    //ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - Sending message: " + whatTypeOfMessageIsThis(msg));
            //    if (!whatTypeOfMessageIsThis(msg).Equals("PmsRestartMesg"))
            //    {
            //        myRetryCount = 0;
            //    }
            //    while (myRunning)
            //    {
            //        myReceivedFrame = 0;
            //        if (myMode == Protocol.FDX)
            //        {
            //            if (sendInSENDING(msg))
            //            {
            //                ////ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - Message sent. " + whatTypeOfMessageIsThis(msg));
            //                return true;
            //            }
            //            else
            //            {
            //                //ourLogger.info("[PMSDEBUG] SerialPmsAdapter - Sending not succeed. " + whatTypeOfMessageIsThis(msg));
            //            }
            //        }
            //        else
            //        {
            //            writeByte(ENQ);
            //            switch (waitForAck(myAckTime))
            //            {
            //                case ACK:
            //                    if (myMode == Protocol.HDX)
            //                    {
            //                        myState = State.SENDING_FINAL;
            //                        //ourLogger.debug("[PMSDEBUG] SerialPmsAdapter :: sendMessage - " + myMode + " : " + myState);
            //                    }
            //                    if (sendInSENDING(msg))
            //                    { // success
            //                        if (myMode == Protocol.MCS)
            //                        {
            //                            writeByte(EOT);
            //                        }
            //                        if (myState != State.RECEIVING)
            //                        {
            //                            myState = State.IDLE;
            //                            //ourLogger.debug(myState);
            //                        }
            //                        //ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - Message sent: " + whatTypeOfMessageIsThis(msg));
            //                        return true;
            //                    }
            //                    else
            //                    { // some error
            //                      //ourLogger.info("[PMSDEBUG] SerialPmsAdapter - Sending not succeed. " + whatTypeOfMessageIsThis(msg));
            //                        if (myMode == Protocol.MCS)
            //                        {
            //                            writeByte(EOT);
            //                        }
            //                        break;
            //                    }
            //                case NAK: // same as in case of timeout
            //                          //ourLogger.debug("[PMSDEBUG] NAK in SEND. State: " + myState + " Message: " + whatTypeOfMessageIsThis(msg));
            //                    break;
            //                default: // timeout
            //                         //ourLogger.info("[PMSDEBUG] Timeout in SEND. " + whatTypeOfMessageIsThis(msg));
            //                    break;
            //            } // end switch
            //        }
            //        if ((++myRetryCount >= RETRY_MAX) || (msg is PmsRestartMesg))
            //        { // Do not resend restart message.
            //            if (myMode == Protocol.MCS)
            //            {
            //                writeByte(EOT);
            //            }
            //            if (myState != State.RECEIVING)
            //            {
            //                myState = State.IDLE;
            //                //ourLogger.debug(myState);
            //            }
            //            // if we are less than the retry count
            //            // to address PHH PMS issues. TODO determine to change this or keep this - dev cya
            //            //ourLogger.debug("SerialPmsAdapter - sendMessage() : myRetryCount = " + myRetryCount);
            //            if (myRetryCount == RETRY_MAX)
            //            { //meaning we sent the message 3 times
            //                myRetryCount = 0;
            //                //ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - Message attempted to be sent: " + whatTypeOfMessageIsThis(msg));
            //                //ourLogger.debug("SerialPmsAdapter - sendMessage() : MESSAGE NOT ACKNOWLEDGED. MOVING ON. Return False. ");
            //                return false;
            //            }
            //            else
            //            {
            //                //==================Original logic===========================
            //                //ourLogger.debug(myState);
            //                //ourLogger.info("[PMSDEBUG] SerialPmsAdapter - Sending given up.");
            //                return false;
            //                //==================Original logic===========================
            //            }
            //        }
            //        else
            //        {
            //            //ourLogger.info("[PMSDEBUG] Waiting.");
            //            waitForAck(myNakTime); // wait and retry
            //        }
            //    } // end while
            //    if (myState != State.RECEIVING)
            //    {
            //        myState = State.IDLE;
            //        //ourLogger.debug(myState);
            //    }
            //ourLogger.debug("Stopped.");
            return false;
            //}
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
                    catch (Exception Ex)
                    {
                        ////ourLogger.warn("Interrupted in wait().");
                    }
                    if (!myRunning)
                    {
                        //ourLogger.debug("Stop signal founded.");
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
		/// Switches to IDLE if timed out in RECEIVING state.
		/// </summary>
		protected internal virtual void checkReceiveTimeout()
        {
            if (myState == State.RECEIVING && DateTimeHelper.CurrentUnixTimeMillis() > myReceivingTimeout)
            {
                myState = State.IDLE;
                //ourLogger.debug(myState);
                //ourLogger.info("timeout in RECV");
                myReceivedMessageCount = 0;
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
        protected internal virtual bool sendInSENDING(PmsMesg msg)
        {
            // //ourLogger.debug("start of sendInSENDING().");
            writeMessage(msg);

            //while (msg != null)
            //{
            //    myReceivedFrame = 0;
            //    try
            //    {
            //        writeMessage(msg);
            //    }
            //    catch (Exception e)
            //    {
            //        myCommQueue.LinkDown = true;
            //        //ourLogger.fatal("[PMSDEBUG] Exception in writeMessage(PmsMesg)", e);
            //        throw new Exception("Exception in writeMessage(PmsMesg)", e);
            //    }
            //    switch (waitForAck(myAckTime))
            //    {
            //        case ACK:
            //            //ourLogger.debug("[PMSDEBUG] Message Sent: " + whatTypeOfMessageIsThis(msg));
            //            return true;
            //        case NAK: // retry immediately
            //            if ((++myRetryCount >= RETRY_MAX) || (msg is PmsRestartMesg))
            //            { // Do not resend restart
            //              // message.
            //                --myRetryCount;
            //                return false;
            //            }
            //            else
            //            {
            //                //ourLogger.info("Retry sending.");
            //                break;
            //            }
            //        default: // timeout
            //            return false;
            //    }
            //}
            return true;
        }

        /// <summary>
        /// Writes the message to myOutputStream, and logs it.
        /// </summary>
        /// <param name="msg"> </param>
        protected internal virtual void writeMessage(PmsMesg msg)
        {

            PMSDBConnector PMSdbcnntr;
            //ourLogger.debug("[PMSDEBUG] SerialPmsAdapter - writeMessage() - Writing message ' " + whatTypeOfMessageIsThis(msg) + " ' to OutputStream");
            //if (mySerialPort.FlowControlMode != SerialPort.FLOWCONTROL_NONE && !mySerialPort.CTS)
            //{
            //    // Flow control is enabled, but remote end is not ready!
            //    //ourLogger.warn("BCM DSR is low for " + mySerialPort.Name + " on " + mySerialPort.Name);
            //    // We discard message to avoid blocking the current thread in myOutputStream.write(..)
            //    //ourLogger.warn("SerialPmsAdapter - Message discarded.");
            //    return;
            //}
            try
            {
                int size;
                myOutputStream.Write((byte[])(Array)myWriteBuffer, 0, size = msg.encode(myWriteBuffer));
                myOutputStream.Flush();
                myCommQueue.BytesData = PmsCommMonitor<PmsCommData>.rawMonitor(myWriteBuffer, size, true);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " SerialPmsAdapter::writeMessage::sent:" + PmsCommMonitor<PmsCommData>.rawMonitor(myWriteBuffer, size, true), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                PMSdbcnntr = new();
                PMSdbcnntr.PMSLogSave(myCommQueue.BytesData, "BS: ");
                //ourEventLogger.debug("SerialPmsAdapter::writeMessage::sent: " + messageString);
                //ourLogger.debug("SerialPmsAdapter::writeMessage::sent: " + messageString);
                //RawPmsMessage newRawMsg = new RawPmsMessage(messageString);
                //try
                //{
                //    newRawMsg.save();
                //}
                //catch (org.hibernate.exception.DataException e)
                //{
                //    //ourLogger.error("Data Exception while storing raw PMS message: " + msg.ToString() + ": Exception " + e);
                //}
            }
            catch (IOException e)
            {
                //ourLogger.debug("IOException in writeMessage(PmsMesg): ", e);
                //			myCommQueue.setLinkDown(true);			
                //			failedWriteCount++;
            }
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


    }
}
