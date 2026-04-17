using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class LM3SCommFixedParams : FixedParams
	{
		public LM3SCommFixedParams() : base(PluginTypes.LM3S_COMM)
		{
		}

		public LM3SCommFixedParams(int version) : base(PluginTypes.LM3S_COMM,version)
		{
		}

		public LM3SCommFixedParams(int size, int version) : base(PluginTypes.LM3S_COMM,version)
		{
			mySize = size;
		}
		
	} // end class LM3SCommFixedParams

}