

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 
    /// <summary>    
    /// </summary>
    public class GetModelNameCmd : SmallCmd<GetModelNameReply>
	{
		public GetModelNameCmd() : base(MesgTypes.GET_MODEL_NAME)
		{
		}

	} // end class GetModelNameCmd

}