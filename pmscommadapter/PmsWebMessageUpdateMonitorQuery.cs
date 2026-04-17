using System;


namespace FlexiBarStub4.flexibar.pmscommadapter
{

    /// RD - 9/9/2022 -  
    /// <summary>
    /// PMS adapter sends this message to the web application while the adapter is in update phase but it
    /// has received the sale counter from the web app. This ensures that the PMS monitor on the web application
    /// is kept up-to-date when neither of the other two general message (WebFirstMessageQuery and WebMessageQuery)
    /// are being sent. 
    /// </summary>

    public class PmsWebMessageUpdateMonitorQuery : PmsMesg, PmsWebMesg
	{

		//private static Logger ourLogger = Logger.getLogger(typeof(PmsWebMessageUpdateMonitorQuery));
		private string rawMessage = "";
		private bool myIsOffline = false;

		internal PmsWebMessageUpdateMonitorQuery()
		{
		}

		internal PmsWebMessageUpdateMonitorQuery(string pRawMessage, bool pIsOffline)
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
			return "PmsWebMessageUpdateMonitorQuery: " + "rawMessage=" + rawMessage + " isOffline=" + (new bool?(myIsOffline)).ToString();
		}

		// Encodes the class in a format suitable for use with HTTP. 

		public static PmsMesg handleMessage(bool restartPending, string rawMessage, string isOfflineString)
		{
            //Commented by RD 10/09/2022 to be revived later

            //		if (string.ReferenceEquals(isOfflineString, null))
            //		{
            //			isOfflineString = "true";
            //		}
            //		Hotel hotel = Hotel.Hotel;
            //		hotel.StaticPmsIsOffline = new bool?(isOfflineString);
            //		hotel.update();
            //		long? storedMessageCount = RawPmsMessage.returnCount();
            ////		ourLogger.error ("stored count = " + storedMessageCount + " max size = " + RawPmsMessage.maxQueueSize());
            //		if (!string.ReferenceEquals(rawMessage, null) && !(rawMessage.Equals("")))
            //		{
            //			if (storedMessageCount > RawPmsMessage.maxQueueSize())
            //			{
            //				RawPmsMessage.deleteAllObjects();
            //			}
            //			RawPmsMessage newRawMsg = null;
            //			newRawMsg = new RawPmsMessage(rawMessage);
            //			try
            //			{
            //				newRawMsg.save();
            //			}
            //			catch (org.hibernate.exception.DataException e)
            //			{
            //				ourLogger.error("Data Exception while storing raw PMS message: " + rawMessage + ": Exception " + e);
            //			}
            //			ourLogger.debug("PMS raw : " + rawMessage);
            //		}
            //		// if a restart is pending, respond with a restart message. 
            //		if (restartPending)
            //		{
            //			restartPending = false;
            //			McsPmsRestartMesg restartMsg = new McsPmsRestartMesg();


            //			return restartMsg;
            //		}

            //		// if a restart is NOT pending, return the standard null response. 
            //		// Get the current transaction counter. 
            		PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();


            return nullMsg;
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