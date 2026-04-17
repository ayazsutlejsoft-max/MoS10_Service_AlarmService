//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>
    /// SettableParams for Ethernet comm plugin.
    /// </summary>
    public class XPortCommSettableParams : LtrxCommSettableParams
	{
		public XPortCommSettableParams() : base(PluginTypes.XPORT_COMM)
		{
			setDefaults();
		}

		public XPortCommSettableParams(int version) : base(PluginTypes.XPORT_COMM, version)
		{
			setDefaults();
		}

		public XPortCommSettableParams(int size, int version, int hostCommTimeout, int hostCommFailTime, int eventPollTime, int hostIPAddress, int hostPort, int registerPeriod) : base(PluginTypes.XPORT_COMM, size, version, hostCommTimeout, hostCommFailTime, eventPollTime, hostIPAddress, hostPort, registerPeriod)
		{
		}

	} // end class XPortCommSettableParams

}