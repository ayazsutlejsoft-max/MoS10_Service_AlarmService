// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class ClearLockFaultReply : SmallReply
	{
		public ClearLockFaultReply() : base(MesgTypes.CLEAR_LOCK_FAULT)
		{
		}
		public ClearLockFaultReply(int result, int size) : this()
		{
			myResult = result;
			mySize = size;
		}
	} // end class ClearLockFaultReply

}