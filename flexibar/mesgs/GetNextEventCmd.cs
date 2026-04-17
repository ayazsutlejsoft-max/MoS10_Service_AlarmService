// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 
    /// <summary>    
    /// </summary> 
    
    public class GetNextEventCmd : SmallCmd<SmallReply>
	{
		public GetNextEventCmd() : base(MesgTypes.GET_NEXT_EVENT)
		{
		}

	} // end class GetNextEventCmd

}