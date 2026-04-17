
namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    // SaveConfigCmd
    /// </summary> 
    
    public class SaveConfigCmd : SmallCmd<SmallReply>
	{
		public SaveConfigCmd() : base(MesgTypes.SAVE_CONFIG)
		{
		}

	} // end class SaveConfigCmd

}