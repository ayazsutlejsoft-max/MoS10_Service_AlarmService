// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class ClearResetFlagReply : SmallReply
	{
		public ClearResetFlagReply() : base(MesgTypes.CLEAR_RESET_FLAG)
		{
		}
		public ClearResetFlagReply(int result, int size) : this()
		{
			myResult = result;
			mySize = size;
		}
	} // end class ClearResetFlagReply

}