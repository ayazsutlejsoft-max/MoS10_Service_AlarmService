using FlexiBarStub4.flexibar.pmscommadapter.pmsmonitor;
using System;
using System.Threading;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
	

    /// RD - 9/9/2022 -  
    /// <summary>
    /// Low level adapter which continually sends a 'do you have messages for me'? Messages 
    /// to the PmsServlet in the web application.  If the PmsServlet responds 'yes, and here they are',
    /// we will add the messages to the higher-level PmsCommQueue's queue for web messages, then notify it
    /// that data is ready for processing.      /// 
    /// </summary>

    public class PmsWebAdapter //: ThreadStart
	{

		//private static Logger ourLogger = Logger.getLogger("FlexiBarStub4.flexibar.pmscommadapter.PmsWebAdapter"); // Apache reporting mechanism.

		protected internal PmsCommQueue myCommQueue; // the main adapter class which processes messages from the
												// communications port and the web interface. 

		private Thread myRunningThread; // the thread that will run this operation.

		private volatile bool myPollForFirstMessage = false; // set to TRUE if the main class wants the
																// initial sale counter, otherwise we either
																// pll for web messages if myPollForWebMessages
																// is set to true, send update keep-alives, 
																//or loop the thread and do nothing.
																// myPollForFirstMessage, and myPollForWebMessages 
																// are mutually exclusive -- if one is true the other
																// must be false. 

		private volatile bool mySendMessagesWhileUpdating = false; // set to TRUE if the main class is updating and we need to
																// keep the web app monitor apprised of events while updating, otherwise we either
																// pll for web messages if myPollForWebMessages
																// is set to true
																//or loop the thread and do nothing.
																// myPollForFirstMessage, mySendMessagesWhileUpdating,and myPollForWebMessages 
																// are mutually exclusive -- if one is true the others
																// must be false.

		private volatile bool myPollForWebMessages = false; // set to TRUE if
													 // the main class wants standard messages
													 // messages, otherwise we either poll for the initial
													 // message (if myPollForFirstMessage is true), send update
													 // messages, or 
													 // we simply loop through the thread 
													 // and do nothing. 
													 // myPollForFirstMessage, mySendMessagesWhileUpdating and myPollForWebMessages 
													 // are mutually exclusive -- if one is true the others
													 // must be false.

		private int loopCount = 0;

		private int sleepTime50 = 50;

		// Setter called by main class to enable or disable polling for first message. 									
		public virtual bool PollForFirstMessage
		{
			set
			{
				myPollForFirstMessage = value;
			}
			get
			{
				return myPollForFirstMessage;
			}
		}


		// Setter called by main class to enable or disable update monitoring.
		public virtual bool SendMessagesWhileUpdating
		{
			set
			{
				mySendMessagesWhileUpdating = value;
			}
			get
			{
				return mySendMessagesWhileUpdating;
			}
		}


		// Setter called by main class to enable or disable polling.
		public virtual bool PollForWebMessages
		{
			set
			{
				myPollForWebMessages = value;
			}
		}
		/// <param name="commQueue">
		///            Where to put received messages.
		///  </param>
		protected internal PmsWebAdapter(PmsCommQueue commQueue)
		{
			myCommQueue = commQueue;
		}
        protected internal PmsWebAdapter()
        {
        }

        /// <summary>
        /// Required by Runnable to kick off a thread. 
        /// 
        /// </summary>
        public virtual void run()
		{
			int testCount = 0;
			int testSaleCount = 1;
			PmsCommMonitor<PmsCommData> pmscom = new pmsmonitor.PmsCommMonitor<PmsCommData>();

            while (true)
			{
			// query the web interface
			// read the messages from the web interface and collect them all. 
			// give them to the adapter class.
			// notify the adapter that it can now process it's web messages. 
				try
				{
					Thread.Sleep(myCommQueue.getConfig().WebPollingInterval);
				}
				catch (Exception)
				{
					//ourLogger.error("Pms Web Adapter: Thread interrupted");
				}
				string rawMessageToPassOn = "";

				bool isOffline = false;
				if (myCommQueue != null)
				{
					isOffline = PmsCommQueue.LinkDown;
				}

				rawMessageToPassOn = pmscom.popRawMessage();
				if (string.ReferenceEquals(rawMessageToPassOn, null))
				{
					rawMessageToPassOn = "";
				}
				if (myPollForFirstMessage)
				{
					myCommQueue.webPut(PmsWebFirstMessageQuery.handleMessage(false,rawMessageToPassOn,"" + isOffline));
					try
					{
						Thread.Yield();
						Thread.Sleep(2500);
						Thread.Yield();
					}
					catch (Exception ie)
					{
						Console.WriteLine(ie.ToString());
						Console.Write(ie.StackTrace);
					}
				}
				else if (mySendMessagesWhileUpdating)
				{
					myCommQueue.webPut(PmsWebMessageUpdateMonitorQuery.handleMessage(false,rawMessageToPassOn,"" + isOffline));
				}
				else
				{
				if (myPollForWebMessages)
				{
					if (loopCount >= PmsCommQueue.LoopsPerQuery)
					{
							//RD 12/09/2022 commented for now
						//myCommQueue.webPut(PmsWebMessageQuery.handleMessage(Hotel.Hotel,false,rawMessageToPassOn, "" + isOffline,"" + (myCommQueue.SaleCounter + 1),"" + (myCommQueue.VoidCounter + 1)));
						try
						{
							Thread.Yield();
							//Thread.CurrentThread.Sleep(sleepTime50);
                            Thread.Sleep(sleepTime50);
                            Thread.Yield();
						}
						catch (Exception ie)
						{
							string errorString = "run() myPollForWebMessages :: Exception in sleep.";
							//ourLogger.error(errorString);
							Console.WriteLine(ie.ToString());
							Console.Write(ie.StackTrace);
						}
						loopCount = 0;
					}
					else
					{
						//ourLogger.debug("web interface loop without query, loopCount = " + loopCount);
						loopCount++;
					}
				}
				}
			}
				
		}
		/* Called when we're ready to use the class. Creates a thread to run 
		 * this Runnable object, stores it in the appropriate  
		 * instance variable, and starts the thread. 
		 */
		public virtual async void launch()
		{
            Task<PmsWebAdapter> McsPmsWebListener = Task.Run(() => new PmsWebAdapter());
           //myRunningThread = new Thread(this, "McsPmsWebListener");
			await McsPmsWebListener;
		}
	}


}