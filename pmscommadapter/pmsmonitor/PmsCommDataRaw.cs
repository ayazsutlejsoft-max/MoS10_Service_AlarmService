/// 
namespace FlexiBarStub4.flexibar.pmscommadapter.pmsmonitor
{
    /// RD - 9/9/2022 -  
    /// <summary>	
    /// 
    /// </summary>

    public class PmsCommDataRaw : PmsCommData
	{
		protected internal bool mySent;

		protected internal string myRawData;

		/// <returns> Returns the mySent. </returns>
		public virtual bool Sent
		{
			get
			{
				return mySent;
			}
		}

		/// <returns> Returns the myRawData. </returns>
		public virtual string RawData
		{
			get
			{
				return myRawData;
			}
		}

		/// <param name="sent"> </param>
		/// <param name="rawData"> </param>
		public PmsCommDataRaw(bool sent, string rawData)
		{
			mySent = sent;
			myRawData = rawData;
		}

		/// <seealso cref= java.lang.Object#toString() </seealso>
		public override string ToString()
		{
			return "PmsCommDataRaw: Sent=" + Sent + ", RawData=" + myRawData;
		}
	}

}