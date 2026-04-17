// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    /// Reset message to plugin.
    /// SaveSettableParamsCmd
    /// </summary>
    
    public class SaveSettableParamsCmd : SmallCmd<SaveSettableParamsReply>
	{
		public SaveSettableParamsCmd() : base(MesgTypes.SAVE_SETTABLE_PARAMS)
		{
		}

	} // end class SaveSettableParamsCmd


}