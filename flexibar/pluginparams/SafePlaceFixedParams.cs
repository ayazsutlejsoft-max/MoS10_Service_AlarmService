using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class SafePlaceFixedParams : FixedParams
	{
		public SafePlaceFixedParams() : base(PluginTypes.SAFE_PLACE)
		{
		}

		public SafePlaceFixedParams(int version) : base(PluginTypes.SAFE_PLACE, version)
		{
		}

		public SafePlaceFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}
		
	} // end class SafePlaceFixedParams

}