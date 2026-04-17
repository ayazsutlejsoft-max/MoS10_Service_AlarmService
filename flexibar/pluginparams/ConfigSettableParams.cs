//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class ConfigSettableParams : SettableParams
	{
		public ConfigSettableParams() : base(PluginTypes.CONFIG)
		{
		}

		public ConfigSettableParams(int version) : base(PluginTypes.CONFIG, version)
		{
		}

		public ConfigSettableParams(int size, int version) : this(version)
		{
			mySize = size;
		}

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}

	} // end class ConfigSettableParams

}