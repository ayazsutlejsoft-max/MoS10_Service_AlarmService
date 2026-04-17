// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 - 
    /// 
    /// <summary>    
    /// </summary>
    public class GetBarTimeCmd : SmallCmd<GetBarTimeReply>
	{
		public GetBarTimeCmd() : base(MesgTypes.GET_BAR_TIME)
		{
		}
	} // end class GetBarTimeCmd

}