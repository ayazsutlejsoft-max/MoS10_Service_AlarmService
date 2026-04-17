using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class ChillerFixedParams : FixedParams
	{
		public ChillerFixedParams() : base(PluginTypes.CHILLER)
		{
		}

		public ChillerFixedParams(int version) : base(PluginTypes.CHILLER, version)
		{
		}

		public ChillerFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}
	
	} // end class ChillerFixedParams

}