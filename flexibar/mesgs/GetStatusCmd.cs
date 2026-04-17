

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022  
    /// <summary>
    /// GetStatus message to plugin.    
    /// </summary>
    public class GetStatusCmd : SmallCmd<GetStatusReply> //<GetStatusReply>
	{
		public GetStatusCmd() : base(MesgTypes.GET_STATUS)
		{
		}
	} // end class GetStatusCmd


}