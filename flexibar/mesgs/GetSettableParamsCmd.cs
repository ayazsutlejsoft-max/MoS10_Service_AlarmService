// ============================================

// ============================================


namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022  
    /// <summary>	
    /// </summary>
    public class GetSettableParamsCmd : SmallCmd<GetSettableParamsReply>
	{
		public GetSettableParamsCmd() : base(MesgTypes.GET_SETTABLE_PARAMS)
		{
		}
	} // end class GetSettableParamsCmd

}