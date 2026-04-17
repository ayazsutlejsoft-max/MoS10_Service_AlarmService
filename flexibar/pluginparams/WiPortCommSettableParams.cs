//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        

    /// <summary>
    /// SettableParams for WiPortComm plugin.
    /// </summary>
    public class WiPortCommSettableParams : LtrxCommSettableParams
	{
		public WiPortCommSettableParams() : base(PluginTypes.WIPORT_COMM)
		{
			setDefaults();
		}

		public WiPortCommSettableParams(int version) : base(PluginTypes.WIPORT_COMM, version)
		{
			setDefaults();
		}

		public WiPortCommSettableParams(int size, int version, int hostCommTimeout, int hostCommFailTime, int eventPollTime, int hostIPAddress, int hostPort, int registerPeriod) : base(PluginTypes.WIPORT_COMM, size, version, hostCommTimeout, hostCommFailTime, eventPollTime, hostIPAddress, hostPort, registerPeriod)
		{
		}


	} // end class WiPortCommSettableParams

}