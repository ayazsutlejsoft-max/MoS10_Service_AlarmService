// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class ColdResetCmd : SmallCmd<ColdResetReply>
	{
		public ColdResetCmd() : base(MesgTypes.COLD_RESET)
		{
		}
	} // end class ColdResetCmd

}