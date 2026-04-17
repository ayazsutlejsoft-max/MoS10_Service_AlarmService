

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class RefillFixedParams : FixedParams
	{
		public RefillFixedParams() : base(PluginTypes.REFILL)
		{
		}

		public RefillFixedParams(int version) : base(PluginTypes.REFILL, version)
		{
		}

		public RefillFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}
	
	} // end class RefillFixedParams

}