

namespace FlexiBarStub4.flexibar.mesgs
{
	using IntToStringMap = FlexiBarStub4.flexibar.bartools.util.IntToStringMap;

    /// RD - 07/08/2022           
    /// <summary>
    /// Plugin types codes in [1..255].
    /// These should match the values in evolution/code/common/pluginTypes.h
    /// Don't change any of these values - they are hard coded in the firmware!!!
    /// </summary>
    public class PluginTypes
	{
		private PluginTypes()
		{
		}

		public const int DATASTORE = 1;
		public const int CONFIG = 2;
		public const int GLOBAL = 3;
		public const int POWER = 4;
		public const int REFILL = 5;
		public const int SAFE = 6;
		public const int DIRECT_COMM = 7;
		public const int TP_COMM = 8;
		public const int COAX_COMM = 9;
		public const int IR_SHELF = 12;
		public const int BLUETOOTH_COMM = 13;
		//public static final int ETHERNET_COMM	= 14; // @deprecated
		public const int DOOR = 16;
		public const int CHILLER = 17;
		public const int SAFE_PLACE = 18;
		public const int XPORT_COMM = 19;
		public const int WIPORT_COMM = 20;
		public const int LM3S_COMM = 21;
		public const int POWER_LINE_COMM = 22;

		public const int PLAP = 124; // Not a real plugin.
		public const int DUMMY_SHELF = 125; // Not a real plugin.
		public const int BCM = 126; // Not a real plugin.
		public const int TEST = 127;

		// The number of the virtual GIP.
		public const int VIRTUAL_GIP_NUMBER = 1;

		// Predefined addresses of virtual plugins
		public const int DIRECT_COMM_ADDRESS = 1;
		public const int DATASTORE_ADDRESS = 2;
		public const int CONFIG_ADDRESS = 3;
		public const int GLOBAL_ADDRESS = 4;
		public const int POWER_ADDRESS = 5;
		public const int REFILL_ADDRESS = 6;
		public const int SAFE_ADDRESS = 7;
		public const int N_VIRTUAL_PLUGINS = SAFE_ADDRESS;

		private static IntToStringMap pluginTypeMap = new IntToStringMap();

		static PluginTypes()
		{
			pluginTypeMap.add(DATASTORE,"DATASTORE");
			pluginTypeMap.add(CONFIG,"CONFIG");
			pluginTypeMap.add(GLOBAL,"GLOBAL");
			pluginTypeMap.add(POWER,"POWER");
			pluginTypeMap.add(REFILL,"REFILL");
			pluginTypeMap.add(SAFE,"SAFE");
			pluginTypeMap.add(DIRECT_COMM,"DIRECT_COMM");
			pluginTypeMap.add(TP_COMM,"TP_COMM");
			pluginTypeMap.add(COAX_COMM,"COAX_COMM");
			pluginTypeMap.add(IR_SHELF,"IR_SHELF");
			pluginTypeMap.add(BLUETOOTH_COMM,"BLUETOOTH_COMM");
			pluginTypeMap.add(XPORT_COMM,"XPORT_COMM");
			pluginTypeMap.add(WIPORT_COMM,"WIPORT_COMM");
			pluginTypeMap.add(LM3S_COMM,"LM3S_COMM");
			pluginTypeMap.add(POWER_LINE_COMM,"POWER_LINE_COMM");
			//pluginTypeMap.add(ETHERNET_COMM,"ETHERNET_COMM");
			pluginTypeMap.add(DOOR,"DOOR");
			pluginTypeMap.add(CHILLER,"CHILLER");
			pluginTypeMap.add(SAFE_PLACE,"SAFE_PLACE");
			pluginTypeMap.add(PLAP,"PLAP");
			pluginTypeMap.add(DUMMY_SHELF,"DUMMY_SHELF");
			pluginTypeMap.add(BCM,"BCM");
			pluginTypeMap.add(TEST,"TEST");
		}

		public static string pluginTypeName(int value)
		{
			return pluginTypeMap.getString(value);
		}

		public static bool isValidPluginType(int value)
		{
			return pluginTypeMap.isValid(value);
		}

		public static int pluginTypeValue(string name)
		{
			return pluginTypeMap.getValue(name);
		}

		// This little bit of nonsense is to give the type corresponding to
		// addresses 1..7 for the virtual plugins.
		// Just because I (TC) didn't make them the same :(
		private static readonly int[] ourVirtualTypeToAddressMap = new int[] {0, DATASTORE_ADDRESS, CONFIG_ADDRESS, GLOBAL_ADDRESS, POWER_ADDRESS, REFILL_ADDRESS, SAFE_ADDRESS, DIRECT_COMM_ADDRESS};

		// This little bit of nonsense is to give the address corresponding to
		// types 1..7 for the virtual plugins.
		// Just because I (TC) didn't make them the same :(
		private static readonly int[] ourVirtualAddressToTypeMap = new int[] {0, DIRECT_COMM, DATASTORE, CONFIG, GLOBAL, POWER, REFILL, SAFE};

		public static int typeToVirtualAddress(int pluginType)
		{
			return (DATASTORE <= pluginType && pluginType <= DIRECT_COMM) ? ourVirtualTypeToAddressMap[pluginType] : 0;
		}

		public static int virtualAddressToType(int virtualAddress)
		{
			return (DIRECT_COMM_ADDRESS <= virtualAddress && virtualAddress <= SAFE_ADDRESS) ? ourVirtualAddressToTypeMap[virtualAddress] : 0;
		}
	} // end class PluginTypes

}