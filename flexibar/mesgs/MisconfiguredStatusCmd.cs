
namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary>
    /// </summary>
    public class MisconfiguredStatusCmd : SmallCmd<SmallReply>
	{
		public MisconfiguredStatusCmd() : base(MesgTypes.MISCONFIGURED_STATUS)
		{
		}

		public MisconfiguredStatusCmd(int isMisconfigured) : base(MesgTypes.MISCONFIGURED_STATUS)
		{
			myIsMisconfigured = isMisconfigured;
		}

		private int myIsMisconfigured;
		private const int DATA_SIZE = 1;

		public virtual int IsMisconfigured
		{
			get
			{
				return myIsMisconfigured;
			}
			set
			{
				myIsMisconfigured = value;
			}
		}


		public virtual sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) myIsMisconfigured});
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myIsMisconfigured = Utils.byteToInt(buffer[myDataOffset++]);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class MisconfiguredStatusCmd


}