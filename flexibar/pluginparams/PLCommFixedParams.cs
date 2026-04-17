using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class PLCommFixedParams : FixedParams
	{
		public PLCommFixedParams() : base(PluginTypes.POWER_LINE_COMM)
		{
		}

		public PLCommFixedParams(int version) : base(PluginTypes.POWER_LINE_COMM, version)
		{
		}
		
	} // end class PLCommFixedParams

}