// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class ClearStatsCmd : SmallCmd<SmallReply>
	{
		public ClearStatsCmd() : base(MesgTypes.CLEAR_STATS)
		{
		}
	} // end class ClearStatsCmd

}