

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// Serial adapter receives this message in response to PmsWebFirstMessageQuery, which
    /// is sent to the web application on startup.
    /// This message returns the initial value of the sale counter, so we don't have to re-send
    /// all the sales ever made by the web application. Instead, we will ask for the first sale 
    /// whose number is greater than that stored in the sale counter. 
    /// </summary>

    public class PmsWebFirstMessageResponse : PmsMesg, PmsWebMesg
	{

		//private static Logger LOGGER = Logger.getLogger(typeof(PmsWebFirstMessageResponse));

		internal long myInitialSaleCounter;
		internal long myInitialVoidCounter;

		public PmsWebFirstMessageResponse()
		{
		}
            public PmsWebFirstMessageResponse(long pSaleCounter, long pVoidCounter)
		{
			myInitialSaleCounter = pSaleCounter;
			myInitialVoidCounter = pVoidCounter;
		}

		public PmsWebFirstMessageResponse(long pSaleCounter)
		{
			myInitialSaleCounter = pSaleCounter;
			myInitialVoidCounter = 0;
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
			return "PmsWebFirstMessageResponse: " + "myInitialSaleCounter = " + myInitialSaleCounter + "myInitialVoidCounter = " + myInitialVoidCounter;
		}

		/// <returns> long value of initial sale counter.  </returns>
		public virtual long InitialSaleCounter
		{
			get
			{
				return myInitialSaleCounter;
			}
		}

		/// <returns> long value of initial void counter.  </returns>
		public virtual long InitialVoidCounter
		{
			get
			{
				return myInitialVoidCounter;
			}
		}

		// Encodes the class in a format suitable for use with HTTP.

	}

}