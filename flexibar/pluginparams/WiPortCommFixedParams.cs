//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class WiPortCommFixedParams : LtrxCommFixedParams
	{
		public WiPortCommFixedParams() : base(PluginTypes.WIPORT_COMM)
		{
		}

		public WiPortCommFixedParams(int version) : base(PluginTypes.WIPORT_COMM, version)
		{
		}

		public WiPortCommFixedParams(int size, int version) : base(PluginTypes.WIPORT_COMM, size, version)
		{
		}
	
	} // end class WiPortCommFixedParams

}