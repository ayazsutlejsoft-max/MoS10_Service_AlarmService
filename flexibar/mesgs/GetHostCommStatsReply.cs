// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 - 
    public class GetHostCommStatsReply : SmallReply
	{
		public GetHostCommStatsReply() : base(MesgTypes.GET_HOST_COMM_STATS)
		{
		}

		public GetHostCommStatsReply(HostCommStats stats) : this()
		{
			myData = stats;
		}

		public override sbyte[] encode()
		{
			sbyte[] res = (myData != null ? ((MesgCodec)myData).encode() : null);
			return base.encode(res);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myData = new HostCommStats();
					res = ((HostCommStats)myData).decode(buffer, myDataOffset);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class GetHostCommStatsReply


}