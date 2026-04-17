using System;
using System.Diagnostics;
// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    

    /// <summary>
    /// Command message with 1-sbyte size field.
    /// </summary>
    public class SmallCmd<SmallReply> : SmallMesg//, MesgDecoder
	{
		public SmallCmd() : base()
		{
			myIsReply = false;
		}

		public SmallCmd(int type) : base(type)
		{
			myIsReply = false;
		}

		public SmallCmd(int type, int result) : base(type, result)
		{
			myIsReply = false;
		}

		public SmallCmd(int type, int result, object data) : base(type, result, data)
		{
			myIsReply = false;
		}

		public const int HEADER_SIZE = 03;
        private static sbyte[] mybufferset2 = new sbyte[0];
        private static int myoffset2 = new int();


        public static SmallCmd<SmallReply> getEmptyCmd(int type)
		{
			return getEmptyCmd(type, MesgResults.OK);
		}

		public static SmallCmd<SmallReply> getEmptyCmd(int type, int result)
		{
			return new SmallCmd<SmallReply>(type,result);
		}
		/// <returns> a SmallCmd decoded from buffer[offset...]. This will never be
		/// null; it will always be possible to call Mesg::getResult(). Only if that returns
		/// OK, should Mesg::getData() be called. </returns>

//ORIGINAL LINE: public static SmallCmd decodeMesg(sbyte[] buffer, int offset) throws UndecodableFlexibarMesgException
		
		public static dynamic decodeMesg(sbyte[] buffer, int offset)
		{
			SmallCmd<SmallReply> res = new SmallCmd<SmallReply>();
            dynamic res2 = null;

            if (res.decode(buffer,offset) == MesgResults.OK)
			{
				if (!res.isReply())
				{
                    // Try instantiating sub-classes of SmallCmd (ones that occur as complete messages).

                    myoffset2 = new int();

                    mybufferset2 = buffer;

                    switch (res.getType())
					{
                        case MesgTypes.ACKNOWLEDGE_EVENTS:
                            res2 = new AcknowledgeEventsCmd();
                            res2.decode(buffer, offset);
                            // ((MesgDecoder)(res2 = new AcknowledgeEventsCmd())).decode(buffer, offset);
                            // ((MesgDecoder)(res = new BluetoothTestCmd())).decode(buffer, offset);

                            break;
                        case MesgTypes.BLUETOOTH_TEST:
                            res2 = new BluetoothTestCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_LOCK_FAULT:
                            res2 = new ClearLockFaultCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_RESET_FLAG:
                            res2 = new ClearResetFlagCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_HOST_COMM_STATS:
                            res2 = new ClearResetFlagCmd();
                            res2.decode(buffer, offset); 
                            break;
                        case MesgTypes.CLEAR_STATS:
                            res2 = new ClearStatsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.COLD_RESET:                          
                            res2 = new ColdResetCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.EVENTS_FROM_BAR:                            
                            res2 = new EventsFromBarCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.DIRECT_CONNECTED_STATUS:
                            res2 = new DirectConnectedStatusCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_BANKED_RAM_DATA:
                            res2 = new GetBankedRamDataCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_BAR_TIME:
                            res2 = new GetBarTimeCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_CONFIG_INFO:                            
                            res2 = new GetConfigInfoCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_EVENTS:
                            res2 = new GetEventsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FIRST_EVENT:
                            res2 = new GetFirstEventCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FIXED_PARAMS:
                            res2 = new GetFixedParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FLASH:                         
                            res2 = new GetFlashCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_HOST_COMM_STATS:
                            res2 = new GetHostCommStatsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_LOGICAL_CONFIG:                            
                            res2 = new GetLogicalConfigCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_MODEL_NAME:
                            res2 = new GetModelNameCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_MODULE_DATE:                            
                            res2 = new GetModuleDateCmd();
                            res2.decode(buffer, offset); 
                            break;
                        case MesgTypes.GET_NEXT_EVENT:                            
                            res2 = new GetNextEventCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PARAMS:                            
                            res2 = new GetParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PHYSICAL_CONFIG:
                            res2 = new GetPhysicalConfigCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PLUGIN_ADDRESSES:                          
                            res2 = new GetPluginAddressesCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_SETTABLE_PARAMS:                         
                            res2 = new GetSettableParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATIC_RAM_DATA:                            
                            res2 = new GetStaticRamDataCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATIC_RAM_INFO:
                            res2 = new GetStaticRamInfoCmd();
                            res2.decode(buffer, offset);                            
                            break;
                        case MesgTypes.GET_STATUS:
                            res2 = new GetStatusCmd();
                            res2.decode(buffer, offset);
                           // ((MesgDecoder)(res = new GetStatusCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_WIFI_PARAMS:                            
                            res2 = new GetWiFiParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.HELLO:
                            res2 = new HelloCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.HOST_COMM_STATUS:
                            res2 = new HostCommStatusCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.INIT_LOGICAL_CONFIG:                           
                            res2 = new InitLogicalConfigCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.IP_COMM_MESG:
                            res2 = new IPCommCmd();
                            res2.decode(buffer, offset);
                           // ((MesgDecoder)(res = new IPCommCmd())).decode(buffer, offset);
							
							break;
                        case MesgTypes.MISCONFIGURED_STATUS:
                            res2 = new MisconfiguredStatusCmd();
                            res2.decode(buffer, offset);
                            break;
                        //case MesgTypes.PLAP_CLEAR_STATS:
                        //	((MesgDecoder)(res = new PlapClearStatsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_FIND:
                        //	((MesgDecoder)(res = new PlapFindCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_PARAMS:
                        //	((MesgDecoder)(res = new PlapGetParamsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_BAR_TABLE:
                        //	((MesgDecoder)(res = new PlapGetBarTableCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_STATUS:
                        //	((MesgDecoder)(res = new PlapGetStatusCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_TRACE_MASK:
                        //	((MesgDecoder)(res = new PlapGetTraceMaskCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_RESET_CONFIRM:
                        //	((MesgDecoder)(res = new PlapResetConfirmCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_RESET_REQUEST:
                        //	((MesgDecoder)(res = new PlapResetRequestCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SAVE_PARAMS:
                        //	((MesgDecoder)(res = new PlapSaveParamsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SET_PARAMS:
                        //	((MesgDecoder)(res = new PlapSetParamsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SET_TRACE_MASK:
                        //	((MesgDecoder)(res = new PlapSetTraceMaskCmd())).decode(buffer, offset);
                        //	break;
                        case MesgTypes.POWER_STATUS:
                            res2 = new PowerStatusCmd();
                            res2.decode(buffer, offset);
                            //((MesgDecoder)(res = new PowerStatusCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.PUT_BAR_EVENT:                            
                            res2 = new PutBarEventCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.PUT_EXTERNAL_EVENT:                           
                            res2 = new PutExternalEventCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_CREATE:                            
                            res2 = new RecordCreateCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_FIND:                            
                            res2 = new RecordFindCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_READ:                            
                            res2 = new RecordReadCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_SWAP:                            
                            res2 = new RecordSwapCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_WRITE:                            
                            res2 = new RecordWriteCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.REFILL_LED:                           
                            res2 = new RefillLedCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.REFILLING_STATUS:
                            res2 = new RefillingStatusCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.REGISTER_BAR:
                            res2 = new RegisterBarCmd();
                                res2.decode(buffer, offset);
                            // ((MesgDecoder)(res = new RegisterBarCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.RESET:
                            res2 = new ResetCmd();
                            res2.decode(buffer, offset);                           
                            break;
                        case MesgTypes.REWIND_EVENT_SPOOLER:
                            res2 = new RewindEventSpoolerCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SAVE_CONFIG:                          
                            res2 = new SaveConfigCmd();
                            res2.decode(buffer, offset);
                            break;                     
                        case MesgTypes.SAVE_SETTABLE_PARAMS:
                            res2 = new SaveSettableParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SEND_BROADCAST:
                            res2 = new SendBroadcastCmd();
                            res2.decode(buffer, offset);
                            //((MesgDecoder)(res = new SendBroadcastCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.SEND_TO_PHYSICAL:
                            res2 = new SendToPhysicalCmd();
                            res2.decode(buffer, offset);
                            //((MesgDecoder)(res = new SendToPhysicalCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_BLUETOOTH_ADDRESS:
                            res2 = new SetBluetoothAddressCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SET_GIP_POWER:
                            res2 = new SetGipPowerCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LIGHT_LEVELS:
                            res2 = new SetLightLevelsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LOCK_INTENTION:
                            res2 = new SetLockIntentionCmd();
                            res2.decode(buffer, offset);
                            //((MesgDecoder)(res = new SetLockIntentionCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LOGICAL_CONFIG:
                            res2 = new SetLogicalConfigCmd();
                            res2.decode(buffer, offset);
                        	break;
                        case MesgTypes.SET_PARAMS:                           
                            res2 = new SetParamsCmd();
                            res2.decode(buffer, offset); 
                            break;
                        case MesgTypes.SET_VEND_TIME:
                            res2 = new SetVendTimeCmd();
                            res2.decode(buffer, offset);                            
                            break;
                        case MesgTypes.SET_WIFI_PARAMS:                           
                            res2 = new SetWiFiParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.VIRTUAL_REFILLING:
                            res2 = new VirtualRefillingCmd();
                            res2.decode(buffer, offset);                            
                            break;
                        case MesgTypes.WARM_RESET:                            
                            res2 = new WarmResetCmd();
                            res2.decode(buffer, offset);
                            break;
                            //default:
                            //	throw new BadMesgTypeException();
                    }
				}
				else
                {
                    /*Temporary to be used for load testing app Rd 19/4/2023*/
                    switch (res.getType())
                    {
                        case MesgTypes.IP_COMM_MESG:
                            res2 = new IPCommCmd();
                            res2.decode(buffer, offset);
                            break;
                    }
                    //throw new NotACommandException();
                }
			}

			return res2;
		}

        public static dynamic decodeMesg(sbyte[] buffer, int offset,bool blnregister)
        {
            SmallCmd<SmallReply> res = new SmallCmd<SmallReply>();
            dynamic res2 = null;

            if (res.decode(buffer, offset) == MesgResults.OK)
            {
                if (!res.isReply())
                {
                    // Try instantiating sub-classes of SmallCmd (ones that occur as complete messages).

                    myoffset2 = new int();

                    mybufferset2 = buffer;

                    switch (res.getType())
                    {
                        case MesgTypes.ACKNOWLEDGE_EVENTS:
                            res2 = new AcknowledgeEventsCmd();
                            res2.decode(buffer, offset);
                            // ((MesgDecoder)(res2 = new AcknowledgeEventsCmd())).decode(buffer, offset);
                            // ((MesgDecoder)(res = new BluetoothTestCmd())).decode(buffer, offset);

                            break;
                        case MesgTypes.BLUETOOTH_TEST:
                            res2 = new BluetoothTestCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_LOCK_FAULT:
                            res2 = new ClearLockFaultCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_RESET_FLAG:
                            res2 = new ClearResetFlagCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_HOST_COMM_STATS:
                            res2 = new ClearResetFlagCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_STATS:
                            res2 = new ClearStatsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.COLD_RESET:
                            res2 = new ColdResetCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.EVENTS_FROM_BAR:
                            res2 = new DirectConnectedStatusCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.DIRECT_CONNECTED_STATUS:
                            res2 = new DirectConnectedStatusCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_BANKED_RAM_DATA:
                            res2 = new GetBankedRamDataCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_BAR_TIME:
                            res2 = new GetBarTimeCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_CONFIG_INFO:
                            res2 = new GetConfigInfoCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_EVENTS:
                            res2 = new GetEventsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FIRST_EVENT:
                            res2 = new GetFirstEventCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FIXED_PARAMS:
                            res2 = new GetFixedParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FLASH:
                            res2 = new GetFlashCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_HOST_COMM_STATS:
                            res2 = new GetHostCommStatsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_LOGICAL_CONFIG:
                            res2 = new GetLogicalConfigCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_MODEL_NAME:
                            res2 = new GetModelNameCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_MODULE_DATE:
                            res2 = new GetModuleDateCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_NEXT_EVENT:
                            res2 = new GetNextEventCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PARAMS:
                            res2 = new GetParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PHYSICAL_CONFIG:
                            res2 = new GetPhysicalConfigCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PLUGIN_ADDRESSES:
                            res2 = new GetPluginAddressesCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_SETTABLE_PARAMS:
                            res2 = new GetSettableParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATIC_RAM_DATA:
                            res2 = new GetStaticRamDataCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATIC_RAM_INFO:
                            res2 = new GetStaticRamInfoCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATUS:
                            res2 = new GetStatusCmd();
                            res2.decode(buffer, offset);
                            // ((MesgDecoder)(res = new GetStatusCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_WIFI_PARAMS:
                            res2 = new GetWiFiParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.HELLO:
                            res2 = new HelloCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.HOST_COMM_STATUS:
                            res2 = new HostCommStatusCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.INIT_LOGICAL_CONFIG:
                            res2 = new InitLogicalConfigCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.IP_COMM_MESG:
                            res2 = new IPCommCmd();
                            res2.decode(buffer, offset);
                            // ((MesgDecoder)(res = new IPCommCmd())).decode(buffer, offset);

                            break;
                        case MesgTypes.MISCONFIGURED_STATUS:
                            res2 = new MisconfiguredStatusCmd();
                            res2.decode(buffer, offset);
                            break;
                        //case MesgTypes.PLAP_CLEAR_STATS:
                        //	((MesgDecoder)(res = new PlapClearStatsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_FIND:
                        //	((MesgDecoder)(res = new PlapFindCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_PARAMS:
                        //	((MesgDecoder)(res = new PlapGetParamsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_BAR_TABLE:
                        //	((MesgDecoder)(res = new PlapGetBarTableCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_STATUS:
                        //	((MesgDecoder)(res = new PlapGetStatusCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_TRACE_MASK:
                        //	((MesgDecoder)(res = new PlapGetTraceMaskCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_RESET_CONFIRM:
                        //	((MesgDecoder)(res = new PlapResetConfirmCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_RESET_REQUEST:
                        //	((MesgDecoder)(res = new PlapResetRequestCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SAVE_PARAMS:
                        //	((MesgDecoder)(res = new PlapSaveParamsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SET_PARAMS:
                        //	((MesgDecoder)(res = new PlapSetParamsCmd())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SET_TRACE_MASK:
                        //	((MesgDecoder)(res = new PlapSetTraceMaskCmd())).decode(buffer, offset);
                        //	break;
                        case MesgTypes.POWER_STATUS:
                            res2 = new PowerStatusCmd();
                            res2.decode(buffer, offset);
                            //((MesgDecoder)(res = new PowerStatusCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.PUT_BAR_EVENT:
                            res2 = new PutBarEventCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.PUT_EXTERNAL_EVENT:
                            res2 = new PutExternalEventCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_CREATE:
                            res2 = new RecordCreateCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_FIND:
                            res2 = new RecordFindCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_READ:
                            res2 = new RecordReadCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_SWAP:
                            res2 = new RecordSwapCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_WRITE:
                            res2 = new RecordWriteCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.REFILL_LED:
                            res2 = new RefillLedCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.REFILLING_STATUS:
                            res2 = new RefillingStatusCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.REGISTER_BAR:
                            res2 = new RegisterBarCmd();
                            res2.decode(buffer, offset);
                            // ((MesgDecoder)(res = new RegisterBarCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.RESET:
                            res2 = new ResetCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.REWIND_EVENT_SPOOLER:
                            res2 = new RewindEventSpoolerCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SAVE_CONFIG:
                            res2 = new SaveConfigCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SAVE_SETTABLE_PARAMS:
                            res2 = new SaveSettableParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SEND_BROADCAST:
                            res2 = new SendBroadcastCmd();
                            res2.decode(buffer, offset);
                            //((MesgDecoder)(res = new SendBroadcastCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.SEND_TO_PHYSICAL:
                            res2 = new SendToPhysicalCmd();
                            res2.decode(buffer, offset);
                            //((MesgDecoder)(res = new SendToPhysicalCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_BLUETOOTH_ADDRESS:
                            res2 = new SetBluetoothAddressCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SET_GIP_POWER:
                            res2 = new SetGipPowerCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LIGHT_LEVELS:
                            res2 = new SetLightLevelsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LOCK_INTENTION:
                            res2 = new SetLockIntentionCmd();
                            res2.decode(buffer, offset);
                            //((MesgDecoder)(res = new SetLockIntentionCmd())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LOGICAL_CONFIG:
                            res2 = new SetLogicalConfigCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SET_PARAMS:
                            res2 = new SetParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SET_VEND_TIME:
                            res2 = new SetVendTimeCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.SET_WIFI_PARAMS:
                            res2 = new SetWiFiParamsCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.VIRTUAL_REFILLING:
                            res2 = new VirtualRefillingCmd();
                            res2.decode(buffer, offset);
                            break;
                        case MesgTypes.WARM_RESET:
                            res2 = new WarmResetCmd();
                            res2.decode(buffer, offset);
                            break;
                            //default:
                            //	throw new BadMesgTypeException();
                    }
                }
                else
                {
                    //throw new NotACommandException();
                }
            }

            return res2;
        }
        public override string ToString()
		{
			return "SmallCmd:" + base.ToString();
		}

		public override string traceString()
		{
			return MesgTypes.mesgTypeName(getType()) + "[" + Mesg.traceString(myData) + "]";
		}

        //public static implicit operator SmallCmd<SmallReply>(AcknowledgeEventsCmd v)
        //{
        //    SmallCmd<SmallReply> test = new SmallCmd<SmallReply>();
        //    v.decode(mybufferset2, myoffset2);
        //    test.myData = v.myData;
        //    return test;
        //    throw new NotImplementedException();
        //}

        //public static implicit operator SmallCmd<SmallReply>(GetStatusCmd v)
        //{
        //    throw new NotImplementedException();
        //}

        //public static implicit operator SmallCmd<SmallReply>(HelloCmd v)
        //{
        //    throw new NotImplementedException();
        //}

        public static implicit operator
            SmallCmd<SmallReply>(IPCommCmd v)
        {
           
            SmallCmd<SmallReply> test = new SmallCmd<SmallReply>();
            v.decode(mybufferset2, myoffset2);
            test.myData = v.myData;
            return test;

			throw new NotImplementedException();
		}

        public static implicit operator SmallCmd<SmallReply>(GetStatusCmd v)
        {
            SmallCmd<SmallReply> test = new SmallCmd<SmallReply>();
            v.decode(mybufferset2, myoffset2);
            test.myData = v.myData;
            return test;
            throw new NotImplementedException();
        }

        public static implicit operator SmallCmd<SmallReply>(SendToPhysicalCmd v)
        {
            SmallCmd<SmallReply> test = new SmallCmd<SmallReply>();
            v.decode(mybufferset2, myoffset2);
            test.myData = v.myData;
            return test;
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns the reply type corresponding to this message<br/> </summary>
        /// <returns> the reply type  </returns>
        //public virtual SmallCmd<SmallReply> getReplyType()
        //{
        //          string cmdName = this.GetType().FullName;
        //          //Debug.Assert(cmdName.EndsWith("Cmd", StringComparison.Ordinal), cmdName);
        //          string replyName = cmdName.Substring(0, cmdName.LastIndexOf("Cmd", StringComparison.Ordinal)) + "Reply";
        //          try
        //          {
        //              return (SmallCmd<SmallReply>).GetType(replyName);
        //          }
        //          catch (Exception e)
        //          {
        //              throw new Exception("Cannot find class " + replyName, e.InnerException);
        //          }

        //      }


    } // end class SmallCmd


}