

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>
    public class SafeFixedParams : FixedParams
	{
		public SafeFixedParams() : base(PluginTypes.SAFE)
		{
		}

		public SafeFixedParams(int version) : base(PluginTypes.SAFE, version)
		{
		}

		public SafeFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}
	
	} // end class SafeFixedParams

}