//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class ConfigFixedParams : FixedParams
	{
		public ConfigFixedParams() : base(PluginTypes.CONFIG)
		{
		}

		public ConfigFixedParams(int version) : base(PluginTypes.CONFIG, version)
		{
		}

		public ConfigFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}

		
	} // end class ConfigFixedParams

}