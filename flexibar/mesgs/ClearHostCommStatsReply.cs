// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class ClearHostCommStatsReply : SmallReply
	{
		public ClearHostCommStatsReply() : base(MesgTypes.CLEAR_HOST_COMM_STATS)
		{
		}
		public ClearHostCommStatsReply(int result, int size) : this()
		{
			myResult = result;
			mySize = size;
		}
	} // end class ClearHostCommStatsReply

}