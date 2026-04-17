//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class PowerFixedParams : FixedParams
	{
		public PowerFixedParams() : base(PluginTypes.POWER)
		{
		}

		public PowerFixedParams(int version) : base(PluginTypes.POWER, version)
		{
		}

		public PowerFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}
	
	} // end class PowerFixedParams

}