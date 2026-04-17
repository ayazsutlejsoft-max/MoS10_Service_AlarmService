// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 
    /// <summary>
    /// GetParams message to plugin.    
    /// </summary>
    public class GetParamsCmd : SmallCmd<GetParamsReply>
	{
		public GetParamsCmd() : base(MesgTypes.GET_PARAMS)
		{
		}
	}


}