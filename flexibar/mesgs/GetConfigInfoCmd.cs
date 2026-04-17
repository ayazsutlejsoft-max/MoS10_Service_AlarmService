// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 - 
    /// <summary>
    /// Command to get the locations of the config data.
    /// </summary>
    public class GetConfigInfoCmd : SmallCmd<SmallReply>
	{
		public GetConfigInfoCmd() : base(MesgTypes.GET_CONFIG_INFO)
		{
		}
	} // end class GetConfigInfoCmd


}