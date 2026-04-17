// Version update - Build 1.24
using BarCommandAPI;
using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.pluginparams;
using FlexiBarStub4.flexibar.pmscommadapter.pmsmonitor;
using FlexiBarStub4.utility;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model.Events;
using NTPS5.BsnsOps.Model;
using S5NTP.ResourcesBsnsOps;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading;
using static FlexiBarStub4.flexibar.pmscommadapter.PmsConfig;
using FlexiBarStub4.DataOperations;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// Higher level PMS communicator. Receives messages from the serial port
    /// and sends a corresponding http post message to the appropriate servlet.
    ///     
    /// 
    /// </summary>

    public class PmsCommQueue : CommQueue<PmsMesg>, IAsyncInitialization
    {
        public static bool ourDiagnosticMessagesOnly = false;

        public static bool ourStripLeadingZeroes = true;

        //private static //LOGGER //LOGGER = //LOGGER.get//LOGGER(typeof(PmsCommQueue));

        private PmsCommQueue ourCommQueue = null;

        static TcpListener server = null;
        //private static IPAddress localAddr = IPAddress.Parse(PmsStartupIntf.cfgPmsDev.Dev_M10IPAddress);
        //private static int myAdapterPort = 5020;

        protected Thread myRunningOutgoingThread;

        protected static internal McsPmsStatus myState = new McsPmsStatus();

        protected static internal PmsConfig myConfig;

        /// <summary>
        /// Used for connecting to the server
        /// </summary>
        private static WebClient permWebclient = null;

        /// <summary>
        /// Stores PmsMesg objects received from PMS
        /// </summary>
        protected static internal BlockingCollection<PmsMesg> myIncomingMessagesFromPMS_Queue = new();

        Thread myRunninginThread;
        /// <summary>
        /// Stores PmsMesg objects received from WebApplication
        /// </summary>
        //protected internal BlockingCollection<PmsMesg> myOutgoingMessageToPMS_Queue = new();
        protected static internal BlockingCollection<PmsMesg> myOutgoingMessageToPMS_Queue = new();

        private static bool killed;
        private static string mybytesstring;
        static AutoResetEvent _AREvt;
        /// <summary>
        /// The lower level communicator object.
        /// </summary>
        protected static internal PmsAdapter mySerialLink;

        /*
		 * Web communicator.
		 */
        protected static internal PmsWebAdapter myWebLink;

        /// <summary>
        /// The state cannot be changed while a thread locks this object.
        /// </summary>
        //    protected Object mySafeGuard = new Object();

        /// <summary>
        /// The running thread waits on this object.
        /// </summary>
        //    protected Object myWaiter = new Object();

        protected internal Thread myRunningThread;

        protected internal Thread myRunningOutgoingMessageThread;

        /// <summary>
        /// Coverts the numerical value of the innerstate and returns the string representation. </summary>
        /// <returns> the string representation of the current pms innerstate. </returns>

        public static int psn = 1;

        //KRTK - 22/05/2023 - used during Onq dataswap
        protected internal static bool onqDataSwap;

        public static string MyInnerState
        {
            get
            {
                //		return myInnerState;
                switch (myInnerState)
                {
                    case 0:
                        return "SHUTDOWN";
                    case 1:
                        return "OFFLINE";
                    case 2:
                        return "INITIALIZING";
                    case 3:
                        return "UPDATING";
                    case 4:
                        return "RUNNING";
                    case 30:
                        return "SUSPEND_TIMEOUT";
                }
                return "";
            }
        }

        /// <summary>
        /// The inner state is similar to the states of PmsStatus, but paused state
        /// is separated. When resuming, the state should be the same as it was
        /// before pausing. The value of state constants is meaningful, e.g.: if
        /// myInnerState>1 means the thread is running. myInnerState>0 means that it
        /// was initialized, and listens to serial events. The thread is stopped when
        /// myPause=true.
        /// </summary>
        protected internal static int myInnerState;

        protected internal const int SHUTDOWN = 0;

        protected internal const int OFFLINE = 1;

        protected internal const int INITIALIZING = 2;

        protected internal const int UPDATING = 3;

        protected internal const int RUNNING = 4;

        protected internal const int SUSPEND_TIMEOUT = 30;

        /// <summary>
        /// The state should be the same after resuming as it was before suspend
        /// (pause).
        /// </summary>
        protected static internal bool myPaused;

        /// <summary>
        /// Tells the worker thread not to wait. There is some message to process, or
        /// state change reguest.
        /// </summary>
        protected static internal bool myChanged;

        /// <summary>
        /// Check if we need to if will wait for a set amount of time
        /// before sending the first restart message.
        ///  true means we won't wait and we send right away
        ///  false means we need to wait for the restartTimeout amount of time (usually 60seconds)
        /// </summary>
        private static Boolean initialRestartFlag = false;

        internal static string myDataTrnsmType = string.Empty;

        // This is the latest sale number that was ack'ed by the PMS system
        // ... if we see it a second time and it isn't a void of the sale, something is very wrong
        private static long latestSerialSaleNumberTransmitted;

        // Indicates whether the latestSerialSaleNumber was a debit (a sale) or a credit (a voided sale).
        // If voids are enabled it is possible we will see the sale twice legitimately, once as the sale and
        // once when it is refunded.
        // So if we see the sale a second time and it was a debit while the new one is a credit, let it through
        // and set this to false so it doesn't happen again. If a new sale comes through, set the flag to true.
        // So we allow the sale to be seen a maximum of once as a debit, and once as a credit, and no more.
        private static Boolean lastTransactionWasDebit = false;

        /// <summary>
        /// The maximum time to spend in INITIALIZING state before sending Restart.
        /// </summary>
        protected static internal long myRestartTimeout;
        /// <summary>
        /// The maximum time to spend in UPDATING state.
        /// </summary>
        protected static internal long myUpdateTimeout;

        /// <summary>
        /// Time before restart the communication after serial communication fails.
        /// </summary>
        protected static internal long myLinkDownTimeout;

        /// <summary>
        /// true if the last communication failed.
        /// </summary>
        protected static internal bool myLinkDown;

        /// <summary>
        /// true if the PMS works with version 2 of AMS - PMS protocol (e.g. HDX or FDX). false if PMS
        /// uses version 3 (MCS like) protocol.
        /// </summary>
        protected static internal bool myAutoClassic;

        /// <summary>
        /// If true, after UPDATING timeout the state should be RUNNING instead of
        /// restarting the communication.
        /// </summary>
        protected static internal bool myNoUpdateTimeout;

        /// <summary>
        /// If true, checks should be sent to PMS instead of product sales.
        /// </summary>
        protected internal bool mySendCheck;

        /// <summary>
        /// If true, occlusions should be sent to PMS.
        /// </summary>
        protected internal bool mySendOcclusions;

        /*
		 * Set to the id of the last sale processed by the web application.
		 * Initialized to a negative value to indicate nothing has been received from the web
		 * application yet.
		 */

        protected static internal long mySaleCounter = -10;

        /*
		 * Set to the id of the last sale processed by the web application.
		 * Initialized to a negative value to indicate nothing has been received from the web
		 * application yet.
		 */

        protected static internal long myVoidCounter = -10;

        /// <summary>
        /// The sale currently being sent to the PMS. Set to null if no sale is
        /// in flight.  May be either an actual sale or a void.
        /// </summary>

        protected static internal volatile McsPmsSaleMesg mySaleInFlight = null;

        /*
		 * Normally we do not resend a sale in flight , but if we have had a comm crash and the port
		 * has been re-opened we must resend it in this exceptional case.
		 */
        private static volatile bool myResendSaleInFlight = false;
        /// <summary>
        /// Collects checkout information grouped by roomNumber during data swap
        /// </summary>
        protected static internal IDictionary<string, McsPmsCheckOutMesg> myDataSwapCheckOut;

        /// <summary>
        /// Collects checkin information grouped by roomNumber during data swap
        /// </summary>
        protected static internal IDictionary<string, ICollection<McsPmsCheckInMesg>> myDataSwapCheckIn;

        // should be of form <loginname>:<password>
        private static string servletLogin = null;
        //private static URL servletUrl = null;


        // The string used to populate the 'about...' status box.
        private static string aboutText = null;

        // the number of times we perform a loop without
        private static int ourLoopsPerQuery = 0;

        private static int restartCounter = 0;
        public Task Initialization { get; private set; }

        // WebClient Factory

        //ORIGINAL LINE: private FlexiBarStub4.flexibar.utility.WebClient webClientFactory() throws Exception
        private WebClient webClientFactory()
        {
            //		//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Just entered webClientFactory method (this may throw a generic Exception...");
            //		//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, and myConfig is: " + myConfig);
            //		//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, and servletLogin is: " + servletLogin);
            //		//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, and servletUrl is: " + servletUrl);
            //		// If it hasn't been initialized
            //		if (permWebclient == null)
            //		{
            //			//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, just determined that member variable permWebclient is null, so about to create a new one...");
            ////			//LOGGER.debug("[CBN] initializing webClient...");
            //			//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, member variable servletLogin is, about to split it on the colon, expecting at least two parts after split: " + servletLogin);

            //			string[] parts = servletLogin.Split(":", true);
            //			//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, about to call WebClient(" + servletUrl + ", " + parts[0] + ", " + parts[1] + ")");
            //			permWebclient = new WebClient(servletUrl, parts[0], parts[1]);
            //			//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, about to call permWebclient.setLocalContext()");
            //			permWebclient.setLocalContext();
            //			//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, about to call permWebclient.setSocketTimeout(" + myConfig.HttpTimeout + ")");
            //			permWebclient.SocketTimeout = myConfig.HttpTimeout;
            //			//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, about to call permWebclient.setConnectTimeout(" + myConfig.HttpTimeout + ")");
            //			permWebclient.ConnectTimeout = myConfig.HttpTimeout;
            //			//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, about to return a new WebClient, and there were no exceptions up to this point in this method");
            return permWebclient;
            //}
            //else //it has been, just return it
            //{
            //	//LOGGER.debug("[PMSDEBUG - WEBCLIENTFACTORY] Still inside webClientFactory method, just determined that member variable permWebclient is NOT null, so returning the existing one...");
            //	return permWebclient;
            //}
        }

        public PmsCommQueue()
        {
            //Initialization = InitializeAsync();
            _AREvt = new AutoResetEvent(false);
            startProcess();
        }
        public PmsCommQueue(PmsConfig pmsConfig)
        {

            //Task.Run(async () => CallAsyncRecieve());
            setConfig(pmsConfig);
            _AREvt = new AutoResetEvent(false);
            //Task.Run(async () => CallAsyncRecieve());
            //setConfig(pmsConfig);
            //LOGGER.debug("New PmsCommQueue constructed.");
        }


        public void startProcess()
        {

            myIncomingMessagesFromPMS_Queue = new();
            //PmsMesg.myOutgoingMessageToPMS_Queue = new();
            myOutgoingMessageToPMS_Queue = new();
            //myIncomingMessagesFromPMS_Queue = new BlockingCollection<PmsMesg>((IProducerConsumerCollection<PmsMesg>)Recieve);

            //myRunningOutgoingThread = new Thread(sender);
            //myRunningOutgoingThread.Start();

            AsyncRun();
            AsyncSend();

            ////myRunninginThread = new Thread(reciever);
            ////myRunninginThread.Start();

            AsyncRecieve();
            //myInnerState = RUNNING;

        }

        static void AsyncRecieve()

        {

            Task.Factory.StartNew(() =>
            {
                try
                {
                    processReceivedMessageNew();
                    Thread.Sleep(100);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                    Console.Write(e.StackTrace);
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": " + "[BarCommQueue : sender Thread] Exception " + e.Message, helper_repository.TracePath);
                }

                // Yield  causes thread to stop/ pause to be revieved later 01 / 27 / 2023 -
                Thread.Yield();
            }, TaskCreationOptions.LongRunning);

        }

        static async Task AsyncSend()
        {

            Task taskoutgoing = new Task(() =>
            {
                while (!killed)
                {
                    try
                    {

                        //myInnerState = RUNNING;
                        _AREvt.WaitOne(10, true);
                        processOutgoingMessages();
                        Thread.Sleep(100);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.ToString());
                        Console.Write(e.StackTrace);
                        Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": " + "[BarCommQueue : sender Thread] Exception " + e.Message, helper_repository.TracePath);
                    }
                }
                // Yield  causes thread to stop/ pause to be revieved later 01 / 27 / 2023 -
                Thread.Yield();
            });
            taskoutgoing.Start();

            //Task taskincoming = new Task(() =>
            //{
            //    while (!killed)
            //    {
            //        try
            //        {
            //            processReceivedMessageNew();
            //        }
            //        catch (Exception e)
            //        {
            //            Console.WriteLine(e.ToString());
            //            Console.Write(e.StackTrace);
            //           Helper.WriteToFile(DateTime.Now.ToLocalTime() + ": " + "[BarCommQueue : sender Thread] Exception " + e.Message, helper_repository.TracePath);
            //        }
            //        //Yield  causes thread to stop/pause to be revieved later 01/27/2023-
            //        Thread.Yield();
            //    }
            //});
            //taskincoming.Start();
        }

        internal ThreadStart reciever = () =>
        {
            while (!killed)
            {
                try
                {
                    processReceivedMessageNew();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                    Console.Write(e.StackTrace);
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": " + "[BarCommQueue : sender Thread] Exception " + e.Message, helper_repository.TracePath);
                }
                //Yield  causes thread to stop/pause to be revieved later 01/27/2023-
                Thread.Yield();
            }

        };
        /// Runs the worker thread (<seealso cref= myRunningThread).  messages to the bars, and waits when nothing to
        /// do.
        /// </seealso>
        internal ThreadStart sender = () =>
        {
            while (!killed)
            {
                try
                {
                    processOutgoingMessages();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                    Console.Write(e.StackTrace);
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": " + "[BarCommQueue : sender Thread] Exception " + e.Message, helper_repository.TracePath);
                }

                // Yield  causes thread to stop/ pause to be revieved later 01 / 27 / 2023 -
                Thread.Yield();
            }

        };
        //async Task MethodReturningVoidTaskAsync()
        //{
        //    //await Task.Factory.StartNew(() =>
        //    //{
        //    //    /* Do some work here... */
        //    //    CallAsyncRecieve();
        //    //    // throw new Exception("Something bad happened");
        //    //});
        //    await Task.Run(() =>
        //    // await Task.Factory.StartNew(() =>
        //    {

        //        while (!killed)
        //        {
        //            try
        //            {
        //                killed = true;
        //                //readMessage();
        //                CallAsyncRecieve();
        //            }
        //            catch (Exception ex)
        //            {
        //            }
        //        }
        //        // throw new Exception("Something bad happened");
        //    }); ;
        //    Console.WriteLine("Void method completed1");
        //}

        //internal Task Recieve = Task.Run(() =>
        //{
        //    // TcpListener server = new TcpListener(port);
        //    server = new TcpListener(localAddr, myAdapterPort);
        //    // Start listening for client requests.
        //    server.Start();
        //    while (!killed)
        //    {
        //        try
        //        {
        //            //processOutgoingMessages();
        //            processReceivedMessage();

        //        }
        //        catch (Exception e)
        //        {
        //            Console.WriteLine(e.ToString());
        //            Console.Write(e.StackTrace);
        //           Helper.WriteToFile(DateTime.Now.ToLocalTime() + ": " + "[BarCommQueue : sender Thread] Exception " + e.Message, helper_repository.TracePath);
        //        }
        //        Thread.Yield();
        //    }

        //});        
        internal ThreadStart CallAsyncRecieve = () =>
        {
            while (!killed)
            {
                try
                {

                    processReceivedMessageNew();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                    Console.Write(e.StackTrace);
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": " + "[BarCommQueue : sender Thread] Exception " + e.Message, helper_repository.TracePath);

                }

                // Yield  causes thread to stop/ pause to be revieved later 01 / 27 / 2023 -
                //Thread.Yield();
            }

        };
        public virtual long SaleCounter
        {
            get
            {
                return mySaleCounter;
            }
            set
            {
                mySaleCounter = value;
            }
        }

        public string BytesData
        {
            get
            {
                return mybytesstring;
            }
            set { mybytesstring = value; }
        }
        public virtual long VoidCounter
        {
            get
            {
                return myVoidCounter;
            }
            set
            {
                myVoidCounter = value;
            }
        }


        protected internal virtual McsPmsSaleMesg SaleInFlight
        {
            get
            {
                return mySaleInFlight;
            }
            set
            {
                mySaleInFlight = value;
            }
        }


        protected internal virtual bool ResendSaleInFlight
        {
            set
            {
                myResendSaleInFlight = value;
            }
            get
            {
                return myResendSaleInFlight;
            }
        }


        private static void handleSerialMessage(PmsMesg msg)
        {
            //LOGGER.debug("[PMSDEBUG - HANDLESERIALMESSAGE]Inside handleSerialMessage...");
            McsPmsSaleMesg saleMsg = (McsPmsSaleMesg)msg;
            //LOGGER.debug("Sale message: " + saleMsg.ToString());
            if (!myAutoClassic)
            { // Protocol is MCS.
                if (!saleMsg.Credit)
                {
                    //LOGGER.debug("[PMSDEBUG - HANDLESERIALMESSAGE]PMSCOMMQUEUE :: handleSerialMessage - Inside calling ...updateSerialStateTracking(saleMsg, true)");
                    updateSerialStateTracking(saleMsg, true); // send sale to the serial port and the Servlet
                }
                else
                {
                    //LOGGER.debug("[PMSDEBUG - HANDLESERIALMESSAGE]PMSCOMMQUEUE :: handleSerialMessage - Inside calling ...updateSerialStateTracking(saleMsg, false)");
                    updateSerialStateTracking(saleMsg, false); // send sale to the serial port and the Servlet
                }

            } // End Serial MCS Protocol
            else
            { // Protocol is Serial HDX/FDX System 7
                checkifIsCreditSystem7(saleMsg);
            } // End of Serial HDX/FDX System 7
        }

        private static void updateSerialStateTracking(McsPmsSaleMesg msg, bool pNotVoid)
        {
            long saleNumber = (long)msg.SaleNumber;
            //LOGGER.debug("Sale Msg Counter: " + msg.SaleNumber + " latestSerialSaleNumberTransmitted: " + latestSerialSaleNumberTransmitted.get() + " lastTransactionWasDebit: " + lastTransactionWasDebit.get() + " hotelTransactionCounter: " + Hotel.Hotel.PostedTransactionCounter);
            //  CBN tracking for serial comms
            if (latestSerialSaleNumberTransmitted == saleNumber)
            /*
            * && !lastTransactionWasDebit.get())
            * ^(ABOVE) Was removed to ensure that if the sale was already processed once before, the sale will not get sent over again.
            * This is to prevent double posted sales to the hotel PMS. As for the sending of voids, this will need to be revisit at a later time when
            * the feature is supported in the future. //TODO - dev cya
            * */
            {
                //LOGGER.debug("[PMSDEBUG - UPDATESERIALSTATETRACKING][serial] Warning! Not sending this... we just saw saleNumber: " + msg.SaleNumber + "");
            }
            else
            {
                // notVoidSendToServer is TRUE if this is a sale, a debit. It is FALSE
                // if this is a credit, or void.
                //LOGGER.debug("[PMSDEBUG - UPDATESERIALSTATETRACKING] Inside calling ...sendSerialMessage(saleMsg, " + pNotVoid + ")");
                sendSerialMessage(msg, pNotVoid);
            }
        }

        private static void checkifIsCreditSystem7(McsPmsSaleMesg saleMsg)
        {
            if (!(saleMsg.Credit))
            {
                //LOGGER.debug("[PMSDEBUG - CHECKIFISCREDITSYSTEM7] Calling updateSerialStateTracking(saleMsg, true)");
                updateSerialStateTracking(saleMsg, true); //send the message to the serial port and the Servlet
            }
            else
            {
                // is void sale or other credit. The false will put a PmsVoidSaleMesg into myState and NOT send to the Servlet
                //LOGGER.debug("[PMSDEBUG - CHECKIFISCREDITSYSTEM7] Calling updateSerialStateTracking(saleMsg, false)");
                updateSerialStateTracking(saleMsg, false);
            }
        }

        private static void sendSerialMessage(McsPmsSaleMesg msg, bool pNotVoid)
        {
            bool messageSent = false;
            long saleNumber = (long)msg.SaleNumber;
            long voidNumber = (long)msg.VoidSaleNumber;

            if (myAutoClassic)
            {
                if (msg.Credit)
                {
                    // convert to PmsVoidSaleMessage.
                    PmsVoidSaleMesg voidMessage = new PmsVoidSaleMesg(msg.SaleNumber, msg.RoomID, msg.Description, msg.ItemNumber, msg.PriceAsDouble, msg.SaleTime, msg.SaleTime);
                    messageSent = mySerialLink.sendMessage(voidMessage);
                }
                else
                {
                    // convert to PmsSaleMessage
                    PmsSaleMesg saleMessage = new PmsSaleMesg(msg.SaleNumber, msg.RoomID, msg.Description, msg.ItemNumber, msg.PriceAsDouble, msg.SaleTime);
                    messageSent = mySerialLink.sendMessage(saleMessage);
                }
            }
            else
            {
                messageSent = mySerialLink.sendMessage(msg);
            }

            if (messageSent)
            {
                //LOGGER.debug("[PMSDEBUG - SENDSERIALMESSAGE] MESSAGE " + SerialPmsAdapter.whatTypeOfMessageIsThis(msg) + " WAS SENT.");
                LinkDown = false;
                // update the last message successfully sent to the serial port.
                checkForVoidSale(msg, pNotVoid);
                //LOGGER.debug("[PMSDEBUG - SENDSERIALMESSAGE] [serial] Sent saleNumber: " + msg.SaleNumber + " to mySerialLink. Msg Details: " + msg.ToString());
                if (pNotVoid)
                {
                    //LOGGER.debug("[PMSDEBUG - SENDSERIALMESSAGE] PmsCommQueue :: sendSerialMessage - Setting latestSerialSaleNumberTransmitted to: " + saleNumber + " lastTransactionWasDebit is true");
                    latestSerialSaleNumberTransmitted = saleNumber;
                    lastTransactionWasDebit = true;
                    // I think we still have to do this
                    if (saleNumber > mySaleCounter)
                    {
                        mySaleCounter = saleNumber;
                    }
                    //we mark the sale to posted if HDX or FDX
                    //LOGGER.debug("[PMSDEBUG - SENDSERIALMESSAGE] Attempting to post sale. AutoClassicMode: " + myAutoClassic);
                    if (myAutoClassic)
                    { // Protocol is HDX or FDX
                        if (myLinkDown)
                        {
                            //LOGGER.debug("[PMSDEBUG - SENDSERIALMESSAGE] Send was successful, Posting sale but PMS link is down. Check Sales.");
                        }
                        PmsAckPostedCheck.handleMessage(msg.SaleNumber.ToString());
                    }
                    /*MCS protocol dosent have a handler -- hence adding it here need to verify
						 with real time  pms as to what should be acknoledgement object for sale 
						RD 08/04/2023*/

                    else
                    {
                        /*Start*/
                        PmsAckPostedCheck.handleMessage(msg.SaleNumber.ToString());
                        /*End*/
                    }
                }
                else
                {
                    //				latestSerialSaleNumberTransmitted.getAndSet(saleNumber);
                    lastTransactionWasDebit = false;
                    if (voidNumber > myVoidCounter)
                    {
                        myVoidCounter = voidNumber;
                    }
                    //LOGGER.debug("[PMSDEBUG - SENDSERIALMESSAGE] PmsCommQueue :: sendSerialMessage - myVoidCounter: " + myVoidCounter + " lastTransactionWasDebit is false");
                    //we mark the void to posted
                    //LOGGER.debug("[PMSDEBUG - SENDSERIALMESSAGE] Attempting to post void. AutoClassicMode: " + myAutoClassic);
                    //if (myAutoClassic)
                    //{
                    //	PmsAckVoidedCheck.handleMessage(msg.SaleNumber.ToString());
                    //}
                }
            }
            else // it didn't go, setLinkDown please!
            {
                //LOGGER.debug("[PMSDEBUG - SENDSERIALMESSAGE] PmsCommQueue :: sendSerialMessage - message was not sent. Setting Link down.");
                LinkDown = true;
            }
        }

        private static void checkForVoidSale(McsPmsSaleMesg msg, bool pNotVoid)
        {
            if (pNotVoid)
            { //send it upstream via HTTP
              //LOGGER.debug("[PMSDEBUG - CHECKFORVOIDSALE] PmsCommQueue - checkForVoidSale() - sendAckSaleToUpstreamServlet(" + SerialPmsAdapter.whatTypeOfMessageIsThis(msg) + ")");
                //sendAckSaleToUpstreamServlet(msg);
            }
            else
            { // it is a void message
              //LOGGER.debug("[PMSDEBUG - CHECKFORVOIDSALE] PmsCommQueue - checkForVoidSale() - sendAckVoidToUpstreamServlet(" + SerialPmsAdapter.whatTypeOfMessageIsThis(msg) + ")");
                sendAckVoidToUpstreamServlet(msg);
            }
        }

        private static void sendAckSaleToUpstreamServlet(McsPmsSaleMesg msg)
        {
            //LOGGER.debug("[PMSDEBUG - SENDACKSALETOUPSTREAMSERVLET] sendAckSaleToUpstreamServlet(McsPmsSaleMesg) - Room: " + msg.RoomID + " Sale Number: " + msg.SaleNumber + " Product Name: " + msg.Description);
            myState.SaleSent = msg;
            PmsAckPostedCheck ackMsg = new PmsAckPostedCheck(msg.SaleNumber);
            //sendMessageToServlet(ackMsg.encodeHTTP());
        }

        private static void sendAckVoidToUpstreamServlet(McsPmsSaleMesg msg)
        {
            // modify state for void sent.
            myState.VoidSent = msg;
            PmsAckVoidedCheck voidMsg = new PmsAckVoidedCheck(msg.SaleNumber, msg.VoidSaleNumber);
            //LOGGER.debug("[PMSDEBUG - SENDACKSALETOUPSTREAMSERVLET] sendAckVoidToUpstreamServlet(PmsAckVoidedCheck) - Room: " + msg.RoomID + " Sale Number: " + msg.SaleNumber + " Void Number: " + voidMsg.VoidCheckId + " Product Name: " + msg.Description);
            //sendMessageToServlet(voidMsg.encodeHTTP());
        }

        private PmsVoidSaleMesg PmsVoidSaleMesgFactory(McsPmsSaleMesg saleMsg)
        {
            return new PmsVoidSaleMesg(saleMsg.SaleNumber, saleMsg.RoomID, saleMsg.Description, saleMsg.ItemNumber, saleMsg.PriceAsDouble, saleMsg.SaleTime, saleMsg.SaleTime);
        }

        private PmsSaleMesg PmsSaleMesgFactory(McsPmsSaleMesg saleMsg)
        {
            return new PmsSaleMesg(saleMsg.SaleNumber, saleMsg.RoomID, saleMsg.Description, saleMsg.ItemNumber, saleMsg.PriceAsDouble, saleMsg.SaleTime);
        }

        private static void handleTcpSaleMessage(PmsMesg pMsg)
        {
            McsPmsSaleMesg originalMsg2 = (McsPmsSaleMesg)pMsg;
            if ((mySaleInFlight == null) || (myResendSaleInFlight == true))
            { // TCP adapter
              //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] mySaleInFlight: " + mySaleInFlight);
              //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] myResendSaleInFlight: " + myResendSaleInFlight);
                myResendSaleInFlight = false;
                McsPmsSaleMesg msg2 = (McsPmsSaleMesg)pMsg;
                //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] PmsSale Adapter message: " + msg2.ToString());
                if (mySerialLink.Mode == Protocol.ONQ)
                {
                    McsPmsSaleMesg originalMsg = (McsPmsSaleMesg)pMsg;

                    // For the follwing fields we don't have data, so we are sending hard-coded data
                    // Dialed Digits (DD)
                    // Duration (DU)
                    // Minibar Article (MA)
                    // Number of articles (M#)
                    // Posting Type (PT)
                    // Sales Outlet (SO)
                    // Clear Text (CT)
                    // Discount (D1-D9, Da-Dc) - we don't have the formula for it
                    // User ID (ID)
                    // Posting Sequence Number (P#)
                    // Posting Call (PC)
                    // Payment Method (PM)
                    // Subtotal
                    // Serving Time (ST)
                    // Table Number (T#)
                    // Tip (TP)
                    // Workstation ID (WS)
                    if (psn > 9999 || psn < 1)
                    {
                        psn = 1;
                    }

                    OnQPmsPstSmpMsg msg3 = new OnQPmsPstSmpMsg(msg2.VoidSaleTime.Date.ToString("yyMMdd"), "498992092780", "123030", "1450", "1", "X", msg2.RoomID, "34", msg2.Price.ToString(), msg2.VoidSaleTime.TimeOfDay.ToString("hhmmss"), msg2.SaleNumber.ToString(), "ONQSaleMesg", "0", "", psn++.ToString(), "X", "Cheque", "1232.64", msg2.myServiceCharges.ToString(), "1245", "344", msg2.myTaxes.ToString(), "28.2", "X732ZZ");
                    // following code is repetative and needs to be optimized into one single set of code 
                    // as  a seperate method RD 23/03/2023 
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSCOMQUEUE : originalMsg.SaleNumber : " + originalMsg.SaleNumber.ToString(), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    if (myState.LastSaleSent != null && !msg2.Credit)
                    {
                        if (myState.LastSaleSent.SaleNumber == msg2.SaleNumber)
                        {
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Warning! Not sending this... we just saw saleNumber: " + msg2.SaleNumber + "");
                        }
                        else
                        {
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Haven't seen sale Number: " + msg2.SaleNumber);
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] The last was: " + myState.LastSaleSent.SaleNumber);
                            mySaleInFlight = originalMsg;
                            mySerialLink.sendMessage(msg3);
                        }
                    }
                    else if (myState.LastVoidSent != null && msg2.Credit)
                    {
                        if (myState.LastVoidSent.SaleNumber == msg2.SaleNumber)
                        {
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Warning! Not sending this... we just saw void Number: " + msg2.SaleNumber + "");
                        }
                        else
                        {
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Haven't seen void Number: " + msg2.SaleNumber);
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] The last was: " + myState.LastVoidSent.SaleNumber);
                            mySaleInFlight = originalMsg;
                            mySerialLink.sendMessage(msg3);
                        }

                    }
                    else // in this we don't have a record of the last sale or void
                    {
                        //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] No record of previous sale or void ..send it on");
                        mySaleInFlight = originalMsg;
                        mySerialLink.sendMessage(msg3);
                    }
                }

                else if (!myAutoClassic)
                { // Protocol is MCS.
                  // send the message to the TCP adapter port.
                  // These are the CBN state tracking changes. We watch to see if the last message we sent is the
                  // the one we're sending now, and if it is, and it's not a resend, send it. We make checks to see whether
                  // this is a resend of a void message OR of a new sale message.
                    if (myState.LastSaleSent != null && !msg2.Credit)
                    {
                        if (myState.LastSaleSent.SaleNumber == msg2.SaleNumber)
                        {
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Warning! Not sending this... we just saw saleNumber: " + msg2.SaleNumber + "");
                        }
                        else
                        {
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Haven't seen sale Number: " + msg2.SaleNumber);
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] The last was: " + myState.LastSaleSent.SaleNumber);
                            mySaleInFlight = msg2;
                            mySerialLink.sendMessage(msg2);
                        }
                    }
                    else if (myState.LastVoidSent != null && msg2.Credit)
                    {
                        if (myState.LastVoidSent.SaleNumber == msg2.SaleNumber)
                        {
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Warning! Not sending this... we just saw void Number: " + msg2.SaleNumber + "");
                        }
                        else
                        {
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Haven't seen void Number: " + msg2.SaleNumber);
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] The last was: " + myState.LastVoidSent.SaleNumber);
                            mySaleInFlight = msg2;
                            mySerialLink.sendMessage(msg2);
                        }

                    }
                    else // in this we don't have a record of the last sale or void
                    {
                        //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] No record of previous sale or void ..send it on");
                        mySaleInFlight = msg2;
                        mySerialLink.sendMessage(msg2);
                        //                  if (mySerialLink.sendMessage(msg2))
                        //{
                        //                      PmsCommQueue.saleProcessed = true;
                        //                      mySaleInFlight = msg2;
                        //                  }
                    }
                }
                else
                { // Protocol is HDX/FDX System 7
                    McsPmsSaleMesg originalMsg = (McsPmsSaleMesg)pMsg;
                    if (!(originalMsg.Credit))
                    {
                        // start of is-a-debit-or-sale
                        PmsSaleMesg msg3 = new PmsSaleMesg(msg2.SaleNumber, msg2.RoomID, msg2.Description, msg2.ItemNumber, msg2.PriceAsDouble, msg2.SaleTime);
                        // These are the CBN state tracking changes. We watch to see if the
                        // last message we sent is the
                        // the one we're sending now, and if it is, and it's not a resend, send it
                        if (myState.LastSaleSent != null)
                        {
                            if (myState.LastSaleSent.SaleNumber == msg2.SaleNumber)
                            {
                                //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Warning! Not sending this... we just saw saleNumber: " + msg2.SaleNumber + "");
                            }
                            else
                            {
                                //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Haven't seen saleNumber: " + msg2.SaleNumber);
                                //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] The last was: " + myState.LastSaleSent.SaleNumber);
                                mySaleInFlight = originalMsg;
                                mySerialLink.sendMessage(msg3); //send msg3 down the pipe
                            }
                        }
                        else // in this case we don't have a record of the last sale
                        {
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] myState.getLastSaleSent is NULL..send it on");
                            mySaleInFlight = originalMsg;
                            mySerialLink.sendMessage(msg3); //send msg3 down the pipe
                        }
                        ////////////////////////////////
                    } // end of is-a-debit-or-sale
                    else
                    {
                        // is void sale or other credit.

                        PmsVoidSaleMesg msg4 = new PmsVoidSaleMesg(msg2.SaleNumber, msg2.RoomID, msg2.Description, msg2.ItemNumber, msg2.PriceAsDouble, msg2.SaleTime, msg2.SaleTime);
                        if (myState.LastVoidSent != null)
                        {
                            if (myState.LastVoidSent.SaleNumber == msg2.SaleNumber)
                            {
                                //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Warning! Not sending this... we just saw voidNumber: " + msg2.SaleNumber + "");
                            }
                            else
                            {
                                //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] Haven't seen void: " + msg2.SaleNumber);
                                //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] The last was: " + myState.LastSaleSent.SaleNumber);
                                mySaleInFlight = originalMsg;
                                mySerialLink.sendMessage(msg4); //send msg3 down the pipe
                            }
                        }
                        else // in this case we don't have a record of the last sale
                        {
                            //LOGGER.debug("[PMSDEBUG - HANDLETCPSALEMESSAGE] myState.getLastSaleSent is NULL..send it on");
                            mySaleInFlight = originalMsg;
                            mySerialLink.sendMessage(msg4); //send msg3 down the pipe
                        }
                    } // end of void sale or other credit

                } // end of if autoclassic
            } // otherwise if serial else sale in flight, just loop over and do nothing with this

            else
            {
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSCOMQUEUE : mySaleInFlight -  " + mySaleInFlight.SaleNumber.ToString(), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                if (Device.saleCollectionFrPms.ContainsKey(mySaleInFlight.SaleNumber) && mySaleInFlight != null)
                    Device.saleCollectionFrPms[mySaleInFlight.SaleNumber].Sale_Status = Constants.STATUS_IN_TRANSIT;
            }



            // sale message. We'll have to ask for it again.
        }

        public static bool IsCoolDown;
        private static void processOutgoingMessages()
        {
            /*Failure of not sending franed data or skip data is question of time to send and recieve - -wait time needs
			 to be tweaked in sending message else repetation or missing of data occurs. RD 31/03/2023*/
            //		LOGGER.debug ("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] PMSCommQueue :: processMessagesFromServlet() - requesting messages from servlet");

            lock (PmsMesg.myOutgoingMessageToPMS_Queue)
            {
                //while (PmsMesg.myOutgoingMessageToPMS_Queue.Count > 0)
                while (myOutgoingMessageToPMS_Queue.Count > 0)
                {
                    //PmsMesg msg = PmsMesg.myOutgoingMessageToPMS_Queue.Take();// (1000, TimeUnit.MILLISECONDS);
                    PmsMesg msg = myOutgoingMessageToPMS_Queue.Take();// (1000, TimeUnit.MILLISECONDS);

                    if (myOutgoingMessageToPMS_Queue.Count == 0)
                    {
                        IsCoolDown = true;
                    }

                    if (msg == null)
                    {
                        return;
                    }

                    if (msg is McsPmsSaleMesg || msg is PmsSaleMesg || msg is OnQPmsPstSmpMsg)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] Processing SaleMesg...");
                        //if (myConfig.PortConfig is SerialPortConfig)
                        if (myDataTrnsmType == "SER")
                        {
                            //     LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] PMSCOMQUEUE :: Call handleSerialMessage....");                           
                            handleSerialMessage(msg);
                        }
                        else
                        {
                            // LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] PMSCOMQUEUE :: Call handleTcpSaleMessage....");

                            /* FDX/ONQ fails when the difference in sending data to the PMS and recieving the same if there's no delay*/

                            // KRTK - 16/06/2023 - Start - below intervals are changes from 700 and 1000 to 3000

                            if (mySerialLink.Mode == Protocol.FDX)
                                Thread.Sleep(3000);
                            else if (mySerialLink.Mode == Protocol.ONQ)
                                Thread.Sleep(3000);

                            // KRTK - 16/06/2023 - End

                            handleTcpSaleMessage(msg);
                        }
                    } // end of if sale
                    else if (msg is McsPmsRestartMesg)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] McsPmsRestartMesg received. Restarting system..");
                        Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSMESSAGESFROMSERVLET] McsPmsRestartMesg received. Restarting system..", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                        restart();
                        //LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] McsPmsRestartMesg processing: Restart complete.");
                        Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSMESSAGESFROMSERVLET] McsPmsRestartMesg processing: Restart complete.", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    }
                    else if (msg is PmsUpdateSaleCounterMesg)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] Processing PmsUpdateSaleCounterMesg...");
                        PmsUpdateSaleCounterMesg msg2 = (PmsUpdateSaleCounterMesg)msg;
                        mySaleCounter = msg2.SaleCounter;
                        myVoidCounter = msg2.VoidCounter;
                        //  LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] Updating PmsUpdateSaleCounterMesg... Sale Counter: " + msg2.SaleCounter + mySaleCounter + " Void Counter: " + myVoidCounter);
                    }
                    else if (msg is PmsWebFirstMessageResponse)
                    {
                        // LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] Processing PmsWebFirstMessageResponse...");
                        PmsWebFirstMessageResponse msg2 = (PmsWebFirstMessageResponse)msg;
                        //commented for now RD 01/23/2023
                        //if (myWebLink.PollForFirstMessage)
                        //{ // if this value is set to false, it means that
                        //  // the value of the sale counter is already set by a
                        //  // previous message. Due to the nature of polling and timeouts,
                        //  // it is possible for a number of first messages to be sent to the
                        //  // web application before we receive a response. In which case,
                        //  // we'll accept the first one and discard the subsequent ones.

                        //    myWebLink.PollForFirstMessage = false;
                        //    if (myInnerState == UPDATING)
                        //    {
                        //        myWebLink.SendMessagesWhileUpdating = true;
                        //    }
                        //    mySaleCounter = msg2.InitialSaleCounter;
                        //    myVoidCounter = msg2.InitialVoidCounter;
                        //   // LOGGER.debug("new sale counter value = " + mySaleCounter + " set from value " + msg2.InitialSaleCounter);
                        //}
                        //LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] PmsWebFirstMessageResponse - But we're not doing anything for this right now.");
                        mySaleCounter = msg2.InitialSaleCounter;
                        myVoidCounter = msg2.InitialVoidCounter;
                        // LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] new sale counter value = " + mySaleCounter + " set from value " + msg2.InitialSaleCounter);
                    }
                    else if (msg is OnQPmsDataSwapRequest)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] McsPmsRestartMesg received. Restarting system..");
                        Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSMESSAGESFROMSERVLET] OnQPmsDataSwapRequest received. Restarting system..", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                        restart();
                        //LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] McsPmsRestartMesg processing: Restart complete.");
                        Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSMESSAGESFROMSERVLET] OnQPmsDataSwapRequest processing: Restart complete.", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

                    }
                    else
                    { // unknown message
                      //					LOGGER.debug ("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] PMSCOMQUEUE :: Unknown message: " + msg);
                    }
                }
            }
            //		LOGGER.debug("[PMSDEBUG - PROCESSMESSAGESFROMSERVLET] Reached End of processMessagesFromServlet(). myOutgoingMessageToPMS_Queue.size(): "+myOutgoingMessageToPMS_Queue.size());
        }


        /// <summary>
        /// Accept a message in URL-encoded format and create a PmsMesg from the
        /// String. Place this string on our web queue, which will be processed during the main thread loop by
        /// the command processMessagesFromServlet().
        /// </summary>
        private void receiveIncomingWebMessage(string msg)
        {
            string[] pairs = msg.Split("\\&", true);
            string[] fields;
            bool messageSent = false;
            if (pairs.Length < 1)
            {
                //LOGGER.error("[PMSDEBUG - RECEIVEINCOMINGWEBMESSAGE] Unknown incoming web message discarded. Message: '" + msg + "'");
                return;
            }
            for (int i = 0; i < pairs.Length; i++)
            {
                fields = pairs[i].Split("=", true);
                string name = "";
                string value = "";
                //try
                //{
                //	name = URLDecoder.decode(fields[0], "UTF-8");
                //	value = URLDecoder.decode(fields[1], "UTF-8");
                //}
                //catch (Exception ex)
                //{
                //	//LOGGER.error("[PMSDEBUG - RECEIVEINCOMINGWEBMESSAGE] Unsupported encoding exception while reading web message '" + msg + "'");
                //}
                if (name.Equals("messagetype") && value.Equals("McsPmsSaleMesg"))
                {
                    //RD commented for now 12/09/2022
                    //				McsPmsSaleMesg saleMsg = McsPmsSaleMesg.decodeHTTP(msg);
                    //				if (saleMsg != null)
                    //				{
                    //					//LOGGER.debug("PMSDEBUG - Attempting to place this salemessage to our Web Queue: " + saleMsg.SaleNumber);
                    //					this.webPut(saleMsg);
                    ////					this.send();
                    //					messageSent = true;
                    //					return;
                    //				}
                }
                //			if (name.Equals("messagetype") && value.Equals("PmsWebFirstMessageResponse"))
                //			{
                //				PmsWebFirstMessageResponse initialMsg = PmsWebFirstMessageResponse.decodeHTTP(msg);
                //				if (initialMsg != null)
                //				{
                //					this.webPut(initialMsg);
                ////					this.send();
                //					messageSent = true;
                //					return;
                //				}
                //			}

                if (name.Equals("messagetype") && value.Equals("McsPmsRestartMesg"))
                {
                    //RD commented for now 12/09/2022
                    //				McsPmsRestartMesg restartMsg = McsPmsRestartMesg.decodeHTTP(msg);
                    //				if (restartMsg != null)
                    //				{
                    //					this.webPut(restartMsg);
                    ////					this.send();
                    //					messageSent = true;
                    //					return;
                    //				}
                }

                //			if (name.Equals("messagetype") && value.Equals("PmsUpdateSaleCounterMesg"))
                //			{
                //				PmsUpdateSaleCounterMesg updateMsg = PmsUpdateSaleCounterMesg.decodeHTTP(msg);
                //				if (updateMsg != null)
                //				{
                //					this.webPut(updateMsg);
                ////					this.send();
                //					messageSent = true;
                //					return;
                //				}
                //			}

                if (name.Equals("messagetype") && value.Equals("PmsNullResponseToWebMessageQuery"))
                {
                    // This is  a null query. Simply continue.
                    //LOGGER.debug("[PMSDEBUG - RECEIVEINCOMINGWEBMESSAGE] No sales or sale cancellations in response to sales query");
                    return;
                }

            }
            if (!messageSent)
            {
                //LOGGER.error("[PMSDEBUG - RECEIVEINCOMINGWEBMESSAGE] Unknown incoming web message discarded. Message: '" + msg + "'");
            }
        }


        /* Returns true if it is a messagetype */
        public virtual bool containsMessageType(string data)
        {
            return data.Contains("messagetype");
        }

        //XXX CBN changes
        public virtual bool sendMessageToServlet(string message)
        {
            //LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] Just entered sendMessageToServlet(String message) method...");
            WebClient webclient = null;

            try
            {
                //LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] sending message: '" + message + "'");
                webclient = webClientFactory();
                //LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] just set webclient = webClientFactory(), and webclient is now: " + webclient);
                //LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] sendMessageToServlet - Sending message: '" + message + "'");

                // Send message
                //string messageFromServer = webclient.sendMessage(message);
                ////LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] sendMessageToServlet - Message sent: " + message);
                //if (!string.ReferenceEquals(messageFromServer, null))
                //{
                //	//LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] Message response: '" + messageFromServer + "'");
                //}
                //else
                //{
                //	//LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] sendMessageToServlet - Message response: null");
                //}
                //sanity check, we are double-checking, it should have thrown one if bad
                //if (webclient.HttpStatus != 200)
                //{
                //	//LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] Server Response code : " + webclient.HttpStatus);
                //	throw new WebClientException("Not 200 ok from server : HTTP code: " + webclient.HttpStatus);
                //}

                //if (!containsMessageType(messageFromServer))
                //{
                //	//LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] Garbage from server");
                //	//throw new WebClientException("Got garbage data from server:'" + messageFromServer + "'");
                //}

                //LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] Webclient is ok");
                // Else we're ok.....
                //manipulate appropriate state
                //receiveIncomingWebMessage(messageFromServer);
                //some debugging message
                //LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] HttpStatus: " + Convert.ToString(webclient.HttpStatus));
            }
            catch (Exception ex)
            {
                //			//LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] WebClient Exception:");
                //			//LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] " + e.getMessage());
                //			if (webclient != null)
                //			{
                //				//LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] HttpStatus: " + Convert.ToString(webclient.HttpStatus));
                //			}
                //			else
                //			{
                ////				//LOGGER.debug("[PMSDEBUG - SENDMESSAGETOSERVLET] [CBN] Webclient is null");
                //			}
                //			return false;
            }

            // Else everything has gone ok
            return true;
        }

        /// <summary>
        /// Wakes up the worker thread. Should be called when new Web Messages
        /// are available.
        /// </summary>
        //	public void send()
        //	{
        ////        synchronized (myWaiter)
        ////        {
        //		//LOGGER.debug("[PMSDEBUG - SEND] send notifies that an inbound web message is available for processing.");
        //		myChanged = true;
        ////            myWaiter.notify();
        ////        }
        //	}


        /// <summary>
        /// The web communicator puts messages here (myOutgoingMessageToPMS_Queue). The
        /// messages are not discarded if received OFFLINE, because the web interface isn't queried
        /// in OFFLINE mode anyway.
        /// </summary>
        /// <param name="msg"> </param>
        public override void webPut(PmsMesg msg)
        {
            //lock (PmsMesg.myOutgoingMessageToPMS_Queue)
            lock (myOutgoingMessageToPMS_Queue)
            {
                myOutgoingMessageToPMS_Queue.Add(msg);
                //LOGGER.debug ("[PMSDEBUG - WEBPUT] Web queue size = " + myOutgoingMessageToPMS_Queue.size());
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - WEBPUT] Web queue size = " + myOutgoingMessageToPMS_Queue.Count, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                myChanged = true;
                processOutgoingMessages();

            }
        }



        /// <summary>
        /// The lower level communicator puts messages here (myIncomingMessagesFromPMS_Queue). The
        /// messages are discarded in OFFLINE state, or when paused and restart
        /// message arrives.
        /// </summary>
        /// <param name="msg"> </param>
        public override void put(PmsMesg msg)
        {
            lock (myIncomingMessagesFromPMS_Queue)
            {
                if (myInnerState == OFFLINE)
                {
                    //LOGGER.debug("[PMSDEBUG - PUT] Message received in OFFLINE mode. Discarded: " + msg);
                    return;
                }
                if (myPaused && msg is PmsRestartMesg)
                {
                    //LOGGER.debug("[PMSDEBUG - PUT] Restart message arrived in PAUSED state. " + myIncomingMessagesFromPMS_Queue.size() + " elements are cleared from received messages queue.");
                    myIncomingMessagesFromPMS_Queue = new BlockingCollection<PmsMesg>();
                }
                myIncomingMessagesFromPMS_Queue.Add(msg);

                processReceivedMessageNew();
                //LOGGER.debug(+myIncomingMessagesFromPMS_Queue.size() + " message in myIncomingMessagesFromPMS_Queue.");
            }
            //        synchronized (myWaiter)
            //        {
            LinkDown = false;
            myChanged = true;
            //            myWaiter.notify();
            //        }
        }

        /// <summary>
        /// Called from mySerialLink when link error happens. The count of errors is
        /// stored in PmsStatus object.
        /// </summary>
        protected internal virtual void serialLinkError()
        {
            //LOGGER.warn("[PMSDEBUG - SERIALLINKERROR] Serial link error.");
        }

        /// <returns> The name of current state. </returns>
        public static string InnerStateName
        {
            get
            {
                switch (myInnerState)
                {
                    case SHUTDOWN:
                        return "SHUTDOWN";
                    case OFFLINE:
                        return "OFFLINE";
                    case INITIALIZING:
                        return "INITIALIZING";
                    case UPDATING:
                        return "UPDATING";
                    case RUNNING:
                        return "RUNNING";
                    default:
                        return "UNKNOWN";
                }
            }
        }

        /// <summary>
        /// Changes the state. Logging, PmsStatus change are handled here.
        /// Synchronizes on mySafeGuard object, and watis till worker thread
        /// processes the state change.
        /// </summary>
        /// <param name="newValue">
        ///            the new state. </param>
        protected static internal int InnerState
        {
            set
            {
                //        synchronized (mySafeGuard)
                //        {
                if (myInnerState != value)
                {
                    myInnerState = value;
                    //LOGGER.debug("[PMSDEBUG - SETINNERSTATE] Inner state changed. New state: " + InnerStateName);
                    myChanged = true;
                }
                if (myPaused)
                {
                    //Console.WriteLine("PMSDEBUG - setInnerState() - switch to PMS_PAUSED");
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - setInnerState() - switch to PMS_PAUSED", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    myState.State = PmsStatus_Fields.PMS_PAUSED;
                }
                else
                {
                    switch (myInnerState)
                    {
                        case SHUTDOWN:
                            //Console.WriteLine("PMSDEBUG - setInnerState() - switch to PMS_SHUTDOWN");
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - setInnerState() - switch to PMS_SHUTDOWN", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                            myState.State = PmsStatus_Fields.PMS_SHUTDOWN;
                            break;
                        case OFFLINE:
                            //Console.WriteLine("PMSDEBUG - setInnerState() - switch to PMS_OFFLINE");
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - setInnerState() - switch to PMS_OFFLINE", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                            myState.State = PmsStatus_Fields.PMS_OFFLINE;
                            break;
                        case INITIALIZING:
                            //Console.WriteLine("PMSDEBUG - setInnerState() - switch to PMS_INITIALIZING");
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - setInnerState() - switch to PMS_INITIALIZING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                            myState.State = PmsStatus_Fields.PMS_INITIALIZING;
                            if (myChanged == true)
                            {
                                //LOGGER.debug("[PMSDEBUG - SETINNERSTATE] setting initialRestartFlag to true");
                                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - SETINNERSTATE] setting initialRestartFlag to true", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                                initialRestartFlag = true;
                            }
                            myRestartTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myConfig.RestartTime;
                            break;
                        case UPDATING:
                            myUpdateTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myConfig.UpdateTime;
                            //Console.WriteLine("New myUpdateTimeout: " + myUpdateTimeout);
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " New myUpdateTimeout: " + myUpdateTimeout, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                            //LOGGER.debug("New myUpdateTimeout: " + myUpdateTimeout);
                            //Console.WriteLine("PMSDEBUG - setInnerState() - switch to PMS_UPDATING");
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - setInnerState() - switch to PMS_UPDATING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                            myState.State = PmsStatus_Fields.PMS_UPDATING;
                            break;
                        case RUNNING:
                            //Console.WriteLine("PMSDEBUG - setInnerState() - switch to PMS_RUNNING");
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - setInnerState() - switch to PMS_RUNNING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                            myState.State = PmsStatus_Fields.PMS_RUNNING;
                            break;
                    }
                }
                //if (Thread.CurrentThread == myRunningThread)
                //{
                //	return;
                //}
                //        }
                //while (myRunningThread != null && myRunningThread.IsAlive && myChanged)
                //{
                //    //            synchronized (myWaiter)
                //    //            {
                //    //                myWaiter.notify();
                //    //            }
                //	// Yield  causes thread to stop/ pause to be revieved later 01 / 27 / 2023 -
                //                //Thread.Yield();
                //            }
            }
        }

        /// <summary>
        /// Sends the message protocol dependent restart message to PMS.
        /// </summary>
        /// <returns> false. </returns>
        public static bool processRestart()
        {
            // KRTK - 17/05/2023
            // We need to figure out the need for restartCounter
            restartCounter++;
            //LOGGER.debug("[PMSDEBUG - PROCESSRESTART] Just entered processRestart method, myAutoClassic is: " + myAutoClassic);
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSRESTART] Just entered processRestart method, myAutoClassic is: " + myAutoClassic, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
            PmsMesg restart;

            if (PmsStartupIntf.cfgPmsDev.Dev_Protocol == Protocol.ONQ.ToString())
            {
                DateTime dt = DateTime.Now;
                restart = new OnQPmsDataSwapRequest(dt.Date.ToString("yyMMdd"), dt.TimeOfDay.ToString("hhmmss"));

            }
            else if (myAutoClassic)
            {
                //LOGGER.debug("[PMSDEBUG - PROCESSRESTART] Sending PMS Restart");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSRESTART] Sending PMS Restart", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                restart = new PmsRestartMesg();
            }
            else
            {
                restart = McsPmsRestartMesg.RESTART;
            }

            if (restartCounter == SerialPmsAdapter.RETRY_MAX)
            { // tried 3 times
              //LOGGER.debug("PMSCOMMQUEUE - processRestart() : RESTART NOT ACKNOWLEDGED. MOVING ON in processRestart()");
                restartCounter = 0;
                //myWebLink.PollForFirstMessage = true;
                //myWebLink.SendMessagesWhileUpdating = false;
                //myWebLink.PollForWebMessages = false;
                //myDataSwapCheckIn = new Dictionary<string, ICollection<McsPmsCheckInMesg>>();
                //myDataSwapCheckOut = new Dictionary<string, McsPmsCheckOutMesg>();

                /* KRTK - 23/06/2023 - Start - No idea why it is being used so commenting it */

                if (myConfig != null && !myConfig.NoRestartMsgAtUpdate)
                {
                    //Console.WriteLine("PMSDEBUG - processRestart() - switch to INITIALIZING because myConfig.isNoRestartMsgAtUpdate() is " + myConfig.NoRestartMsgAtUpdate);
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - processRestart() - switch to INITIALIZING because myConfig.isNoRestartMsgAtUpdate() is " + myConfig.NoRestartMsgAtUpdate, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    InnerState = INITIALIZING;
                }
                else
                {
                    //Console.WriteLine("PMSDEBUG - processRestart() - switch to UPDATING because myConfig.isNoRestartMsgAtUpdate() is " + myConfig.NoRestartMsgAtUpdate);
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - processRestart() - switch to UPDATING because myConfig.isNoRestartMsgAtUpdate() is " + myConfig.NoRestartMsgAtUpdate, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    InnerState = UPDATING;
                    //LOGGER.debug("[PMSDEBUG - PROCESSRESTART] - else block. InnerState: UPDATING");
                }

                /* KRTK - 23/06/2023 - End */
                return false;
            }

            if (mySerialLink.sendMessage(restart))
            {
                //PmsCommMonitor.cookedMonitor("Sent: " + restart);
                LinkDown = false;
                //LOGGER.debug("[PMSDEBUG - PROCESSRESTART] Restart sent successfully.");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSRESTART] Restart sent successfully.", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                // we must reset this otherwise we can't check it -- Next three lines are NEW
                //LOGGER.debug("[PMSDEBUG - PROCESSRESTART] setting initialRestartFlag to false");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSRESTART] setting initialRestartFlag to false", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                initialRestartFlag = false; // need to set this so that we wait the getRestartTime seconds on the next loop through
                myRestartTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myConfig.RestartTime;
                //LOGGER.debug("[PMSDEBUG - PROCESSRESTART] myAutoClassic: " + myAutoClassic);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSRESTART] myAutoClassic: " + myAutoClassic, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                if (myAutoClassic.ToString() == "true")
                {
                    //myWebLink.PollForFirstMessage = true;
                    //myWebLink.SendMessagesWhileUpdating = false;
                    //myWebLink.PollForWebMessages = false;
                    //Console.WriteLine("PMSDEBUG - processRestart() - switch to INITIALIZING");
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - processRestart() - switch to INITIALIZING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    InnerState = INITIALIZING;
                }
                else
                {
                    //myDataSwapCheckIn = new Dictionary<string, ICollection<McsPmsCheckInMesg>>();
                    //myDataSwapCheckOut = new Dictionary<string, McsPmsCheckOutMesg>();
                    //myWebLink.PollForFirstMessage = true;
                    //myWebLink.SendMessagesWhileUpdating = false;
                    //myWebLink.PollForWebMessages = false;
                    //Console.WriteLine("PMSDEBUG - processRestart() - switch to UPDATING");
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - processRestart() - switch to UPDATING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    InnerState = UPDATING;
                    restartCounter = 0;
                    //LOGGER.debug("[PMSDEBUG - PROCESSRESTART] - else block. InnerState: UPDATING");
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSRESTART] - else block. InnerState: UPDATING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                }
                return false;
            }
            //LOGGER.debug("[PMSDEBUG - PROCESSRESTART] Restart failed. Waiting.");
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSRESTART] Restart failed. Waiting.", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

            LinkDown = true;
            return false;
        }

        /// <summary>
        /// Processes the first message in queue received from PMS. void
        /// processXXX(PmsMesg msg) functions are called here.
        /// </summary>
        /// <returns> false if no mesage was found in the queue. </returns>

        //ORIGINAL LINE: protected boolean processReceivedMessage() throws InterruptedException
        protected static bool processReceivedMessage()
        {
            int i, size = 0;
            //PMSLog objpmslog = new();
            // Buffer for reading data
            Byte[] bytes = new Byte[79];

            //if (myMode == "MCS")
            //    bytes = new Byte[67];
            //else if (myMode == "HDX")
            //    bytes = new Byte[127];


            String data = null;
            //PMSDBConnector pmsdbcon = new();
            // TcpListener server = new TcpListener(port);
            //server = new TcpListener(localAddr, port);

            //// Start listening for client requests.
            //server.Start();
            while (true)
            {
                //Console.Write("Waiting for a connection... ");

                // Perform a blocking call to accept requests.
                // You could also use server.AcceptSocket() here.
                TcpClient client = server.AcceptTcpClient();

                //Console.WriteLine("Connected!");

                data = null;

                // Get a stream object for reading and writing
                NetworkStream stream = client.GetStream();

                // int i;

                // Loop to receive all the data sent by the client.
                while ((i = stream.Read(bytes, 0, bytes.Length)) != 0)
                {
                    // Translate data bytes to a ASCII string.
                    data = System.Text.Encoding.ASCII.GetString(bytes, 0, i);

                }

            }

            if (myIncomingMessagesFromPMS_Queue.Count() == 0)
            {
                return false;
            }
            PmsMesg msg;
            bool blnret;
            PmsWebMesg response = null;
            lock (myIncomingMessagesFromPMS_Queue)
            {
                blnret = myOutgoingMessageToPMS_Queue.TryTake(out msg, 1000);
                //msg = myOutgoingMessageToPMS_Queue.poll(1000, DateTime.Now.Millisecond);
            }

            //           if (blnret == false)
            //		{
            //			//PmsCommMonitor.cookedMonitor("Recvd: Ping");
            //			return false;
            //		}


            //		//PmsCommMonitor.cookedMonitor("Recvd: " + msg);
            //		//LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] Processing received message: " + SerialPmsAdapter.whatTypeOfMessageIsThis(msg));

            //		if (msg is PmsRestartMesg)
            //		{
            //			//LOGGER.debug("Restart requested.");
            //			myWebLink.PollForFirstMessage = true;
            //			myWebLink.SendMessagesWhileUpdating = false;
            //			myWebLink.PollForWebMessages = false;
            //			Console.WriteLine("PMSDEBUG - processReceivedMessage() - PmsRestartMesg - switch to INITIALIZING");
            //			InnerState = INITIALIZING;
            //			if (!ourDiagnosticMessagesOnly)
            //			{
            //				PmsRestartMesg msg2 = (PmsRestartMesg) msg;
            //				PmsRestartMesg.handleMessage();
            //			}
            //			return true;
            //		}
            if (msg is PmsStartupMesg)
            {
                //LOGGER.debug("Restart finished.");
                //myWebLink.PollForFirstMessage = true;
                //myWebLink.SendMessagesWhileUpdating = false;
                //myWebLink.PollForWebMessages = false;
                Console.WriteLine("PMSDEBUG - processReceivedMessage() - PmsStartupMesg - switch to UPDATING");
                InnerState = UPDATING;
                if (!ourDiagnosticMessagesOnly)
                {

                    PmsStartupMesg msg3 = (PmsStartupMesg)msg;
                    //PmsStartupMesg.handleMessage();
                }

                return true;
            }
            //		if (msg is PmsAllowanceMesg)
            //		{
            //			//LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsAllowanceMesg.");
            //			if (!ourDiagnosticMessagesOnly)
            //			{
            //				PmsAllowanceMesg msg4 = (PmsAllowanceMesg) msg;
            //				//PmsAllowanceMesg.handleMessage();

            //			}
            //			return true;
            //		}
            //		if (msg is PmsGuestProfileMesg)
            //		{
            //			//LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsGuestProfileMesg.");
            //			if (!ourDiagnosticMessagesOnly)
            //			{
            //				PmsGuestProfileMesg msg5 = (PmsGuestProfileMesg) msg;
            //				//PmsGuestProfileMesg.handleMessage();
            //			}
            //			return true;
            //		}

            //		if (msg is PmsPriceCodeMesg)
            //		{
            //			//LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsPriceCodeMesg.");
            //			if (!ourDiagnosticMessagesOnly)
            //			{
            //				PmsPriceCodeMesg msg6 = (PmsPriceCodeMesg) msg;
            //				//PmsPriceCodeMesg.handleMessage();
            //			}
            //			return true;
            //		}
            //		if (msg is PmsUpdateOrChangeMesg)
            //		{
            //			//LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsUpdateOrChangeMesg.");
            //			PmsUpdateOrChangeMesg msg7 = (PmsUpdateOrChangeMesg) msg;
            //			bool isUpdate = msg7.Type == 'U';
            //			//LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PmsUpdateOrChangeMesg InnerState: " + myInnerState + " PmsUpdateOrChangeMesg.getType(): " + msg7.Type + " isUpdate: " + isUpdate);
            //			if ((myInnerState == UPDATING) && (!isUpdate))
            //			{
            //				//LOGGER.debug("Update phase finished.");
            //				Console.WriteLine("PMSDEBUG - processReceivedMessage() - PmsUpdateOrChangeMesg - switch to RUNNING");
            //				InnerState = RUNNING;
            //				myWebLink.SendMessagesWhileUpdating = false;
            //				myWebLink.PollForWebMessages = true;
            //				myWebLink.PollForFirstMessage = false;
            //				// NOTE: This will only take effect if
            //				// setPollForFirstMessage has also been set to false, which occurs when we receive
            //				// PmsWebFirstMessageResponse from the web application.
            //			}

            //			if (!ourDiagnosticMessagesOnly)
            //			{

            //				try
            //				{
            //					//response = PmsUpdateOrChangeMesg.handleMessage(msg7.RoomID, msg7.Op);
            //				}
            //				catch (IOException e)
            //				{

            //					Console.WriteLine(e.ToString());
            //					Console.Write(e.StackTrace);
            //				}
            //			}

            //			return true;
            //		}
            //		if (msg is McsPmsRestartMesg)
            //		{
            //			//LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing McsPmsRestartMesg.");
            //			if (myInnerState == UPDATING)
            //			{
            //				//LOGGER.debug("Update phase finished.");
            //				//LOGGER.debug("[PMSDEBUG] - processReceivedMessage() - McsPmsRestartMesg - switch to RUNNING");
            //				InnerState = RUNNING;
            //				myWebLink.SendMessagesWhileUpdating = false;
            //				myWebLink.PollForWebMessages = true; // takes effect only if the first message
            //				// has been received from the web application, which is indicated by setting
            //				// setPollForFirstMessage to true.
            //			}
            //			else
            //			{
            //				//LOGGER.debug("Restart requested from PMS.");
            //				myWebLink.PollForFirstMessage = true;
            //				myWebLink.SendMessagesWhileUpdating = false;
            //				myWebLink.PollForWebMessages = false;
            //				//LOGGER.debug("PMSDEBUG - processReceivedMessage() - McsPmsRestartMesg - switch to INITIALIZING");
            //				InnerState = INITIALIZING;
            //				//LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] Update phase finished. Innserstate: " + myInnerState + ":" + MyInnerState);
            //			}

            //			if (!ourDiagnosticMessagesOnly)
            //			{

            //				McsPmsRestartMesg msg8 = (McsPmsRestartMesg) msg;
            //				McsPmsRestartMesg.handleMessage();
            //			}
            //			return true;
            //		}

            if (msg is McsPmsCheckInMesg)
            {
                McsPmsCheckInMesg msg9 = (McsPmsCheckInMesg)msg;
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing McsPmsCheckInMesg.");
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Pms Check In message " + msg9.ToString());

                if (!ourDiagnosticMessagesOnly)
                {
                    response = McsPmsCheckInMesg.handleMessage(msg9, "");
                }
                return true;
            }

            if (msg is McsPmsCheckOutMesg)
            {
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing McsPmsCheckOutMesg.");
                McsPmsCheckOutMesg msg10 = (McsPmsCheckOutMesg)msg;
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Pms Check Out message " + msg10.ToString());
                if (!ourDiagnosticMessagesOnly)
                {
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] sending checkout to URL");
                    //try
                    //{
                    //	//string checkOutMesg = msg10.encodeHTTP();
                    response = McsPmsCheckOutMesg.handleMessage(msg10, "");
                    //}
                    //catch (Exception e)
                    //{
                    //	Console.WriteLine(e.ToString());
                    //	Console.Write(e.StackTrace);
                    //}
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] sent checkout to URL");
                }
                return true;
            }
            if (msg is PmsAckVoidedCheck)
            {
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsAckVoidedCheck.");
                PmsAckVoidedCheck ackMsg = (PmsAckVoidedCheck)msg;
                McsPmsSaleMesg currentVoid = mySaleInFlight;
                if (currentVoid == null)
                {
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] currentVoid is NULL!");
                }

                if (!ourDiagnosticMessagesOnly && currentVoid != null)
                {
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Ack Void message " + ackMsg.ToString());
                    LinkDown = false;
                    myState.VoidSent = currentVoid; // update the last message successfully sent to the
                                                    // the serial port.

                    //response = PmsAckVoidedCheck..handleMessage("" + ackMsg.CheckId);

                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tcurrentVoid.getSaleNumber: " + currentVoid.SaleNumber);
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tmyVoidCounter: " + myVoidCounter);
                    if (currentVoid.VoidSaleNumber > myVoidCounter)
                    {
                        myVoidCounter = currentVoid.VoidSaleNumber;
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tmyVoidCounter is set to saleNumber");
                    }
                    else if (currentVoid.VoidSaleNumber == myVoidCounter)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] getSaleNumber is equal to myVoidCounter!");
                    }
                    else if (currentVoid.VoidSaleNumber < myVoidCounter)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] getSaleNumber is less than myVoidCounter!");
                    }
                    /* This ThreadSleep is only needed in the Serial Adapter */
                    if (myConfig.PortConfig is SerialPortConfig)
                    {
                        //We wait 3 seconds and set mySaleInFlight to null
                        //Thread clearSaleThread = new Thread(new ClearSaleInFlightThread(this, Thread.CurrentThread, 3000));
                        Thread.Sleep(3000);
                        //clearSaleThread.Start();
                    }
                    else
                    {
                        mySaleInFlight = null; //else, TCP is fast enough, no need to sleep
                                               //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] mySaleInFlight is set to null");
                    }
                }
                return true;
            }
            if (msg is PmsAckPostedCheck)
            {
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsAckPostedCheck.");
                PmsAckPostedCheck ackMsg = (PmsAckPostedCheck)msg;
                ////LOGGER.debug("mySaleInFlight: " + mySaleInFlight);
                McsPmsSaleMesg currentSale = mySaleInFlight;
                if (currentSale == null)
                {
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] currentSale is NULL!");
                }
                if (!ourDiagnosticMessagesOnly && currentSale != null)
                {
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Ack message " + ackMsg.ToString());
                    LinkDown = false;
                    myState.SaleSent = currentSale; // update the last message successfully sent to the
                                                    // the serial port.
                                                    //response = PmsAckPostedCheck.handleMessage("" + ackMsg.CheckId);//PmsWebMesg

                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tcurrentSale.getSaleNumber: " + currentSale.SaleNumber);
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tmySaleCounter: " + mySaleCounter);
                    if (currentSale.SaleNumber > mySaleCounter)
                    {
                        mySaleCounter = currentSale.SaleNumber;
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tmySaleCounter is set to saleNumber");
                    }
                    else if (currentSale.SaleNumber == mySaleCounter)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] getSaleNumber is equal to mySaleCounter!");
                    }
                    else if (currentSale.SaleNumber < mySaleCounter)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] getSaleNumber is less than mySaleCounter!");
                    }
                    ///* This ThreadSleep is only needed in the Serial Adapter */
                    //if (myConfig.PortConfig is SerialPortConfig)
                    //{
                    //	//We wait 3 seconds and set mySaleInFlight to null
                    //	Thread clearSaleThread = new Thread(new ClearSaleInFlightThread(this, Thread.CurrentThread, 3000));
                    //	clearSaleThread.Start();
                    //}
                    //else
                    //{
                    //	mySaleInFlight = null; //else, TCP is fast enough, no need to sleep
                    //	//LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] mySaleInFlight is set to null");
                    //}
                }
                //if (response != null) //PmsWebMesg
                //{
                //	this.webPut((PmsMesg)response);
                //}
                return true;
            }
            //		//LOGGER.warn("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] Unexpected message type: " + msg);
            return true;
        }


        protected static bool processReceivedMessageNew()
        {

            //		if (myIncomingMessagesFromPMS_Queue.size() == 0){
            //			return false;
            //		}
            PmsMesg msg;
            PmsWebMesg response = null;
            lock (myIncomingMessagesFromPMS_Queue)
            {
                myIncomingMessagesFromPMS_Queue.TryTake(out msg, TimeSpan.FromMilliseconds(100));
                //msg = myIncomingMessagesFromPMS_Queue.poll(1000, TimeUnit.MILLISECONDS);
            }

            if (msg == null)
            {
                //PmsCommMonitor.cookedMonitor("Recvd: Ping");
                return false;
            }

            //while (!myIncomingMessagesFromPMS_Queue.IsCompleted)
            //{
            //PmsCommMonitor.cookedMonitor("Recvd: " + msg);
            //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] Processing received message: " + SerialPmsAdapter.whatTypeOfMessageIsThis(msg));

            if (msg is PmsRestartMesg)
            {
                //LOGGER.debug("Restart requested.");
                //myWebLink.PollForFirstMessage = true;
                //myWebLink.SendMessagesWhileUpdating = false;
                //myWebLink.PollForWebMessages = false;
                //Console.WriteLine("PMSDEBUG - processReceivedMessage() - PmsRestartMesg - switch to INITIALIZING");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - processReceivedMessage() - PmsRestartMesg - switch to INITIALIZING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                InnerState = INITIALIZING;
                if (!ourDiagnosticMessagesOnly)
                {
                    PmsRestartMesg msg2 = (PmsRestartMesg)msg;
                    PmsRestartMesg.handleMessage();
                }
                return true;
            }
            if (msg is PmsStartupMesg)
            {
                //LOGGER.debug("Restart finished.");
                //myWebLink.PollForFirstMessage = true;
                //myWebLink.SendMessagesWhileUpdating = false;
                //myWebLink.PollForWebMessages = false;
                //Console.WriteLine("PMSDEBUG - processReceivedMessage() - PmsStartupMesg - switch to UPDATING");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - processReceivedMessage() - PmsStartupMesg - switch to UPDATING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                InnerState = UPDATING;
                if (!ourDiagnosticMessagesOnly)
                {

                    PmsStartupMesg msg3 = (PmsStartupMesg)msg;
                    PmsStartupMesg.handleMessage();
                }

                return true;
            }
            //         if (msg is PmsAllowanceMesg)
            //{
            //             //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsAllowanceMesg.");
            //             if (!ourDiagnosticMessagesOnly)
            //             {
            //                 PmsAllowanceMesg msg4 = (PmsAllowanceMesg)msg;
            //                 PmsAllowanceMesg.handleMessage();

            //             }
            //             return true;
            //         }
            if (msg is PmsGuestProfileMesg)
            {
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsGuestProfileMesg.");
                if (!ourDiagnosticMessagesOnly)
                {
                    PmsGuestProfileMesg msg5 = (PmsGuestProfileMesg)msg;
                    PmsGuestProfileMesg.handleMessage(msg5, mybytesstring);
                }
                return true;
            }

            //        if (msg is PmsPriceCodeMesg)
            //        {
            ////LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsPriceCodeMesg.");
            //            if (!ourDiagnosticMessagesOnly)
            //            {
            //                PmsPriceCodeMesg msg6 = (PmsPriceCodeMesg)msg;
            //                PmsPriceCodeMesg.handleMessage();
            //            }
            //            return true;
            //        }
            if (msg is PmsUpdateOrChangeMesg)
            {
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsUpdateOrChangeMesg.");
                PmsUpdateOrChangeMesg msg7 = (PmsUpdateOrChangeMesg)msg;
                bool isUpdate = msg7.Type == 'U';
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PmsUpdateOrChangeMesg InnerState: " + myInnerState + " PmsUpdateOrChangeMesg.getType(): " + msg7.Type + " isUpdate: " + isUpdate);
                if ((myInnerState == UPDATING) && (!isUpdate))
                {
                    //LOGGER.debug("Update phase finished.");
                    //Console.WriteLine("PMSDEBUG - processReceivedMessage() - PmsUpdateOrChangeMesg - switch to RUNNING");
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - processReceivedMessage() - PmsUpdateOrChangeMesg - switch to RUNNING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    InnerState = RUNNING;
                    //myWebLink.SendMessagesWhileUpdating = false;
                    //myWebLink.PollForWebMessages = true;
                    //myWebLink.PollForFirstMessage = false;
                    // NOTE: This will only take effect if
                    // setPollForFirstMessage has also been set to false, which occurs when we receive
                    // PmsWebFirstMessageResponse from the web application.
                }

                if (!ourDiagnosticMessagesOnly)
                {

                    try
                    {
                        response = PmsUpdateOrChangeMesg.handleMessage(msg7, mybytesstring);
                    }
                    catch (IOException e)
                    {

                        Console.WriteLine(e.ToString());
                        Console.Write(e.StackTrace);
                    }
                }

                return true;
            }
            if (msg is McsPmsRestartMesg)
            {
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing McsPmsRestartMesg.");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing McsPmsRestartMesg.", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                if (myInnerState == UPDATING)
                {
                    //LOGGER.debug("Update phase finished.");
                    //LOGGER.debug("[PMSDEBUG] - processReceivedMessage() - McsPmsRestartMesg - switch to RUNNING");
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " Update phase finished.", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG] - processReceivedMessage() - McsPmsRestartMesg - switch to RUNNING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    myInnerState = RUNNING;

                    //myWebLink.SendMessagesWhileUpdating = false;
                    //myWebLink.PollForWebMessages = true; // takes effect only if the first message
                    // has been received from the web application, which is indicated by setting
                    // setPollForFirstMessage to true.
                }
                else
                {
                    //LOGGER.debug("Restart requested from PMS.");
                    //myWebLink.PollForFirstMessage = true;
                    //myWebLink.SendMessagesWhileUpdating = false;
                    //myWebLink.PollForWebMessages = false;
                    //LOGGER.debug("PMSDEBUG - processReceivedMessage() - McsPmsRestartMesg - switch to INITIALIZING");
                    myInnerState = INITIALIZING;
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] Update phase finished. Innserstate: " + myInnerState + ":" + MyInnerState);
                }

                if (!ourDiagnosticMessagesOnly)
                {

                    McsPmsRestartMesg msg8 = (McsPmsRestartMesg)msg;
                    McsPmsRestartMesg.handleMessage();
                }
                return true;
            }

            if (msg is McsPmsCheckInMesg)
            {
                McsPmsCheckInMesg msg9 = (McsPmsCheckInMesg)msg;
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing McsPmsCheckInMesg.");
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Pms Check In message " + msg9.ToString());

                if (!ourDiagnosticMessagesOnly)
                {
                    response = McsPmsCheckInMesg.handleMessage(msg9, mybytesstring);

                }
                return true;
            }

            if (msg is McsPmsCheckOutMesg)
            {
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing McsPmsCheckOutMesg.");
                McsPmsCheckOutMesg msg10 = (McsPmsCheckOutMesg)msg;
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Pms Check Out message " + msg10.ToString());
                if (!ourDiagnosticMessagesOnly)
                {
                    response = McsPmsCheckOutMesg.handleMessage(msg10, mybytesstring);

                }
                return true;
            }
            //}
            //        if (msg is PmsAckVoidedCheck)
            //        {
            //            //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsAckVoidedCheck.");
            //PmsAckVoidedCheck ackMsg = (PmsAckVoidedCheck)msg;
            //            McsPmsSaleMesg currentVoid = mySaleInFlight;
            //            if (currentVoid == null)
            //            {
            //                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] currentVoid is NULL!");
            //}

            //            if (!ourDiagnosticMessagesOnly && currentVoid != null)
            //            {
            //                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Ack Void message " + ackMsg.ToString());
            //	LinkDown = false;
            //	myState.VoidSent = currentVoid; // update the last message successfully sent to the
            //									// the serial port.

            //                response = PmsAckVoidedCheck.handleMessage("" + ackMsg.CheckId);

            //                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tcurrentVoid.getSaleNumber: " + currentVoid.SaleNumber);
            //                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tmyVoidCounter: " + myVoidCounter);
            //                if (currentVoid.VoidSaleNumber > myVoidCounter)
            //	{
            //		myVoidCounter = currentVoid.VoidSaleNumber;
            //                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tmyVoidCounter is set to saleNumber");
            //                }
            //                else if/ string checkOutMesg = msg10.encodeHTTP();
            // response = McsPmsCheckOutMesg.handleMessage(msg10.CheckOutTimeStamp, msg10.RoomID, msg10.AccountNumber, msg10.GuestName); (currentVoid.VoidSaleNumber == myVoidCounter)
            //	{
            //                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] getSaleNumber is equal to myVoidCounter!");
            //                }
            //                else if (currentVoid.VoidSaleNumber < myVoidCounter)
            //	{
            //                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] getSaleNumber is less than myVoidCounter!");
            //                }
            //	/* This ThreadSleep is only needed in the Serial Adapter */
            //	if (myConfig.PortConfig is SerialPortConfig)
            //	{
            //		//We wait 3 seconds and set mySaleInFlight to null
            //                    Thread clearSaleThread = new Thread(new ClearSaleInFlightThread(Thread.CurrentThread, 3000));
            //                    clearSaleThread.Start();
            //                }
            //                else
            //                {
            //                    mySaleInFlight = null; //else, TCP is fast enough, no need to sleep
            //                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] mySaleInFlight is set to null");
            //                }
            //            }
            //            return true;
            //        }
            if (msg is PmsAckPostedCheck)
            {
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsAckPostedCheck.");
                PmsAckPostedCheck ackMsg = (PmsAckPostedCheck)msg;
                ////LOGGER.debug("mySaleInFlight: " + mySaleInFlight);
                McsPmsSaleMesg currentSale = mySaleInFlight;
                if (myConfig.PortConfig is SerialPortConfig)
                {
                    //We wait 3 seconds and set mySaleInFlight to null
                    //Thread clearSaleThread = new Thread(new ClearSaleInFlightThread(Thread.CurrentThread, 3000));
                    //clearSaleThread.Start();

                    mySaleInFlight = null;
                    //Thread.Sleep(3000);
                }
                if (currentSale == null)
                {
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] currentSale is NULL!");
                }
                if (!ourDiagnosticMessagesOnly && currentSale != null)
                {
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Ack message " + ackMsg.ToString());
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " received Ack message " + ackMsg.ToString(), System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());

                    LinkDown = false;
                    myState.SaleSent = currentSale; // update the last message successfully sent to the
                                                    // the serial port.
                    response = PmsAckPostedCheck.handleMessage("" + ackMsg.CheckId);

                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tcurrentSale.getSaleNumber: " + currentSale.SaleNumber);
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tmySaleCounter: " + mySaleCounter);
                    if (currentSale.SaleNumber > mySaleCounter)
                    {
                        mySaleCounter = currentSale.SaleNumber;
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tmySaleCounter is set to saleNumber");
                    }
                    else if (currentSale.SaleNumber == mySaleCounter)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] getSaleNumber is equal to mySaleCounter!");
                    }
                    else if (currentSale.SaleNumber < mySaleCounter)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] getSaleNumber is less than mySaleCounter!");
                    }
                    /* This ThreadSleep is only needed in the Serial Adapter */
                    //commented for now RD 01/24/2023
                    if (myConfig.PortConfig is SerialPortConfig)
                    {
                        //We wait 3 seconds and set mySaleInFlight to null
                        //Thread clearSaleThread = new Thread(new ClearSaleInFlightThread(Thread.CurrentThread, 3000));
                        //clearSaleThread.Start();

                        mySaleInFlight = null;
                        Thread.Sleep(3000);
                    }
                    else
                    {
                        mySaleInFlight = null; //else, TCP is fast enough, no need to sleep
                                               //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] mySaleInFlight is set to null");
                    }
                }
                //if (response != null)
                //{
                //	this.webPut((PmsMesg)response);
                //}
                return true;
            }

            if (msg is OnQPmsPstAnsMsg)
            {
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing PmsAckPostedCheck.");
                OnQPmsPstAnsMsg ackMsg = (OnQPmsPstAnsMsg)msg;
                ////LOGGER.debug("mySaleInFlight: " + mySaleInFlight);
                McsPmsSaleMesg currentSale = mySaleInFlight;
                if (currentSale == null)
                {
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] currentSale is NULL!");
                }
                if (!ourDiagnosticMessagesOnly && currentSale != null)
                {
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Ack message " + ackMsg.ToString());

                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " received Ack message " + ackMsg.ToString(), System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());

                    LinkDown = false;
                    myState.SaleSent = currentSale; // update the last message successfully sent to the
                                                    // the serial port.
                    response = OnQPmsPstAnsMsg.handleMessage("" + ackMsg.CheckNumber);

                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tcurrentSale.getSaleNumber: " + currentSale.SaleNumber);
                    //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tmySaleCounter: " + mySaleCounter);
                    if (currentSale.SaleNumber > mySaleCounter)
                    {
                        mySaleCounter = currentSale.SaleNumber;
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] \tmySaleCounter is set to saleNumber");
                    }
                    else if (currentSale.SaleNumber == mySaleCounter)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] getSaleNumber is equal to mySaleCounter!");
                    }
                    else if (currentSale.SaleNumber < mySaleCounter)
                    {
                        //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] getSaleNumber is less than mySaleCounter!");
                    }
                    /* This ThreadSleep is only needed in the Serial Adapter */
                    //commented for now RD 01/24/2023
                    if (myConfig.PortConfig is SerialPortConfig)
                    {
                        //We wait 3 seconds and set mySaleInFlight to null
                        //Thread clearSaleThread = new Thread(new ClearSaleInFlightThread(Thread.CurrentThread, 3000));
                        //clearSaleThread.Start();
                    }
                    else
                    {
                        mySaleInFlight = null; //else, TCP is fast enough, no need to sleep
                                               //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] mySaleInFlight is set to null");
                    }
                }
                //if (response != null)
                //{
                //	this.webPut((PmsMesg)response);
                //}
                return true;
            }

            if (msg is OnQPmsCheckInMesg)
            {
                OnQPmsCheckInMesg msg11 = (OnQPmsCheckInMesg)msg;
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing McsPmsCheckInMesg.");
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Pms Check In message " + msg9.ToString());

                if (!ourDiagnosticMessagesOnly)
                {
                    response = OnQPmsCheckInMesg.handleMessage(msg11, mybytesstring);

                }
                return true;
            }

            if (msg is OnQPmsCheckOutMesg)
            {
                OnQPmsCheckOutMesg msg12 = (OnQPmsCheckOutMesg)msg;
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing McsPmsCheckInMesg.");
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Pms Check In message " + msg9.ToString());

                if (!ourDiagnosticMessagesOnly)
                {
                    response = OnQPmsCheckOutMesg.handleMessage(msg12, mybytesstring);

                }
                return true;
            }

            if (msg is OnQPmsRoomMoveMesg)
            {
                OnQPmsRoomMoveMesg msg13 = (OnQPmsRoomMoveMesg)msg;
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] PMSCommQueue processing McsPmsCheckInMesg.");
                //LOGGER.debug("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] received Pms Check In message " + msg9.ToString());

                if (!ourDiagnosticMessagesOnly)
                {
                    response = OnQPmsRoomMoveMesg.handleMessage(msg13, mybytesstring);

                }
                return true;
            }

            if (msg is OnQPmsDataSwapEnd)
            {
                InnerState = RUNNING;
            }
            if (msg is OnQPmsDataSwapRequest)
            {
                InnerState = UPDATING;
            }

            //if (msg is OnQPmsLinkStart)
            //{
            //             Helper.WriteToFile(DateTime.Now.ToLocalTime() + " received Link Start message. Initiating transmission of Link Description and Link Record messages" + msg.ToString(), System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());
            //	myOutgoingMessageToPMS_Queue = new();
            //	Device.saleCollectionFrPms.Clear();
            //             mySaleInFlight = null;
            //	DateTime dt = DateTime.Now;
            //	mySerialLink.sendMessage(new OnQPmsLinkDescription(dt.Date.ToString("yyMMdd"), dt.TimeOfDay.ToString("hhmmss")));
            //	mySerialLink.sendMessage(new OnQPmsLinkRecord("GI"));
            //             mySerialLink.sendMessage(new OnQPmsLinkRecord("GC"));
            //             mySerialLink.sendMessage(new OnQPmsLinkRecord("GO"));
            //	mySerialLink.sendMessage(new OnQPmsLinkAlive(dt.Date.ToString("yyMMdd"), dt.TimeOfDay.ToString("hhmmss")));
            //	processRestart();


            //         }

            //LOGGER.warn("[PMSDEBUG - PROCESSRECEIVEDMESSAGE] Unexpected message type: " + msg);
            return true;
        }

        /// <summary>
        /// If Link is down, starts the timeout interval.
        /// </summary>
        /// <param name="newValue">
        ///            true if Link is down. </param>
        public static bool LinkDown
        {
            set
            {
                if (myLinkDown == value)
                {
                    return;
                }
                myLinkDown = value;
                if (myLinkDown)
                {
                    //LOGGER.debug("[PMSDEBUG - SETLINKDOWN] Link down.");
                    myLinkDownTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myConfig.LinkDownTime;
                }
            }
            get
            {
                return myLinkDown;
            }
        }


        public virtual PmsConfig getConfig()
        {
            if (myConfig == null)
            {
                myConfig = new PmsConfig();
            }
            return myConfig;
        }

        public virtual void setConfig(MinibarConfig conf)
        {
            if (conf == null)
            {
                return;
            }
            if (myState.State != PmsStatus_Fields.PMS_SHUTDOWN)
            {
                shutdown();
            }
            myConfig = (PmsConfig)conf;

            myDataTrnsmType = myConfig.DataTrnsmType;
            //LOGGER.error("[PMSDEBUG - SETCONFIG] Adapter Type: " + myConfig.PortConfig.GetType().ToString());
            //if (myConfig.PortConfig is SerialPortConfig) // commented serialport config need to check if this is ok so that this code can be removed -- RD 3/3/23
            if (myDataTrnsmType == "SER")
            {
                //LOGGER.error("[PMSDEBUG - SETCONFIG] Using Serial Adapter.");
                mySerialLink = new SerialPmsAdapter(this);
            }
            else
            {
                //LOGGER.error("[PMSDEBUG - SETCONFIG] Using TCP/IP Adapter.");
                mySerialLink = new TcpIpAdapter(this);
                mySerialLink.setConfig(myConfig);
                //PmsCommQueue pmscomeq = this;
                //mySerialLink.PmsComQue = this;
                //mySerialLink = new TcpIpAdapter(this);
                //mySerialLink.PmsComQue = pmscomeq;
            }
            mySerialLink.Mode = myConfig.getProtocol();
            //myWebLink = new PmsWebAdapter(this);
            ////LOGGER.debug("[PMSDEBUG - SETCONFIG] Launching PMS web adapter...");
            ////myWebLink.launch(); Commented for now RD 01/13/2022
            //myAutoClassic = !myConfig.getProtocol().Equals(Protocol.MCS);
            if (mySerialLink.Mode == Protocol.HDX || mySerialLink.Mode == Protocol.FDX)
            {
                myAutoClassic = true;
            }

            myNoUpdateTimeout = myConfig.NoRestartMsgAtUpdate;
            PmsMesg.RoomIDSize = myAutoClassic ? myConfig.RoomIDSize : 8; // Fix 8 in case of MCS protocol

        }

        /// <summary>
        /// Shuts down the communication. In SHUTDOWN state the serial port is
        /// released.
        /// 
        /// </summary>

        public override void shutdown()
        {
            lock (this)
            {
                //LOGGER.debug("[PMSDEBUG - SHUTDOWN] Shut down requested.");
                if (myInnerState == SHUTDOWN)
                {
                    //LOGGER.debug("[PMSDEBUG - SHUTDOWN] shutdown() ignored. Already shut down.");
                    return;
                }
                //myWebLink.PollForFirstMessage = false;
                //myWebLink.SendMessagesWhileUpdating = false;
                //myWebLink.PollForWebMessages = false;
                //Console.WriteLine("PMSDEBUG - shutdown() - switch to SHUTDOWN");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - shutdown() - switch to SHUTDOWN", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                InnerState = SHUTDOWN;
                mySerialLink.stop();
                mySerialLink.closePort();
                killed = true;
                //LOGGER.debug("[PMSDEBUG - SHUTDOWN] Shut down.");
                //Hotel hotel = Hotel.Hotel;
                //hotel.StaticPmsIsOffline = new bool?(true);
                //hotel.update();
            }
        }

        // Startable Interface
        /// <summary>
        /// Opens serial port, and starts the communicating to PMS. Calls restart()
        /// function. </summary>
        /// <exception cref="PortOpenException">
        ///  </exception>

        //ORIGINAL LINE: public synchronized void startNow() throws FlexiBarStub4.flexibar.exceptions.PortOpenException
        public virtual void startNow()
        {
            lock (this)
            {
                //LOGGER.debug("[PMSDEBUG - STARTNOW] Start requested.");
                if (myInnerState != SHUTDOWN)
                {
                    //LOGGER.debug("[PMSDEBUG - STARTNOW] startNow() ignored. Current state is: " + myState.StateName);
                    return;
                }
                killed = false;
                //myWebLink.PollForFirstMessage = true;
                //myWebLink.SendMessagesWhileUpdating = false;
                //myWebLink.PollForWebMessages = false;
                //Console.WriteLine("PMSDEBUG - startNow() - switch to OFFLINE");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - startNow() - switch to OFFLINE", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                InnerState = OFFLINE;

                mySerialLink.setConfig(myConfig);
                if (myDataTrnsmType != "SER")
                {
                    //mySerialLink.setConfig(myConfig);
                    mySerialLink.openPort();
                }
                //mySerialLink.setConfig(myConfig);
                //Commented for now 01/13/2022
                restart();
                //Included for now 01/13/2022
                //InnerState = INITIALIZING;
                //LOGGER.debug("[PMSDEBUG - STARTNOW] Started.");
            }
        }

        public virtual int RoomIDSize
        {
            get
            {
                if (myAutoClassic)
                {
                    return PmsMesg.RoomIDSize;
                }
                else
                {
                    return 8;
                }
            }
        }

        public virtual PmsStatus Status
        {
            get
            {
                return myState;
            }
        }

        public static int LoopsPerQuery
        {
            get
            {
                return ourLoopsPerQuery;
            }
        }

        /// <summary>
        /// If PmsImpl.isOffline() switches to OFFLINE state. Else restart the
        /// communication. Starts the worker thread, and sends Restart message to
        /// PMS.
        /// 
        /// </summary>
        public static void restart()
        {
            // KRTK - 02/06/2023 - we need to clear Out going queue when restart is requested

            myOutgoingMessageToPMS_Queue = new();
            //lock (this)
            //{
            //LOGGER.debug("[PMSDEBUG - RESTART] Restart requested.");
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - RESTART] Restart requested.", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
            if (mySerialLink.isOffline)
            {
                if (myInnerState == SHUTDOWN)
                {
                    //LOGGER.debug("[PMSDEBUG - RESTART] restart() ignored. Cannot go to OFFLINE. Current state is: " + myState.StateName);
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - RESTART] restart() ignored. Cannot go to OFFLINE. Current state is: " + myState.StateName, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    return;
                }
                killed = true;
                //myWebLink.PollForFirstMessage = true;
                //myWebLink.SendMessagesWhileUpdating = false;
                //myWebLink.PollForWebMessages = false;
                //Console.WriteLine("PMSDEBUG - restart()  - switch to OFFLINE");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - restart()  - switch to OFFLINE", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                myInnerState = OFFLINE;
                mySerialLink.stop();
                //LOGGER.debug("[PMSDEBUG - RESTART] Went offline.");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - RESTART] Went offline.", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());

            }
            else
            { // !myPmsActions.isOffline()
                if ((myInnerState == SHUTDOWN) || myPaused)
                {
                    //LOGGER.debug("[PMSDEBUG - RESTART] restart() ignored. Cannot go to ONLINE. Current state is: " + myState.StateName);
                    Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - RESTART] restart() ignored. Cannot go to ONLINE. Current state is: " + myState.StateName, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                    return;
                }
                //myWebLink.PollForFirstMessage = true;
                //myWebLink.SendMessagesWhileUpdating = false;
                //myWebLink.PollForWebMessages = false;
                killed = false;
                //Console.WriteLine("PMSDEBUG - restart() - switch to INITIALIZING");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - restart() - switch to INITIALIZING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                //if (myRunningThread == null)
                //{ // if the thread is dead, then create a new one
                //	//myRunningThread.Name = "McsPmsComm";
                // //                  myRunningThread = new Thread(this, "McsPmsComm");
                //}
                //commented for now RD 02/19/2023
                //Start
                //if (!myRunningThread.IsAlive)
                //{ // if the thread is not running, then start it
                //	myRunningThread.Start();
                //}
                ////myRunningOutgoingMessageThread.Name = "PMSOutgoingMessageThread";                    
                //myRunningOutgoingMessageThread.Start();
                //Finish
                myInnerState = INITIALIZING;
                //if ((myInnerState == INITIALIZING))// && ((System.currentTimeMillis() > myRestartTimeout)))
                //{
                //    //LOGGER.debug("[PMSDEBUG - RUN] Attempting to Process Restart... InnerState: " + myInnerState + " Are we past the RestartTimeout? : " + (System.currentTimeMillis() > myRestartTimeout));
                //    Helper.WriteToFile(DateTime.Now.ToLocalTime() + " [PMSDEBUG - RUN] Attempting to Process Restart... InnerState: " + myInnerState + " Are we past the RestartTimeout ? : " + (DateTimeHelper.CurrentUnixTimeMillis() > myRestartTimeout), System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                //    if (processRestart())
                //    {
                //        //LOGGER.debug("[PMSDEBUG - RUN] Process Restart cleared.");
                //        Helper.WriteToFile(DateTime.Now.ToLocalTime() + " [PMSDEBUG - RUN] Process Restart cleared.", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                //         myChanged = true;
                //        //continue;
                //    }
                //}

                //LOGGER.debug("[PMSDEBUG - RESTART] Restarted.");
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " [PMSDEBUG - RESTART] Restarted.", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
            }
            //}
        }

        /// <param name="paused">
        ///             never. </param>
        /// <seealso cref= #suspendOperation() if true, and </seealso>
        /// <seealso cref= #resumeOperation() if false. </seealso>
        public virtual bool Paused
        {
            set
            {
                lock (this)
                {
                    if (value)
                    {
                        suspendOperation();
                    }
                    else
                    {
                        resumeOperation();
                    }
                }
            }
        }

        // Suspendable Interface
        public virtual int MaxTimeoutValue
        {
            get
            {
                return SUSPEND_TIMEOUT;
            }
        }

        public virtual void resumeOperation()
        {
            lock (this)
            {
                //LOGGER.debug("[PMSDEBUG - RESUMEOPERATION] Resuming.");
                myPaused = false;
                //Console.WriteLine("PMSDEBUG - resumeOperation() - switch to " + myInnerState);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - resumeOperation() - switch to " + myInnerState, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                InnerState = myInnerState;
                if (myInnerState > OFFLINE)
                {
                    myRunningThread.Name = "McsPmsComm";
                    //myRunningThread = new Thread(this, "McsPmsComm");
                    myRunningThread.Start();
                }
                //LOGGER.debug("[PMSDEBUG - RESUMEOPERATION] Resumed.");
            }
        }

        public virtual void suspendOperation()
        {
            lock (this)
            {
                //LOGGER.debug("[PMSDEBUG - SUSPENDOPERATION] Suspending.");
                myPaused = true;
                //Console.WriteLine("PMSDEBUG - suspendOperation() - switch to " + myInnerState);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - suspendOperation() - switch to " + myInnerState, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                InnerState = myInnerState;
                //LOGGER.debug("[PMSDEBUG - SUSPENDOPERATION] Suspended.");
            }
        }

        // Runnable Interface
        /// Runs the worker thread (<seealso cref= myRunningThread). Handles state change
        /// requests, messages from PMS, messages to PMS, and waits when nothing to
        /// do.

        static async Task AsyncPrcRestart()
        {
            if ((myInnerState == INITIALIZING) && ((DateTimeHelper.CurrentUnixTimeMillis() > myRestartTimeout)))
            {
                //LOGGER.debug("[PMSDEBUG - RUN] Attempting to Process Restart... InnerState: " + myInnerState + " Are we past the RestartTimeout? : " + (DateTimeHelper.CurrentUnixTimeMillis() > myRestartTimeout));
                while (true)
                {
                    try
                    {

                        if (processRestart())
                        {
                            //LOGGER.debug("[PMSDEBUG - RUN] Process Restart cleared.");
                            myChanged = true;
                            continue;
                        }
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.ToString());
                        Console.Write(e.StackTrace);
                        //LOGGER.error("[PMSDEBUG - RUN] Exception in main PMSCommQueue run thread ... calling processRestart()!");
                        //LOGGER.debug("[PMSDEBUG - RUN] Setting Hotel staticPmsIsOffline to TRUE");
                        //Hotel hotel = Hotel.Hotel;
                        //hotel.StaticPmsIsOffline = new bool?(true);
                        //hotel.update();
                        //CommQueueManager.Instance.restartPMS();
                    }
                }
            }
        }
        static void AsyncRun()
        {
            //if (Thread.CurrentThread != myRunningThread)
            //{
            //	return;
            //}
            ////LOGGER.debug("[PMSDEBUG - RUN] Thread started.");
            Task.Factory.StartNew(() =>
            {
                try
                {
                    while (true)
                    {
                        //myInnerState = RUNNING;
                        // Yield  causes thread to stop/ pause to be revieved later 01 / 27 / 2023 -
                        //Thread.Yield();
                        //				//LOGGER.debug("[PMSDEBUG - RUN] PmsCommQueue :: run() - current innerState = " +myInnerState+":"+getMyInnerState());
                        if (!myChanged)
                        {
                            // check if hotel parameter has changed. At this point there no
                            // sales to send, so no sales will lost when switching to send
                            // checks.
                            long waitTime = 0;
                            if (myLinkDown)
                            {
                                waitTime = myLinkDownTimeout;
                            }
                            else
                            {
                                if (myInnerState == INITIALIZING)
                                {
                                    waitTime = myRestartTimeout;
                                }
                                if (myInnerState == UPDATING)
                                {
                                    waitTime = myUpdateTimeout;
                                }
                            }
                            if (waitTime != 0)
                            {
                                waitTime = waitTime - DateTimeHelper.CurrentUnixTimeMillis();
                                if (waitTime < 0)
                                {
                                    waitTime = 1000;
                                }
                            }

                            if (myChanged)
                            { // this can be changed between the 2 synchronized block. So check it again.
                                continue;
                            }
                        }

                        myChanged = false;
                        // KRTK - 22/05/2023 - below code is commented for now
                        //if (myInnerState <= OFFLINE || myPaused)// || Thread.CurrentThread != myRunningThread)
                        //{
                        //	//LOGGER.debug("[PMSDEBUG - RUN] Thread stopped.");
                        //	return;
                        //}
                        if (myLinkDown && (DateTimeHelper.CurrentUnixTimeMillis() > myLinkDownTimeout))
                        {
                            //myWebLink.PollForFirstMessage = true;
                            //myWebLink.SendMessagesWhileUpdating = false;
                            //myWebLink.PollForWebMessages = false;
                            //Console.WriteLine("PMSDEBUG - run() - switch to INITIALIZING");
                            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - run() - switch to INITIALIZING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                            InnerState = INITIALIZING;
                            myLinkDownTimeout = DateTimeHelper.CurrentUnixTimeMillis() + myConfig.LinkDownTime;

                            // KRTK - 12/06/2023 - we need to clear Out going queue and dictionary when restart is triggered
                            myOutgoingMessageToPMS_Queue = new();
                            Device.saleCollectionFrPms.Clear();
                            mySaleInFlight = null;

                            //LOGGER.debug("[PMSDEBUG - RUN] myLinkDown : " + myLinkDown + " myLinkDownTimeout: " + myLinkDownTimeout + " Setting InnerState to INITIALIZING");
                            //						//LOGGER.debug("[PMSDEBUG - RUN] Clearing WebMessageQueue due to LinkDown...");
                            //PmsMesg.myOutgoingMessageToPMS_Queue = new BlockingCollection<PmsMesg>();
                            //myOutgoingMessageToPMS_Queue = new BlockingCollection<PmsMesg>();
                            //LOGGER.debug("[PMSDEBUG - RUN] WebMessageQueue cleared.");
                            continue;
                        }
                        if ((myInnerState == UPDATING) && (DateTimeHelper.CurrentUnixTimeMillis() > myUpdateTimeout))
                        {
                            //LOGGER.debug("Update timed out.");
                            if (myNoUpdateTimeout)
                            {
                                //Console.WriteLine("PMSDEBUG - run() - switch to RUNNING");
                                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - run() - switch to RUNNING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                                InnerState = RUNNING;
                                //Hotel hotel = Hotel.Hotel;
                                //hotel.StaticPmsIsOffline = new bool?(false); //if we are in a running state, we should set this in the hotel
                                //hotel.LastPmsAdapterTimeStamp = DateTime.Now;
                                //Hotel.StaticLastPmsAdapterTimeStamp = DateTime.Now; //todo dev cya - difference of the two? determine in the future
                                ////hotel.update();
                                //myWebLink.SendMessagesWhileUpdating = false;
                                //myWebLink.PollForWebMessages = true;
                                //myWebLink.PollForFirstMessage = false; // only takes effect when
                                // setPollForFirstMessage is set to true, which should happen when we receive
                                // PmsWebFirstMessageResponse from the web application.
                            }
                            else
                            {
                                //	myWebLink.PollForFirstMessage = true;
                                //	myWebLink.SendMessagesWhileUpdating = false;
                                //	myWebLink.PollForWebMessages = false;
                                //Console.WriteLine("PMSDEBUG - run() - switch to INITIALIZING");
                                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " PMSDEBUG - run() - switch to INITIALIZING", System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                                InnerState = INITIALIZING;
                            }
                            continue;
                        }


                        //if (processReceivedMessage())
                        //{
                        //	//LOGGER.debug("[PMSDEBUG - RUN] Processed Received Message finished.");
                        //	myChanged = true;
                        //	continue;
                        //}
                        // old condtitional
                        //if (myInnerState == INITIALIZING)
                        // Must have a sanity check
                        // Do not call restart unless we have outlasted out restartTimeout, otherwise
                        // we will call it everytime
                        // Also, the check that if initRestartFlag is true we send the processRestart messge down the pipe
                        if ((myInnerState == INITIALIZING) && ((DateTimeHelper.CurrentUnixTimeMillis() > myRestartTimeout)))
                        {
                            //LOGGER.debug("[PMSDEBUG - RUN] Attempting to Process Restart... InnerState: " + myInnerState + " Are we past the RestartTimeout? : " + (DateTimeHelper.CurrentUnixTimeMillis() > myRestartTimeout));

                            // KRTK - 12/07/2023 - commented process restart
                            if (true)//processRestart())
                            {
                                //LOGGER.debug("[PMSDEBUG - RUN] Process Restart cleared.");
                                myChanged = true;

                                // KRTK - 12/07/2023 - below two lines are added
                                InnerState = UPDATING;
                                InnerState = RUNNING;
                                continue;

                            }
                        }
                        //Thread.Yield();
                        Thread.Sleep(100);
                        //Thread.Yield();

                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                    Console.Write(e.StackTrace);
                    //LOGGER.error("[PMSDEBUG - RUN] Exception in main PMSCommQueue run thread ... calling processRestart()!");
                    //LOGGER.debug("[PMSDEBUG - RUN] Setting Hotel staticPmsIsOffline to TRUE");
                    //Hotel hotel = Hotel.Hotel;
                    //hotel.StaticPmsIsOffline = new bool?(true);
                    //hotel.update();
                    //CommQueueManager.Instance.restartPMS();
                }
            }, TaskCreationOptions.None);

        }

        public static bool StripLeadingZeroes
        {
            get
            {
                return ourStripLeadingZeroes;
            }
        }
        public override void start(string[] args)
        {
            //LOGGER.error("[PMSDEBUG - PMSCOMMQUEUE - GETSTRIPLEADINGZEROES] Launching PMS adapter");


            try
            {
                this.startNow();
            }
            catch (Exception e)
            {
                LinkDown = true;
                //LOGGER.error("[PMSDEBUG - PMSCOMMQUEUE - GETSTRIPLEADINGZEROES] Exception while opening connection " + e);
                Console.WriteLine(e.ToString());
                Console.Write(e.StackTrace);
            }


        }

        // Runnable Interface
        /// Runs the worker thread (<seealso cref= myRunningThread).  messages to the PMS, and waits when nothing to
        /// do.
        /// </seealso>

        // KRTK - 02/06/2023
        /// <summary>
        /// Updates failed save status in database and remove it from the concurrent dictionary
        /// </summary>
        public static void handleFailedSale(PmsMesg msg)
        {
            SaleOps slo = new(Helper.getConfig());
            PMSDBConnector pmsdbcon = new();
            Sale sl = new();
            try
            {
                if (msg is McsPmsSaleMesg)
                {
                    McsPmsSaleMesg saleMsg = (McsPmsSaleMesg)msg;

                    sl.SaleId = saleMsg.SaleNumber;
                    sl.Sale_PmsStatus = 2;
                    pmsdbcon.Updtonsndgsldt(sl);
                }
                else if (msg is PmsSaleMesg)
                {
                    PmsSaleMesg saleMsg = (PmsSaleMesg)msg;

                    sl.SaleId = saleMsg.SaleNumber;
                    sl.Sale_PmsStatus = 2;
                    pmsdbcon.Updtonsndgsldt(sl);
                }
                else if (msg is OnQPmsPstSmpMsg)
                {
                    OnQPmsPstSmpMsg saleMsg = (OnQPmsPstSmpMsg)msg;

                    sl.SaleId = Convert.ToInt32(saleMsg.CheckNumber);
                    sl.Sale_PmsStatus = 2;
                    pmsdbcon.Updtonsndgsldt(sl);
                }

                Constants.PMSLogger.Error(": [PMSDEBUG] PmsCommQueue - Updated failed sale status, Sale ID = " + sl.SaleId);

                if (Device.saleCollectionFrPms.TryRemove(sl.SaleId, out Sale value))
                    Constants.PMSLogger.Error(": [PMSDEBUG] PmsCommQueue - Sale ID = " + sl.SaleId + " removed from concurrent dictionary successfully");
                else
                    Constants.PMSLogger.Error(": [PMSDEBUG] PmsCommQueue - Sale ID = " + sl.SaleId + " couldn't be removed from concurrent dictionary");
            }
            catch (Exception ex)
            {
                Constants.PMSLogger.Error(": [PMSDEBUG] PmsCommQueue - Failed to update sale status");
            }

        }
    }

    public class ClearSaleInFlightThread : BaseThread
    {
        private readonly PmsCommQueue outerInstance;

        internal Thread myParent;
        internal int myDelay;
        public ClearSaleInFlightThread(Thread pParent, int pDelay)
        {
            this.outerInstance = outerInstance;
            this.myParent = pParent;
            this.myDelay = pDelay;
        }
        public override void run()
        {
            try
            {
                Thread.Sleep(myDelay);
            }
            catch (Exception ex)
            {
            }
            outerInstance.SaleInFlight = null;
        }
    }

}