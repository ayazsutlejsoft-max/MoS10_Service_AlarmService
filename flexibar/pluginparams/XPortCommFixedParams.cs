//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class XPortCommFixedParams : LtrxCommFixedParams
	{
		public XPortCommFixedParams() : base(PluginTypes.XPORT_COMM)
		{
		}

		public XPortCommFixedParams(int version) : base(PluginTypes.XPORT_COMM, version)
		{
		}

		public XPortCommFixedParams(int size, int version) : base(PluginTypes.XPORT_COMM, size, version)
		{
		}
	

	} // end class XPortCommFixedParams

}