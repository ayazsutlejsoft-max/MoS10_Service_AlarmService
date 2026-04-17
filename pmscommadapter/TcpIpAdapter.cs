// Version update - Build 1.24
using BarCommandAPI;
using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.pmscommadapter.pmsmonitor;
using FlexiBarStub4.utility;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using NTPS5.BsnsOps.Model;
using S5NTP.ResourcesBsnsOps;
using System;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Timers;
using System.Xml.Linq;
using static FlexiBarStub4.flexibar.pmscommadapter.PmsConfig;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
	/// RD - 9/9/2022 -  
	/// <summary>
	/// PMS Communicator. Sends and receives byte stream messages over
	/// TCPIP communication link. 
	/// 
	/// 
	/// </summary>

	public class TcpIpAdapter : PmsAdapter //, IAsyncInitialization, BaseThread, ThreadStart, PmsAdapter
    {

		public enum State
		{
			IDLE,
			SENDING,
			RECEIVING,
			SENDING_FINAL

		}

        //private static Logger ourLogger = Logger.getLogger("FlexiBarStub4.flexibar.pmscommadapter.TcpIpAdapter");
        //private static Logger ourEventLogger = Logger.getLogger("pms_event");


        protected internal Thread myListenerThread; // listens on the socket for input from the PMS and calls
                                                    // readMessage to make it available to PmsCommQueue. 

        protected static internal PmsCommQueue myCommQueue;
        // protected internal PmsCommQueue myCommQueue;
        // protected PmsCommQueue myCommQueue; // made public as pmscommqueue overloaded constructor
        // not firing the task, need to check again -- RD 01/11/2023 
        protected internal Socket mySocket = null;

		protected internal NetworkStream myInputStream = null;

		protected internal NetworkStream myOutputStream = null;

		protected static internal int myRetryCount = 0;

		private static volatile int failedWriteCount = 0;
		private volatile bool myPaused = false;

		protected internal const int RETRY_MAX = 3;

		protected static internal bool myRunning;

		protected internal long myAckTime;

		protected internal long myNakTime;

		protected static internal long myRecTime;

		protected internal const int READ_BUFFER_SIZE = 256;

		protected internal sbyte[]? myWriteBuffer = new sbyte[READ_BUFFER_SIZE];

		protected static internal sbyte myReceivedFrame;

		protected static internal int myReceivedMessageCount = 0;

		protected static internal long myReceivingTimeout;

		/// <summary>
		/// Can be IDLE, SENDING, or RECEIVING.
		/// </summary>
		protected static State myState;

		private string myAdapterHost;

		private int myAdapterPollingInterval;
        private static IPAddress localAddr = IPAddress.Parse(PmsStartupIntf.cfgPmsDev.Dev_M10IPAddress);
        private static int myAdapterPort = int.Parse(PmsStartupIntf.cfgPmsDev.Dev_M10LstnrPort);


        //private static TcpListener tcplstnr = null;
        //static IPAddress localAddr = IPAddress.Parse("192.168.0.134");
        protected static Thread myRunningOutgoingThread;



        /// <summary>
        /// Can be System 7 full duplex (FDX = 2), System 7 half duplex (HDX = 1), or MCS (MCS = 0).
        /// Both System 7 and MCS were protocols developed for  Minibar by a third party for the 
        /// Robobar and MCS products, respectively. 
        /// </summary>
        protected static internal Protocol myMode;

		private PmsConfig myPmsConfig; // PmsConfiguration associated with this serial adapter.

		//Temporary property as its used in serial port confg
		//to be removed later RD 01/12/2022
        public virtual SerialPort SrlPrtCnfg
        {
			get;set;
        }
        Thread myRunninginThread;

        public const sbyte STX = 0x02;

		public const sbyte ETX = 0x03;

		public const sbyte EOT = 0x04;

		public const sbyte ENQ = 0x05;

		public const sbyte ACK = 0x06;

		public const sbyte NAK = 0x15;

        public const sbyte CONTEST = 0x16;
        //public Task Initialization { get; private set; }

        public  TcpIpAdapter() : base()
        {
            //Initialization = InitializeAsync();
            // TcpListener server = new TcpListener(port);
            //tcplstnr = new TcpListener(localAddr, myAdapterPort);
            //tcplstnr.ExclusiveAddressUse = false;            
            //// Start listening for client requests.
            //tcplstnr.Start();
            //myRunninginThread = new Thread(CallTcpRecieve);
            //myRunninginThread.Start();

            try
            {
                CallTcpRecieve();
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex);
            }
        }

        private static System.Threading.Timer enqTimer;
        static void taskEnqTimer()
        {
            Task.Factory.StartNew(() => { runEnqTimer(); },TaskCreationOptions.LongRunning);
        }

        static void runEnqTimer()
        {

            // KRTK - 16/05/2023
            // ONQ protocol doesn't need an enquiry so we are checking if it is not ONQ
            if (PmsStartupIntf.cfgPmsDev.Dev_Protocol != Protocol.ONQ.ToString())
            {
                var autoEvent = new AutoResetEvent(false);

                enqTimer = new System.Threading.Timer(EnqHndShk, autoEvent, 0, PmsStartupIntf.cfgPmsDev.Dev_PollFreq);

                autoEvent.WaitOne();
            }


        }

        // KRTK - 13/05/2023 - This method needs relooking
        // as the check in, check out and sales data
        // that which are being sent and received should not clash with this call
        public static void EnqHndShk(Object stateInfo)
        {
            //myCommQueue.webPut(null);
            if(PmsCommQueue.myInnerState == PmsCommQueue.RUNNING && PmsCommQueue.myOutgoingMessageToPMS_Queue.Count==0 && PmsCommQueue.myIncomingMessagesFromPMS_Queue.Count==0 && PmsCommQueue.mySaleInFlight == null && myState!=State.RECEIVING)
            {
                //PmsCommQueue.LinkDown = false;
                //myCommQueue.ResendSaleInFlight = false;
                if (PmsCommQueue.IsCoolDown)
                {
                    PmsCommQueue.IsCoolDown = false;
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " TcpIPAdapter : PMS Alive Check cool down", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    Thread.Sleep(10000);
                }
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " TcpIPAdapter : PMS Alive Check", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                writeByte((byte)ENQ);
            }
        }
        //private async Task InitializeAsync()
        //{
        //    // Asynchronously initialize this instance.
        //    //await CallTcpRecieve();
        //}
        /// <param name="commQueue">
        ///            Where to put received messages. </param>
        /// <seealso cref= McsSerialPmsControlImpl#put(PmsMesg) </seealso>
        protected internal TcpIpAdapter(PmsCommQueue commQueue) : base()
        {
            //

            //Initialization = InitializeAsync();              
            myCommQueue = commQueue;
            //myRunninginThread = new Thread(CallTcpRecieve);
            //myRunninginThread.Start();
            //myRunningOutgoingThread = new Thread(sender);

            CallTcpRecieve();
        }
        //protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        //{

        //    await CallTcpRecieve();
        //    // await DoReceiveAsync(udpSocket_e, throughput, cancelToken);
        //    //}
        //}


         static async Task CallTcpRecieve()
        {
            await Task.Run(() =>
            {
                if (!myRunning)
                {
                    try
                    {
                        //Thread.Sleep(myAdapterPollingInterval);

                        //if (!myPaused)
                        //{
                        //server.Start();
                        //TcpClient client = server.AcceptTcpClient();
                        //myOutputStream = mySocket.OutputStream;
                        //myInputStream = client.GetStream();

                        //myRunning = true;
                        Recieve();
                        // McsIncomingMsgs();
                        //}
                    }
                    catch (Exception ex)
                    {
                    }
                    //Thread.Yield(); With yield listener stops - RD 01/28/2023
                }
            });
        }

        //internal ThreadStart CallTcpRecieve = () =>
        //{


        //    if (!myRunning)
        //    {
        //        try
        //                {
        //                    //Thread.Sleep(myAdapterPollingInterval);

        //                    //if (!myPaused)
        //                    //{
        //                    //server.Start();
        //                    //TcpClient client = server.AcceptTcpClient();
        //                    //myOutputStream = mySocket.OutputStream;
        //                    //myInputStream = client.GetStream();
                       
        //                    //myRunning = true;
        //                    Recieve();
        //                    // McsIncomingMsgs();
        //            //}
        //        }
        //        catch (Exception ex)
        //                {
        //                }
        //        //Thread.Yield(); With yield listener stops - RD 01/28/2023
        //    }
        //    // throw new Exception("Something bad happened");

        //};

        //async Task CallTcpRecieve()
        //{
        //    await Task.Run(() =>
        //   // await Task.Factory.StartNew(() =>
        //    {

        //        if (!myRunning)
        //        {
        //            try
        //            {
        //                //Thread.Sleep(myAdapterPollingInterval);

        //                //if (!myPaused)
        //                //{
        //                    //server.Start();
        //                    //TcpClient client = server.AcceptTcpClient();
        //                    //myOutputStream = mySocket.OutputStream;
        //                    //myInputStream = client.GetStream();
        //                    // TcpListener server = new TcpListener(port);
        //                    server = new TcpListener(localAddr, myAdapterPort);

        //                    // Start listening for client requests.
        //                    server.Start();
        //                    myRunning = true;
        //                    //readMessage();
        //                    McsIncomingMsgs();
        //                //}
        //            }
        //            catch (Exception ex)
        //            {
        //            }
        //        }
        //        // throw new Exception("Something bad happened");
        //    });;
        //}


        //Start commented as this is not required Rd 01/21/2023
        //public override void run() //override
        //{
        //    //ourLogger.info("Listener started");
        //    while (myRunning)
        //    //while (!Thread.CurrentThread.Interrupted && myRunning
        //    {
        //        try
        //        {
        //            Thread.Sleep(myAdapterPollingInterval);
        //        }
        //        catch (Exception ex)
        //        {
        //        }
        //        if (!myPaused)
        //        {
        //            readMessage();
        //        }
        //    }
        //}

        //End
        // This run method takes the place of the serialEvent method in the serial adapter. 
        // serialEvent is called by a third party thread which monitors the COM port status.
        // Since we don't have such a third party thread, we must spawn our own to monitor the 
        // TCP/IP socket. 
        //public override void run()
        //public Task Recieve = Task.Run(() =>
        //internal static ThreadStart sender = () =>
        //{
        //    while (!killed)
        //    {
        //        try
        //        {
        //            //McsIncomingMsgs();
        //            readMessage();
        //        }
        //        catch (Exception e)
        //        {
        //            //Console.WriteLine(e.ToString());
        //            Console.Write(e.StackTrace);
        //            Helper.WriteToFile(DateTime.Now.ToLocalTime() + ": " + "[BarCommQueue : sender Thread] Exception " + e.Message, helper_repository.TracePath);
        //        }
        //        Thread.Yield();
        //    }

        //};
        //internal static ThreadStart CallTcpRecieve = () =>
        //{
        //    //ourLogger.info("Listener started");
        //    //while (!Thread.CurrentThread.Interrupted && myRunning)

        //    while (!myRunning)
        //    {
        //        try
        //        {
        //            Thread.Sleep(myAdapterPollingInterval);

        //            if (!myPaused)
        //            {
        //                //server.Start();
        //                //TcpClient client = server.AcceptTcpClient();
        //                //myOutputStream = mySocket.OutputStream;
        //                //myInputStream = client.GetStream();
        //                readMessage();
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //        }
        //    }
        //    //ourLogger.info("Shut down, exiting.");
        //};

        public virtual bool isOffline
        {
            get { return false; }
        }
        /// <summary>
        /// Tries to send a message to PMS at maximum 3 times (if not success).
        /// </summary>
        /// <param name="msg">
        ///            the PmsMesg to send. </param>
        /// <returns> true if sending succeeded. </returns>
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
        public void setConfig(PmsConfig pPmsConfig)
        {
            myPmsConfig = pPmsConfig;
        }

        public bool sendMessage(PmsMesg msg)
        {

            //bool blnsndmsg = false;
            lock (this)
            {
                try
                {
                    if (msg != null)
                    {
                        //ourLogger.debug("Just entered sendMessage method, msg.toString() is: " + msg.ToString() + ", and the class of msg is: " + msg.GetType() + ", and msg.getMesgTime() is: " + msg.MesgTime);
                    }
                    else
                    {
                        //ourLogger.debug("Just entered sendMessage method and got an incoming PmsMesg that was null");
                    }
                    //Commented for now RD 01/27/2023
                    checkReceiveTimeout();
                    if (failedWriteCount >= 3)
                    {

                        myPaused = true;
                        // KRTK - 12/05/2022 - Following lines are commented as they don't have any relevance as of now
                        //closePort();
                        //openPort();
                        /*This is to ensure that if the app is down but the sysetem is up the PMS flag 
                         should still show Not avilable RD 11/05/2023 */
                        PmsCommQueue.LinkDown = true;
                        myCommQueue.ResendSaleInFlight = true;

                        if(!(msg is McsPmsRestartMesg || msg is PmsRestartMesg || msg is OnQPmsDataSwapRequest))
                        {
                            Constants.PMSLogger.Error(": [PMSDEBUG] TcpIpAdapter - Failed to send sale");
                            PmsCommQueue.handleFailedSale(msg);
                        }
                        //}

                        //myPaused = false;
                        failedWriteCount = 0;
                    }
                    //start();
                    if (!myRunning || (msg == null))
                    {
                        //ourLogger.debug("Cannot send message. Message: " + msg);
                        return false;
                    }
                    if (myState == State.RECEIVING)
                    {
                        //ourLogger.info("Waiting.");
                        //commented for now RD 01/23/2023
                        waitForAck(myRecTime); // wait and retry
                        //waitForAck(ACK);
                        if (myState == State.RECEIVING)
                        {
                            //ourLogger.debug("Cannot send message. Still receiving.");
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + "Cannot send message. Still receiving.", System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
                            //commented for now RD 01/23/2023 - uncommented - 02/21/2023
                            return false;
                        }
                    }
                    if (myMode != Protocol.FDX)
                    {
                        myState = State.SENDING;
                        //ourLogger.debug(myState);
                    }
                    //ourLogger.debug("Sending message.");
                    myRetryCount = 0;
                    while (myRunning)
                    {
                        myReceivedFrame = 0;
                        if (myMode == Protocol.ONQ)
                        {
                            if (sendInSENDING(msg))
                            {
                                /* Need to check on highload of 1000 transactions*/
                                //myCommQueue.SaleInFlight = null;

                                //Thread.Sleep(200);
                                return true;
                            }
                        }
                        else
                        {
                            if (myMode == Protocol.FDX)
                            {
                                if (sendInSENDING(msg))
                                {
                                    //ourLogger.debug("Message sent.");
                                    return true;
                                }
                                else
                                {
                                    //ourLogger.info("Sending not succeed.");
                                }
                            }
                            else
                            {
                                //Commented for now 01/23/2023
                                writeByte((byte)ENQ);
                                switch (waitForAck(myAckTime))
                                //switch (ACK)
                                {
                                    case ACK:
                                        if (myMode == Protocol.HDX)
                                        {
                                            myState = State.SENDING_FINAL;//only for HDX
                                            //ourLogger.debug(myState);
                                        }
                                        if (sendInSENDING(msg))
                                        { // success
                                            //if (msg is McsPmsSaleMesg)
                                            //    PmsCommQueue.mySaleInFlight = (McsPmsSaleMesg)msg;

                                            if (myMode == Protocol.MCS)
                                            {
                                                //if (msg is not McsPmsENQ)
                                                //{   
                                                //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIpAdapter:: recvd: <ack> ", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                                                //myCommQueue.SaleInFlight = null; //Temporary as more than one record not coming through Rd 01/26/2023
                                                writeByte((byte)EOT);
                                                //}
                                            }
                                            if (myState != State.RECEIVING)
                                            {
                                                myState = State.IDLE;
                                                //ourLogger.debug(myState);
                                            }
                                            //myCommQueue.SaleInFlight = null;
                                            //ourLogger.debug("Message sent.");
                                            return true;
                                        }
                                        else
                                        { // some error
                                            //ourLogger.info("Sending not succeed.");
                                            if (myMode == Protocol.MCS)
                                            {
                                                writeByte((byte)EOT);
                                            }
                                            break;
                                        }
                                    case NAK: // same as in case of timeout
                                        break;
                                    default: // timeout
                                             //ourLogger.info("timeout in SEND.");
                                        break;
                                } // end switch
                            }
                            if ((++myRetryCount >= RETRY_MAX) || (msg is PmsRestartMesg))
                            { // Do not resend restart message.
                                if (myMode == Protocol.MCS)
                                {
                                    writeByte((byte)EOT);
                                }
                                if (myState != State.RECEIVING)
                                {
                                    myState = State.IDLE;
                                    //ourLogger.debug(myState);
                                }
                                myCommQueue.SaleInFlight = null;
                                //ourLogger.debug(myState);
                                //ourLogger.info("Sending given up.");
                                return false;
                            }
                            else
                            {
                                //ourLogger.info("Waiting.");
                                waitForAck(myNakTime); // wait and retry
                            }

                        }
                    } // end while
                    if (myState != State.RECEIVING)
                    {
                        myState = State.IDLE;
                        //ourLogger.debug(myState);
                    }
                    //ourLogger.debug("Stopped.");
                    //blnsndmsg = false;
                }
                
                catch (SocketException e)
                {
                    //ourLogger.error("Cannot re-open closed port: " + e);                                        
                    PmsCommQueue.LinkDown = true;
                    myCommQueue.ResendSaleInFlight = true;

                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " TcpIPAdapter : LinkDown is true", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

                    //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIPAdapter : SendMessage " .ToString(), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

                    //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIPAdapter : SendMessage " .ToString(), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

                    return false;
                }
                catch (Exception e)
                {
                
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " TcpIPAdapter : SendMessage ".ToString(), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    return false;
                }
            }


            /* New code RD 30/11/2022 
            blnsndmsg = sendInSENDING(msg);

            if (blnsndmsg == false)
                blnsndmsg = false;*/

            return false;
        }

      

        /* RD commented to test synchronized send message 
        public bool sendMessage(PmsMesg msg)
		{
			bool blnsndmsg = false;
			//lock (this)
			//{
			if (msg != null)
			{
				////ourLogger.debug("Just entered sendMessage method, msg.toString() is: " + msg.ToString() + ", and the class of msg is: " + msg.GetType() + ", and msg.getMesgTime() is: " + msg.MesgTime);
			}
			else
			{
				////ourLogger.debug("Just entered sendMessage method and got an incoming PmsMesg that was null");
			}
			//checkReceiveTimeout();
			//if (failedWriteCount >= 3)
			//{
			//	try
			//	{
			//		myPaused = true;
			//		closePort();
			//                 openPort();
			//	}
			//	catch (Exception e)
			//	{
			//		////ourLogger.error("Cannot re-open closed port: " + e);
			//		myCommQueue.LinkDown = true;
			//		myCommQueue.ResendSaleInFlight = true;
			//		return false;
			//	}
			//	myPaused = false;
			//	failedWriteCount = 0;
			//}
			//start();
			//if (!myRunning || (msg == null))
			//{
			//	////ourLogger.debug("Cannot send message. Message: " + msg);
			//	return false;
			//}
			//if (myState == State.RECEIVING)
			//{
			//	////ourLogger.info("Waiting.");
			//	waitForAck(myRecTime); // wait and retry
			//	if (myState == State.RECEIVING)
			//	{
			//		////ourLogger.debug("Cannot send message. Still receiving.");
			//		return false;
			//	}
			//}
			//if (myMode != Protocol.FDX)
			//{
			//	myState = State.SENDING;
			//	////ourLogger.debug(myState);
			//}
			////ourLogger.debug("Sending message.");
			//myRetryCount = 0;
			//while (myRunning)
			//{
			//	myReceivedFrame = 0;
			//	if (myMode == Protocol.FDX)
			//	{
			//		if (sendInSENDING(msg))
			//		{
			//			////ourLogger.debug("Message sent.");
			//			return true;
			//		}
			//		else
			//		{
			//			////ourLogger.info("Sending not succeed.");
			//		}
			//	}
			//	else
			//	{
			//		writeByte((byte)ENQ);
			//		switch (waitForAck(myAckTime))
			//		{
			//			case ACK:
			//				if (myMode == Protocol.HDX)
			//				{
			//					myState = State.SENDING_FINAL;
			//					////ourLogger.debug(myState);
			//				}
			//				if (sendInSENDING(msg))
			//				{ // success
			//					if (myMode == Protocol.MCS)
			//					{
			//						writeByte((byte)EOT);
			//					}
			//					if (myState != State.RECEIVING)
			//					{
			//						myState = State.IDLE;
			//						////ourLogger.debug(myState);
			//					}
			//					////ourLogger.debug("Message sent.");
			//					return true;
			//				}
			//				else
			//				{ // some error
			//					////ourLogger.info("Sending not succeed.");
			//					if (myMode == Protocol.MCS)
			//					{
			//						writeByte((byte)EOT);
			//					}
			//					break;
			//				}
			//			case NAK: // same as in case of timeout
			//				break;
			//			default: // timeout
			//				////ourLogger.info("timeout in SEND.");
			//				break;
			//		} // end switch
			//	}
			//	if ((++myRetryCount >= RETRY_MAX) || (msg is PmsRestartMesg))
			//	{ // Do not resend restart message.
			//		if (myMode == Protocol.MCS)
			//		{
			//			writeByte((byte)EOT);
			//		}
			//		if (myState != State.RECEIVING)
			//		{
			//			myState = State.IDLE;
			//			////ourLogger.debug(myState);
			//		}
			//		myCommQueue.SaleInFlight = null;
			//		////ourLogger.debug(myState);
			//		////ourLogger.info("Sending given up.");
			//		return false;
			//	}
			//	else
			//	{
			//		////ourLogger.info("Waiting.");
			//		waitForAck(myNakTime); // wait and retry
			//	}
			//} // end while
			//if (myState != State.RECEIVING)
			//{
			//	myState = State.IDLE;
			//	////ourLogger.debug(myState);
			//}
			////ourLogger.debug("Stopped.");

			//}

			/* New code RD 30/11/2022
        blnsndmsg = sendInSENDING(msg);

            if (blnsndmsg == false)
                blnsndmsg = false;

			return blnsndmsg;
        }
		*/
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
            //commented for now 30/11/2022 RD
            //while (msg != null)
            //{
            myReceivedFrame = 0;
				try
				{
				writeMessage(msg);
                //commented for now RD 01/23/2023
                //myRunninginThread.Resume();

                if (myMode != Protocol.ONQ)
                {
                    switch (waitForAck(myAckTime))
                    //switch (ACK)
                    {
                        case ACK:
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
                                ////ourLogger.info("Retry sending.");
                                break;
                            }
                        default: // timeout
                            return false;
                    }
                }
                return true;

            }
				catch (Exception e)
				{
                    PmsCommQueue.LinkDown = true;
					////ourLogger.fatal("Exception in writeMessage(PmsMesg)", e);
					//throw new Exception("Exception in writeMessage(PmsMesg)", e);
				}
            //commented for now 30/11/2022 RD
            
            //}
            return true;
		}

        /// <summary>
        /// Switches to IDLE if timed out in RECEIVING state.
        /// </summary>
        protected static internal  void checkReceiveTimeout()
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
					//try
					//{
     //                   //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " ACK TIME START", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
     //                   Monitor.Wait(this, TimeSpan.FromMilliseconds(endTime - DateTimeHelper.CurrentUnixTimeMillis()));
     //                   //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " ACK TIME END", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
     //                   if (myReceivedFrame > 0)
     //                   {
     //                       return myReceivedFrame;
     //                   }
     //               }
					//catch (Exception ex)
					//{
					//	////ourLogger.warn("Interrupted in wait().");
					//}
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
				////ourLogger.info("TcpIpAdapter - waitForAck() timed out. Remaining time: " + (endTime - DateTimeHelper.CurrentUnixTimeMillis()));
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
				//lock (this)
				//{
					if (!myRunning)
					{
						myMode = value;
					}
				//}
			}
			get
			{
				return myMode;
			}
		}
        public  PmsCommQueue PmsComQue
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
        public MinibarConfig getConfig()
        {
            return myPmsConfig;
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

        /// <summary>
        /// Stops communication with PMS.
        /// </summary>

        public void stop() 
		{
            lock (this)
            {
                if (myRunning)
                {
                    myRunning = false;
                    Monitor.PulseAll(this);
                    //ourLogger.debug("Stopped.");
                }
            }
        }

		/// <summary>
		/// Opens a port to test PMS communication.
		/// </summary>
		/// <param name="pmsConfig">
		///            port and protocol settings </param>
		/// <exception cref="PortOpenException">
		///             when opening port is not success from any reason. </exception>

		public virtual void openPort()
		{

            var tcplsclnt = new TcpClient();
            taskEnqTimer();
            //lock (this)
            //{
                if (myPmsConfig == null)
				{
					//throw new PortOpenException("PmsConfigIsNull");
				}
				myAckTime = myPmsConfig.AckTime;
				myNakTime = myPmsConfig.NakTime;
				myRecTime = myPmsConfig.RecTime;
				//myAdapterPort = ((IPPortConfig)myPmsConfig.PortConfig).AdapterPort;
				//myAdapterPollingInterval = myPmsConfig.AdapterPollingInterval;

				//tcplstnr = new TcpListener(localAddr, myAdapterPort);
				NetworkStream stream;

            try
            {


                tcplsclnt.Connect(PmsStartupIntf.cfgPmsDev.Dev_IpAddress, int.Parse(PmsStartupIntf.cfgPmsDev.Dev_IpPort));
                stream = tcplsclnt.GetStream();
                stream.WriteByte((byte)CONTEST);
                stream.Close();
                tcplsclnt.Close();
                //			//ourLogger.error("Attempting to open socket to " + myAdapterHost + " : " + myAdapterPort); 
                //RD commented for now 12/09/2022
                //mySocket = new Socket(localAddr, myAdapterPort);
                //			mySocket.setSoTimeout(30000); 
                //if (!mySocket.Connected)
                //{
                //    ////ourLogger.error("Socket failed to connect to " + myAdapterHost + " :  " + myAdapterPort);
                //    PmsCommQueue.myLinkDown = true;
                //}
                //else
                //{
                //    //							//ourLogger.error("Opened socket to " + myAdapterHost + " : " + myAdapterPort); 
                //}
                //RD commented for now 12 / 09 / 2022

                //server.Start();
                //TcpClient client = server.AcceptTcpClient();
                ////myOutputStream = mySocket.OutputStream;
                //myInputStream = client.GetStream();

            }
            catch (SocketException e)
            {
                //ourLogger.error("Cannot re-open closed port: " + e);                                        
                PmsCommQueue.LinkDown = true;
                myCommQueue.ResendSaleInFlight = true;
            }
            catch (IOException e)
            { // //ourLogger.error ("IOException while opening socket" );
              //throw new PortOpenException("IOException " + e.ToString(), e);
            }
            
        }
			
		

            /// <summary>
            /// Closes the serial port, and input/output streams. Before closing the port
            /// stop() required.
                /// </summary> 
        public virtual void closePort()
		{
			lock (this)
			{
                stop();
                //      if (myRunning)
                //        {
                //            //ourLogger.warn("Stop the listener before closing the port!");
                //            return;
                //        }
                try
				{
                    
                    if (mySocket != null)
					{
						mySocket.Close();
					}
					if (myInputStream != null)
					{
						myInputStream.Close();
					}
					if (myOutputStream != null)
					{
						myOutputStream.Close();
					}
				}
				catch (IOException e)
				{
					////ourLogger.warn("Exception when closing port", e);
				}
				myInputStream = null;
				myOutputStream = null;
				mySocket = null;
				////ourLogger.debug("Port closed.");
			}
		}

        //Start commented as this is not required Rd 01/21/2023
        //     protected internal int readStream(int offset)
        // {
        //if (!myRunning)
        //{
        //             //RD commented for now 12/09/2022
        //             //myInputStream.skip(myInputStream.available());
        //             return 0;
        //}
        //int size = 0;
        //int discard = 0;
        //         //RD commented for now 12/09/2022
        //         //size = myInputStream.available();
        //         if (size <= 0)
        //{
        //	return 0;
        //}
        //if (offset + size > READ_BUFFER_SIZE)
        //{
        //	discard = offset + size - READ_BUFFER_SIZE;
        //	size = READ_BUFFER_SIZE - offset;
        //}
        //size = myInputStream.Read((byte[])(Array)(myReadBuffer), offset, size);
        //if (discard > 0)
        //{
        //             //ourLogger.warn("Buffer overflow. discarding " + discard + " bytes.");
        //             //RD commented for now 12/09/2022
        //             //myInputStream.skip(discard);
        //         }
        //         return size;
        // }
        //End

        /// <summary>
        /// Reads answers (ACK/NAK) for sent messages, sends answer for received
        /// messages. Tries to read full message (PmsMesg), and/or control frame(s),
        /// but does not wait more then 1 second for the remaining part of a message,
        /// if it arrives in pieces. The received messages are put in myCommQueue.
        /// </summary>
        /// 

        //temp method to check recieving message - Rd 01/21/2023
        private static void tempstatechange(bool bEnq)
        {
            if (bEnq && (myMode != Protocol.FDX))
            {
                bEnq = false;
                if (myState != State.SENDING)
                {
                    myState = State.RECEIVING;
                    //ourLogger.debug(myState);
                    //writeByte(ACK);
                    //ourLogger.debug("Receiving.");
                    //myReceivingTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myRecTime;
                }
                else
                {
                    //writeByte(NAK);
                }
            }

        }


        public static void Recieve()
        {
            TcpListener server = null;
            try
            {
                int i, k, size = 0, offset = 0;
                sbyte[] myReadBuffer = new sbyte[READ_BUFFER_SIZE];
                PMSDBConnector PMSdbcnntr;
                checkReceiveTimeout();
                //long timeOut = DateTimeHelper.CurrentUnixTimeMillis() + 1000;
                // Buffer for reading data
                bool bErr = false;
                bool bAck = false;
                bool bNak = false;
                bool bEnq = false;
                bool bEot = false;
                bool bMsg = false;
                PmsMesg msg = null;

                // Set the TcpListener on port 13000.
                Int32 port = int.Parse(PmsStartupIntf.cfgPmsDev.Dev_M10LstnrPort);
                IPAddress localAddr = IPAddress.Parse(PmsStartupIntf.cfgPmsDev.Dev_M10IPAddress);

                // TcpListener server = new TcpListener(port);
                server = new TcpListener(localAddr, port);

                // Start listening for client requests.
                server.Start();

                // Buffer for reading data
                Byte[] bytes = new Byte[READ_BUFFER_SIZE];
                String data = null;

                // Enter the listening loop.
                while (true)
                {
                    Console.Write("Waiting for a connection... ");
                    if (!myRunning)
                        myRunning = true;
                    // Perform a blocking call to accept requests.
                    // You could also use server.AcceptSocket() here.
                    using TcpClient client = server.AcceptTcpClient();
                    //Console.WriteLine("Connected!");

                    data = null;

                    // Get a stream object for reading and writing
                    NetworkStream stream = client.GetStream();


                    // Loop to receive all the data sent by the client. working test code dont delete RD 01/28/2023
                    //while ((i = stream.Read(bytes, 0, bytes.Length)) != 0)
                    //{
                    //    // Translate data bytes to a ASCII string.
                    //    data = System.Text.Encoding.ASCII.GetString(bytes, 0, 1); ;// System.Text.Encoding.ASCII.GetString(bytes, 0, i);
                    //    //Console.WriteLine("Received: {0}", System.Text.Encoding.ASCII.GetBytes(data)[0].ToString());
                    //    Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIpAdapter:: recvd: " + System.Text.Encoding.ASCII.GetBytes(data)[0].ToString(), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    //    // Process the data sent by the client.
                    //    data = data.ToUpper();

                    //    byte[] msg2 = System.Text.Encoding.ASCII.GetBytes(data);

                    //    byte[] target = new byte[1];
                    //    // Send back a response.
                    //    const byte ACK = 0x06;
                    //    target[0] = ACK;
                    //    //stream.Write(target, 0, target.Length);
                    //    byte[] bytesall = System.Text.Encoding.ASCII.GetBytes(System.Text.Encoding.ASCII.GetString(bytes, 0, i));
                    //    //Send("192.168.0.123", target);
                    //    ////Console.WriteLine("Sent: {0}", System.Text.Encoding.ASCII.GetBytes(target[0].ToString()));
                    //}

                    while ((i = stream.Read(bytes, 0, bytes.Length)) != 0)
                    //how does these help in the while loop in our context need to check --
                    //a(offset < size)
                    //b && (DateTimeHelper.CurrentUnixTimeMillis() < timeOut   
                    //c !bErr
                    //   while (!bErr && (offset < size) && (DateTimeHelper.CurrentUnixTimeMillis() < timeOut))
                    //commented for now Rd 01/23/2023
                    {
                        byte[] bytesall = System.Text.Encoding.ASCII.GetBytes(System.Text.Encoding.ASCII.GetString(bytes, 0, i));
                        myReadBuffer = (sbyte[])(Array)bytesall;
                        size = 1;
                        if (myMode == Protocol.ONQ)
                        {
                            k = 0;                            
                            while (k < bytesall.Length - 1)
                            {
                                if (myReadBuffer[k] == ETX)
                                {

                                    msg = PmsMesg.fromBytes(myReadBuffer, 1, k - 1,true);
                                    if (msg == null)
                                    {
                                        //ourLogger.info("Unrecognized data frame.");
                                    }
                                    //}
                                    offset = i + 2;
                                    size = myReadBuffer.Length;
                                    bMsg = true;
                                    break;
                                }

                                k++;

                            }

                        }
                        else
                        {

                            switch ((sbyte)bytesall[0])
                            {
                                case ACK:
                                    if (bAck || bNak)
                                    {
                                        //ourLogger.warn("More than one answer arrived.");
                                    }
                                    else
                                    {
                                        bAck = true;
                                        //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIpAdapter:: recvd: " + PmsCommMonitor<PmsCommData>.rawMonitor(myReadBuffer, 1, false), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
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
                                        //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIpAdapter:: recvd: " + "<ENQ>", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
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
                                        //bErr = true; // CurSw breaking here - -do we need to? Rd 01/21/2023 commented for now!
                                        //break;
                                    }
                                    bMsg = true;
                                    k = 0;
                                    while (k < bytesall.Length - 1)
                                    {
                                        if (myReadBuffer[k] == ETX)
                                        {
                                            // Not working as of now need to fix it
                                            // commented for now Rd 01/23/2023
                                            //if (!PmsMesg.bccOK(myReadBuffer, offset++, i - offset++ + 2))
                                            //{
                                            //    //ourLogger.warn("bit consistency check (bcc) error.");
                                            //}
                                            //else
                                            //{
                                            msg = PmsMesg.fromBytes(myReadBuffer, 1, k - 1);
                                            if (msg == null)
                                            {
                                                //ourLogger.info("Unrecognized data frame.");
                                            }
                                            //}
                                            offset = i + 2;
                                            break;
                                        }

                                        k++;
                                    }
                                    size = k + 1;
                                    if (i > offset)
                                    { // End of message(<ETX><bcc>) cannot be recognized
                                      //RD commented  07/03/2023 not sure if its required
                                      // in the buffer.
                                      // Try to read more data from the InputStream.
                                      //try
                                      //{
                                      //    Thread.Sleep(100);
                                      //}

                                        //bMsg = false;
                                        //offset--;
                                        //size = size + readStream(size);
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
                        Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " TcpIpAdapter:: recvd: " + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                        PMSdbcnntr = new();
                        PMSdbcnntr.PMSLogSave(myCommQueue.BytesData, "PMS: ");
                        processReadMessage(bErr, bAck, bNak, bEnq, bEot, bMsg, msg);

                        //commented for now Rd 01/23/2023 start
                        //Monitor.PulseAll(this);//notifyAll();
                        //end
                        msg = null;
                        bErr = false;
                        bAck = false;
                        bNak = false;
                        bEnq = false;
                        bEot = false;
                        bMsg = false;
                    }
            }
            }
            catch (SocketException e)
            {
                //Console.WriteLine("SocketException: {0}", e);
            }
            finally
            {
                //server.Stop();
                //server.Start();
            }

            //Console.WriteLine("\nHit enter to continue...");
            
        }


        //internal static void McsIncomingMsgs()
        //{
        //    int i,k, size=0, offset = 0;
        //    sbyte[] myReadBuffer = new sbyte[READ_BUFFER_SIZE];
        //    // Buffer for reading data
        //    bool bErr = false;
        //    bool bAck = false;
        //    bool bNak = false;
        //    bool bEnq = false;
        //    bool bEot = false;
        //    bool bMsg = false;
        //    PmsMesg msg = null;
            


        //    byte[] bytes = new byte[READ_BUFFER_SIZE];

        //    //tempstatechange(true); //temp method to check recieving message - Rd 01/21/2023

        //    while (true)
        //    {
        //        //Console.Write("Waiting for a connection... ");

        //        // Perform a blocking call to accept requests.
        //        // You could also use server.AcceptSocket() here.
        //        TcpClient client = tcplstnr.AcceptTcpClient();

        //        ////Console.WriteLine("Connected!");


        //        // Get a stream object for reading and writing
        //        NetworkStream stream = client.GetStream();

        //        // int i;

        //        // Loop to receive all the data sent by the client.
        //        while ((i = stream.Read(bytes, 0, bytes.Length)) != 0)
        //        //how does these help in the while loop in our context need to check --
        //        //a(offset < size)
        //        //b && (DateTimeHelper.CurrentUnixTimeMillis() < timeOut   
        //        //c !bErr
        //        //   while (!bErr && (offset < size) && (DateTimeHelper.CurrentUnixTimeMillis() < timeOut))
        //        //commented for now Rd 01/23/2023
        //        {
        //            byte[] bytesall = System.Text.Encoding.ASCII.GetBytes(System.Text.Encoding.ASCII.GetString(bytes, 0, i));
        //            myReadBuffer = (sbyte[])(Array)bytesall;
        //            size = 1;
        //            switch ((sbyte)bytesall[0])
        //            {
        //                case ACK:
        //                    if (bAck || bNak)
        //                    {
        //                        //ourLogger.warn("More than one answer arrived.");
        //                    }
        //                    else
        //                    {
        //                        bAck = true;
        //                        //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIpAdapter:: recvd: " + PmsCommMonitor<PmsCommData>.rawMonitor(myReadBuffer, 1, false), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
        //                    }
        //                    break;
        //                case NAK:
        //                    if (bAck || bNak)
        //                    {
        //                        //ourLogger.warn("More than one answer arrived.");
        //                    }
        //                    else
        //                    {
        //                        bNak = true;
        //                    }
        //                    break;
        //                case ENQ:
        //                    if (!bEnq)
        //                    {
        //                        bEnq = true;
        //                        //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIpAdapter:: recvd: " + "<ENQ>", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
        //                    }
        //                    break;
        //                case EOT:
        //                    if (!bEot)
        //                    {
        //                        bEot = true;
        //                    }
        //                    break;
        //                case STX:
        //                    if (bMsg)
        //                    {
        //                        //ourLogger.warn("More than one data frame arrived.");
        //                        //bErr = true; // CurSw breaking here - -do we need to? Rd 01/21/2023 commented for now!
        //                        //break;
        //                    }
        //                    bMsg = true;
        //                    k = 0;
        //                    while (k < bytesall.Length - 1)
        //                    {
        //                        if (myReadBuffer[k] == ETX)
        //                        {
        //                            // Not working as of now need to fix it
        //                            // commented for now Rd 01/23/2023
        //                            //if (!PmsMesg.bccOK(myReadBuffer, offset++, i - offset++ + 2))
        //                            //{
        //                            //    //ourLogger.warn("bit consistency check (bcc) error.");
        //                            //}
        //                            //else
        //                            //{
        //                            msg = PmsMesg.fromBytes(myReadBuffer, 1, k - 1);
        //                                if (msg == null)
        //                                {
        //                                    //ourLogger.info("Unrecognized data frame.");
        //                                }
        //                            //}
        //                            offset = i + 2;
        //                            break;
        //                        }
                                
        //                        k++;
        //                    }
        //                    size = k+1;
        //                    if (i > offset)
        //                    { // End of message(<ETX><bcc>) cannot be recognized
        //                      // in the buffer.
        //                      // Try to read more data from the InputStream.
        //                        //try
        //                        //{
        //                        //    Thread.Sleep(100);
        //                        //}
                                
        //                        //bMsg = false;
        //                        //offset--;
        //                        //size = size + readStream(size);
        //                    }
        //                    break;
        //                default:
        //                    //ourLogger.warn("Unrecognized frame.");
        //                    //myCommQueue.serialLinkError();
        //                    bErr = true;
        //                    break;
        //            }
        //            //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIpAdapter:: recvd: " + PmsCommMonitor<PmsCommData>.rawMonitor(myReadBuffer, size, false), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
        //            processReadMessage(bErr, bAck, bNak, bEnq, bEot, bMsg, msg);
        //            //commented for now Rd 01/23/2023 start
        //            //Monitor.PulseAll(this);//notifyAll();in  --
        //            //end
        //            msg = null;
        //        }
        //    }

        //}
		protected static void processReadMessage(bool bErr, bool bAck, bool bNak, bool bEnq, bool bEot, bool bMsg, PmsMesg msg)
		{
			if (bErr)
            {   //RD 01/29/2023 commented for now -- to be handled later in reat time pms
                //writeByte((byte)NAK);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " TTcpIpAdapter::writeByte - sent: <nak> -- to be handled later in reat time pms", System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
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
                        writeByte((byte)ACK);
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
                        writeByte((byte)ACK);
                        myState = State.RECEIVING;
                    }
                    else if(msg is McsPmsRestartMesg)
                    {
                        writeByte((byte)ACK);
                        myState = State.RECEIVING;
                        myCommQueue.put(msg);
                    }
                    else
                    {
                        writeByte((byte)NAK);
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
                        writeByte((byte)ACK);
                        //ourLogger.debug("Receiving.");
                        //commented for now Rd 01/23/2023
                        //myReceivingTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myRecTime;
                    }
                    else
                    {
                        //RD 01/29/2023 commented for now -- to be handled later in reat time pms
                        writeByte((byte)NAK);
                    }
                }
            }
			if (bAck || bNak || bMsg || bEot || bEnq)
			{
				//ourLogger.warn("Unexpected frame. " + bAck + ", " + bNak + ", " + bMsg + ", " + bEot + ", " + bEnq);
			}
		}

		

		/// <summary>
		/// Writes the control frame to myOutputStream, and logs it.
		/// </summary>
		/// <param name="control"> </param>
		protected static void writeByte(byte inputBytes)
		{
            PMSDBConnector PMSdbcnntr;

            try
			{

                // Create a TcpClient.
                // Note, for this client to work you need to have a TcpServer
                // connected to the same address as specified by the server, port
                // combination.
                Int32 port = 13000;

                //Enable this on and for mos10pmsinterface 
                // Prefer a using declaration to ensure the instance is Disposed later.
                var client = new TcpClient();
                client.ExclusiveAddressUse = false;
                client.Connect(PmsStartupIntf.cfgPmsDev.Dev_IpAddress, int.Parse(PmsStartupIntf.cfgPmsDev.Dev_IpPort));
                //client.Client.KeepAlive(30);
                //client.Connect(System.Configuration.ConfigurationManager.AppSettings["MOSPMSIP"].ToString(), 5020);

                // Translate the passed message into ASCII and store it as a Byte array.
                //Byte[] data = System.Text.Encoding.ASCII.GetBytes(message);

                // Get a client stream for reading and writing.
                //  Stream stream = client.GetStream();

                NetworkStream stream = client.GetStream();

                // Send the message to the connected TcpServer.
                stream.WriteByte(inputBytes);
                stream.Close();
                client.Close();
                myCommQueue.BytesData = PmsCommMonitor<PmsCommData>.rawMonitor(new sbyte[] { (sbyte)inputBytes }, 1, true);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " TcpIpAdapter::writeByte - sent: " + myCommQueue.BytesData, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                PMSdbcnntr = new();
                PMSdbcnntr.PMSLogSave(myCommQueue.BytesData, "BS: ");
                //PmsCommQueue.LinkDown = false;

                //ourEventLogger.debug("TcpIpAdapter::writeByte - sent: " + PmsCommMonitor.rawMonitor(data, 1, true));
                //ourLogger.debug("TcpIpAdapter::writeByte - sent: " + PmsCommMonitor.rawMonitor(data, 1, true));
            }
            catch (SocketException e)
            {
                //ourLogger.error("Cannot re-open closed port: " + e);                                        
                PmsCommQueue.LinkDown = true;
                myCommQueue.ResendSaleInFlight = true;

                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " TcpIPAdapter : LinkDown is true", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

                //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIPAdapter : SendMessage " .ToString(), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

                //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " TcpIPAdapter : SendMessage " .ToString(), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

            }
            catch (IOException e)
			{
				//ourLogger.debug("IOException in sendMessage(byte): ", e);
	//			myCommQueue.setLinkDown(true);			
				failedWriteCount++;
			}
		}

		/// <summary>
		/// Writes the message to myOutputStream, and logs it.
		/// </summary>
		/// <param name="msg"> </param>
		protected internal virtual void writeMessage(PmsMesg msg)
		{
            sbyte[] ourData = new sbyte[256];
            PMSDBConnector PMSdbcnntr;
            int size=0;
            //		try
            //		{
            //			int size;
            //			myOutputStream.Write((byte[]) (Array)(myWriteBuffer), 0, size = msg.encode(myWriteBuffer));
            //			myOutputStream.Flush();
            //			//ourEventLogger.debug("TcpIpAdapter::writeMessage - sent: " + PmsCommMonitor.rawMonitor(myWriteBuffer, size, true));
            //			//ourLogger.debug("TcpIpAdapter::writeMessage - sent: " + PmsCommMonitor.rawMonitor(myWriteBuffer, size, true));
            //		}
            //		catch (IOException e)
            //		{
            //			//ourLogger.debug("IOException in writeMessage(PmsMesg): ", e);
            ////			myCommQueue.setLinkDown(true);			
            //			failedWriteCount++;
            //		}
            try
            {
                // Create a TcpClient.
                // Note, for this client to work you need to have a TcpServer
                // connected to the same address as specified by the server, port
                // combination.
                Int32 port = 13000;
                // TcpClient client = new TcpClient("192.168.0.152", 5010);
                //TcpClient client = new TcpClient("192.168.0.112", 5020);
                size=msg.encode(ourData);

                //Enable this on and for mos10pmsinterface 
                // Prefer a using declaration to ensure the instance is Disposed later.
                using TcpClient client = new TcpClient();
                client.ExclusiveAddressUse = false;
                client.Connect(PmsStartupIntf.cfgPmsDev.Dev_IpAddress, int.Parse(PmsStartupIntf.cfgPmsDev.Dev_IpPort));

                //Enable this on and for PMS                
                // client.Connect(System.Configuration.ConfigurationManager.AppSettings["MOSPMSIP"].ToString(), 5020);
                // Translate the passed message into ASCII and store it as a Byte array.
                //Byte[] data = System.Text.Encoding.ASCII.GetBytes(message);

                // Get a client stream for reading and writing.
                //  Stream stream = client.GetStream();

                NetworkStream stream = client.GetStream();

                // Send the message to the connected TcpServer.
                stream.Write((byte[])(Array)ourData, 0, size);
                myCommQueue.BytesData = PmsCommMonitor<PmsCommData>.rawMonitor(ourData, size, true);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " TcpIpAdapter::writeMessage - sent: " + PmsCommMonitor<PmsCommData>.rawMonitor(ourData, size, true), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                PMSdbcnntr = new();
                PMSdbcnntr.PMSLogSave(myCommQueue.BytesData, "BS: ");
                // Receive the TcpServer.response.

                // Buffer to store the response bytes.
                //data = new Byte[256];

                // String to store the response ASCII representation.
                String responseData = String.Empty;

                // Read the first batch of the TcpServer response bytes.
                //Int32 bytes = stream.Read(data, 0, data.Length);
                //responseData = System.Text.Encoding.ASCII.GetString(data, 0, bytes);
                ////Console.WriteLine("Received: {0}", responseData);

                // Explicit close is not necessary since TcpClient.Dispose() will be
                // called automatically.
                // stream.Close();
                // client.Close();
            }
            catch (ArgumentNullException e)
            {
                //Console.WriteLine("ArgumentNullException: {0}", e);
            }
            catch (SocketException e)
            {
                //Console.WriteLine("SocketException: {0}", e);
            }

            //Console.WriteLine("\n Press Enter to continue...");
            
        }

		
		public virtual bool Offline
		{
			get
			{
		//		return 	myOffline; 
				return false;
			}
		}


        // Need to make this into a Single method -- used in checkin, check out and enquiry
        //RD 21/10/2022
        static void PMSSend(byte[] inputBytes)
        {
            try
            {
                // Create a TcpClient.
                // Note, for this client to work you need to have a TcpServer
                // connected to the same address as specified by the server, port
                // combination.
                Int32 port = 13000;
                //TcpClient client = new TcpClient("192.168.0.134", 5020);
                TcpClient client = new TcpClient(System.Configuration.ConfigurationManager.AppSettings["MOSPMSIP"].ToString(), 5022);
                // Translate the passed message into ASCII and store it as a Byte array.
                //Byte[] data = System.Text.Encoding.ASCII.GetBytes(message);

                // Get a client stream for reading and writing.
                //  Stream stream = client.GetStream();

                NetworkStream stream = client.GetStream();

                // Send the message to the connected TcpServer.
                stream.Write(inputBytes, 0, inputBytes.Length);

                //Console.WriteLine("Sent: {0}", inputBytes.Length);

                // Receive the TcpServer.response.

                // Buffer to store the response bytes.
                //data = new Byte[256];

                // String to store the response ASCII representation.
                String responseData = String.Empty;

                // Read the first batch of the TcpServer response bytes.
                //Int32 bytes = stream.Read(data, 0, data.Length);
                //responseData = System.Text.Encoding.ASCII.GetString(data, 0, bytes);
                ////Console.WriteLine("Received: {0}", responseData);

                // Close everything.
                stream.Close();
                client.Close();
            }
            catch (ArgumentNullException e)
            {
                //Console.WriteLine("ArgumentNullException: {0}", e);
            }
            catch (SocketException e)
            {
                //Console.WriteLine("SocketException: {0}", e);
            }

            //Console.WriteLine("\n Press Enter to continue...");
            
        }

        //Protocol PmsAdapter.Mode { set => throw new NotImplementedException(); }
        //MinibarConfig Adapter<PmsMesg, PmsConfig>.Config { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        //bool Adapter<PmsMesg, PmsConfig>.isOffline => throw new NotImplementedException();

        public  void EnquireHandShake(object source, ElapsedEventArgs e)
        {

            myCommQueue.webPut(null);
        }
    }
}