//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class GlobalFixedParams : FixedParams
	{
		public GlobalFixedParams() : base(PluginTypes.GLOBAL)
		{
		}

		public GlobalFixedParams(int version) : base(PluginTypes.GLOBAL, version)
		{
		}

		public GlobalFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}
		
	} // end class GlobalFixedParams

}