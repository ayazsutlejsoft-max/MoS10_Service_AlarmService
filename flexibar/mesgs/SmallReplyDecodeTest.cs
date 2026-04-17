using FlexiBarStub4.flexibar.barcommadapter;
using FlexiBarStub4.flexibar.util;
using System.Diagnostics;

namespace FlexiBarStub4.flexibar.mesgs
{


    /// RD - 07/08/2022        
    /// <summary>
    /// Unit tests of SmallReply decoding 	
    /// </summary>
    public class SmallReplyDecodeTest
	{
        
        public virtual void test1A()
        {
            smallReplyDecodeMesg("81 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(AcknowledgeEventsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
               ));
        }

        public virtual void bigreplytest1A()
        {
            smallReplyDecodeMesg("81 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(AcknowledgeEventsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
               ));
        }

        
        
        //		public virtual void test1B()
        //		{
        //			smallReplyDecodeMesg("81 34 00", AllBarToolsUnitTests.AllBarToolsUnitTests.AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(AcknowledgeEventsReply), new MakeParam("result",MesgResults.RESET_FLAG_SET), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test1C() 
        //
        //		public virtual void test1C()
        //		{
        //			smallReplyDecodeMesg("81 2a 00", AllBarToolsUnitTests.AllBarToolsUnitTests.AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(AcknowledgeEventsReply), new MakeParam("result",MesgResults.OK_RESET), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test4() 
        //
        //		public virtual void test4()
        //		{
        //			smallReplyDecodeMesg("84 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ClearLockFaultReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test5() 
        //
        //		public virtual void test5()
        //		{
        //			smallReplyDecodeMesg("85 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ClearResetFlagReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test6() 
        //
        //		public virtual void test6()
        //		{
        //			smallReplyDecodeMesg("86 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ClearStatsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test7() 
        //
        public virtual void test7()
        {
            smallReplyDecodeMesg("87 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ColdResetReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
               ));
        }

        
        //test8() 
        //
        //		public virtual void test8()
        //		{
        //			smallReplyDecodeMesg("88 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(DirectConnectedStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test9() 
        //
        //		public virtual void test9()
        //		{
        //			smallReplyDecodeMesg("89 00 04 12 34 56 78", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetBarTimeReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("barTime",0x0078563412)
        //			   ));
        //		}

        
        //test10A() 
        //
        //		public virtual void test10A()
        //		{
        //			smallReplyDecodeMesg("8a 80 22 23 01 01 84 08 11 00 02 0c 29 00 00 07 c1 63 0b 00 03 02 09 05 0c 2a 00 00 07 8e 64 0b 00 03 02 08 05", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetEventsReply), new MakeParam("directConnected",true), new MakeParam("misconfigured",false), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x022), new MakeParam("barAddress",0x2301), new MakeParam("moreFollows",1), new MakeParam("barTime",0x00110884), new MakeParam("nEvents", 2), new MakeParam("events", Arrays.asList(make(typeof(ShelfEvent), "eventSize=12","eventId=0x000029","eventTime=0x000b63c1","gipN=3","gipAddress=2","subCode=9","sensorN=5"), make(typeof(ShelfEvent), "eventSize=12","eventId=0x00002a","eventTime=0x000b648e","gipN=3","gipAddress=2","subCode=8","sensorN=5")))
        //			   ));
        //		}

        
        //test10B() 
        //
        //		public virtual void test10B()
        //		{
        //			smallReplyDecodeMesg("8a 40 22 23 01 00 91 08 11 00 02 0c 39 00 00 07 e0 c4 10 00 02 01 01 07 0c 3a 00 00 07 e0 c4 10 00 02 01 01 08", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetEventsReply), new MakeParam("directConnected",false), new MakeParam("misconfigured",true), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x022), new MakeParam("barAddress",0x2301), new MakeParam("moreFollows",1), new MakeParam("barTime",0x00110891), new MakeParam("nEvents", 2), new MakeParam("events", Arrays.asList(make(typeof(ShelfEvent), "eventSize=12","eventId=0x000039","eventTime=0x0010c4e0","gipN=2","gipAddress=1","subCode=1","sensorN=7"), make(typeof(ShelfEvent), "eventSize=12","eventId=0x00003a","eventTime=0x0010c4e0","gipN=2","gipAddress=1","subCode=1","sensorN=8")))
        //			   ));
        //		}

        
        //test10C() 
        //
        //		public virtual void test10C()
        //		{
        //			smallReplyDecodeMesg("8a 28 02 23 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetEventsReply), new MakeParam("directConnected",false), new MakeParam("misconfigured",false), new MakeParam("result",MesgResults.EVENT_LOG_EOF), new MakeParam("size", 0x02), new MakeParam("barAddress",0x2301), new MakeParam("moreFollows",0), new MakeParam("barTime",0), new MakeParam("events", null)
        //			   ));
        //		}

        
        //test13() 
        //
        //		public virtual void test13()
        //		{
        //			smallReplyDecodeMesg("8d 00 0d 01 01 02 03 04 05 06 07 08 09 0a 0b 0c", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetLogicalConfigReply), new MakeParam("size",13), new MakeParam("result",MesgResults.OK), new MakeParam("startUnitN",1), new MakeParam("pluginNumbers",Arrays.asList(new int[] {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12}))
        //			   ));
        //		}

        
        //test14() 
        //
        //		public virtual void test14()
        //		{
        //			smallReplyDecodeMesg("8e 00 05 31 32 33 34 35", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetModelNameReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",5), new MakeParam("modelName", "12345")
        //			   ));
        //		}   

        
        //test15A() 
        //
        //		public virtual void test15A()
        //		{
        //			smallReplyDecodeMesg("8f 00 0e 0c 0c 39 00 00 07 e0 c4 10 00 02 01 01 07", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",14), new MakeParam("nextSize",12), new MakeParam("event", make(typeof(ShelfEvent), new MakeParam("EventSize",12), new MakeParam("EventId",57), new MakeParam("EventTime",0x0010c4e0), new MakeParam("GipN",2), new MakeParam("GipAddress",1), new MakeParam("SubCode",1), new MakeParam("SensorN",7)
        //					   ))));
        //		}

        
        //test15B() 
        //
        //		public virtual void test15B()
        //		{
        //			smallReplyDecodeMesg("8f 2a 0e 0c 0c 39 00 00 07 e0 c4 10 00 02 01 01 07", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.OK_RESET), new MakeParam("size",14), new MakeParam("nextSize",12), new MakeParam("event", make(typeof(ShelfEvent), new MakeParam("EventSize",12), new MakeParam("EventId",57), new MakeParam("EventTime",0x0010c4e0), new MakeParam("GipN",2), new MakeParam("GipAddress",1), new MakeParam("SubCode",1), new MakeParam("SensorN",7)
        //					   ))));
        //		}

        
        //test15C() 
        //
        //		public virtual void test15C()
        //		{
        //			smallReplyDecodeMesg("8f 28 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EOF), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test15D() 
        //
        //		public virtual void test15D()
        //		{
        //			smallReplyDecodeMesg("8f 29 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EOF_RESET), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test15E() 
        //
        //		public virtual void test15E()
        //		{
        //			smallReplyDecodeMesg("8f 2c 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EMPTY), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test15F() 
        //
        //		public virtual void test15F()
        //		{
        //			smallReplyDecodeMesg("8f 2b 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.INVALID_CURRENT_POINTER), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test16A() 
        //
        //		public virtual void test16A()
        //		{
        //			smallReplyDecodeMesg("90 00 04 07 03 64 1e", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DirectCommFixedParams),"size=2","version=3")), new MakeParam("settableParams", make(typeof(DirectCommSettableParams),"size=4","version=3","hostCommTimeout=100","directConnectTime=30"))
        //					   ))));
        //		}

        
        //test16B() 
        //
        //		public virtual void test16B()
        //		{
        //			smallReplyDecodeMesg("90 00 05 01 03 00 00 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DataStoreFixedParams), "size=5", "version=3", "maxEventSpace=0x10000")), new MakeParam("settableParams", make(typeof(DataStoreSettableParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test16C() 
        //
        //		public virtual void test16C()
        //		{
        //			smallReplyDecodeMesg("90 00 02 02 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(ConfigFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(ConfigSettableParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test16D() 
        //
        //		public virtual void test16D()
        //		{
        //			smallReplyDecodeMesg("90 00 12 03 02 31 32 33 34 35 00 00 00 00 00 00 00 00 00 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",18), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(GlobalFixedParams), "size=2", "version=2")), new MakeParam("settableParams", make(typeof(GlobalSettableParams), "size=7", "version=2", "barID=12345"))
        //					   ))));
        //		}

        
        //test16E() 
        //
        //		public virtual void test16E()
        //		{
        //			smallReplyDecodeMesg("90 00 04 04 03 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(PowerFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(PowerSettableParams), "size=4", "version=3", "batteryThreshold=0x012", "shutdownDelay=0x034"))
        //					   ))));
        //		}

        
        //test16F() 
        //
        //		public virtual void test16F()
        //		{
        //			smallReplyDecodeMesg("90 00 02 05 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(RefillFixedParams), "size=2", "version=1")), new MakeParam("settableParams", make(typeof(RefillSettableParams), "size=2", "version=1"))
        //					   ))));
        //		}

        
        //test16G() 
        //
        //		public virtual void test16G()
        //		{
        //			smallReplyDecodeMesg("90 00 02 06 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(SafeFixedParams), "size=2", "version=1")), new MakeParam("settableParams", make(typeof(SafeSettableParams), "size=2", "version=1"))
        //					   ))));
        //		}

        
        //test16H() 
        //
        //		public virtual void test16H()
        //		{
        //			smallReplyDecodeMesg("90 00 06 08 03 12 34 64 1e", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(TpCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(TpCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))
        //					   ))));
        //		}

        
        //test16I() 
        //
        //		public virtual void test16I()
        //		{
        //			smallReplyDecodeMesg("90 00 06 09 03 12 34 64 1e", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(CoaxCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(CoaxCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))
        //					   ))));
        //		}

        
        //test16J() 
        //
        //		public virtual void test16J()
        //		{
        //			smallReplyDecodeMesg("90 00 19 0c 03 02 04 12 34 03 14 02 02 02 98 76 54 32 07 03 06 03 07 07 02 01 14 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",25), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(IrShelfFixedParams), "size=6", "version=3", "depth=2", "width=4", "inactiveDflt=0x1234")), new MakeParam("settableParams", make(typeof(IrShelfSettableParams), "size=21", "version=3", "t0=3", "t1=20", "pgaPower1=2", "pgaPower1=2", "cmpPower=2", "sensitivity=0x9876", "inactive=0x5432", "pga1GainLow=7", "pga1GainHigh=3", "pga2GainLow=6", "pga2GainHigh=3", "cmpThresholdLow=7", "cmpThresholdHigh=7", "debounceScans=2", "vendTimeout=1", "occludeTime=20", "initialRefillRequired=0"))
        //					   ))));
        //		}

        
        //test16K() 
        //
        //		public virtual void test16K()
        //		{
        //			smallReplyDecodeMesg("90 00 03 0d 03 c8", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",3), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(BluetoothCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(BluetoothCommSettableParams), "size=3", "version=3", "hostCommTimeout=200"))
        //					   ))));
        //		}

        
        //test16L() 
        //
        //		public virtual void test16L()
        //		{
        //			smallReplyDecodeMesg("90 00 0f 10 03 01 01 01 0a 0a 0a 02 02 00 00 00 0a 0a", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",15), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DoorFixedParams), "size=5", "version=3", "hasLock=true", "hasLights=true", "lockType=1")), new MakeParam("settableParams", make(typeof(DoorSettableParams), "size=12", "version=3", "doorCloseDelay=10", "maxLockingTime=10", "maxUnlockingTime=10", "extraLockingTime=2", "extraUnlockingTime=2", "lockOnMainsFailTime=0", "lockOnCommFailTime=0", "unlockOnOpen=0", "interiorLightLevel=10", "exteriorLightLevel=10"))
        //					   ))));
        //		}

        
        //test16M() 
        //
        //		public virtual void test16M()
        //		{
        //			smallReplyDecodeMesg("90 00 02 11 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(ChillerFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(ChillerSettableParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test16N() 
        //
        //		public virtual void test16N()
        //		{
        //			smallReplyDecodeMesg("90 00 02 12 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(SafePlaceFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(SafePlaceSettableParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test16O() 
        //
        //		public virtual void test16O()
        //		{
        //			smallReplyDecodeMesg("90 00 0c 13 03 0a 00 0a c0 a8 02 02 11 27 0a", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(XPortCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(XPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))
        //					   ))));
        //		}

        
        //test16P() 
        //
        //		public virtual void test16P()
        //		{
        //			smallReplyDecodeMesg("90 00 0c 14 03 0a 00 0a c0 a8 02 02 11 27 0a", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(WiPortCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(WiPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))
        //					   ))));
        //		}

        
        //test17() 
        //
        //		public virtual void test17()
        //		{
        //			smallReplyDecodeMesg("91 00 19 01 08 07 03 01 01 00 00 01 02 02 03 02 04 02 05 01 06 01 0c 03 02 04 aa 55", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetPhysicalConfigReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 25), new MakeParam("startPluginN", 1), new MakeParam("physicalUnits", Arrays.asList(make(typeof(DirectCommFixedParams), "size=2","version=3"), make(typeof(DataStoreFixedParams), "size=5", "version=1", "maxEventSpace=0x10000"), make(typeof(ConfigFixedParams), "size=2", "version=2"), make(typeof(GlobalFixedParams), "size=2", "version=2"), make(typeof(PowerFixedParams), "size=2", "version=2"), make(typeof(RefillFixedParams), "size=2", "version=1"), make(typeof(SafeFixedParams), "size=2", "version=1"), make(typeof(IrShelfFixedParams), "size=6", "version=3", "depth=2", "width=4", "inactiveDflt=0x0aa55")))
        //			   ));
        //		}

        
        //test18() 
        //
        //		public virtual void test18()
        //		{
        //			smallReplyDecodeMesg("92 00 07 07 01 02 00 00 01 02", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetPluginAddressesReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",7), new MakeParam("pluginAddresses", new int[] {7, 1, 2, 0, 0, 1, 2})
        //			   ));
        //		}

        
        //test19A() 
        //
        //		public virtual void test19A()
        //		{
        //			smallReplyDecodeMesg("93 00 04 07 03 64 1e", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(DirectCommSettableParams), "size=4","version=3","hostCommTimeout=100","directConnectTime=30"))));
        //		}

        
        //test19B() 
        //
        //		public virtual void test19B()
        //		{
        //			smallReplyDecodeMesg("93 00 02 01 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(DataStoreSettableParams), "size=2", "version=3"))));
        //		}

        
        //test19C() 
        //
        //		public virtual void test19C()
        //		{
        //			smallReplyDecodeMesg("93 00 02 02 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(ConfigSettableParams), "size=2", "version=3"))));
        //		}

        
        //test19D() 
        //
        //		public virtual void test19D()
        //		{
        //			smallReplyDecodeMesg("93 00 12 03 02 31 32 33 34 35 00 00 00 00 00 00 00 00 00 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",18), new MakeParam("data", make(typeof(GlobalSettableParams), "size=7", "version=2", "barID=12345"))));
        //		}

        
        //test19E() 
        //
        //		public virtual void test19E()
        //		{
        //			smallReplyDecodeMesg("93 00 04 04 03 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(PowerSettableParams), "size=4", "version=3", "batteryThreshold=0x012", "shutdownDelay=0x034"))));
        //		}

        
        //test19F() 
        //
        //		public virtual void test19F()
        //		{
        //			smallReplyDecodeMesg("93 00 02 05 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(RefillSettableParams), "size=2", "version=1"))));
        //		}

        
        //test19G() 
        //
        //		public virtual void test19G()
        //		{
        //			smallReplyDecodeMesg("93 00 02 06 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(SafeSettableParams), "size=2", "version=1"))));
        //		}

        
        //test19H() 
        //
        //		public virtual void test19H()
        //		{
        //			smallReplyDecodeMesg("93 00 06 08 03 12 34 64 1e", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(TpCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))));
        //		}

        
        //test19I() 
        //
        //		public virtual void test19I()
        //		{
        //			smallReplyDecodeMesg("93 00 06 09 03 12 34 64 1e", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(CoaxCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))));
        //		}

        
        //test19J() 
        //
        //		public virtual void test19J()
        //		{
        //			smallReplyDecodeMesg("93 00 15 0c 03 03 14 02 02 02 98 76 54 32 07 03 06 03 07 07 02 01 14 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",21), new MakeParam("data", make(typeof(IrShelfSettableParams), "size=21", "version=3", "t0=3", "t1=20", "pgaPower1=2", "pgaPower1=2", "cmpPower=2", "sensitivity=0x9876", "inactive=0x5432", "pga1GainLow=7", "pga1GainHigh=3", "pga2GainLow=6", "pga2GainHigh=3", "cmpThresholdLow=7", "cmpThresholdHigh=7", "debounceScans=2", "vendTimeout=1", "occludeTime=20", "initialRefillRequired=0"))));
        //		}

        
        //test19K() 
        //
        //		public virtual void test19K()
        //		{
        //			smallReplyDecodeMesg("93 00 03 0d 03 c8", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",3), new MakeParam("data", make(typeof(BluetoothCommSettableParams), "size=3", "version=3", "hostCommTimeout=200"))));
        //		}

        
        //test19L() 
        //
        //		public virtual void test19L()
        //		{
        //			smallReplyDecodeMesg("93 00 0c 10 03 0a 0a 0a 02 02 00 00 00 0a 0a", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(DoorSettableParams), "size=12", "version=3", "doorCloseDelay=10", "maxLockingTime=10", "maxUnlockingTime=10", "extraLockingTime=2", "extraUnlockingTime=2", "lockOnMainsFailTime=0", "lockOnCommFailTime=0", "unlockOnOpen=0", "interiorLightLevel=10", "exteriorLightLevel=10"))));
        //		}

        
        //test19M() 
        //
        //		public virtual void test19M()
        //		{
        //			smallReplyDecodeMesg("93 00 02 11 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(ChillerSettableParams), "size=2", "version=3"))));
        //		}

        
        //test19N() 
        //
        //		public virtual void test19N()
        //		{
        //			smallReplyDecodeMesg("93 00 02 12 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(SafePlaceSettableParams), "size=2", "version=3"))));
        //		}

        
        //test19O() 
        //
        //		public virtual void test19O()
        //		{
        //			smallReplyDecodeMesg("93 00 0c 13 03 0a 00 0a c0 a8 02 02 11 27 0a", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(XPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))));
        //		}

        
        //test19P() 
        //
        //		public virtual void test19P()
        //		{
        //			smallReplyDecodeMesg("93 00 0c 14 03 0a 00 0a c0 a8 02 02 11 27 0a", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetSettableParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(WiPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))
        //			   ));
        //		}

        
        //test20() 
        //
        //		public virtual void test20()
        //		{
        //			smallReplyDecodeMesg("94 00 13 01 78 90 00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStaticRamDataReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 19), new MakeParam("ramBank", 1), new MakeParam("ramOffset", 0x7890), new MakeParam("ramData", parseHexBytes("00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff"))
        //			   ));
        //		}

        
        //test21() 
        //
        //		public virtual void test21()
        //		{
        //			smallReplyDecodeMesg("95 00 10 05 01 10 11 02 20 22 03 30 33 04 40 44 05 50 55", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStaticRamInfoReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",16), new MakeParam("data", make(typeof(StaticRamInfo), new MakeParam("NSections",5), new MakeParam("SectionType",new int[]{1, 2, 3, 4, 5}), new MakeParam("SectionPage",new int[]{16, 32, 48, 64, 80}), new MakeParam("SectionSize",new int[]{17, 34, 51, 68, 85})
        //					   ))));
        //		}

        
        //test22A() 
        //
        //		public virtual void test22A()
        //		{
        //			smallReplyDecodeMesg("96 00 02 11 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(ChillerStatus), new MakeParam("size", 2), new MakeParam("version", 1)
        //					   ))));
        //		}

        
        //test22B() 
        //
        //		public virtual void test22B()
        //		{
        //			smallReplyDecodeMesg("96 00 04 02 02 02 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(ConfigStatus), new MakeParam("size",4), new MakeParam("version",2), new MakeParam("SavedConfigStatus",ConfigStatus.CONFIGURED_OK), new MakeParam("Misconfigured",1)
        //					   ))));
        //		}

        
        //test22C() 
        //
        //		public virtual void test22C()
        //		{
        //			smallReplyDecodeMesg("96 00 16 01 01 00 00 16 01 00 00 17 00 00 01 1f 00 00 01 11 00 1a 22 ea 22", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x16), new MakeParam("data", make(typeof(DataStoreStatus), new MakeParam("size",0x16), new MakeParam("version",1), new MakeParam("ResetFlag", 0), new MakeParam("NEvents", 0x0016), new MakeParam("FirstEventId", 0x000001), new MakeParam("NextEventId", 0x000017), new MakeParam("HeadOffset", 0x011f), new MakeParam("TailOffset", 0x0000), new MakeParam("CurrentOffset", 0x0111), new MakeParam("NRecords", 0), new MakeParam("NextRecordOffset", 0x1a22), new MakeParam("RecordFreeSpace", 0xea22)
        //					   ))));
        //		}

        
        //test22D() 
        //
        //		public virtual void test22D()
        //		{
        //			smallReplyDecodeMesg("96 00 18 10 01 01 01 01 00 00 02 00 00 12 34 56 78 9a bc de f0 11 22 33 44 09 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x18), new MakeParam("data", make(typeof(DoorStatus), new MakeParam("size",0x18), new MakeParam("version",1), new MakeParam("DoorState", DoorStatus.OPEN_DOOR_STATE), new MakeParam("ActualLockState", DoorStatus.UNLOCKED_LOCK_STATE), new MakeParam("IntendedLockState", bytesToInts(parseHexBytes("01 00 00 02 00 00"))), new MakeParam("LapseTimeLeft", new int[] {0x1234, 0x5678, 0x9abc, 0xdef0, 0x1122, 0x3344}), new MakeParam("InteriorLightLevel", 9), new MakeParam("ExteriorLightLevel", 0)
        //					   ))));
        //		}

        
        //test22E() 
        //
        //		public virtual void test22E()
        //		{
        //			smallReplyDecodeMesg("96 00 02 7d 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(DummyShelfStatus), new MakeParam("size",2), new MakeParam("version",1)
        //					   ))));
        //		}

        
        //test22F() 
        //
        //		public virtual void test22F()
        //		{
        //			smallReplyDecodeMesg("96 00 03 03 02 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",3), new MakeParam("data", make(typeof(GlobalStatus), new MakeParam("size",3), new MakeParam("version",2), new MakeParam("HostCommIsUp", 1)
        //					   ))));
        //		}

        
        //test22G1() 
        //
        //		public virtual void test22G1()
        //		{
        //			smallReplyDecodeMesg("96 00 1d 0d 03 11 22 33 44 55 66 77 88 99 01 30 30 30 34 33 65 32 33 32 64 33 62 32 2e 32 20 20", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x1d), new MakeParam("data", make(typeof(BluetoothCommStatus), new MakeParam("size",0x1d), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877), new MakeParam("Mode", BluetoothCommStatus.COMMAND_MODE), new MakeParam("BDAddress", new string(parseHexBytes("30 30 30 34 33 65 32 33 32 64 33 62"))), new MakeParam("KCSerialVer", new string(parseHexBytes("32 2e 32 20 20")))
        //					   ))));
        //		}

        
        //test22G2() 
        //
        //		public virtual void test22G2()
        //		{
        //			smallReplyDecodeMesg("96 00 0c 09 03 11 22 33 44 55 66 77 88 99 ab", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x0c), new MakeParam("data", make(typeof(CoaxCommStatus), new MakeParam("size",0x0c), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877), new MakeParam("SignalStrength", 0x00ab)
        //					   ))));
        //		}

        
        //test22G3() 
        //
        //		public virtual void test22G3()
        //		{
        //			smallReplyDecodeMesg("96 00 0b 07 03 11 22 33 44 55 66 77 88 99", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x0b), new MakeParam("data", make(typeof(DirectCommStatus), new MakeParam("size",0x0b), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877)
        //					   ))));
        //		}

        
        //test22G4() 
        //
        //		public virtual void test22G4()
        //		{
        //			smallReplyDecodeMesg("96 00 0b 08 03 11 22 33 44 55 66 77 88 99", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x0b), new MakeParam("data", make(typeof(TpCommStatus), new MakeParam("size",0x0b), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877)
        //					   ))));
        //		}

        
        //test22G5() 
        //
        //		public virtual void test22G5()
        //		{
        //			smallReplyDecodeMesg("96 00 1b 13 03 11 22 33 44 55 66 77 88 99 04 c0 a8 02 03 01 02 03 04 05 06 50 06 57 38 02", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x1b), new MakeParam("data", make(typeof(XPortCommStatus), new MakeParam("size",0x1b), new MakeParam("version",3), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877), new MakeParam("Mode", LtrxCommStatus.FAULTY_MODE), new MakeParam("IPAddress", 0xc0a80203), new MakeParam("MACAddress", new int[] {1, 2, 3, 4, 5, 6}), new MakeParam("SWVersion", 0x0650), new MakeParam("myFileName", new string(parseHexBytes("57 38"))), new MakeParam("FaultReason", LtrxCommStatus.FR_NO_ZZZ_PROMPT)
        //					   ))));
        //		}

        
        //test22G6() 
        //
        //		public virtual void test22G6()
        //		{
        //			smallReplyDecodeMesg("96 00 1c 14 03 11 22 33 44 55 66 77 88 99 04 c0 a8 02 03 01 02 03 04 05 06 50 06 57 38 02 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x1c), new MakeParam("data", make(typeof(WiPortCommStatus), new MakeParam("size",0x1c), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877), new MakeParam("Mode", LtrxCommStatus.FAULTY_MODE), new MakeParam("IPAddress", 0xc0a80203), new MakeParam("MACAddress", new int[] {1, 2, 3, 4, 5, 6}), new MakeParam("SWVersion", 0x0650), new MakeParam("myFileName", new string(parseHexBytes("57 38"))), new MakeParam("FaultReason", LtrxCommStatus.FR_NO_ZZZ_PROMPT), new MakeParam("ParamsValid", 1)
        //					   ))));
        //		}

        
        //test22H() 
        //
        //		public virtual void test22H()
        //		{
        //			smallReplyDecodeMesg("96 00 0f 0c 03 28 12 34 00 00 90 90 90 90 90 90 90 90", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",15), new MakeParam("data", make(typeof(IrShelfStatus), new MakeParam("size",15), new MakeParam("version",2), new MakeParam("NSensors", 8), new MakeParam("Refilling", RefillStatus.NOT_REFILLING_REFILL_STATE), new MakeParam("PendingInactive", 0x1234), new MakeParam("sensors", new IrShelfSensor[] {(IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0")})
        //					   ))));
        //		}

        
        //test22I() 
        //
        //		public virtual void test22I()
        //		{
        //			smallReplyDecodeMesg("96 00 05 04 02 01 01 53", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(PowerStatus), new MakeParam("size",5), new MakeParam("version",2), new MakeParam("MainsConnected", 1), new MakeParam("BatteryOK", 1), new MakeParam("BatteryLevel", 0x53)
        //					   ))));
        //		}

        
        //test22J() 
        //
        //		public virtual void test22J()
        //		{
        //			smallReplyDecodeMesg("96 00 05 05 01 01 01 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(RefillStatus), new MakeParam("size",5), new MakeParam("version",2), new MakeParam("RefillState", RefillStatus.NOT_REFILLING_REFILL_STATE), new MakeParam("RefillLockState", RefillStatus.LOCKED_REFILL_LOCK_STATE), new MakeParam("RefillLedIsOn", 0)
        //					   ))));
        //		}

        
        //test22K() 
        //
        //		public virtual void test22K()
        //		{
        //			smallReplyDecodeMesg("96 00 02 12 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(SafePlaceStatus), new MakeParam("size",2), new MakeParam("version",1)
        //					   ))));
        //		}

        
        //test22L() 
        //
        //		public virtual void test22L()
        //		{
        //			smallReplyDecodeMesg("96 00 04 06 01 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(SafeStatus), new MakeParam("size",4), new MakeParam("version",2), new MakeParam("Connected", 1), new MakeParam("Locked", 1)
        //					   ))));
        //		}

        
        //test22M() 
        //
        //		public virtual void test22M()
        //		{
        //			smallReplyDecodeMesg("96 00 06 7f 01 01 02 03 04", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(TestStatus), new MakeParam("size",6), new MakeParam("version",1), new MakeParam("StOne", 1), new MakeParam("StTwo", 2), new MakeParam("StThree", 3), new MakeParam("StFour", 4)
        //					   ))));
        //		}

        
        //test23() 
        //
        //		public virtual void test23()
        //		{
        //			smallReplyDecodeMesg("97 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(HostCommStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)));
        //		}

        
        //test24() 
        //
        //		public virtual void test24()
        //		{
        //			smallReplyDecodeMesg("98 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(InitLogicalConfigReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)));
        //		}

        
        //test25() 
        //
        //		public virtual void test25()
        //		{
        //			smallReplyDecodeMesg("99 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(MisconfiguredStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)));
        //		}

        
        //test26() 
        //
        //		public virtual void test26()
        //		{
        //			smallReplyDecodeMesg("9a 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(PowerStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)));
        //		}

        //
        ////ORIGINAL LINE: public void test27() 
        //		public virtual void test27()
        //		{
        //			smallReplyDecodeMesg("9b 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(PutBarEventReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)));
        //		}

        
        //test28() 
        //
        //		public virtual void test28()
        //		{
        //			smallReplyDecodeMesg("9c 00 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RecordCreateReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",1), new MakeParam("RecordNumber", 1)
        //			   ));
        //		}

        
        //test29() 
        //
        //		public virtual void test29()
        //		{
        //			smallReplyDecodeMesg("9d 00 03 01 00 20", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RecordFindReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",3), new MakeParam("RecordNumber", 1), new MakeParam("RecordSize", 32)
        //			   ));
        //		}

        
        //test30() 
        //
        //		public virtual void test30()
        //		{
        //			smallReplyDecodeMesg("9e 00 10 00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RecordReadReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",16), new MakeParam("RecordData", parseHexBytes("00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff"))
        //			   ));
        //		}

        
        //test31() 
        //
        //		public virtual void test31()
        //		{
        //			smallReplyDecodeMesg("9f 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RecordSwapReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test32() 
        //
        //		public virtual void test32()
        //		{
        //			smallReplyDecodeMesg("a0 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RecordWriteReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test33() 
        //
        //		public virtual void test33()
        //		{
        //			smallReplyDecodeMesg("a1 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RefillingStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test34() 
        //
        //		public virtual void test34()
        //		{
        //			smallReplyDecodeMesg("a2 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RefillLedReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test35() 
        //
        //		public virtual void test35()
        //		{
        //			smallReplyDecodeMesg("a3 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ResetReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test36() 
        //
        //		public virtual void test36()
        //		{
        //			smallReplyDecodeMesg("a4 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SaveConfigReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test37() 
        //
        //		public virtual void test37()
        //		{
        //			smallReplyDecodeMesg("a5 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SaveSettableParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test38() 
        //
        //		public virtual void test38()
        //		{
        //			smallReplyDecodeMesg("a6 80 02 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SendBroadcastReply), new MakeParam("result",MesgResults.OK), new MakeParam("directConnected", true), new MakeParam("misconfigured", false), new MakeParam("size", 2), new MakeParam("barAddress", 0x1234)
        //			   ));
        //		}

        
        //test39A() 
        //
        //		public virtual void test39A()
        //		{
        //			smallReplyDecodeMesg("a7 00 0e 0c 0c 39 00 00 07 e0 c4 10 00 02 01 01 07", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFirstEventReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",14), new MakeParam("nextSize",12), new MakeParam("event", make(typeof(ShelfEvent), new MakeParam("EventSize",12), new MakeParam("EventId",57), new MakeParam("EventTime",0x0010c4e0), new MakeParam("GipN",2), new MakeParam("GipAddress",1), new MakeParam("SubCode",1), new MakeParam("SensorN",7)
        //					   ))));
        //		}

        
        //test39B() 
        //
        //		public virtual void test39B()
        //		{
        //			smallReplyDecodeMesg("a7 2a 0e 0c 0c 39 00 00 07 e0 c4 10 00 02 01 01 07", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFirstEventReply), new MakeParam("result",MesgResults.OK_RESET), new MakeParam("size",14), new MakeParam("nextSize",12), new MakeParam("event", make(typeof(ShelfEvent), new MakeParam("EventSize",12), new MakeParam("EventId",57), new MakeParam("EventTime",0x0010c4e0), new MakeParam("GipN",2), new MakeParam("GipAddress",1), new MakeParam("SubCode",1), new MakeParam("SensorN",7)
        //					   ))));
        //		}

        
        //test39C() 
        //
        //		public virtual void test39C()
        //		{
        //			smallReplyDecodeMesg("a7 28 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFirstEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EOF), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test39D() 
        //
        //		public virtual void test39D()
        //		{
        //			smallReplyDecodeMesg("a7 29 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFirstEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EOF_RESET), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test39E() 
        //
        //		public virtual void test39E()
        //		{
        //			smallReplyDecodeMesg("a7 2c 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFirstEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EMPTY), new MakeParam("size",0)
        //			   ));
        //		}

        
        //test40() 
        //
        //		public virtual void test40()
        //		{
        //			smallReplyDecodeMesg("a8 c0 09 04 04 96 00 04 02 02 02 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SendToPhysicalReply), new MakeParam("DirectConnected",true), new MakeParam("Misconfigured",true), new MakeParam("result",MesgResults.OK), new MakeParam("size",9), new MakeParam("barAddress",0x0404), new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(ConfigStatus), new MakeParam("size",4), new MakeParam("version",2), new MakeParam("SavedConfigStatus",ConfigStatus.CONFIGURED_OK), new MakeParam("Misconfigured",1)
        //							   ))))));
        //		}

        
        //test41() 
        //
        //		public virtual void test41()
        //		{
        //			smallReplyDecodeMesg("a9 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLockIntentionReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test42() 
        //
        //		public virtual void test42()
        //		{
        //			smallReplyDecodeMesg("aa 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLogicalConfigReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test43A() 
        //
        //		public virtual void test43A()
        //		{
        //			smallReplyDecodeMesg("ab 00 04 07 03 64 1e", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DirectCommFixedParams),"size=2","version=3")), new MakeParam("settableParams", make(typeof(DirectCommSettableParams),"size=4","version=3","hostCommTimeout=100","directConnectTime=30"))
        //					   ))));
        //		}

        
        //test43B() 
        //
        //		public virtual void test43B()
        //		{
        //			smallReplyDecodeMesg("ab 00 05 01 03 00 00 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DataStoreFixedParams), "size=5", "version=3", "maxEventSpace=0x10000")), new MakeParam("settableParams", make(typeof(DataStoreSettableParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test43C() 
        //
        //		public virtual void test43C()
        //		{
        //			smallReplyDecodeMesg("ab 00 02 02 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(ConfigFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(ConfigSettableParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test43D() 
        //
        //		public virtual void test43D()
        //		{
        //			smallReplyDecodeMesg("ab 00 12 03 02 31 32 33 34 35 00 00 00 00 00 00 00 00 00 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",18), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(GlobalFixedParams), "size=2", "version=2")), new MakeParam("settableParams", make(typeof(GlobalSettableParams), "size=7", "version=2", "barID=12345"))
        //					   ))));
        //		}

        
        //test43E() 
        //
        //		public virtual void test43E()
        //		{
        //			smallReplyDecodeMesg("ab 00 04 04 03 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(PowerFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(PowerSettableParams), "size=4", "version=3", "batteryThreshold=0x012", "shutdownDelay=0x034"))
        //					   ))));
        //		}

        
        //test43F() 
        //
        //		public virtual void test43F()
        //		{
        //			smallReplyDecodeMesg("ab 00 02 05 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(RefillFixedParams), "size=2", "version=1")), new MakeParam("settableParams", make(typeof(RefillSettableParams), "size=2", "version=1"))
        //					   ))));
        //		}

        
        //test43G() 
        //
        //		public virtual void test43G()
        //		{
        //			smallReplyDecodeMesg("ab 00 02 06 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(SafeFixedParams), "size=2", "version=1")), new MakeParam("settableParams", make(typeof(SafeSettableParams), "size=2", "version=1"))
        //					   ))));
        //		}

        
        //test43H() 
        //
        //		public virtual void test43H()
        //		{
        //			smallReplyDecodeMesg("ab 00 06 08 03 12 34 64 1e", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(TpCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(TpCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))
        //					   ))));
        //		}

        
        //test43I() 
        //
        //		public virtual void test43I()
        //		{
        //			smallReplyDecodeMesg("ab 00 06 09 03 12 34 64 1e", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(CoaxCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(CoaxCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))
        //					   ))));
        //		}

        
        //test43J() 
        //
        //		public virtual void test43J()
        //		{
        //			smallReplyDecodeMesg("ab 00 19 0c 03 02 04 12 34 03 14 02 02 02 98 76 54 32 07 03 06 03 07 07 02 01 14 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",25), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(IrShelfFixedParams), "size=6", "version=3", "depth=2", "width=4", "inactiveDflt=0x1234")), new MakeParam("settableParams", make(typeof(IrShelfSettableParams), "size=21", "version=3", "t0=3", "t1=20", "pgaPower1=2", "pgaPower1=2", "cmpPower=2", "sensitivity=0x9876", "inactive=0x5432", "pga1GainLow=7", "pga1GainHigh=3", "pga2GainLow=6", "pga2GainHigh=3", "cmpThresholdLow=7", "cmpThresholdHigh=7", "debounceScans=2", "vendTimeout=1", "occludeTime=20", "initialRefillRequired=0"))
        //					   ))));
        //		}

        
        //test43K() 
        //
        //		public virtual void test43K()
        //		{
        //			smallReplyDecodeMesg("ab 00 03 0d 03 c8", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",3), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(BluetoothCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(BluetoothCommSettableParams), "size=3", "version=3", "hostCommTimeout=200"))
        //					   ))));
        //		}

        
        //test43L() 
        //
        //		public virtual void test43L()
        //		{
        //			smallReplyDecodeMesg("ab 00 0f 10 03 01 01 01 0a 0a 0a 02 02 00 00 00 0a 0a", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",15), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DoorFixedParams), "size=5", "version=3", "hasLock=true", "hasLights=true", "lockType=1")), new MakeParam("settableParams", make(typeof(DoorSettableParams), "size=12", "version=3", "doorCloseDelay=10", "maxLockingTime=10", "maxUnlockingTime=10", "extraLockingTime=2", "extraUnlockingTime=2", "lockOnMainsFailTime=0", "lockOnCommFailTime=0", "unlockOnOpen=0", "interiorLightLevel=10", "exteriorLightLevel=10"))
        //					   ))));
        //		}

        
        //test43M() 
        //
        //		public virtual void test43M()
        //		{
        //			smallReplyDecodeMesg("ab 00 02 11 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(ChillerFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(ChillerSettableParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test43N() 
        //
        //		public virtual void test43N()
        //		{
        //			smallReplyDecodeMesg("ab 00 02 12 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(SafePlaceFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(SafePlaceSettableParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test43O() 
        //
        //		public virtual void test43O()
        //		{
        //			smallReplyDecodeMesg("ab 00 0c 13 03 0a 00 0a c0 a8 02 02 11 27 0a", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(XPortCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(XPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))
        //					   ))));
        //		}

        
        //test43P() 
        //
        //		public virtual void test43P()
        //		{
        //			smallReplyDecodeMesg("ab 00 0c 14 03 0a 00 0a c0 a8 02 02 11 27 0a", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(WiPortCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(WiPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))
        //					   ))));
        //		}

        
        //test44A() 
        //
        //		public virtual void test44A()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 07 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",2), new MakeParam("data", new MakeParam("fixedParams", make(typeof(DirectCommFixedParams),"size=2","version=3"))
        //				   )));
        //		}

        
        //test44B() 
        //
        //		public virtual void test44B()
        //		{
        //			smallReplyDecodeMesg("ac 00 05 01 03 00 00 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DataStoreFixedParams), "size=5", "version=3", "maxEventSpace=0x10000"))
        //					   ))));
        //		}

        
        //test44C() 
        //
        //		public virtual void test44C()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 02 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(ConfigFixedParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test44D() 
        //
        //		public virtual void test44D()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 03 02", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(GlobalFixedParams), "size=2", "version=2"))
        //					   ))));
        //		}

        
        //test44E() 
        //
        //		public virtual void test44E()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 04 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(PowerFixedParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test44F() 
        //
        //		public virtual void test44F()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 05 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(RefillFixedParams), "size=2", "version=1"))
        //					   ))));
        //		}

        
        //test44G() 
        //
        //		public virtual void test44G()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 06 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(SafeFixedParams), "size=2", "version=1"))
        //					   ))));
        //		}

        
        //test44H() 
        //
        //		public virtual void test44H()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 08 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(TpCommFixedParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test44I() 
        //
        //		public virtual void test44I()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 09 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(CoaxCommFixedParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test44J() 
        //
        //		public virtual void test44J()
        //		{
        //			smallReplyDecodeMesg("ac 00 06 0c 03 02 04 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",0x6), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(IrShelfFixedParams), "size=6", "version=3", "depth=2", "width=4", "inactiveDflt=0x1234"))
        //					   ))));
        //		}

        
        //test44K() 
        //
        //		public virtual void test44K()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 0d 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(BluetoothCommFixedParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test44L() 
        //
        //		public virtual void test44L()
        //		{
        //			smallReplyDecodeMesg("ac 00 05 10 03 01 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DoorFixedParams), "size=5", "version=3", "hasLock=true", "hasLights=true", "lockType=1"))
        //					   ))));
        //		}

        
        //test44M() 
        //
        //		public virtual void test44M()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 11 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(ChillerFixedParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test44N() 
        //
        //		public virtual void test44N()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 12 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(SafePlaceFixedParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test44O() 
        //
        //		public virtual void test44O()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 13 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(XPortCommFixedParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test44P() 
        //
        //		public virtual void test44P()
        //		{
        //			smallReplyDecodeMesg("ac 00 02 14 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(WiPortCommFixedParams), "size=2", "version=3"))
        //					   ))));
        //		}

        
        //test45() 
        //
        //		public virtual void test45()
        //		{
        //			smallReplyDecodeMesg("ad 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(VirtualRefillingReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test46() 
        //
        //		public virtual void test46()
        //		{
        //			smallReplyDecodeMesg("ae 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(WarmResetReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test47() 
        //
        //		public virtual void test47()
        //		{
        //			smallReplyDecodeMesg("af 00 12 12 34 00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetFlashReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", Limits_Fields.FLASH_DATA_SIZE+2), new MakeParam("flashAddress", 0x1234), new MakeParam("flashData", parseHexBytes("00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff"))
        //			   ));
        //		}

        
        //test48() 
        //
        //		public virtual void test48()
        //		{
        //			smallReplyDecodeMesg("b0 00 1c 11 11 22 22 33 33 44 44 55 55 66 66 77 77 01 01 02 02 03 03 04 04 05 05 06 06 07 07", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetConfigInfoReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 14 * 2), new MakeParam("data", make(typeof(ConfigInfo), new MakeParam("RamAddresses", new int[]{0x1111, 0x2222, 0x3333, 0x4444}), new MakeParam("FlashAddresses", new int[]{0x5555, 0x6666, 0x7777}), new MakeParam("RamSizes", new int[]{0x0101, 0x0202, 0x0303, 0x0404}), new MakeParam("FlashSizes", new int[]{0x0505, 0x0606, 0x0707})
        //					   ))));
        //		}

        
        //test49() 
        //
        //		public virtual void test49()
        //		{
        //			smallReplyDecodeMesg("b1 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(PutExternalEventReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test50() 
        //
        //		public virtual void test50()
        //		{
        //			smallReplyDecodeMesg("b2 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLightLevelsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test52() 
        //
        //		public virtual void test52()
        //		{
        //			smallReplyDecodeMesg("b4 00 03 01 02 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(EventsFromBarReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 3), new MakeParam("ackID", 0x030201)
        //			   ));
        //		}

        
        //test53() 
        //
        //		public virtual void test53()
        //		{
        //			smallReplyDecodeMesg("b5 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RewindEventSpoolerReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test54A() 
        //
        //		public virtual void test54A()
        //		{
        //			smallReplyDecodeMesg("b6 00 01 01", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(BluetoothTestReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 1), new MakeParam("LastResult", BluetoothTestReply.LAST_RESULT_ERR)
        //			   ));
        //		}

        
        //test54B() 
        //
        //		public virtual void test54B()
        //		{
        //			smallReplyDecodeMesg("b6 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(BluetoothTestReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0), new MakeParam("LastResult", BluetoothTestReply.LAST_RESULT_OK)
        //			   ));
        //		}

        
        //test55() 
        //
        //		public virtual void test55()
        //		{
        //			smallReplyDecodeMesg("b7 00 0c 32 30 30 38 30 35 31 36 31 32 34 35", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetModuleDateReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 12), new MakeParam("ModuleDate", "200805161245")
        //			   ));
        //		}

        
        //test56() 
        //
        //		public virtual void test56()
        //		{
        //			smallReplyDecodeMesg("b8 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetVendTimeReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test57() 
        //
        //		public virtual void test57()
        //		{
        //			smallReplyDecodeMesg("b9 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(RegisterBarReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test58() 
        //
        //		public virtual void test58()
        //		{
        //			smallReplyDecodeMesg("ba 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test59() 
        //
        public virtual void test59()
        {
              //  orginal
            //smallReplyDecodeMesg("bb 00 1a 31 32 33 34 00 00 00 00 00 00 00 00 00 00 00 00 b6 d0 01 00 b4 00 03 01 02 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 26), new MakeParam("barID", "1234"), new MakeParam("seqN", 0x0001d0b6), new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(EventsFromBarReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 3), new MakeParam("ackID", 0x030201)
            //           ))));
            smallReplyDecodeMesg("bb 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 02 4f 00 00 a8 00 09 00 00 89 00 04 01 00 00 00 0b ac 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 26), new MakeParam("barID", "1234"), new MakeParam("seqN", 0x0001d0b6), new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(EventsFromBarReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 3), new MakeParam("ackID", 0x030201)
                       ))));
        }

        
        //test60() 
        //
        //		public virtual void test60()
        //		{
        //			smallReplyDecodeMesg("bc 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetGipPowerReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
        //			   ));
        //		}

        
        //test61() 
        //
        public virtual void test61()
        {
            smallReplyDecodeMesg("bd 00 02 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(HelloReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("misconfigured", false), new MakeParam("directConnected", false), new MakeParam("barAddress", 0x1234)
               ));
        }

        
        //test62() ,java.io.UnsupportedEncodingException
        //
        //		public virtual void test62()
        //		{
        //			WifiParams wfp = new WifiParams();
        //			GetWiFiParamsReply gwpr = (GetWiFiParamsReply) smallReplyDecodeMesg("be 00 1d 00 01 01 03 00 00 01 00 00 01 03 00 01 01 02 00 6d 69 6e 69 62 61 72 73 31 00 00 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("01 03 00 00 01 00 00 01 03 00 01 01 02 00 6d 69 6e 69 62 61 72 73 31 00 00 00 00"))
        //			   ));
        //			Assert.assertTrue(wfp.update(gwpr.ParamData, gwpr.Offset, gwpr.Size-2) == 0x1b);

        //			gwpr = (GetWiFiParamsReply) smallReplyDecodeMesg("be 00 1d 1b 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 11 22 33 44 55 66 77", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0x1b), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 11 22 33 44 55 66 77"))
        //			   ));
        //			Assert.assertTrue(wfp.update(gwpr.ParamData, gwpr.Offset, gwpr.Size-2) == 0x36);

        //			gwpr = (GetWiFiParamsReply) smallReplyDecodeMesg("be 00 1d 36 01 88 99 aa bb cc dd 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0x36), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("88 99 aa bb cc dd 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00"))
        //			   ));
        //			Assert.assertTrue(wfp.update(gwpr.ParamData, gwpr.Offset, gwpr.Size-2) == 0x51);

        //			gwpr = (GetWiFiParamsReply) smallReplyDecodeMesg("be 00 1d 51 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0x51), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00"))
        //			   ));
        //			Assert.assertTrue(wfp.update(gwpr.ParamData, gwpr.Offset, gwpr.Size-2) == 0x6c);

        //			gwpr = (GetWiFiParamsReply) smallReplyDecodeMesg("be 00 07 6c 00 00 00 00 b7 d7", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x07), new MakeParam("offset", 0x6c), new MakeParam("moreFollows", 0), new MakeParam("paramData", parseHexBytes("00 00 00 b7 d7"))
        //			   ));
        //			Assert.assertTrue(wfp.update(gwpr.ParamData, gwpr.Offset, gwpr.Size-2) == WifiParams.GOOD_DATA_END);

        //			Assert.assertTrue(wfp.isSame((WifiParams) make(typeof(WifiParams), new MakeParam("DataPresent", 1), new MakeParam("CountryCode", 3), new MakeParam("EnablePowerManagement", 0), new MakeParam("PowerLevel", 0), new MakeParam("EnableAutoTxRate", 1), new MakeParam("FixedTxRate", 0), new MakeParam("NetworkType", 0), new MakeParam("AdHocChannel", 1), new MakeParam("GroupEncryption", 3), new MakeParam("TxKeyIndex", 0), new MakeParam("Security", 1), new MakeParam("Authentication", 1), new MakeParam("Encryption", 2), new MakeParam("KeyType", 0), new MakeParam("Ssid", "minibars1"), new MakeParam("Key", new string(parseHexBytes("11 22 33 44 55 66 77 88 99 aa bb cc dd"),"ISO-8859-1"))
        //			   )));
        //		}

        //============================= helpers =============================
        
        //ORIGINAL LINE: private static Mesg smallReplyDecodeMesg(String mesgBytes, Mesg expectedMesg) 
        private static Mesg smallReplyDecodeMesg(string mesgBytes, Mesg expectedMesg)
		{
			Mesg res = SmallReply.decodeMesg(AllBarToolsUnitTests.AllBarToolsUnitTests.parseHexBytes(mesgBytes), 0);
           // udapdtr.Recieve(mesgBytes);
           // Debug.Assert(res.isSame(expectedMesg));
            //mesgBytes = // 02 3b 00 1b 1b 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 37 0c 00 00 28 00 04 00 00 00 00 a4 17 03";
            mesgBytes = "bb 00 17 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 a4 1a 00 00 80 04 00 c5 1e 03";


            Mesg res2 = SmallReply.decodeMesg(AllBarToolsUnitTests.AllBarToolsUnitTests.parseHexBytes(mesgBytes), 0);
            string abc= ((System.Delegate)res2.decodeResult).Target.ToString();

            return res;
		}

        public static Mesg smallReplyDecodeMesg_SS()
        {
           //CMD_NOT_ALLOWED    
            string mesgBytes = "02 82 02 14 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 2e 6e 00 00 0f 5a 03";
            sbyte[] sbytes = AllBarToolsUnitTests.AllBarToolsUnitTests.parseHexBytes(mesgBytes);
            sbytes = BarFraming.unframe_SS(sbytes);
            Mesg res2 = SmallReply.decodeMesg(sbytes, 0);
            string abc = ((System.Delegate)res2.decodeResult).Target.ToString();

            return res2;
        }
    }

}