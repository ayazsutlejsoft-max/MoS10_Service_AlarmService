

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022  
    /// <summary>
    /// Command to get (up to) 16 bytes of static RAM.    
    /// </summary>
    public class GetStaticRamInfoCmd : SmallCmd<SmallReply>
	{
		public GetStaticRamInfoCmd() : base(MesgTypes.GET_STATIC_RAM_INFO)
		{
		}
	} // end class GetStaticRamInfoCmd


}