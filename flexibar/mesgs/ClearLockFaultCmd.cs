// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class ClearLockFaultCmd : SmallCmd<RegisterBarReply>
	{
		public ClearLockFaultCmd() : base(MesgTypes.CLEAR_LOCK_FAULT)
		{
		}
	} // end class ClearLockFaultCmd

}