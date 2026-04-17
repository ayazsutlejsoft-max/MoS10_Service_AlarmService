// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class ColdResetReply : SmallReply
	{

		public ColdResetReply() : base(MesgTypes.COLD_RESET)
		{
		}
		public  ColdResetReply(int result, int size) : this()
		{
			myResult = result;
			mySize = size;
		}

	} // end class ColdResetReply

}