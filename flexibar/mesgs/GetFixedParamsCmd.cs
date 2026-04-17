// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 - 
    /// 
    /// <summary>    
    /// </summary>
    public class GetFixedParamsCmd : SmallCmd<GetFixedParamsReply>
	{
		public GetFixedParamsCmd() : base(MesgTypes.GET_FIXED_PARAMS)
		{
		}
	} // end class GetFixedParamsCmd

}