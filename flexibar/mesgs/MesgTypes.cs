using System;
using FlexiBarStub4.flexibar.bartools.util;


namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary>
    /// Message type codes in [1..127].
    /// </summary>
    public class MesgTypes
	{
		private MesgTypes()
		{
		}

		public static readonly int REPLY_INDICATION_MASK = unchecked((sbyte) 0x80);

		// **NB**
		// Do not: delete or change the value of any of these.
		// Do: add new ones at the end.
		public const int ACKNOWLEDGE_EVENTS = 1;
		public const int BAR_EVENTS = 2;
		public const int BAR_TRACE_EVENT = 3;
		public const int CLEAR_LOCK_FAULT = 4;
		public const int CLEAR_RESET_FLAG = 5;
		public const int CLEAR_STATS = 6;
		public const int COLD_RESET = 7;
		public const int DIRECT_CONNECTED_STATUS = 8;
		public const int GET_BAR_TIME = 9;
		public const int GET_EVENTS = 10;
		public const int SEND_TO_BAR = 11;
		public const int SET_TRACING = 12;
		public const int GET_LOGICAL_CONFIG = 13;
		public const int GET_MODEL_NAME = 14;
		public const int GET_NEXT_EVENT = 15;
		public const int GET_PARAMS = 16;
		public const int GET_PHYSICAL_CONFIG = 17;
		public const int GET_PLUGIN_ADDRESSES = 18;
		public const int GET_SETTABLE_PARAMS = 19;
		public const int GET_STATIC_RAM_DATA = 20;
		public const int GET_STATIC_RAM_INFO = 21;
		public const int GET_STATUS = 22;
		public const int HOST_COMM_STATUS = 23;
		public const int INIT_LOGICAL_CONFIG = 24;
		public const int MISCONFIGURED_STATUS = 25;
		public const int POWER_STATUS = 26;
		public const int PUT_BAR_EVENT = 27;
		public const int RECORD_CREATE = 28;
		public const int RECORD_FIND = 29;
		public const int RECORD_READ = 30;
		public const int RECORD_SWAP = 31;
		public const int RECORD_WRITE = 32;
		public const int REFILLING_STATUS = 33;
		public const int REFILL_LED = 34;
		public const int RESET = 35;
		public const int SAVE_CONFIG = 36;
		public const int SAVE_SETTABLE_PARAMS = 37;
		public const int SEND_BROADCAST = 38;
		public const int GET_FIRST_EVENT = 39;
		public const int SEND_TO_PHYSICAL = 40;
		public const int SET_LOCK_INTENTION = 41;
		public const int SET_LOGICAL_CONFIG = 42;
		public const int SET_PARAMS = 43;
		public const int GET_FIXED_PARAMS = 44;
		public const int VIRTUAL_REFILLING = 45;
		public const int WARM_RESET = 46;
		public const int GET_FLASH = 47;
		public const int GET_CONFIG_INFO = 48;
		public const int PUT_EXTERNAL_EVENT = 49;
		public const int SET_LIGHT_LEVELS = 50;
		public const int EVENTS_FROM_BAR = 52;
		public const int REWIND_EVENT_SPOOLER = 53;
		public const int BLUETOOTH_TEST = 54;
		public const int GET_MODULE_DATE = 55;
		public const int SET_VEND_TIME = 56;
		public const int REGISTER_BAR = 57;
		public const int SET_WIFI_PARAMS = 58;
		public const int IP_COMM_MESG = 59;
		public const int SET_GIP_POWER = 60;
		public const int HELLO = 61;
		public const int GET_WIFI_PARAMS = 62;
		public const int GET_HOST_COMM_STATS = 63;
		public const int CLEAR_HOST_COMM_STATS = 64;
		public const int GET_BANKED_RAM_DATA = 65;
		public const int PLAP_CLEAR_STATS = 66;
		public const int PLAP_FIND = 68;
		public const int PLAP_GET_PARAMS = 69;
		public const int PLAP_GET_STATUS = 70;
		public const int PLAP_NEURON_PARAMS = 71;
		public const int PLAP_RESET_CONFIRM = 72;
		public const int PLAP_RESET_REQUEST = 73;
		public const int PLAP_SAVE_PARAMS = 74;
		public const int PLAP_SET_PARAMS = 75;
		public const int PLAP_WRAPPED_MESG = 76;
		public const int PLAP_NEURON_STATUS = 77;
		public const int PLCOMM_NEURON_PARAMS = 78;
		public const int PLCOMM_NEURON_STATUS = 79;
		public const int PLAP_GET_TRACE_MASK = 80;
		public const int PLAP_SET_TRACE_MASK = 81;
		public const int PLAP_GET_BAR_TABLE = 83;
		public const int SET_PLC_POWER = 84;
		public const int SET_BLUETOOTH_ADDRESS = 85;

		public const int SPI_DUMMY_sbyte = 126;

		//-----------------------------------------------------------------
		// Don't use codes 67, 82, 105, 114 -- they are used by the LMX9838
		// Bluetooth device, which also uses STX...ETX framing!!
		//-----------------------------------------------------------------

		// The EXTENDED_MESG code is an open ended-extension; messages with this
		// type will have an extendedType code within the message data.
		public const int EXTENDED_MESG = 127;

		private static IntToStringMap toStringMap = new IntToStringMap();
		private static IntToStringMap toClassNameMap = new IntToStringMap();

		static MesgTypes()
		{
			// Find string: <public static final int ([A-Z_]+)[ \t]*=[ \t]*([0-9]+);[ \t]*//([^\n]*)>
			// Find string: <public static final int ([A-Z_]+)[ \t]*=[ \t]*([0-9]+);>
			// Replace string: <toStringMap.add\($1,"$1"\);>
			toStringMap.add(ACKNOWLEDGE_EVENTS,"ACKNOWLEDGE_EVENTS");
			toStringMap.add(BAR_EVENTS,"BAR_EVENTS");
			toStringMap.add(BAR_TRACE_EVENT,"BAR_TRACE_EVENT");
			toStringMap.add(CLEAR_LOCK_FAULT,"CLEAR_LOCK_FAULT");
			toStringMap.add(CLEAR_RESET_FLAG,"CLEAR_RESET_FLAG");
			toStringMap.add(CLEAR_STATS,"CLEAR_STATS");
			toStringMap.add(COLD_RESET,"COLD_RESET");
			toStringMap.add(DIRECT_CONNECTED_STATUS,"DIRECT_CONNECTED_STATUS");
			toStringMap.add(GET_BAR_TIME,"GET_BAR_TIME");
			toStringMap.add(GET_EVENTS,"GET_EVENTS");
			toStringMap.add(GET_FIRST_EVENT,"GET_FIRST_EVENT");
			toStringMap.add(GET_FIXED_PARAMS,"GET_FIXED_PARAMS");
			toStringMap.add(GET_LOGICAL_CONFIG,"GET_LOGICAL_CONFIG");
			toStringMap.add(GET_MODEL_NAME,"GET_MODEL_NAME");
			toStringMap.add(GET_NEXT_EVENT,"GET_NEXT_EVENT");
			toStringMap.add(GET_PARAMS,"GET_PARAMS");
			toStringMap.add(GET_PHYSICAL_CONFIG,"GET_PHYSICAL_CONFIG");
			toStringMap.add(GET_PLUGIN_ADDRESSES,"GET_PLUGIN_ADDRESSES");
			toStringMap.add(GET_SETTABLE_PARAMS,"GET_SETTABLE_PARAMS");
			toStringMap.add(GET_STATIC_RAM_DATA,"GET_STATIC_RAM_DATA");
			toStringMap.add(GET_STATIC_RAM_INFO,"GET_STATIC_RAM_INFO");
			toStringMap.add(GET_STATUS,"GET_STATUS");
			toStringMap.add(HOST_COMM_STATUS,"HOST_COMM_STATUS");
			toStringMap.add(INIT_LOGICAL_CONFIG,"INIT_LOGICAL_CONFIG");
			toStringMap.add(MISCONFIGURED_STATUS,"MISCONFIGURED_STATUS");
			toStringMap.add(POWER_STATUS,"POWER_STATUS");
			toStringMap.add(PUT_BAR_EVENT,"PUT_BAR_EVENT");
			toStringMap.add(RECORD_CREATE,"RECORD_CREATE");
			toStringMap.add(RECORD_FIND,"RECORD_FIND");
			toStringMap.add(RECORD_READ,"RECORD_READ");
			toStringMap.add(RECORD_SWAP,"RECORD_SWAP");
			toStringMap.add(RECORD_WRITE,"RECORD_WRITE");
			toStringMap.add(REFILLING_STATUS,"REFILLING_STATUS");
			toStringMap.add(REFILL_LED,"REFILL_LED");
			toStringMap.add(RESET,"RESET");
			toStringMap.add(SAVE_CONFIG,"SAVE_CONFIG");
			toStringMap.add(SAVE_SETTABLE_PARAMS,"SAVE_SETTABLE_PARAMS");
			toStringMap.add(SEND_BROADCAST,"SEND_BROADCAST");
			toStringMap.add(SEND_TO_BAR,"SEND_TO_BAR");
			toStringMap.add(SEND_TO_PHYSICAL,"SEND_TO_PHYSICAL");
			toStringMap.add(SET_LOCK_INTENTION,"SET_LOCK_INTENTION");
			toStringMap.add(SET_LOGICAL_CONFIG,"SET_LOGICAL_CONFIG");
			toStringMap.add(SET_PARAMS,"SET_PARAMS");
			toStringMap.add(SET_TRACING,"SET_TRACING");
			toStringMap.add(VIRTUAL_REFILLING,"VIRTUAL_REFILLING");
			toStringMap.add(WARM_RESET,"WARM_RESET");
			toStringMap.add(GET_FLASH,"GET_FLASH");
			toStringMap.add(GET_CONFIG_INFO,"GET_CONFIG_INFO");
			toStringMap.add(PUT_EXTERNAL_EVENT,"PUT_EXTERNAL_EVENT");
			toStringMap.add(SET_LIGHT_LEVELS,"SET_LIGHT_LEVELS");
			toStringMap.add(EVENTS_FROM_BAR,"EVENTS_FROM_BAR");
			toStringMap.add(REWIND_EVENT_SPOOLER,"REWIND_EVENT_SPOOLER");
			toStringMap.add(BLUETOOTH_TEST,"BLUETOOTH_TEST");
			toStringMap.add(GET_MODULE_DATE,"GET_MODULE_DATE");
			toStringMap.add(SET_VEND_TIME,"SET_VEND_TIME");
			toStringMap.add(REGISTER_BAR, "REGISTER_BAR");
			toStringMap.add(SET_WIFI_PARAMS, "SET_WIFI_PARAMS");
			toStringMap.add(IP_COMM_MESG, "IP_COMM_MESG");
			toStringMap.add(SET_GIP_POWER, "SET_GIP_POWER");
			toStringMap.add(HELLO, "HELLO");
			toStringMap.add(GET_WIFI_PARAMS, "GET_WIFI_PARAMS");
			toStringMap.add(GET_HOST_COMM_STATS, "GET_HOST_COMM_STATS");
			toStringMap.add(CLEAR_HOST_COMM_STATS, "CLEAR_HOST_COMM_STATS");
			toStringMap.add(GET_BANKED_RAM_DATA, "GET_BANKED_RAM_DATA");
			toStringMap.add(SPI_DUMMY_sbyte, "SPI_DUMMY_sbyte");
			toStringMap.add(PLAP_CLEAR_STATS, "PLAP_CLEAR_STATS");
			toStringMap.add(PLAP_FIND, "PLAP_FIND");
			toStringMap.add(PLAP_GET_PARAMS, "PLAP_GET_PARAMS");
			toStringMap.add(PLAP_GET_STATUS, "PLAP_GET_STATUS");
			toStringMap.add(PLAP_RESET_CONFIRM, "PLAP_RESET_CONFIRM");
			toStringMap.add(PLAP_RESET_REQUEST, "PLAP_RESET_REQUEST");
			toStringMap.add(PLAP_SAVE_PARAMS, "PLAP_SAVE_PARAMS");
			toStringMap.add(PLAP_SET_PARAMS, "PLAP_SET_PARAMS");
			toStringMap.add(PLAP_GET_TRACE_MASK, "PLAP_GET_TRACE_MASK");
			toStringMap.add(PLAP_SET_TRACE_MASK, "PLAP_SET_TRACE_MASK");
			toStringMap.add(PLAP_GET_BAR_TABLE, "PLAP_GET_BAR_TABLE");
			toStringMap.add(SET_PLC_POWER, "SET_PLC_POWER");
			toStringMap.add(SET_BLUETOOTH_ADDRESS, "SET_BLUETOOTH_ADDRESS");
			toStringMap.add(EXTENDED_MESG, "EXTENDED_MESG");

			toClassNameMap.add(ACKNOWLEDGE_EVENTS,"AcknowledgeEvents");
			toClassNameMap.add(BAR_EVENTS,"BarEvents");
			toClassNameMap.add(BAR_TRACE_EVENT,"BarTraceEvent");
			toClassNameMap.add(CLEAR_LOCK_FAULT,"ClearLockFault");
			toClassNameMap.add(CLEAR_RESET_FLAG,"ClearResetFlag");
			toClassNameMap.add(CLEAR_STATS,"ClearStats");
			toClassNameMap.add(COLD_RESET,"ColdReset");
			toClassNameMap.add(DIRECT_CONNECTED_STATUS,"DirectConnectedStatus");
			toClassNameMap.add(GET_BAR_TIME,"GetBarTime");
			toClassNameMap.add(GET_EVENTS,"GetEvents");
			toClassNameMap.add(GET_FIRST_EVENT,"GetFirstEvent");
			toClassNameMap.add(GET_FIXED_PARAMS,"GetFixedParams");
			toClassNameMap.add(GET_LOGICAL_CONFIG,"GetLogicalConfig");
			toClassNameMap.add(GET_MODEL_NAME,"GetModelName");
			toClassNameMap.add(GET_NEXT_EVENT,"GetNextEvent");
			toClassNameMap.add(GET_PARAMS,"GetParams");
			toClassNameMap.add(GET_PHYSICAL_CONFIG,"GetPhysicalConfig");
			toClassNameMap.add(GET_PLUGIN_ADDRESSES,"GetPluginAddresses");
			toClassNameMap.add(GET_SETTABLE_PARAMS,"GetSettableParams");
			toClassNameMap.add(GET_STATIC_RAM_DATA,"GetStaticRamData");
			toClassNameMap.add(GET_STATIC_RAM_INFO,"GetStaticRamInfo");
			toClassNameMap.add(GET_STATUS,"GetStatus");
			toClassNameMap.add(HOST_COMM_STATUS,"HostCommStatus");
			toClassNameMap.add(INIT_LOGICAL_CONFIG,"InitLogicalConfig");
			toClassNameMap.add(MISCONFIGURED_STATUS,"MisconfiguredStatus");
			toClassNameMap.add(POWER_STATUS,"PowerStatus");
			toClassNameMap.add(PUT_BAR_EVENT,"PutBarEvent");
			toClassNameMap.add(RECORD_CREATE,"RecordCreate");
			toClassNameMap.add(RECORD_FIND,"RecordFind");
			toClassNameMap.add(RECORD_READ,"RecordRead");
			toClassNameMap.add(RECORD_SWAP,"RecordSwap");
			toClassNameMap.add(RECORD_WRITE,"RecordWrite");
			toClassNameMap.add(REFILLING_STATUS,"RefillingStatus");
			toClassNameMap.add(REFILL_LED,"RefillLed");
			toClassNameMap.add(RESET,"Reset");
			toClassNameMap.add(SAVE_CONFIG,"SaveConfig");
			toClassNameMap.add(SAVE_SETTABLE_PARAMS,"SaveSettableParams");
			toClassNameMap.add(SEND_BROADCAST,"SendBroadcast");
			toClassNameMap.add(SEND_TO_BAR,"SendToBar");
			toClassNameMap.add(SEND_TO_PHYSICAL,"SendToPhysical");
			toClassNameMap.add(SET_LOCK_INTENTION,"SetLockIntention");
			toClassNameMap.add(SET_LOGICAL_CONFIG,"SetLogicalConfig");
			toClassNameMap.add(SET_PARAMS,"SetParams");
			toClassNameMap.add(SET_TRACING,"SetTracing");
			toClassNameMap.add(VIRTUAL_REFILLING,"VirtualRefilling");
			toClassNameMap.add(WARM_RESET,"WarmReset");
			toClassNameMap.add(GET_FLASH,"GetFlash");
			toClassNameMap.add(GET_CONFIG_INFO,"GetConfigInfo");
			toClassNameMap.add(PUT_EXTERNAL_EVENT,"PutExternalEvent");
			toClassNameMap.add(SET_LIGHT_LEVELS,"SetLightLevels");
			toClassNameMap.add(EVENTS_FROM_BAR,"EventsFromBar");
			toClassNameMap.add(REWIND_EVENT_SPOOLER,"RewindEventSpooler");
			toClassNameMap.add(BLUETOOTH_TEST,"BluetoothTest");
			toClassNameMap.add(GET_MODULE_DATE,"GetModuleDate");
			toClassNameMap.add(SET_VEND_TIME,"SetVendTime");
			toClassNameMap.add(REGISTER_BAR, "RegisterBar");
			toClassNameMap.add(SET_WIFI_PARAMS, "SetWiFiParams");
			toClassNameMap.add(IP_COMM_MESG, "IPComm");
			toClassNameMap.add(SET_GIP_POWER, "SetGipPower");
			toClassNameMap.add(HELLO, "Hello");
			toClassNameMap.add(GET_WIFI_PARAMS, "GetWiFiParams");
			toClassNameMap.add(GET_HOST_COMM_STATS, "GetHostCommStats");
			toClassNameMap.add(CLEAR_HOST_COMM_STATS, "ClearHostCommStats");
			toClassNameMap.add(GET_BANKED_RAM_DATA, "GetBankedRamData");
			toClassNameMap.add(SPI_DUMMY_sbyte,"SpiDummysbyte");
			toClassNameMap.add(EXTENDED_MESG, "ExtendedMesg");
			toClassNameMap.add(PLAP_CLEAR_STATS, "PlapClearStats");
			toClassNameMap.add(PLAP_FIND, "PlapFind");
			toClassNameMap.add(PLAP_GET_PARAMS, "PlapGetParams");
			toClassNameMap.add(PLAP_GET_STATUS, "PlapGetStatus");
			toClassNameMap.add(PLAP_RESET_CONFIRM, "PlapResetConfirm");
			toClassNameMap.add(PLAP_RESET_REQUEST, "PlapResetRequest");
			toClassNameMap.add(PLAP_SAVE_PARAMS, "PlapSaveParams");
			toClassNameMap.add(PLAP_SET_PARAMS, "PlapSetParams");
			toClassNameMap.add(PLAP_GET_TRACE_MASK, "PlapGetTraceMask");
			toClassNameMap.add(PLAP_SET_TRACE_MASK, "PlapSetTraceMask");
			toClassNameMap.add(PLAP_GET_BAR_TABLE, "PlapGetBarTable");
			toClassNameMap.add(SET_PLC_POWER, "SetPlcPower");
			toClassNameMap.add(SET_BLUETOOTH_ADDRESS, "SetBluetoothAddress");
		}

		public static string mesgTypeName(int type)
		{
			return toStringMap.getString(type);
		}

		public static int mesgTypeFromName(string name)
		{
			return toStringMap.getValue(name);
		}

		public static bool isValidMesgType(int value)
		{
			return toStringMap.isValid(value);
		}

		public static string mesgClassName(int type)
		{
			return toClassNameMap.getString(type);
		}

	
	} // end class MesgTypes

}