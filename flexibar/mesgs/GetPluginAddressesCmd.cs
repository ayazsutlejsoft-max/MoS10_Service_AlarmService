// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022  
    /// <summary>	
    /// </summary> 
   
    public class GetPluginAddressesCmd : SmallCmd<GetPluginAddressesReply>
	{
		public GetPluginAddressesCmd() : base(MesgTypes.GET_PLUGIN_ADDRESSES)
		{
		}

	} // end class GetPluginAddressesCmd

}