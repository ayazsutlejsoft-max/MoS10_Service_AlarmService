// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   
    /// <summary>
    /// Reset message to plugin.
    /// <br>
    /// ResetCmd
    /// </summary>
    public class ResetCmd : SmallCmd<SmallReply>
	{
		public ResetCmd() : base(MesgTypes.RESET)
		{
		}

	} // end class ResetCmd


}