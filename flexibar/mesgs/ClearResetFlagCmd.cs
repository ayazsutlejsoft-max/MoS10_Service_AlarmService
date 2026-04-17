// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class ClearResetFlagCmd : SmallCmd<ClearResetFlagReply>
	{
		public ClearResetFlagCmd() : base(MesgTypes.CLEAR_RESET_FLAG)
		{
		}
	} // end class ClearResetFlagCmd

}