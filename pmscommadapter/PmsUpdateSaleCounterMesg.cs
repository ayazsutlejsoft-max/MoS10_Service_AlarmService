using System;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// Web application responds to a PmsWebMessageQuery 
    /// message from the PMS Adapter with this message if 
    /// the sales counter of the PMS adapter needs updating. This typically occurs 
    /// if the next sale in the list is void and we want to skip over it. 
    /// </summary>

    public class PmsUpdateSaleCounterMesg : PmsMesg, PmsWebMesg
	{

		//private static Logger ourLogger = Logger.getLogger(typeof(PmsUpdateSaleCounterMesg));
		protected internal int mySaleCounter;
		protected internal int myVoidCounter;

		public PmsUpdateSaleCounterMesg(int pSaleCounter, int pVoidCounter)
		{
			mySaleCounter = pSaleCounter;
			myVoidCounter = pVoidCounter;
		}

		public PmsUpdateSaleCounterMesg(int pSaleCounter)
		{
			mySaleCounter = pSaleCounter;
			myVoidCounter = 0;
		}

		public virtual int SaleCounter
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


		public virtual int VoidCounter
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
			return "PmsUpdateSaleCounterMesg" + " saleCounter=" + this.SaleCounter + " voidCounter=" + this.VoidCounter;
		}

			// Encodes the class in a format suitable for use with HTTP. 

	}

}