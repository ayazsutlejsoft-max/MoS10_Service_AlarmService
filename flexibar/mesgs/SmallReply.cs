

using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
  
    /// <summary>
    /// Reply message with 1-sbyte size field.
    /// </summary>
    public class SmallReply : SmallMesg
	{
		public SmallReply() : base()
		{
			myIsReply = true;
		}

		public SmallReply(int type) : base(type)
		{
			myIsReply = true;
		}

		public SmallReply(int type, int result) : base(type, result)
		{
			myIsReply = true;
		}

		public SmallReply(int type, int result, object data) : base(type, result, data)
		{
			myIsReply = true;
		}

		public const int HEADER_SIZE = SmallCmd<SmallReply>.HEADER_SIZE;

        public int Result { get; internal set; }

        public static SmallReply getEmptyReply(SmallCmd<SmallReply> cmd)
		{
			return getEmptyReply(cmd.getType(), MesgResults.OK);
		}

		public static SmallReply getEmptyReply(SmallCmd<SmallReply> cmd, int result)
		{
			return new SmallReply(cmd.getType(), result);
		}

		public static SmallReply getEmptyReply(int type, int result)
		{
			return new SmallReply(type,result);
		}

		/// <returns> a SmallReply decoded from buffer[offset...]. This will never be
		/// null; it will always be possible to call Mesg::getResult(). Only if that returns
		/// OK, should Mesg::getData() be called. </returns>
		/// <exception cref="ClassNotFoundException">  </exception>

//ORIGINAL LINE: public static SmallReply decodeMesg(sbyte[] buffer, int offset) throws UndecodableFlexibarMesgException
	
		public static SmallReply decodeMesg(sbyte[] buffer, int offset)
		{
            SmallReply res = new SmallReply();

            int result = res.decode(buffer, offset);

            if (res.isReply())
            {
                if (res.getType() == MesgTypes.SEND_TO_PHYSICAL)
                {
                    ((MesgDecoder)(res = new SendToPhysicalReply())).decode(buffer, offset);
                }
                //else
                //{
                else if (res.getType() == MesgTypes.GET_EVENTS)
                {
                    ((MesgDecoder)(res = new GetEventsReply())).decode(buffer, offset);
                }
                //else
                //{
                else if (res.getType() == MesgTypes.SEND_BROADCAST)
                {
                    ((MesgDecoder)(res = new SendBroadcastReply())).decode(buffer, offset);
                }
                else if (res.getType() == MesgTypes.IP_COMM_MESG)
                {
                    ((MesgDecoder)(res = new IPCommReply())).decode(buffer, offset);
                }                
                else if (!MesgResults.isError(result))
                {
                    switch (res.getType())
                    {
                        case MesgTypes.ACKNOWLEDGE_EVENTS:
                            ((MesgDecoder)(res = new AcknowledgeEventsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.BLUETOOTH_TEST:
                            ((MesgDecoder)(res = new BluetoothTestReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_HOST_COMM_STATS:
                            ((MesgDecoder)(res = new ClearHostCommStatsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_LOCK_FAULT:
                            ((MesgDecoder)(res = new ClearLockFaultReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_RESET_FLAG:
                            ((MesgDecoder)(res = new ClearResetFlagReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_STATS:
                            ((MesgDecoder)(res = new ClearStatsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.COLD_RESET:
                            ((MesgDecoder)(res = new ColdResetReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.DIRECT_CONNECTED_STATUS:
                            ((MesgDecoder)(res = new DirectConnectedStatusReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.EVENTS_FROM_BAR:
                            ((MesgDecoder)(res = new EventsFromBarReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_BANKED_RAM_DATA:
                            ((MesgDecoder)(res = new GetBankedRamDataReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_BAR_TIME:
                            ((MesgDecoder)(res = new GetBarTimeReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_CONFIG_INFO:
                            ((MesgDecoder)(res = new GetConfigInfoReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FIRST_EVENT:
                            ((MesgDecoder)(res = new GetFirstEventReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FIXED_PARAMS:
                            ((MesgDecoder)(res = new GetFixedParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FLASH:
                            ((MesgDecoder)(res = new GetFlashReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_HOST_COMM_STATS:
                            ((MesgDecoder)(res = new GetHostCommStatsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_LOGICAL_CONFIG:
                            ((MesgDecoder)(res = new GetLogicalConfigReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_MODEL_NAME:
                            ((MesgDecoder)(res = new GetModelNameReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_MODULE_DATE:
                            ((MesgDecoder)(res = new GetModuleDateReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_NEXT_EVENT:
                            ((MesgDecoder)(res = new GetNextEventReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PARAMS:
                            ((MesgDecoder)(res = new GetParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PHYSICAL_CONFIG:
                            ((MesgDecoder)(res = new GetPhysicalConfigReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PLUGIN_ADDRESSES:
                            ((MesgDecoder)(res = new GetPluginAddressesReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_SETTABLE_PARAMS:
                            ((MesgDecoder)(res = new GetSettableParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATIC_RAM_DATA:
                            ((MesgDecoder)(res = new GetStaticRamDataReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATIC_RAM_INFO:
                            ((MesgDecoder)(res = new GetStaticRamInfoReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATUS:
                            ((MesgDecoder)(res = new GetStatusReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.HOST_COMM_STATUS:
                            ((MesgDecoder)(res = new HostCommStatusReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_WIFI_PARAMS:
                            ((MesgDecoder)(res = new GetWiFiParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.HELLO:
                            ((MesgDecoder)(res = new HelloReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.INIT_LOGICAL_CONFIG:
                            ((MesgDecoder)(res = new InitLogicalConfigReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.MISCONFIGURED_STATUS:
                            ((MesgDecoder)(res = new MisconfiguredStatusReply())).decode(buffer, offset);
                            break;
                        //case MesgTypes.PLAP_CLEAR_STATS:
                        //	((MesgDecoder)(res = new PlapClearStatsReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_FIND:
                        //	((MesgDecoder)(res = new PlapFindReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_PARAMS:
                        //	((MesgDecoder)(res = new PlapGetParamsReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_BAR_TABLE:
                        //	((MesgDecoder)(res = new PlapGetBarTableReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_STATUS:
                        //	((MesgDecoder)(res = new PlapGetStatusReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_TRACE_MASK:
                        //	((MesgDecoder)(res = new PlapGetTraceMaskReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_RESET_REQUEST:
                        //	((MesgDecoder)(res = new PlapResetRequestReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_RESET_CONFIRM:
                        //	((MesgDecoder)(res = new PlapResetConfirmReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SAVE_PARAMS:
                        //	((MesgDecoder)(res = new PlapSaveParamsReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SET_PARAMS:
                        //	((MesgDecoder)(res = new PlapSetParamsReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SET_TRACE_MASK:
                        //	((MesgDecoder)(res = new PlapSetTraceMaskReply())).decode(buffer, offset);
                        //	break;
                        case MesgTypes.POWER_STATUS:
                            ((MesgDecoder)(res = new PowerStatusReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.PUT_BAR_EVENT:
                            ((MesgDecoder)(res = new PutBarEventReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.PUT_EXTERNAL_EVENT:
                            ((MesgDecoder)(res = new PutExternalEventReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_CREATE:
                            ((MesgDecoder)(res = new RecordCreateReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_FIND:
                            ((MesgDecoder)(res = new RecordFindReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_READ:
                            ((MesgDecoder)(res = new RecordReadReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_SWAP:
                            ((MesgDecoder)(res = new RecordSwapReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_WRITE:
                            ((MesgDecoder)(res = new RecordWriteReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.REFILL_LED:
                            ((MesgDecoder)(res = new RefillLedReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.REFILLING_STATUS:
                            ((MesgDecoder)(res = new RefillingStatusReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.REGISTER_BAR:
                            ((MesgDecoder)(res = new RegisterBarReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RESET:
                            ((MesgDecoder)(res = new ResetReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.REWIND_EVENT_SPOOLER:
                            ((MesgDecoder)(res = new RewindEventSpoolerReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SAVE_CONFIG:
                            ((MesgDecoder)(res = new SaveConfigReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SAVE_SETTABLE_PARAMS:
                            ((MesgDecoder)(res = new SaveSettableParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_BLUETOOTH_ADDRESS:
                            ((MesgDecoder)(res = new SetBluetoothAddressReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_GIP_POWER:
                            ((MesgDecoder)(res = new SetGipPowerReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LIGHT_LEVELS:
                            ((MesgDecoder)(res = new SetLightLevelsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LOCK_INTENTION:
                            ((MesgDecoder)(res = new SetLockIntentionReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LOGICAL_CONFIG:
                            ((MesgDecoder)(res = new SetLogicalConfigReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_PARAMS:
                            ((MesgDecoder)(res = new SetParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_VEND_TIME:
                            ((MesgDecoder)(res = new SetVendTimeReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_WIFI_PARAMS:
                            ((MesgDecoder)(res = new SetWiFiParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.VIRTUAL_REFILLING:
                            ((MesgDecoder)(res = new VirtualRefillingReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.WARM_RESET:
                            ((MesgDecoder)(res = new WarmResetReply())).decode(buffer, offset);
                            break;
                            //default:
                            //	throw new BadMesgTypeException();
                    }
                }
                else
                {
                    // Instantiate a subclass of SmallReply so that the reply object's type corresponds to the sent command.
                    string className = "FlexiBarStub4.flexibar.mesgs" + MesgTypes.mesgClassName(res.getType()) + "Reply";
                    try
                    {

                        SmallReply sr = (SmallReply)System.Activator.CreateInstance(System.Type.GetType(className));
                        sr.setResult(res.getResult());
                        sr.setSeqN(res.getSeqN());
                        res = sr;
                    }
                    catch (Exception)
                    {
                        //throw new BadMesgTypeException();
                    }
                }

            }

            else
            {
                //throw new NotAReplyException();
            }
            return res;
        }
        public static SmallReply decodeMesg(sbyte[] buffer, int offset, bool blnregister)
        {
            SmallReply res = new SmallReply();

            int result = res.decode(buffer, offset);

            if (res.isReply())
            {
                if (res.getType() == MesgTypes.SEND_TO_PHYSICAL)
                {
                    ((MesgDecoder)(res = new SendToPhysicalReply())).decode(buffer, offset);
                }
                //else
                //{
                else if (res.getType() == MesgTypes.GET_EVENTS)
                {
                    ((MesgDecoder)(res = new GetEventsReply())).decode(buffer, offset);
                }
                //else
                //{
                else if (res.getType() == MesgTypes.SEND_BROADCAST)
                {
                    ((MesgDecoder)(res = new SendBroadcastReply())).decode(buffer, offset);
                }
                else if (res.getType() == MesgTypes.IP_COMM_MESG)
                {
                    ((MesgDecoder)(res = new IPCommReply())).decode(buffer, offset);
                }
                else if (!MesgResults.isError(result))
                {
                    switch (res.getType())
                    {
                        case MesgTypes.ACKNOWLEDGE_EVENTS:
                            ((MesgDecoder)(res = new AcknowledgeEventsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.BLUETOOTH_TEST:
                            ((MesgDecoder)(res = new BluetoothTestReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_HOST_COMM_STATS:
                            ((MesgDecoder)(res = new ClearHostCommStatsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_LOCK_FAULT:
                            ((MesgDecoder)(res = new ClearLockFaultReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_RESET_FLAG:
                            ((MesgDecoder)(res = new ClearResetFlagReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.CLEAR_STATS:
                            ((MesgDecoder)(res = new ClearStatsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.COLD_RESET:
                            ((MesgDecoder)(res = new ColdResetReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.DIRECT_CONNECTED_STATUS:
                            ((MesgDecoder)(res = new DirectConnectedStatusReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.EVENTS_FROM_BAR:
                            ((MesgDecoder)(res = new EventsFromBarReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_BANKED_RAM_DATA:
                            ((MesgDecoder)(res = new GetBankedRamDataReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_BAR_TIME:
                            ((MesgDecoder)(res = new GetBarTimeReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_CONFIG_INFO:
                            ((MesgDecoder)(res = new GetConfigInfoReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FIRST_EVENT:
                            ((MesgDecoder)(res = new GetFirstEventReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FIXED_PARAMS:
                            ((MesgDecoder)(res = new GetFixedParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_FLASH:
                            ((MesgDecoder)(res = new GetFlashReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_HOST_COMM_STATS:
                            ((MesgDecoder)(res = new GetHostCommStatsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_LOGICAL_CONFIG:
                            ((MesgDecoder)(res = new GetLogicalConfigReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_MODEL_NAME:
                            ((MesgDecoder)(res = new GetModelNameReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_MODULE_DATE:
                            ((MesgDecoder)(res = new GetModuleDateReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_NEXT_EVENT:
                            ((MesgDecoder)(res = new GetNextEventReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PARAMS:
                            ((MesgDecoder)(res = new GetParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PHYSICAL_CONFIG:
                            ((MesgDecoder)(res = new GetPhysicalConfigReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_PLUGIN_ADDRESSES:
                            ((MesgDecoder)(res = new GetPluginAddressesReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_SETTABLE_PARAMS:
                            ((MesgDecoder)(res = new GetSettableParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATIC_RAM_DATA:
                            ((MesgDecoder)(res = new GetStaticRamDataReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATIC_RAM_INFO:
                            ((MesgDecoder)(res = new GetStaticRamInfoReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_STATUS:
                            ((MesgDecoder)(res = new GetStatusReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.HOST_COMM_STATUS:
                            ((MesgDecoder)(res = new HostCommStatusReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.GET_WIFI_PARAMS:
                            ((MesgDecoder)(res = new GetWiFiParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.HELLO:
                            ((MesgDecoder)(res = new HelloReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.INIT_LOGICAL_CONFIG:
                            ((MesgDecoder)(res = new InitLogicalConfigReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.MISCONFIGURED_STATUS:
                            ((MesgDecoder)(res = new MisconfiguredStatusReply())).decode(buffer, offset);
                            break;
                        //case MesgTypes.PLAP_CLEAR_STATS:
                        //	((MesgDecoder)(res = new PlapClearStatsReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_FIND:
                        //	((MesgDecoder)(res = new PlapFindReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_PARAMS:
                        //	((MesgDecoder)(res = new PlapGetParamsReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_BAR_TABLE:
                        //	((MesgDecoder)(res = new PlapGetBarTableReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_STATUS:
                        //	((MesgDecoder)(res = new PlapGetStatusReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_GET_TRACE_MASK:
                        //	((MesgDecoder)(res = new PlapGetTraceMaskReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_RESET_REQUEST:
                        //	((MesgDecoder)(res = new PlapResetRequestReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_RESET_CONFIRM:
                        //	((MesgDecoder)(res = new PlapResetConfirmReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SAVE_PARAMS:
                        //	((MesgDecoder)(res = new PlapSaveParamsReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SET_PARAMS:
                        //	((MesgDecoder)(res = new PlapSetParamsReply())).decode(buffer, offset);
                        //	break;
                        //case MesgTypes.PLAP_SET_TRACE_MASK:
                        //	((MesgDecoder)(res = new PlapSetTraceMaskReply())).decode(buffer, offset);
                        //	break;
                        case MesgTypes.POWER_STATUS:
                            ((MesgDecoder)(res = new PowerStatusReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.PUT_BAR_EVENT:
                            ((MesgDecoder)(res = new PutBarEventReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.PUT_EXTERNAL_EVENT:
                            ((MesgDecoder)(res = new PutExternalEventReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_CREATE:
                            ((MesgDecoder)(res = new RecordCreateReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_FIND:
                            ((MesgDecoder)(res = new RecordFindReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_READ:
                            ((MesgDecoder)(res = new RecordReadReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_SWAP:
                            ((MesgDecoder)(res = new RecordSwapReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RECORD_WRITE:
                            ((MesgDecoder)(res = new RecordWriteReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.REFILL_LED:
                            ((MesgDecoder)(res = new RefillLedReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.REFILLING_STATUS:
                            ((MesgDecoder)(res = new RefillingStatusReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.REGISTER_BAR:
                            ((MesgDecoder)(res = new RegisterBarReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.RESET:
                            ((MesgDecoder)(res = new ResetReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.REWIND_EVENT_SPOOLER:
                            ((MesgDecoder)(res = new RewindEventSpoolerReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SAVE_CONFIG:
                            ((MesgDecoder)(res = new SaveConfigReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SAVE_SETTABLE_PARAMS:
                            ((MesgDecoder)(res = new SaveSettableParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_BLUETOOTH_ADDRESS:
                            ((MesgDecoder)(res = new SetBluetoothAddressReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_GIP_POWER:
                            ((MesgDecoder)(res = new SetGipPowerReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LIGHT_LEVELS:
                            ((MesgDecoder)(res = new SetLightLevelsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LOCK_INTENTION:
                            ((MesgDecoder)(res = new SetLockIntentionReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_LOGICAL_CONFIG:
                            ((MesgDecoder)(res = new SetLogicalConfigReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_PARAMS:
                            ((MesgDecoder)(res = new SetParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_VEND_TIME:
                            ((MesgDecoder)(res = new SetVendTimeReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.SET_WIFI_PARAMS:
                            ((MesgDecoder)(res = new SetWiFiParamsReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.VIRTUAL_REFILLING:
                            ((MesgDecoder)(res = new VirtualRefillingReply())).decode(buffer, offset);
                            break;
                        case MesgTypes.WARM_RESET:
                            ((MesgDecoder)(res = new WarmResetReply())).decode(buffer, offset);
                            break;
                            //default:
                            //	throw new BadMesgTypeException();
                    }
                }
                else
                {
                    // Instantiate a subclass of SmallReply so that the reply object's type corresponds to the sent command.
                    string className = "FlexiBarStub4.flexibar.mesgs" + MesgTypes.mesgClassName(res.getType()) + "Reply";
                    try
                    {

                        SmallReply sr = (SmallReply)System.Activator.CreateInstance(System.Type.GetType(className));
                        sr.setResult(res.getResult());
                        sr.setSeqN(res.getSeqN());
                        res = sr;
                    }
                    catch (Exception)
                    {
                        //throw new BadMesgTypeException();
                    }
                }

            }

            else
            {
                //throw new NotAReplyException();
            }
            return res;
        }
        public override string ToString()
        {
            return "SmallReply:" + base.ToString();
        }


        public override string traceString()
        {
            return MesgTypes.mesgTypeName(getType()) + "[" + "result=" + MesgResults.mesgResultName(myResult) + Mesg.traceString(myData) + "]";
        }
		
	} // end class SmallReply


}