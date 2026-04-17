// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 
    /// <summary>    
    /// </summary>
    public class GetModuleDateCmd : SmallCmd<SmallReply>
	{
		public GetModuleDateCmd() : base(MesgTypes.GET_MODULE_DATE)
		{
		}

	} // end class GetModuleDateCmd

}