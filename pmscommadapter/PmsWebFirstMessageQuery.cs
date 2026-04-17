using System;
using System.Diagnostics.Metrics;


namespace FlexiBarStub4.flexibar.pmscommadapter
{

    /// RD - 9/9/2022 -  
    /// <summary>
    /// Serial adapter sends this initial message to the web application on startup.
    /// It is used to get the initial value of the sale counter and the void counter, so we don't have to re-send
    /// all the sales and voids ever made by the web application. Instead, we will ask for the first sale 
    /// whose number is greater than that stored in the sale counter, and the first void whose number is greater than
    /// that stored in the void counter. 
    /// We also use this message to pass on PMS chatter to the web application, since
    /// this is one of two messages sent by the adapter to the web application on a
    /// regular basis.     
    /// </summary>

    public class PmsWebFirstMessageQuery : PmsMesg, PmsWebMesg
	{
		//private static Logger ourLogger = Logger.getLogger(typeof(PmsWebFirstMessageQuery));
		private string rawMessage = "";
		private bool myIsOffline = false;

		internal PmsWebFirstMessageQuery()
		{
		}

		internal PmsWebFirstMessageQuery(string pRawMessage, bool pIsOffline)
		{
			rawMessage = pRawMessage;
			myIsOffline = pIsOffline;
		}

		/// 
		/// <summary>
		/// Placeholder method to fulfill requirements of extending abstract class PmsMesg. 
		/// </summary>

		public override int encode(sbyte[] buffer)
		{
			return 0;
		}
		public override string ToString()
		{
			return "PmsWebFirstMessageQuery: " + "rawMessage=" + rawMessage + " isOffline=" + (new bool?(myIsOffline)).ToString();
		}

		// Encodes the class in a format suitable for use with HTTP. 

		private static string lastOfflineStatusString = ""; //an instance var to reduce the times we have to hit getHotel/write

		public static PmsMesg handleMessage(bool restartPending, string rawMessage, string isOfflineString)
		{
            //Commented by RD 10/09/2022 to be revived later
            //if (string.ReferenceEquals(isOfflineString, null))
            //{
            //	isOfflineString = "true";
            //}
            ////this logic added because the database was constantly being hit with this update
            //if (!lastOfflineStatusString.Equals(isOfflineString))
            //{
            //	lastOfflineStatusString = isOfflineString;
            //	Hotel hotel = Hotel.Hotel;
            //	hotel.StaticPmsIsOffline = new bool?(isOfflineString);
            //	hotel.update();
            //}
            //long? storedMessageCount = RawPmsMessage.returnCount();
            //if (!string.ReferenceEquals(rawMessage, null) && !(rawMessage.Equals("")))
            //{
            //	if (storedMessageCount > RawPmsMessage.maxQueueSize())
            //	{
            //		RawPmsMessage.deleteAllObjects();
            //	}
            //	RawPmsMessage newRawMsg = null;
            //	newRawMsg = new RawPmsMessage(rawMessage);
            //	try
            //	{
            //		newRawMsg.save();
            //	}
            //	catch (org.hibernate.exception.DataException e)
            //	{
            //		ourLogger.error("Data Exception while storing raw PMS message: " + rawMessage + ": Exception " + e);
            //	}
            //	ourLogger.debug("PMS raw : " + rawMessage);
            //}
            //// if a restart is pending, respond with a restart message. 
            //if (restartPending)
            //{
            //	restartPending = false;
            //	McsPmsRestartMesg restartMsg = new McsPmsRestartMesg();

            //	return restartMsg;

            //}

            //// if a restart is NOT pending, return the transaction counter. 
            //// Get the current transaction counter for both sales and voids.
            //HotelPostedTransactionCounter aCounter = HotelPostedTransactionCounter.Instance;
            //PmsWebFirstMessageResponse responseMsg = new PmsWebFirstMessageResponse(Counter.PostedTransactionCounter, aCounter.PostedVoidTransactionCounter);
            PmsWebFirstMessageResponse responseMsg = new PmsWebFirstMessageResponse();
            return responseMsg;
		}

		public virtual string RawMessage
		{
			get
			{
				return rawMessage;
			}
			set
			{
				rawMessage = value;
			}
		}


		public virtual bool IsOffline
		{
			get
			{
				return myIsOffline;
			}
			set
			{
				myIsOffline = value;
			}
		}

	}
}