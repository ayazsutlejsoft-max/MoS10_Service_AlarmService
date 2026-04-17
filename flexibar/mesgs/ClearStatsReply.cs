// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class ClearStatsReply : SmallReply
	{
		public ClearStatsReply() : base(MesgTypes.CLEAR_STATS)
		{
		}
		public ClearStatsReply(int result, int size) : this()
		{
			myResult = result;
			mySize = size;
		}
	} // end class ClearStatsReply

}