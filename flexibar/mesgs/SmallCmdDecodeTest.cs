using FlexiBarStub4.flexibar.barcommadapter;
using FlexiBarStub4.flexibar.util;
using System.Diagnostics;
using System.Net;

namespace FlexiBarStub4.flexibar.mesgs
{


    /// RD - 07/08/2022        
    /// <summary>
    /// Unit tests of SmallCmd decoding -     
    /// </summary>
    public class SmallCmdDecodeTest
	{


		public virtual void test01()
		{
			smallCmdDecodeMesg("01 00 03 01 02 03",
				AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(AcknowledgeEventsCmd),
				new MakeParam("result", MesgResults.OK), new MakeParam("size", 3),
				new MakeParam("AckEventId", 0x030201)
			   ));
		
			
		}

        
        
        //		public virtual void test04()
        //		{
        //			smallCmdDecodeMesg("04 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ClearLockFaultCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //		public virtual void test05()
        //		{
        //			smallCmdDecodeMesg("05 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ClearResetFlagCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //		public virtual void test06()
        //		{
        //			smallCmdDecodeMesg("06 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ClearStatsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        
        public virtual void test07()
        {          
            

            smallCmdDecodeMesg(
            "07 00 00",
            AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ColdResetCmd),
				new MakeParam("result", MesgResults.OK),
				new MakeParam("size",0)
			));
        }

        
        //		public virtual void test08()
        //		{
        //			smallCmdDecodeMesg("08 00 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(DirectConnectedStatusCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 1), new MakeParam("IsConnected", 1)
        //			   ));
        //		}

        
        //		public virtual void test09()
        //		{
        //			smallCmdDecodeMesg("09 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetBarTimeCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //		public virtual void test0a()
        //		{
        //			smallCmdDecodeMesg("0a 00 08 aa bb 12 34 56 78 9a bc", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetEventsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 8), new MakeParam("barAddress", 0x00aabb), new MakeParam("FirstEventId", 0x563412), new MakeParam("AckEventId", 0xbc9a78)
        //			   ));
        //		}

        
        //		public virtual void test0d()
        //		{
        //			smallCmdDecodeMesg("0d 00 01 02", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetLogicalConfigCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 1), new MakeParam("FirstUnitN", 2)
        //			   ));
        //		}

        
        //		public virtual void test0e()
        //		{
        //			smallCmdDecodeMesg("0e 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetModelNameCmd), new MakeParam("result", MesgResults.OK)
        //			   ));
        //		}
               
        
        //		public virtual void test0f()
        //		{
        //			smallCmdDecodeMesg("0f 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetNextEventCmd), new MakeParam("result", MesgResults.OK)
        //			   ));
        //		}

        //		public virtual void test10()
        //		{
        //			smallCmdDecodeMesg("10 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsCmd), new MakeParam("result", MesgResults.OK)
        //			   ));
        //		}

        //		public virtual void test11()
        //		{
        //			smallCmdDecodeMesg("11 00 01 02", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetPhysicalConfigCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 1), new MakeParam("FirstPluginN", 2)
        //			   ));
        //		}

        //		public virtual void test12()
        //		{
        //			smallCmdDecodeMesg("12 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetPluginAddressesCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        //		public virtual void test13()
        //		{
        //			smallCmdDecodeMesg("13 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        //		public virtual void test14()
        //		{
        //			smallCmdDecodeMesg("14 00 03 01 34 56", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStaticRamDataCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 3), new MakeParam("RamBank", 1), new MakeParam("RamOffset", 0x3456)
        //			   ));
        //		}

        //		public virtual void test15()
        //		{
        //			smallCmdDecodeMesg("15 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStaticRamInfoCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        //		public virtual void test16()
        //		{
        //			smallCmdDecodeMesg("16 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        //		public virtual void test17()
        //		{
        //			smallCmdDecodeMesg("17 00 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(HostCommStatusCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 1), new MakeParam("CommFailed", 1)
        //			   ));
        //		}

        //		public virtual void test18()
        //		{
        //			smallCmdDecodeMesg("18 00 05 31 32 33 34 35", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(InitLogicalConfigCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 5), new MakeParam("ModelName", "12345")
        //			   ));
        //		}

        //		public virtual void test19()
        //		{
        //			smallCmdDecodeMesg("19 00 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(MisconfiguredStatusCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 1), new MakeParam("IsMisconfigured", 1)
        //			   ));
        //		}

        //		public virtual void test1a()
        //		{
        //			smallCmdDecodeMesg("1a 00 02 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(PowerStatusCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("MainsHasFailed", 1), new MakeParam("BatteryIsLow", 1)
        //			   ));
        //		}

        //		public virtual void test1b()
        //		{
        //			smallCmdDecodeMesg("1b 00 03 07 02 06", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(PutBarEventCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 3), new MakeParam("data", make(typeof(ShelfEventData), new MakeParam("SubCode", 2), new MakeParam("SensorN", 6)
        //					   ))));
        //		}

        //		public virtual void test1c()
        //		{
        //			smallCmdDecodeMesg("1c 00 12 31 32 33 34 35 36 37 38 39 30 31 32 33 34 35 36 00 64", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RecordCreateCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x12), new MakeParam("myRecordName", "1234567890123456"), new MakeParam("RecordSize", 100)
        //			   ));
        //		}

        //		public virtual void test1d()
        //		{
        //			smallCmdDecodeMesg("1d 00 10 31 32 33 34 35 36 37 38 39 30 31 32 33 34 35 36", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RecordFindCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x10), new MakeParam("myRecordName", "1234567890123456")
        //			   ));
        //		}

        //		public virtual void test1e()
        //		{
        //			smallCmdDecodeMesg("1e 00 04 0a 00 20 15", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RecordReadCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 4), new MakeParam("RecordNumber", 10), new MakeParam("RecordOffset", 0x20), new MakeParam("RecordReadSize", 0x15)
        //			   ));
        //		}

        //		public virtual void test1f()
        //		{
        //			smallCmdDecodeMesg("1f 00 02 11 22", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RecordSwapCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("RecordNumber1", 0x11), new MakeParam("RecordNumber2", 0x22)
        //			   ));
        //		}

        //		public virtual void test20()
        //		{
        //			smallCmdDecodeMesg("20 00 0b 11 22 33 01 02 03 04 05 06 07 08", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RecordWriteCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x0b), new MakeParam("RecordNumber", 0x11), new MakeParam("RecordOffset", 0x2233), new MakeParam("RecordData", parseHexBytes("01 02 03 04 05 06 07 08"))
        //			   ));
        //		}

        //		public virtual void test21()
        //		{
        //			smallCmdDecodeMesg("21 00 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RefillingStatusCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 1), new MakeParam("Refilling", 1)
        //			   ));
        //		}

        //		public virtual void test22()
        //		{
        //			smallCmdDecodeMesg("22 00 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RefillLedCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 1), new MakeParam("RefillLedOn", 1)
        //			   ));
        //		}

        
        //		public virtual void test23()
        //		{
        //			smallCmdDecodeMesg("23 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ResetCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        //		public virtual void test24()
        //		{
        //			smallCmdDecodeMesg("24 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SaveConfigCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        //		public virtual void test25()
        //		{
        //			smallCmdDecodeMesg("25 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SaveSettableParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        //		public virtual void test26()
        //		{
        //			smallCmdDecodeMesg("26 00 06 12 34 38 00 01 14", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SendBroadcastCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 6), new MakeParam("barAddress", 0x1234), new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetVendTimeCmd), new MakeParam("result", MesgResults.OK), new MakeParam("VendTime", 20)
        //					   ))));
        //		}

        //		public virtual void test27()
        //		{
        //			smallCmdDecodeMesg("27 00 03 56 34 12", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFirstEventCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 3), new MakeParam("FirstEventId", 0x123456)
        //			   ));
        //		}

        //		public virtual void test28()
        //		{
        //			smallCmdDecodeMesg("28 00 07 12 34 02 03 16 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SendToPhysicalCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 7), new MakeParam("BarAddress", 0x1234), new MakeParam("GipN", 2), new MakeParam("PluginAddress", 3), new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //					   ))));
        //		}

        //		public virtual void test29()
        //		{
        //			smallCmdDecodeMesg("29 00 04 02 03 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLockIntentionCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 4), new MakeParam("IntendedState", SetLockIntentionCmd.INTENDED_LOCKED), new MakeParam("Requestor", SetLockIntentionCmd.REQ_FROM_COMM_FAIL), new MakeParam("Timeout", 0x1234)
        //			   ));
        //		}

        //		public virtual void test2a()
        //		{
        //			smallCmdDecodeMesg("2a 00 0a 01 01 02 03 04 05 06 07 08 09", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLogicalConfigCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x0a), new MakeParam("StartUnitN", 1), new MakeParam("LogicalUnits", Arrays.asList(new int[] {1, 2, 3, 4, 5, 6, 7, 8, 9}))
        //			   ));
        //		}

        //		public virtual void test2bA()
        //		{
        //			smallCmdDecodeMesg("2b 00 02 11 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("data", make(typeof(ChillerSettableParams), new MakeParam("version", 1)
        //					   ))));
        //		}

        //		public virtual void test2bB()
        //		{
        //			smallCmdDecodeMesg("2b 00 02 02 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("data", make(typeof(ConfigSettableParams), new MakeParam("version", 1)
        //					   ))));
        //		}

        //		public virtual void test2bC()
        //		{
        //			smallCmdDecodeMesg("2b 00 02 01 02", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("data", make(typeof(DataStoreSettableParams), new MakeParam("version", 2)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bD()
        //		{
        //			smallCmdDecodeMesg("2b 00 0c 10 02 11 22 33 44 55 66 77 01 88 99", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x0c), new MakeParam("data", make(typeof(DoorSettableParams), new MakeParam("version", 2), new MakeParam("DoorCloseDelay", 0x11), new MakeParam("MaxLockingTime", 0x22), new MakeParam("MaxUnlockingTime", 0x33), new MakeParam("ExtraLockingTime", 0x44), new MakeParam("ExtraUnlockingTime", 0x55), new MakeParam("LockOnMainsFailTime", 0x66), new MakeParam("LockOnCommFailTime", 0x77), new MakeParam("UnlockOnOpen", true), new MakeParam("InteriorLightLevel", 0x088), new MakeParam("ExteriorLightLevel", 0x099)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bE()
        //		{
        //			smallCmdDecodeMesg("2b 00 12 03 02 31 32 33 34 35 36 37 38 39 30 31 32 33 34 35 36", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x12), new MakeParam("data", make(typeof(GlobalSettableParams), new MakeParam("version", 2), new MakeParam("BarID", "1234567890123456")
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bF()
        //		{
        //			smallCmdDecodeMesg("2b 00 03 0d 02 55", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 3), new MakeParam("data", make(typeof(BluetoothCommSettableParams), new MakeParam("version", 2), new MakeParam("HostCommTimeout", 0x55)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bG()
        //		{
        //			smallCmdDecodeMesg("2b 00 06 09 02 12 34 55 66", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 6), new MakeParam("data", make(typeof(CoaxCommSettableParams), new MakeParam("version", 2), new MakeParam("BarAddress", 0x1234), new MakeParam("HostCommTimeout", 0x55), new MakeParam("HostCommFailTime", 0x66)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bH()
        //		{
        //			smallCmdDecodeMesg("2b 00 04 07 02 55 66", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 4), new MakeParam("data", make(typeof(DirectCommSettableParams), new MakeParam("version", 2), new MakeParam("HostCommTimeout", 0x55), new MakeParam("DirectConnectTime", 0x66)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bI()
        //		{
        //			smallCmdDecodeMesg("2b 00 06 08 02 12 34 55 66", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 6), new MakeParam("data", make(typeof(TpCommSettableParams), new MakeParam("version", 2), new MakeParam("BarAddress", 0x1234), new MakeParam("HostCommTimeout", 0x55), new MakeParam("HostCommFailTime", 0x66)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bJ()
        //		{
        //			smallCmdDecodeMesg("2b 00 15 0c 02 11 22 33 44 55 67 68 78 89 12 34 56 78 01 02 03 04 05 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x15), new MakeParam("data", make(typeof(IrShelfSettableParams), new MakeParam("version", 2), new MakeParam("T0", 0x11), new MakeParam("T1", 0x22), new MakeParam("PgaPower1", 0x33), new MakeParam("PgaPower2", 0x44), new MakeParam("CmpPower", 0x55), new MakeParam("Sensitivity", 0x6768), new MakeParam("Inactive", 0x7889), new MakeParam("Pga1GainLow", 0x12), new MakeParam("Pga1GainHigh", 0x34), new MakeParam("Pga2GainLow", 0x56), new MakeParam("Pga2GainHigh", 0x78), new MakeParam("CmpThresholdLow", 0x01), new MakeParam("CmpThresholdHigh", 0x02), new MakeParam("DebounceScans", 0x03), new MakeParam("VendTimeout", 0x04), new MakeParam("OccludeTime", 0x05), new MakeParam("InitialRefillRequired", 1)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bK()
        //		{
        //			smallCmdDecodeMesg("2b 00 0c 14 03 11 22 33 c0 a8 02 03 98 76 55", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x0c), new MakeParam("data", make(typeof(WiPortCommSettableParams), new MakeParam("version", 3), new MakeParam("HostCommTimeout", 0x11), new MakeParam("HostCommFailTime", 0x22), new MakeParam("EventPollTime", 0x33), new MakeParam("HostIPAddress", 0xc0a80203), new MakeParam("HostPort", 0x7698), new MakeParam("RegisterPeriod", 0x55)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bL()
        //		{
        //			smallCmdDecodeMesg("2b 00 0c 13 03 11 22 33 c0 a8 02 03 98 76 55", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x0c), new MakeParam("data", make(typeof(XPortCommSettableParams), new MakeParam("version", 3), new MakeParam("HostCommTimeout", 0x11), new MakeParam("HostCommFailTime", 0x22), new MakeParam("EventPollTime", 0x33), new MakeParam("HostIPAddress", 0xc0a80203), new MakeParam("HostPort", 0x7698), new MakeParam("RegisterPeriod", 0x55)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bM()
        //		{
        //			smallCmdDecodeMesg("2b 00 04 04 02 31 32", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 4), new MakeParam("data", make(typeof(PowerSettableParams), new MakeParam("version", 2), new MakeParam("BatteryThreshold", 0x31), new MakeParam("ShutdownDelay", 0x32)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bN()
        //		{
        //			smallCmdDecodeMesg("2b 00 02 05 02", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("data", make(typeof(RefillSettableParams), new MakeParam("version", 2)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bO()
        //		{
        //			smallCmdDecodeMesg("2b 00 02 12 02", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("data", make(typeof(SafePlaceSettableParams), new MakeParam("version", 2)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bP()
        //		{
        //			smallCmdDecodeMesg("2b 00 02 06 02", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("data", make(typeof(SafeSettableParams), new MakeParam("version", 2)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2bQ()
        //		{
        //			smallCmdDecodeMesg("2b 00 05 7f 02 31 32 33", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 5), new MakeParam("data", make(typeof(TestSettableParams), new MakeParam("version", 2), new MakeParam("SpOne", 0x31), new MakeParam("SpTwo", 0x32), new MakeParam("SpThree", 0x33)
        //					   ))));
        //		}

        
        
        //
        //		public virtual void test2c()
        //		{
        //			smallCmdDecodeMesg("2c 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsCmd), new MakeParam("result", MesgResults.OK)
        //			   ));
        //		}

        
        
        //
        //		public virtual void test2d()
        //		{
        //			smallCmdDecodeMesg("2d 00 03 01 23 45", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(VirtualRefillingCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 3), new MakeParam("Refilling", 1), new MakeParam("Timeout", 0x2345)
        //			   ));
        //		}

        
        //		public virtual void test2e()
        //		{
        //			smallCmdDecodeMesg("2e 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(WarmResetCmd), new MakeParam("result", MesgResults.OK)
        //			   ));
        //		}

        
        //		public virtual void test2f()
        //		{
        //			smallCmdDecodeMesg("2f 00 02 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFlashCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("FlashAddress", 0x1234)
        //			   ));
        //		}

        
        //		public virtual void test30()
        //		{
        //			smallCmdDecodeMesg("30 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetConfigInfoCmd), new MakeParam("result", MesgResults.OK)
        //			   ));
        //		}

        
        //		public virtual void test31()
        //		{
        //			smallCmdDecodeMesg("31 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(PutExternalEventCmd), new MakeParam("result", MesgResults.OK)
        //			   ));
        //		}

        
        //		public virtual void test32()
        //		{
        //			smallCmdDecodeMesg("32 00 04 01 08 01 07", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLightLevelsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 4), new MakeParam("InteriorChange", 1), new MakeParam("InteriorLevel", 8), new MakeParam("ExteriorChange", 1), new MakeParam("ExteriorLevel", 7)
        //			   ));
        //		}

        
        //		public virtual void test34()
        //		{
        //			smallCmdDecodeMesg("34 00 1f 78 56 34 12 02 0c 29 00 00 07 c1 63 0b 00 03 02 09 05 0c 2a 00 00 07 8e 64 0b 00 03 02 08 05", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(EventsFromBarCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x1f), new MakeParam("BarTime", 0x12345678), new MakeParam("NEvents", 2), new MakeParam("EventDataSize", 26), new MakeParam("Events", Arrays.asList(make(typeof(ShelfEvent), "eventSize=12","eventId=0x000029","eventTime=0x000b63c1","gipN=3","gipAddress=2","subCode=9","sensorN=5"), make(typeof(ShelfEvent), "eventSize=12","eventId=0x00002a","eventTime=0x000b648e","gipN=3","gipAddress=2","subCode=8","sensorN=5")))
        //			   ));
        //		}

        
        //		public virtual void test35()
        //		{
        //			smallCmdDecodeMesg("35 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RewindEventSpoolerCmd), new MakeParam("result", MesgResults.OK)
        //			   ));
        //		}

        
        //		public virtual void test36()
        //		{
        //			smallCmdDecodeMesg("36 00 0f 01 01 02 00 00 66 72 65 71 20 31 20 32 0d 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(BluetoothTestCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x0f), new MakeParam("SubCmd", BluetoothTestCmd.FREQ_SUBCMD), new MakeParam("RxFreq", 1), new MakeParam("TxFreq", 2), new MakeParam("Payload", 0), new MakeParam("PacketType", 0), new MakeParam("CmdText", "freq 1 2\x000D\x0000")
        //			   ));
        //		}

        
        //		public virtual void test37()
        //		{
        //			smallCmdDecodeMesg("37 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetModuleDateCmd), new MakeParam("result", MesgResults.OK)
        //			   ));
        //		}

        
        //		public virtual void test38()
        //		{
        //			smallCmdDecodeMesg("38 00 01 14", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetVendTimeCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 1), new MakeParam("VendTime", 20)
        //			   ));
        //		}

        
        //		public virtual void test39()
        //		{
        //			smallCmdDecodeMesg("39 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RegisterBarCmd), new MakeParam("result", MesgResults.OK)
        //			   ));
        //		}

        
        //public virtual void test3a()
        //{
        //	smallCmdDecodeMesg("3a 00 1d 00 01 01 03 00 00 01 00 00 01 03 00 01 01 02 00 6d 69 6e 69 62 61 72 73 31 00 00 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetWiFiParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0x00), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("01 03 00 00 01 00 00 01 03 00 01 01 02 00 6d 69 6e 69 62 61 72 73 31 00 00 00 00"))
        //	   ));

        //	smallCmdDecodeMesg("3a 00 22 1b 01 be 00 1d 36 01 88 99 aa bb cc dd 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetWiFiParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x22), new MakeParam("offset", 0x1b), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("be 00 1d 36 01 88 99 aa bb cc dd 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00"))
        //	   ));

        //	smallCmdDecodeMesg("3a 00 1d 36 01 88 99 aa bb cc dd 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetWiFiParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0x36), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("88 99 aa bb cc dd 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00"))
        //	   ));

        //	smallCmdDecodeMesg("3a 00 1d 51 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetWiFiParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0x51), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00"))
        //	   ));

        //	smallCmdDecodeMesg("3a 00 07 6c 00 00 00 00 b7 d7", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetWiFiParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0x07), new MakeParam("offset", 0x6c), new MakeParam("moreFollows", 0), new MakeParam("paramData", parseHexBytes("00 00 00 b7 d7"))
        //	   ));
        //}

        
        public virtual void test3bA()
		{
                                
			smallCmdDecodeMesg("3b 00 1e " + "31 32 33 34 35 00 00 00 00 00 00 00 00 00 00 00 " + "78 56 34 12 " + "28 00 07 12 34 02 03 " + "16 00 00",
				AllBarToolsUnitTests.AllBarToolsUnitTests.
				makeMesg(typeof(IPCommCmd), 
				new MakeParam("result", MesgResults.OK),
				new MakeParam("size", 0x1e), new MakeParam("BarID", "12345"),
				new MakeParam("seqN", 0x12345678),
				new MakeParam("data", 
				AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SendToPhysicalCmd),
				new MakeParam("result", MesgResults.OK), new MakeParam("size", 7), 
				new MakeParam("barAddress", 0x1234), new MakeParam("gipN", 2), 
				new MakeParam("pluginAddress", 3), 
				new MakeParam("data",
				AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusCmd),
				new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
							   ))))));
		}


        ////ORIGINAL LINE: @Test public void test3bB() throws UndecodableFlexibarMesgException
        //
        //		public virtual void test3bB()
        //		{
        //			smallCmdDecodeMesg("3b 40 d0 31 32 33 34 00 00 00 00 00 00 00 00 00 00 00 00 b6 d0 01 00 " + "34 40 b9 f8 c4 10 00 0e " + "0b 2d 00 00 04 cd c4 10 00 01 06 01 " + "0b 2e 00 00 04 e0 c4 10 00 01 06 02 " + "0c 2f 00 00 07 e0 c4 10 00 02 01 01 01 " + "0c 30 00 00 07 e0 c4 10 00 03 01 01 01 " + "0c 31 00 00 07 e0 c4 10 00 03 02 01 06 " + "0c 32 00 00 07 e0 c4 10 00 02 01 01 02 " + "0c 33 00 00 07 e0 c4 10 00 03 01 01 04 " + "0c 34 00 00 07 e0 c4 10 00 03 02 01 01 " + "0c 35 00 00 07 e0 c4 10 00 02 01 01 03 " + "0c 36 00 00 07 e0 c4 10 00 02 01 01 04 " + "0c 37 00 00 07 e0 c4 10 00 02 01 01 05 " + "0c 38 00 00 07 e0 c4 10 00 02 01 01 06 " + "0c 39 00 00 07 e0 c4 10 00 02 01 01 07 " + "0c 3a 00 00 07 e0 c4 10 00 02 01 01 08", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd), new MakeParam("directConnected", false), new MakeParam("misconfigured", true), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0xd0), new MakeParam("barID", "1234"), new MakeParam("seqN", 0x0001d0b6), new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(EventsFromBarCmd), new MakeParam("directConnected", false), new MakeParam("misconfigured", true), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0xb9), new MakeParam("barTime", 0x0010c4f8), new MakeParam("nEvents", 0x0e), new MakeParam("EventDataSize", 2 * (0x0b + 1) + 12 * (0x0c + 1)), new MakeParam("events", Arrays.asList(new BarEvent[]
        //			{
        //				new RefillEvent(0x0b,0x00002d,0x0010c4cd,1,6,RefillEvent.REFILL_START_EVENT),
        //				new RefillEvent(0x0b,0x00002e,0x0010c4e0,1,6,RefillEvent.REFILL_END_EVENT),
        //				new ShelfEvent(0x0c,0x00002f,0x0010c4e0,2,1,ShelfEvent.SubType.EMPTY.ordinal(),1),
        //				new ShelfEvent(0x0c,0x000030,0x0010c4e0,3,1,ShelfEvent.SubType.EMPTY.ordinal(),1),
        //				new ShelfEvent(0x0c,0x000031,0x0010c4e0,3,2,ShelfEvent.SubType.EMPTY.ordinal(),6),
        //				new ShelfEvent(0x0c,0x000032,0x0010c4e0,2,1,ShelfEvent.SubType.EMPTY.ordinal(),2),
        //				new ShelfEvent(0x0c,0x000033,0x0010c4e0,3,1,ShelfEvent.SubType.EMPTY.ordinal(),4),
        //				new ShelfEvent(0x0c,0x000034,0x0010c4e0,3,2,ShelfEvent.SubType.EMPTY.ordinal(),1),
        //				new ShelfEvent(0x0c,0x000035,0x0010c4e0,2,1,ShelfEvent.SubType.EMPTY.ordinal(),3),
        //				new ShelfEvent(0x0c,0x000036,0x0010c4e0,2,1,ShelfEvent.SubType.EMPTY.ordinal(),4),
        //				new ShelfEvent(0x0c,0x000037,0x0010c4e0,2,1,ShelfEvent.SubType.EMPTY.ordinal(),5),
        //				new ShelfEvent(0x0c,0x000038,0x0010c4e0,2,1,ShelfEvent.SubType.EMPTY.ordinal(),6),
        //				new ShelfEvent(0x0c,0x000039,0x0010c4e0,2,1,ShelfEvent.SubType.EMPTY.ordinal(),7),
        //				new ShelfEvent(0x0c,0x00003a,0x0010c4e0,2,1,ShelfEvent.SubType.EMPTY.ordinal(),8)
        //			}))
        //					   ))));
        //		}



        //
        //		public virtual void test3c()
        //		{
        //			smallCmdDecodeMesg("3c 00 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetGipPowerCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 1), new MakeParam("TurnOn", 1)
        //			   ));
        //		}


        public virtual void test3d()
        {
            smallCmdDecodeMesg("3d 00 02 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(HelloCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("barAddress", 0x1234)
               ));
        }


        //		public virtual void test3e()
        //		{
        //			smallCmdDecodeMesg("3e 00 01 56", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetWiFiParamsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 1), new MakeParam("Offset", 0x56)
        //			   ));
        //		}

        //============================= helpers =============================


        public static void smallCmdDecodeMesg(string cmdBytes, Mesg expectedMesg)
		{
            //Mesg res = SmallCmd<SmallReply>.decodeMesg(AllBarToolsUnitTests.AllBarToolsUnitTests.parseHexBytes(cmdBytes), 0);
            Mesg res = SmallCmd<SmallReply>.decodeMesg(AllBarToolsUnitTests.AllBarToolsUnitTests.parseHexBytes(cmdBytes), 0);
            Debug.Assert(res.isSame(expectedMesg));
			
		}

        public static void smallCmdDecodeMesg_SS()
        {

            //Mesg res = SmallCmd<SmallReply>.decodeMesg(AllBarToolsUnitTests.AllBarToolsUnitTests.parseHexBytes(cmdBytes), 0);
            //Get events
            //string cmdBytes = "3b 00 1f 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 b5 fe 00 00 0a 00 08 00 00 57 00 00 00 00 00 85 01";


            //string cmdBytes = "02 3b 00 1e 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 3e 2e 1b 03 00 28 00 07 00 c9 01 02 09 00 00 b8 43 03";
            //string cmdBytes = "02 3b 00 1e 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 26 00 00 00 28 00 07 00 00 06 01 09 00 00 33 c3 03";
            //string cmdBytes = "02 3b 00 1e 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 3e 2e 1b 03 00 28 00 07 00 c9 01 02 09 00 00 b8 43 03";

            //string cmdBytes = "02 bb 00 17 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 ce f3 1b 03 00 8a 37 00 81 8a 03"; 

            //string cmdBytes = "02 3b 00 1e 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 3e 2e 1b 03 00 28 00 07 00 c9 01 02 09 00 00 b8 43 03";

            //string cmdBytes = "02 3b 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 4c 26 04 00 26 00 09 07 d4 29 00 04 01 00 00 00 fe 10 03";

            //string cmdBytes = "02 3b 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 4c 26 04 00 26 00 09 07 d4 29 00 04 01 00 00 00 fe 10 03";

            //pollig 1
            //string cmdBytes = "02 3b 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 8b f0 00 00 26 00 09 07 d4 29 00 04 02 00 00 00 92 55 03";

            //Mesg res = SmallCmd<SmallReply>.decodeMesg(AllBarToolsUnitTests.AllBarToolsUnitTests.parseHexBytes(cmdBytes), 0);
            //Get events
            //string cmdBytes = "3b 00 1f 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 b5 fe 00 00 0a 00 08 00 00 57 00 00 00 00 00 85 01";
            //pollig 1
            //string cmdBytes = "02 3b 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 8b f0 00 00 26 00 09 07 d4 29 00 04 02 00 00 00 92 55 03";

            //comm test
            string cmdBytes = "02 3b 00 1e 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 28 00 07 00 c9 01 01 09 00 00 c2 af 03";


            //Security Lock
            //string cmdBytes = "02 3b 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 08 d3 00 00 26 00 09 07 d4 29 00 04 02 00 00 00 0c 58 03";

            //Security Unlock
            //string cmdBytes = "02 3b 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 4a d3 00 00 26 00 09 07 d4 29 00 04 01 00 00 00 5b c5 03";


            //initialise 2
            // string cmdBytes = "02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 aa ee 01 00 28 00 07 07 d4 01 1b 03 0e 00 00 38 9d 03";
            //initialise 3
            //string cmdBytes = "02 3b 00 22 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 ad ee 01 00 28 00 0b 07 d4 07 1b 03 32 00 04 01 0a 01 0a 3f 09 03";
            //initialise 4
            //string cmdBytes = "02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 bf ee 01 00 28 00 07 07 d4 01 01 16 00 00 7f 04 03";
            //initialise 5
            // string cmdBytes = "02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 c8 ee 01 00 28 00 07 07 d4 01 02 16 00 00 e4 59 03";


            //string cmdBytes = "02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 4a ef 01 00 28 00 07 07 d4 01 02 2c 00 00 02 e2 03";



            //string cmdBytes = "02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 4a ef 01 00 28 00 07 07 d4 01 02 2c 00 00 02 e2 03";

            //Polling 1
            //string cmdBytes = "02 3b 00 1f 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 93 a6 00 00 0a 00 08 00 00 0f 00 00 00 00 00 6c 3b 03";

            //Polling 2
            //string cmdBytes = "02 3b 00 20 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 c8 a8 00 00 26 00 09 00 c9 29 00 04 02 00 00 00 85 d9 03";

            //Polling 3
            //string cmdBytes = "02 3b 00 1f 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 ce a8 00 00 0a 00 08 00 00 0f 00 00 00 00 00 fa bf 03";

            //string cmdBytes = "02 3b 00 17 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 5c 01 00 00 39 00 00 06 14 03";


            sbyte[] sbytes = AllBarToolsUnitTests.AllBarToolsUnitTests.parseHexBytes(cmdBytes);
            //string[] strArry = cmdBytes.Split(" ");
            //sbyte[] sbytes = new sbyte[strArry.Length];
            //int count = 0;
            //foreach(string str in strArry)
            //{
            //    sbytes[count] = Convert.ToSByte(str);
            //    count++;
            //}
            sbytes = BarFraming.unframe_SS(sbytes);
            
            Mesg res = SmallCmd<SmallReply>.decodeMesg(sbytes, 0);
            string abc = ((System.Delegate)res.decodeResult).Target.ToString();
            //Debug.Assert(res.isSame(expectedMesg));

        }
    }

}