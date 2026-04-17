using FlexiBarStub4.flexibar.barcommadapter;
using FlexiBarStub4.flexibar.util;
using System;

namespace FlexiBarStub4.flexibar.mesgs
{

    /// RD - 07/08/2022            
    /// <summary>
    /// Unit tests of SmallReply encoding
    /// </summary>
    public class SmallReplyEncodeTest
	{

		//test01A() 

		//		public virtual void test01A()
		//		{
		//			smallReplyEncodeMesg("81 00 00", makeMesg(typeof(AcknowledgeEventsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test01B() 
		//
		//		public virtual void test01B()
		//		{
		//			smallReplyEncodeMesg("81 34 00", makeMesg(typeof(AcknowledgeEventsReply), new MakeParam("result",MesgResults.RESET_FLAG_SET), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test01C() 
		//
		//		public virtual void test01C()
		//		{
		//			smallReplyEncodeMesg("81 2a 00", makeMesg(typeof(AcknowledgeEventsReply), new MakeParam("result",MesgResults.OK_RESET), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test04() 
		//
		//		public virtual void test04()
		//		{
		//			smallReplyEncodeMesg("84 00 00", makeMesg(typeof(ClearLockFaultReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test05() 
		//
		//		public virtual void test05()
		//		{
		//			smallReplyEncodeMesg("85 00 00", makeMesg(typeof(ClearResetFlagReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test06() 
		//
		//		public virtual void test06()
		//		{
		//			smallReplyEncodeMesg("86 00 00", makeMesg(typeof(ClearStatsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test07() 
		//
		//		public virtual void test07()
		//		{
		//			smallReplyEncodeMesg("87 00 00", makeMesg(typeof(ColdResetReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test08() 
		//
		//		public virtual void test08()
		//		{
		//			smallReplyEncodeMesg("88 00 00", makeMesg(typeof(DirectConnectedStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test09() 
		//
		//		public virtual void test09()
		//		{
		//			smallReplyEncodeMesg("89 00 04 12 34 56 78", makeMesg(typeof(GetBarTimeReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("barTime",0x0078563412)
		//			   ));
		//		}

		//
		////test0aA() 
		//
		//		public virtual void test0aA()
		//		{
		//			smallReplyEncodeMesg("8a 80 22 23 01 " + "01 " + "84 08 11 00 " + "02 " + "0c 29 00 00 07 c1 63 0b 00 03 02 09 05 " + "0c 2a 00 00 07 8e 64 0b 00 03 02 08 05", makeMesg(typeof(GetEventsReply), new MakeParam("directConnected",true), new MakeParam("misconfigured",false), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x022), new MakeParam("barAddress",0x2301), new MakeParam("myEncodedSize", 1 + 4 + 1 + (12 + 1) + (12 + 1)), new MakeParam("moreFollows",1), new MakeParam("barTime",0x00110884), new MakeParam("nEvents", 2), new MakeParam("events", Arrays.asList(make(typeof(ShelfEvent), "eventSize=12","eventId=0x000029","eventTime=0x000b63c1","gipN=3","gipAddress=2","subCode=9","sensorN=5"), make(typeof(ShelfEvent), "eventSize=12","eventId=0x00002a","eventTime=0x000b648e","gipN=3","gipAddress=2","subCode=8","sensorN=5")))
		//			   ));
		//		}

		//
		////test0aB() 
		//
		//		public virtual void test0aB()
		//		{
		//			smallReplyEncodeMesg("8a 40 22 23 01 " + "00 " + "91 08 11 00 " + "02 " + "0c 39 00 00 07 e0 c4 10 00 02 01 01 07 " + "0c 3a 00 00 07 e0 c4 10 00 02 01 01 08", makeMesg(typeof(GetEventsReply), new MakeParam("directConnected",false), new MakeParam("misconfigured",true), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x022), new MakeParam("barAddress",0x2301), new MakeParam("myEncodedSize", 1 + 4 + 1 + (12 + 1) + (12 + 1)), new MakeParam("moreFollows",0), new MakeParam("barTime",0x00110891), new MakeParam("nEvents", 2), new MakeParam("events", Arrays.asList(make(typeof(ShelfEvent), "eventSize=12","eventId=0x000039","eventTime=0x0010c4e0","gipN=2","gipAddress=1","subCode=1","sensorN=7"), make(typeof(ShelfEvent), "eventSize=12","eventId=0x00003a","eventTime=0x0010c4e0","gipN=2","gipAddress=1","subCode=1","sensorN=8")))
		//			   ));
		//		}

		//
		////test0aC() 
		//
		//		public virtual void test0aC()
		//		{
		//			smallReplyEncodeMesg("8a 28 02 23 01", makeMesg(typeof(GetEventsReply), new MakeParam("directConnected",false), new MakeParam("misconfigured",false), new MakeParam("result",MesgResults.EVENT_LOG_EOF), new MakeParam("size", 0x02), new MakeParam("barAddress",0x2301), new MakeParam("moreFollows",0), new MakeParam("barTime",0), new MakeParam("events", null)
		//			   ));
		//		}

		//
		////test0d() 
		//
		//		public virtual void test0d()
		//		{
		//			smallReplyEncodeMesg("8d 00 0d 01 01 02 03 04 05 06 07 08 09 0a 0b 0c", makeMesg(typeof(GetLogicalConfigReply), new MakeParam("size",13), new MakeParam("result",MesgResults.OK), new MakeParam("startUnitN",1), new MakeParam("pluginNumbers",Arrays.asList(new int[] {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12}))
		//			   ));
		//		}

		//
		////test0e() 
		//
		//		public virtual void test0e()
		//		{
		//			smallReplyEncodeMesg("8e 00 05 31 32 33 34 35", makeMesg(typeof(GetModelNameReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",5), new MakeParam("modelName", "12345")
		//			   ));
		//		}

		//
		////test0fA() 
		//
		//		public virtual void test0fA()
		//		{
		//			smallReplyEncodeMesg("8f 00 0e 0c 0c 39 00 00 07 e0 c4 10 00 02 01 01 07", makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",14), new MakeParam("nextSize",12), new MakeParam("event", make(typeof(ShelfEvent), new MakeParam("EventSize",12), new MakeParam("EventId",57), new MakeParam("EventTime",0x0010c4e0), new MakeParam("GipN",2), new MakeParam("GipAddress",1), new MakeParam("SubCode",1), new MakeParam("SensorN",7)
		//					   ))));
		//		}

		//
		////test0fB() 
		//
		//		public virtual void test0fB()
		//		{
		//			smallReplyEncodeMesg("8f 2a 0e 0c 0c 39 00 00 07 e0 c4 10 00 02 01 01 07", makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.OK_RESET), new MakeParam("size",14), new MakeParam("nextSize",12), new MakeParam("event", make(typeof(ShelfEvent), new MakeParam("EventSize",12), new MakeParam("EventId",57), new MakeParam("EventTime",0x0010c4e0), new MakeParam("GipN",2), new MakeParam("GipAddress",1), new MakeParam("SubCode",1), new MakeParam("SensorN",7)
		//					   ))));
		//		}

		//
		////test0fC() 
		//
		//		public virtual void test0fC()
		//		{
		//			smallReplyEncodeMesg("8f 28 00", makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EOF), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test0fD() 
		//
		//		public virtual void test0fD()
		//		{
		//			smallReplyEncodeMesg("8f 29 00", makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EOF_RESET), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test0fE() 
		//
		//		public virtual void test0fE()
		//		{
		//			smallReplyEncodeMesg("8f 2c 00", makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EMPTY), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test0fF() 
		//
		//		public virtual void test0fF()
		//		{
		//			smallReplyEncodeMesg("8f 2b 00", makeMesg(typeof(GetNextEventReply), new MakeParam("result",MesgResults.INVALID_CURRENT_POINTER), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test10A() 
		//
		//		public virtual void test10A()
		//		{
		//			smallReplyEncodeMesg("90 00 04 07 03 64 1e", makeMesg(typeof(GetParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DirectCommFixedParams),"size=2","version=3")), new MakeParam("settableParams", make(typeof(DirectCommSettableParams),"size=4","version=3","hostCommTimeout=100","directConnectTime=30"))
		//					   ))));
		//		}

		//
		////test10B() 
		//
		//		public virtual void test10B()
		//		{
		//			smallReplyEncodeMesg("90 00 05 01 03 00 00 01", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DataStoreFixedParams), "size=5", "version=3", "maxEventSpace=0x10000")), new MakeParam("settableParams", make(typeof(DataStoreSettableParams), "size=2", "version=3"))
		//					   ))));
		//		}

		//
		////test10C() 
		//
		//		public virtual void test10C()
		//		{
		//			smallReplyEncodeMesg("90 00 02 02 03", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(ConfigFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(ConfigSettableParams), "size=2", "version=3"))
		//					   ))));
		//		}

		//
		////test10D() 
		//
		//		public virtual void test10D()
		//		{
		//			smallReplyEncodeMesg("90 00 12 03 02 31 32 33 34 35 00 00 00 00 00 00 00 00 00 00 00", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",18), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(GlobalFixedParams), "size=2", "version=2")), new MakeParam("settableParams", make(typeof(GlobalSettableParams), "size=7", "version=2", "barID=12345"))
		//					   ))));
		//		}

		//
		////test10E() 
		//
		//		public virtual void test10E()
		//		{
		//			smallReplyEncodeMesg("90 00 04 04 03 12 34", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(PowerFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(PowerSettableParams), "size=4", "version=3", "batteryThreshold=0x012", "shutdownDelay=0x034"))
		//					   ))));
		//		}

		//
		////test10F() 
		//
		//		public virtual void test10F()
		//		{
		//			smallReplyEncodeMesg("90 00 02 05 01", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(RefillFixedParams), "size=2", "version=1")), new MakeParam("settableParams", make(typeof(RefillSettableParams), "size=2", "version=1"))
		//					   ))));
		//		}

		//
		////test10G() 
		//
		//		public virtual void test10G()
		//		{
		//			smallReplyEncodeMesg("90 00 02 06 01", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(SafeFixedParams), "size=2", "version=1")), new MakeParam("settableParams", make(typeof(SafeSettableParams), "size=2", "version=1"))
		//					   ))));
		//		}

		//
		////test10H() 
		//
		//		public virtual void test10H()
		//		{
		//			smallReplyEncodeMesg("90 00 06 08 03 12 34 64 1e", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(TpCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(TpCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))
		//					   ))));
		//		}

		//
		////test10I() 
		//
		//		public virtual void test10I()
		//		{
		//			smallReplyEncodeMesg("90 00 06 09 03 12 34 64 1e", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(CoaxCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(CoaxCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))
		//					   ))));
		//		}

		//
		////test10J() 
		//
		//		public virtual void test10J()
		//		{
		//			smallReplyEncodeMesg("90 00 19 0c 03 02 04 12 34 03 14 02 02 02 98 76 54 32 07 03 06 03 07 07 02 01 14 00", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",25), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(IrShelfFixedParams), "size=6", "version=3", "depth=2", "width=4", "inactiveDflt=0x1234")), new MakeParam("settableParams", make(typeof(IrShelfSettableParams), "size=21", "version=3", "t0=3", "t1=20", "pgaPower1=2", "pgaPower1=2", "cmpPower=2", "sensitivity=0x9876", "inactive=0x5432", "pga1GainLow=7", "pga1GainHigh=3", "pga2GainLow=6", "pga2GainHigh=3", "cmpThresholdLow=7", "cmpThresholdHigh=7", "debounceScans=2", "vendTimeout=1", "occludeTime=20", "initialRefillRequired=0"))
		//					   ))));
		//		}

		//
		////test10K() 
		//
		//		public virtual void test10K()
		//		{
		//			smallReplyEncodeMesg("90 00 03 0d 03 c8", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",3), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(BluetoothCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(BluetoothCommSettableParams), "size=3", "version=3", "hostCommTimeout=200"))
		//					   ))));
		//		}

		//
		////test10L() 
		//
		//		public virtual void test10L()
		//		{
		//			smallReplyEncodeMesg("90 00 0f 10 03 01 01 01 0a 0a 0a 02 02 00 00 00 0a 0a", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",15), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DoorFixedParams), "size=5", "version=3", "hasLock=true", "hasLights=true", "lockType=1")), new MakeParam("settableParams", make(typeof(DoorSettableParams), "size=12", "version=3", "doorCloseDelay=10", "maxLockingTime=10", "maxUnlockingTime=10", "extraLockingTime=2", "extraUnlockingTime=2", "lockOnMainsFailTime=0", "lockOnCommFailTime=0", "unlockOnOpen=0", "interiorLightLevel=10", "exteriorLightLevel=10"))
		//					   ))));
		//		}

		//
		////test10M() 
		//
		//		public virtual void test10M()
		//		{
		//			smallReplyEncodeMesg("90 00 02 11 03", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(ChillerFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(ChillerSettableParams), "size=2", "version=3"))
		//					   ))));
		//		}

		//
		////test10N() 
		//
		//		public virtual void test10N()
		//		{
		//			smallReplyEncodeMesg("90 00 02 12 03", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(SafePlaceFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(SafePlaceSettableParams), "size=2", "version=3"))
		//					   ))));
		//		}

		//
		////test10O() 
		//
		//		public virtual void test10O()
		//		{
		//			smallReplyEncodeMesg("90 00 0c 13 03 0a 00 0a c0 a8 02 02 11 27 0a", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(XPortCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(XPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))
		//					   ))));
		//		}

		//
		////test10P() 
		//
		//		public virtual void test10P()
		//		{
		//			smallReplyEncodeMesg("90 00 0c 14 03 0a 00 0a c0 a8 02 02 11 27 0a", makeMesg(typeof(GetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(WiPortCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(WiPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))
		//					   ))));
		//		}

		//
		////test11() 
		//
		//		public virtual void test11()
		//		{
		//			smallReplyEncodeMesg("91 00 19 01 08 07 03 01 01 00 00 01 02 02 03 02 04 02 05 01 06 01 0c 03 02 04 aa 55", makeMesg(typeof(GetPhysicalConfigReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 25), new MakeParam("startPluginN", 1), new MakeParam("physicalUnits", Arrays.asList(make(typeof(DirectCommFixedParams), "size=2","version=3"), make(typeof(DataStoreFixedParams), "size=5", "version=1", "maxEventSpace=0x10000"), make(typeof(ConfigFixedParams), "size=2", "version=2"), make(typeof(GlobalFixedParams), "size=2", "version=2"), make(typeof(PowerFixedParams), "size=2", "version=2"), make(typeof(RefillFixedParams), "size=2", "version=1"), make(typeof(SafeFixedParams), "size=2", "version=1"), make(typeof(IrShelfFixedParams), "size=6", "version=3", "depth=2", "width=4", "inactiveDflt=0x0aa55")))
		//			   ));
		//		}

		//
		////test12() 
		//
		//		public virtual void test12()
		//		{
		//			smallReplyEncodeMesg("92 00 07 07 01 02 00 00 01 02", makeMesg(typeof(GetPluginAddressesReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",7), new MakeParam("pluginAddresses", new int[] {7, 1, 2, 0, 0, 1, 2})
		//			   ));
		//		}

		//
		////test13A() 
		//
		//		public virtual void test13A()
		//		{
		//			smallReplyEncodeMesg("93 00 04 07 03 64 1e", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(DirectCommSettableParams), "size=4","version=3","hostCommTimeout=100","directConnectTime=30"))));
		//		}

		//
		////test13B() 
		//
		//		public virtual void test13B()
		//		{
		//			smallReplyEncodeMesg("93 00 02 01 03", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(DataStoreSettableParams), "size=2", "version=3"))));
		//		}

		//
		////test13C() 
		//
		//		public virtual void test13C()
		//		{
		//			smallReplyEncodeMesg("93 00 02 02 03", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(ConfigSettableParams), "size=2", "version=3"))));
		//		}

		//
		////test13D() 
		//
		//		public virtual void test13D()
		//		{
		//			smallReplyEncodeMesg("93 00 12 03 02 31 32 33 34 35 00 00 00 00 00 00 00 00 00 00 00", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",18), new MakeParam("data", make(typeof(GlobalSettableParams), "size=7", "version=2", "barID=12345"))));
		//		}

		//
		////test13E() 
		//
		//		public virtual void test13E()
		//		{
		//			smallReplyEncodeMesg("93 00 04 04 03 12 34", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(PowerSettableParams), "size=4", "version=3", "batteryThreshold=0x012", "shutdownDelay=0x034"))));
		//		}

		//
		////test13F() 
		//
		//		public virtual void test13F()
		//		{
		//			smallReplyEncodeMesg("93 00 02 05 01", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(RefillSettableParams), "size=2", "version=1"))));
		//		}

		//
		////test13G() 
		//
		//		public virtual void test13G()
		//		{
		//			smallReplyEncodeMesg("93 00 02 06 01", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(SafeSettableParams), "size=2", "version=1"))));
		//		}

		//
		////test13H() 
		//
		//		public virtual void test13H()
		//		{
		//			smallReplyEncodeMesg("93 00 06 08 03 12 34 64 1e", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(TpCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))));
		//		}

		//
		////test13I() 
		//
		//		public virtual void test13I()
		//		{
		//			smallReplyEncodeMesg("93 00 06 09 03 12 34 64 1e", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(CoaxCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))));
		//		}

		//
		////test13J() 
		//
		//		public virtual void test13J()
		//		{
		//			smallReplyEncodeMesg("93 00 15 0c 03 03 14 02 02 02 98 76 54 32 07 03 06 03 07 07 02 01 14 00", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",21), new MakeParam("data", make(typeof(IrShelfSettableParams), "size=21", "version=3", "t0=3", "t1=20", "pgaPower1=2", "pgaPower1=2", "cmpPower=2", "sensitivity=0x9876", "inactive=0x5432", "pga1GainLow=7", "pga1GainHigh=3", "pga2GainLow=6", "pga2GainHigh=3", "cmpThresholdLow=7", "cmpThresholdHigh=7", "debounceScans=2", "vendTimeout=1", "occludeTime=20", "initialRefillRequired=0"))));
		//		}

		//
		////test13K() 
		//
		//		public virtual void test13K()
		//		{
		//			smallReplyEncodeMesg("93 00 03 0d 03 c8", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",3), new MakeParam("data", make(typeof(BluetoothCommSettableParams), "size=3", "version=3", "hostCommTimeout=200"))));
		//		}

		//
		////test13L() 
		//
		//		public virtual void test13L()
		//		{
		//			smallReplyEncodeMesg("93 00 0c 10 03 0a 0a 0a 02 02 00 00 00 0a 0a", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(DoorSettableParams), "size=12", "version=3", "doorCloseDelay=10", "maxLockingTime=10", "maxUnlockingTime=10", "extraLockingTime=2", "extraUnlockingTime=2", "lockOnMainsFailTime=0", "lockOnCommFailTime=0", "unlockOnOpen=0", "interiorLightLevel=10", "exteriorLightLevel=10"))));
		//		}

		//
		////test13M() 
		//
		//		public virtual void test13M()
		//		{
		//			smallReplyEncodeMesg("93 00 02 11 03", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(ChillerSettableParams), "size=2", "version=3"))));
		//		}

		//
		////test13N() 
		//
		//		public virtual void test13N()
		//		{
		//			smallReplyEncodeMesg("93 00 02 12 03", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(SafePlaceSettableParams), "size=2", "version=3"))));
		//		}

		//
		////test13O() 
		//
		//		public virtual void test13O()
		//		{
		//			smallReplyEncodeMesg("93 00 0c 13 03 0a 00 0a c0 a8 02 02 11 27 0a", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(XPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))));
		//		}

		//
		////test13P() 
		//
		//		public virtual void test13P()
		//		{
		//			smallReplyEncodeMesg("93 00 0c 14 03 0a 00 0a c0 a8 02 02 11 27 0a", makeMesg(typeof(GetSettableParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(WiPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))
		//			   ));
		//		}

		//
		////test14() 
		//
		//		public virtual void test14()
		//		{
		//			smallReplyEncodeMesg("94 00 13 01 78 90 00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff", makeMesg(typeof(GetStaticRamDataReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 19), new MakeParam("ramBank", 1), new MakeParam("ramOffset", 0x7890), new MakeParam("ramData", parseHexBytes("00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff"))
		//			   ));
		//		}

		//
		////test15() 
		//
		//		public virtual void test15()
		//		{
		//			smallReplyEncodeMesg("95 00 10 05 01 10 11 02 20 22 03 30 33 04 40 44 05 50 55", makeMesg(typeof(GetStaticRamInfoReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",16), new MakeParam("data", make(typeof(StaticRamInfo), new MakeParam("NSections",5), new MakeParam("SectionType",new int[]{1, 2, 3, 4, 5}), new MakeParam("SectionPage",new int[]{16, 32, 48, 64, 80}), new MakeParam("SectionSize",new int[]{17, 34, 51, 68, 85})
		//					   ))));
		//		}

		//
		////test16A() 
		//
		//		public virtual void test16A()
		//		{
		//			smallReplyEncodeMesg("96 00 02 11 01", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(ChillerStatus), new MakeParam("size", 2), new MakeParam("version", 1)
		//					   ))));
		//		}

		//
		////test16B() 
		//
		//		public virtual void test16B()
		//		{
		//			smallReplyEncodeMesg("96 00 04 02 02 02 01", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(ConfigStatus), new MakeParam("size",4), new MakeParam("version",2), new MakeParam("SavedConfigStatus",ConfigStatus.CONFIGURED_OK), new MakeParam("Misconfigured",1)
		//					   ))));
		//		}

		//
		////test16C() 
		//
		//		public virtual void test16C()
		//		{
		//			smallReplyEncodeMesg("96 00 16 01 01 00 00 16 01 00 00 17 00 00 01 1f 00 00 01 11 00 1a 22 ea 22", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x16), new MakeParam("data", make(typeof(DataStoreStatus), new MakeParam("size",0x16), new MakeParam("version",1), new MakeParam("ResetFlag", 0), new MakeParam("NEvents", 0x0016), new MakeParam("FirstEventId", 0x000001), new MakeParam("NextEventId", 0x000017), new MakeParam("HeadOffset", 0x011f), new MakeParam("TailOffset", 0x0000), new MakeParam("CurrentOffset", 0x0111), new MakeParam("NRecords", 0), new MakeParam("NextRecordOffset", 0x1a22), new MakeParam("RecordFreeSpace", 0xea22)
		//					   ))));
		//		}

		//
		////test16D() 
		//
		//		public virtual void test16D()
		//		{
		//			smallReplyEncodeMesg("96 00 18 10 01 01 01 01 00 00 02 00 00 12 34 56 78 9a bc de f0 11 22 33 44 09 00", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x18), new MakeParam("data", make(typeof(DoorStatus), new MakeParam("size",0x18), new MakeParam("version",1), new MakeParam("DoorState", DoorStatus.OPEN_DOOR_STATE), new MakeParam("ActualLockState", DoorStatus.UNLOCKED_LOCK_STATE), new MakeParam("IntendedLockState", bytesToInts(parseHexBytes("01 00 00 02 00 00"))), new MakeParam("LapseTimeLeft", new int[] {0x1234, 0x5678, 0x9abc, 0xdef0, 0x1122, 0x3344}), new MakeParam("InteriorLightLevel", 9), new MakeParam("ExteriorLightLevel", 0)
		//					   ))));
		//		}

		//
		////test16E() 
		//
		//		public virtual void test16E()
		//		{
		//			smallReplyEncodeMesg("96 00 02 7d 01", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(DummyShelfStatus), new MakeParam("size",2), new MakeParam("version",1)
		//					   ))));
		//		}

		//
		////test16F() 
		//
		//		public virtual void test16F()
		//		{
		//			smallReplyEncodeMesg("96 00 03 03 02 01", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",3), new MakeParam("data", make(typeof(GlobalStatus), new MakeParam("size",3), new MakeParam("version",2), new MakeParam("HostCommIsUp", 1)
		//					   ))));
		//		}

		//
		////test16G1() 
		//
		//		public virtual void test16G1()
		//		{
		//			smallReplyEncodeMesg("96 00 1d 0d 03 11 22 33 44 55 66 77 88 99 01 30 30 30 34 33 65 32 33 32 64 33 62 32 2e 32 20 20", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x1d), new MakeParam("data", make(typeof(BluetoothCommStatus), new MakeParam("size",0x1d), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877), new MakeParam("Mode", BluetoothCommStatus.COMMAND_MODE), new MakeParam("BDAddress", new string(parseHexBytes("30 30 30 34 33 65 32 33 32 64 33 62"))), new MakeParam("KCSerialVer", new string(parseHexBytes("32 2e 32 20 20")))
		//					   ))));
		//		}

		//
		////test16G2() 
		//
		//		public virtual void test16G2()
		//		{
		//			smallReplyEncodeMesg("96 00 0c 09 03 11 22 33 44 55 66 77 88 99 ab", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x0c), new MakeParam("data", make(typeof(CoaxCommStatus), new MakeParam("size",0x0c), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877), new MakeParam("SignalStrength", 0x00ab)
		//					   ))));
		//		}

		//
		////test16G3() 
		//
		//		public virtual void test16G3()
		//		{
		//			smallReplyEncodeMesg("96 00 0b 07 03 11 22 33 44 55 66 77 88 99", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x0b), new MakeParam("data", make(typeof(DirectCommStatus), new MakeParam("size",0x0b), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877)
		//					   ))));
		//		}

		//
		////test16G4() 
		//
		//		public virtual void test16G4()
		//		{
		//			smallReplyEncodeMesg("96 00 0b 08 03 11 22 33 44 55 66 77 88 99", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x0b), new MakeParam("data", make(typeof(TpCommStatus), new MakeParam("size",0x0b), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877)
		//					   ))));
		//		}

		//
		////test16G5() 
		//
		//		public virtual void test16G5()
		//		{
		//			smallReplyEncodeMesg("96 00 1b " + "13 03 " + "11 22 33 " + "44 55 66 " + "77 88 99 " + "04 " + "c0 a8 02 03 " + "01 02 03 04 05 06 " + "50 06 " + "57 38 " + "02", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x1b), new MakeParam("data", make(typeof(XPortCommStatus), new MakeParam("size",0x1b), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877), new MakeParam("Mode", LtrxCommStatus.FAULTY_MODE), new MakeParam("IPAddress", 0xc0a80203), new MakeParam("MACAddress", new int[] {1, 2, 3, 4, 5, 6}), new MakeParam("SWVersion", 0x0650), new MakeParam("myFileName", new string(parseHexBytes("57 38"))), new MakeParam("FaultReason", LtrxCommStatus.FR_NO_ZZZ_PROMPT)
		//					   ))));
		//		}

		//
		////test16G6() 
		//
		//		public virtual void test16G6()
		//		{
		//			smallReplyEncodeMesg("96 00 1c " + "14 03 " + "11 22 33 " + "44 55 66 " + "77 88 99 " + "04 " + "c0 a8 02 03 " + "01 02 03 04 05 06 " + "50 06 " + "57 38 " + "02 " + "01", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0x1c), new MakeParam("data", make(typeof(WiPortCommStatus), new MakeParam("size",0x1c), new MakeParam("version",3), new MakeParam("MessageCount", 0x332211), new MakeParam("CrcErrorCount", 0x665544), new MakeParam("GipTimeoutCount", 0x998877), new MakeParam("Mode", LtrxCommStatus.FAULTY_MODE), new MakeParam("IPAddress", 0xc0a80203), new MakeParam("MACAddress", new int[] {1, 2, 3, 4, 5, 6}), new MakeParam("SWVersion", 0x0650), new MakeParam("myFileName", new string(parseHexBytes("57 38"))), new MakeParam("FaultReason", LtrxCommStatus.FR_NO_ZZZ_PROMPT), new MakeParam("ParamsValid", 1)
		//					   ))));
		//		}

		//
		////test16H() 
		//
		//		public virtual void test16H()
		//		{
		//			smallReplyEncodeMesg("96 00 0f " + "0c 03 " + "28 " + "12 34 " + "00 00 " + "90 90 90 90 90 90 90 90", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",15), new MakeParam("data", make(typeof(IrShelfStatus), new MakeParam("DATA_SIZE", 8 + 5), new MakeParam("size",15), new MakeParam("version",3), new MakeParam("NSensors", 8), new MakeParam("Refilling", RefillStatus.NOT_REFILLING_REFILL_STATE), new MakeParam("PendingInactive", 0x1234), new MakeParam("sensors", new IrShelfSensor[] {(IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0"), (IrShelfSensor) make(typeof(IrShelfSensor), "occupied=false", "state=18", "vendCount=0")})
		//					   ))));
		//		}

		//
		////test16I() 
		//
		//		public virtual void test16I()
		//		{
		//			smallReplyEncodeMesg("96 00 05 04 02 01 01 53", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(PowerStatus), new MakeParam("size",5), new MakeParam("version",2), new MakeParam("MainsConnected", 1), new MakeParam("BatteryOK", 1), new MakeParam("BatteryLevel", 0x53)
		//					   ))));
		//		}

		//
		////test16J() 
		//
		//		public virtual void test16J()
		//		{
		//			smallReplyEncodeMesg("96 00 05 05 02 01 01 00", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(RefillStatus), new MakeParam("size",5), new MakeParam("version",2), new MakeParam("RefillState", RefillStatus.NOT_REFILLING_REFILL_STATE), new MakeParam("RefillLockState", RefillStatus.LOCKED_REFILL_LOCK_STATE), new MakeParam("RefillLedIsOn", 0)
		//					   ))));
		//		}

		//
		////test16K() 
		//
		//		public virtual void test16K()
		//		{
		//			smallReplyEncodeMesg("96 00 02 12 01", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(SafePlaceStatus), new MakeParam("size",2), new MakeParam("version",1)
		//					   ))));
		//		}

		//
		////test16L() 
		//
		//		public virtual void test16L()
		//		{
		//			smallReplyEncodeMesg("96 00 04 06 02 01 01", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(SafeStatus), new MakeParam("size",4), new MakeParam("version",2), new MakeParam("Connected", 1), new MakeParam("Locked", 1)
		//					   ))));
		//		}

		//
		////test16M() 
		//
		//		public virtual void test16M()
		//		{
		//			smallReplyEncodeMesg("96 00 06 7f 01 01 02 03 04", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(TestStatus), new MakeParam("size",6), new MakeParam("version",1), new MakeParam("StOne", 1), new MakeParam("StTwo", 2), new MakeParam("StThree", 3), new MakeParam("StFour", 4)
		//					   ))));
		//		}

		//
		////test17() 
		//
		//		public virtual void test17()
		//		{
		//			smallReplyEncodeMesg("97 00 00", makeMesg(typeof(HostCommStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)));
		//		}

		//
		////test18() 
		//
		//		public virtual void test18()
		//		{
		//			smallReplyEncodeMesg("98 00 00", makeMesg(typeof(InitLogicalConfigReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)));
		//		}

		//
		////test19() 
		//
		//		public virtual void test19()
		//		{
		//			smallReplyEncodeMesg("99 00 00", makeMesg(typeof(MisconfiguredStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)));
		//		}

		//
		////test1a() 
		//
		//		public virtual void test1a()
		//		{
		//			smallReplyEncodeMesg("9a 00 00", makeMesg(typeof(PowerStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)));
		//		}

		//
		////ORIGINAL LINE: public void test1b() 
		//		public virtual void test1b()
		//		{
		//			smallReplyEncodeMesg("9b 00 00", makeMesg(typeof(PutBarEventReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)));
		//		}

		//
		////test1c() 
		//
		//		public virtual void test1c()
		//		{
		//			smallReplyEncodeMesg("9c 00 01 01", makeMesg(typeof(RecordCreateReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",1), new MakeParam("RecordNumber", 1)
		//			   ));
		//		}

		//
		////test1d() 
		//
		//		public virtual void test1d()
		//		{
		//			smallReplyEncodeMesg("9d 00 03 01 00 20", makeMesg(typeof(RecordFindReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",3), new MakeParam("RecordNumber", 1), new MakeParam("RecordSize", 32)
		//			   ));
		//		}

		//
		////test1e() 
		//
		//		public virtual void test1e()
		//		{
		//			smallReplyEncodeMesg("9e 00 10 00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff", makeMesg(typeof(RecordReadReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",16), new MakeParam("RecordData", parseHexBytes("00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff"))
		//			   ));
		//		}

		//
		////test1f() 
		//
		//		public virtual void test1f()
		//		{
		//			smallReplyEncodeMesg("9f 00 00", makeMesg(typeof(RecordSwapReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test20() 
		//
		//		public virtual void test20()
		//		{
		//			smallReplyEncodeMesg("a0 00 00", makeMesg(typeof(RecordWriteReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test21() 
		//
		//		public virtual void test21()
		//		{
		//			smallReplyEncodeMesg("a1 00 00", makeMesg(typeof(RefillingStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test22() 
		//
		//		public virtual void test22()
		//		{
		//			smallReplyEncodeMesg("a2 00 00", makeMesg(typeof(RefillLedReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test23() 
		//
		//		public virtual void test23()
		//		{
		//			smallReplyEncodeMesg("a3 00 00", makeMesg(typeof(ResetReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test24() 
		//
		//		public virtual void test24()
		//		{
		//			smallReplyEncodeMesg("a4 00 00", makeMesg(typeof(SaveConfigReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test25() 
		//
		//		public virtual void test25()
		//		{
		//			smallReplyEncodeMesg("a5 00 00", makeMesg(typeof(SaveSettableParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test26() 
		//
		//		public virtual void test26()
		//		{
		//			smallReplyEncodeMesg("a6 80 02 12 34", makeMesg(typeof(SendBroadcastReply), new MakeParam("result",MesgResults.OK), new MakeParam("directConnected", true), new MakeParam("misconfigured", false), new MakeParam("size", 2), new MakeParam("barAddress", 0x1234)
		//			   ));
		//		}

		//
		////test27A() 
		//
		//		public virtual void test27A()
		//		{
		//			smallReplyEncodeMesg("a7 00 0e 0c 0c 39 00 00 07 e0 c4 10 00 02 01 01 07", makeMesg(typeof(GetFirstEventReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",14), new MakeParam("nextSize",12), new MakeParam("event", make(typeof(ShelfEvent), new MakeParam("EventSize",12), new MakeParam("EventId",57), new MakeParam("EventTime",0x0010c4e0), new MakeParam("GipN",2), new MakeParam("GipAddress",1), new MakeParam("SubCode",1), new MakeParam("SensorN",7)
		//					   ))));
		//		}

		//
		////test27B() 
		//
		//		public virtual void test27B()
		//		{
		//			smallReplyEncodeMesg("a7 2a 0e 0c 0c 39 00 00 07 e0 c4 10 00 02 01 01 07", makeMesg(typeof(GetFirstEventReply), new MakeParam("result",MesgResults.OK_RESET), new MakeParam("size",14), new MakeParam("nextSize",12), new MakeParam("event", make(typeof(ShelfEvent), new MakeParam("EventSize",12), new MakeParam("EventId",57), new MakeParam("EventTime",0x0010c4e0), new MakeParam("GipN",2), new MakeParam("GipAddress",1), new MakeParam("SubCode",1), new MakeParam("SensorN",7)
		//					   ))));
		//		}

		//
		////test27C() 
		//
		//		public virtual void test27C()
		//		{
		//			smallReplyEncodeMesg("a7 28 00", makeMesg(typeof(GetFirstEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EOF), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test27D() 
		//
		//		public virtual void test27D()
		//		{
		//			smallReplyEncodeMesg("a7 29 00", makeMesg(typeof(GetFirstEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EOF_RESET), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test27E() 
		//
		//		public virtual void test27E()
		//		{
		//			smallReplyEncodeMesg("a7 2c 00", makeMesg(typeof(GetFirstEventReply), new MakeParam("result",MesgResults.EVENT_LOG_EMPTY), new MakeParam("size",0)
		//			   ));
		//		}

		//
		////test28() 
		//
		//		public virtual void test28()
		//		{
		//			smallReplyEncodeMesg("a8 c0 09 04 04 96 00 04 02 02 02 01", makeMesg(typeof(SendToPhysicalReply), new MakeParam("DirectConnected",true), new MakeParam("Misconfigured",true), new MakeParam("result",MesgResults.OK), new MakeParam("size",9), new MakeParam("barAddress",0x0404), new MakeParam("data", makeMesg(typeof(GetStatusReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(ConfigStatus), new MakeParam("size",4), new MakeParam("version",2), new MakeParam("SavedConfigStatus",ConfigStatus.CONFIGURED_OK), new MakeParam("Misconfigured",1)
		//							   ))))));
		//		}

		//
		////test29() 
		//
		//		public virtual void test29()
		//		{
		//			smallReplyEncodeMesg("a9 00 00", makeMesg(typeof(SetLockIntentionReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test2a() 
		//
		//		public virtual void test2a()
		//		{
		//			smallReplyEncodeMesg("aa 00 00", makeMesg(typeof(SetLogicalConfigReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test2bA() 
		//
		//		public virtual void test2bA()
		//		{
		//			smallReplyEncodeMesg("ab 00 04 07 03 64 1e", makeMesg(typeof(SetParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DirectCommFixedParams),"size=2","version=3")), new MakeParam("settableParams", make(typeof(DirectCommSettableParams),"size=4","version=3","hostCommTimeout=100","directConnectTime=30"))
		//					   ))));
		//		}

		//
		////test2bB() 
		//
		//		public virtual void test2bB()
		//		{
		//			smallReplyEncodeMesg("ab 00 05 01 03 00 00 01", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DataStoreFixedParams), "size=5", "version=3", "maxEventSpace=0x10000")), new MakeParam("settableParams", make(typeof(DataStoreSettableParams), "size=2", "version=3"))
		//					   ))));
		//		}

		//
		////test2bC() 
		//
		//		public virtual void test2bC()
		//		{
		//			smallReplyEncodeMesg("ab 00 02 02 03", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(ConfigFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(ConfigSettableParams), "size=2", "version=3"))
		//					   ))));
		//		}

		//
		////test2bD() 
		//
		//		public virtual void test2bD()
		//		{
		//			smallReplyEncodeMesg("ab 00 12 03 02 31 32 33 34 35 00 00 00 00 00 00 00 00 00 00 00", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",18), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(GlobalFixedParams), "size=2", "version=2")), new MakeParam("settableParams", make(typeof(GlobalSettableParams), "size=7", "version=2", "barID=12345"))
		//					   ))));
		//		}

		//
		////test2bE() 
		//
		//		public virtual void test2bE()
		//		{
		//			smallReplyEncodeMesg("ab 00 04 04 03 12 34", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",4), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(PowerFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(PowerSettableParams), "size=4", "version=3", "batteryThreshold=0x012", "shutdownDelay=0x034"))
		//					   ))));
		//		}

		//
		////test2bF() 
		//
		//		public virtual void test2bF()
		//		{
		//			smallReplyEncodeMesg("ab 00 02 05 01", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(RefillFixedParams), "size=2", "version=1")), new MakeParam("settableParams", make(typeof(RefillSettableParams), "size=2", "version=1"))
		//					   ))));
		//		}

		//
		////test2bG() 
		//
		//		public virtual void test2bG()
		//		{
		//			smallReplyEncodeMesg("ab 00 02 06 01", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(SafeFixedParams), "size=2", "version=1")), new MakeParam("settableParams", make(typeof(SafeSettableParams), "size=2", "version=1"))
		//					   ))));
		//		}

		//
		////test2bH() 
		//
		//		public virtual void test2bH()
		//		{
		//			smallReplyEncodeMesg("ab 00 06 08 03 12 34 64 1e", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(TpCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(TpCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))
		//					   ))));
		//		}

		//
		////test2bI() 
		//
		//		public virtual void test2bI()
		//		{
		//			smallReplyEncodeMesg("ab 00 06 09 03 12 34 64 1e", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",6), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(CoaxCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(CoaxCommSettableParams), "size=6", "version=3", "barAddress=0x1234", "hostCommTimeout=100", "hostCommFailTime=30"))
		//					   ))));
		//		}

		//
		////test2bJ() 
		//
		//		public virtual void test2bJ()
		//		{
		//			smallReplyEncodeMesg("ab 00 19 0c 03 02 04 12 34 03 14 02 02 02 98 76 54 32 07 03 06 03 07 07 02 01 14 00", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",25), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(IrShelfFixedParams), "size=6", "version=3", "depth=2", "width=4", "inactiveDflt=0x1234")), new MakeParam("settableParams", make(typeof(IrShelfSettableParams), "size=21", "version=3", "t0=3", "t1=20", "pgaPower1=2", "pgaPower1=2", "cmpPower=2", "sensitivity=0x9876", "inactive=0x5432", "pga1GainLow=7", "pga1GainHigh=3", "pga2GainLow=6", "pga2GainHigh=3", "cmpThresholdLow=7", "cmpThresholdHigh=7", "debounceScans=2", "vendTimeout=1", "occludeTime=20", "initialRefillRequired=0"))
		//					   ))));
		//		}

		//
		////test2bK() 
		//
		//		public virtual void test2bK()
		//		{
		//			smallReplyEncodeMesg("ab 00 03 0d 03 c8", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",3), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(BluetoothCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(BluetoothCommSettableParams), "size=3", "version=3", "hostCommTimeout=200"))
		//					   ))));
		//		}

		//
		////test2bL() 
		//
		//		public virtual void test2bL()
		//		{
		//			smallReplyEncodeMesg("ab 00 0f 10 03 01 01 01 0a 0a 0a 02 02 00 00 00 0a 0a", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",15), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(DoorFixedParams), "size=5", "version=3", "hasLock=true", "hasLights=true", "lockType=1")), new MakeParam("settableParams", make(typeof(DoorSettableParams), "size=12", "version=3", "doorCloseDelay=10", "maxLockingTime=10", "maxUnlockingTime=10", "extraLockingTime=2", "extraUnlockingTime=2", "lockOnMainsFailTime=0", "lockOnCommFailTime=0", "unlockOnOpen=0", "interiorLightLevel=10", "exteriorLightLevel=10"))
		//					   ))));
		//		}

		//
		////test2bM() 
		//
		//		public virtual void test2bM()
		//		{
		//			smallReplyEncodeMesg("ab 00 02 11 03", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(ChillerFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(ChillerSettableParams), "size=2", "version=3"))
		//					   ))));
		//		}

		//
		////test2bN() 
		//
		//		public virtual void test2bN()
		//		{
		//			smallReplyEncodeMesg("ab 00 02 12 03", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(SafePlaceFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(SafePlaceSettableParams), "size=2", "version=3"))
		//					   ))));
		//		}

		//
		////test2bO() 
		//
		//		public virtual void test2bO()
		//		{
		//			smallReplyEncodeMesg("ab 00 0c 13 03 0a 00 0a c0 a8 02 02 11 27 0a", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(XPortCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(XPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))
		//					   ))));
		//		}

		//
		////test2bP() 
		//
		//		public virtual void test2bP()
		//		{
		//			smallReplyEncodeMesg("ab 00 0c 14 03 0a 00 0a c0 a8 02 02 11 27 0a", makeMesg(typeof(SetParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",12), new MakeParam("data", make(typeof(Params), new MakeParam("fixedParams", make(typeof(WiPortCommFixedParams), "size=2", "version=3")), new MakeParam("settableParams", make(typeof(WiPortCommSettableParams), "size=12", "version=3", "hostCommTimeout=10", "hostCommFailTime=0", "eventPollTime=10", "hostIPAddress=0x00c0a80202", "hostPort=10001", "registerPeriod=10"))
		//					   ))));
		//		}

		//
		////test2cA() 
		//
		//		public virtual void test2cA()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 07 03", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(DirectCommFixedParams),"size=2","version=3"))
		//			   ));
		//		}

		//
		////test2cB() 
		//
		//		public virtual void test2cB()
		//		{
		//			smallReplyEncodeMesg("ac 00 05 01 03 00 00 01", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(DataStoreFixedParams), "size=5", "version=3", "maxEventSpace=0x10000"))
		//			   ));
		//		}

		//
		////test2cC() 
		//
		//		public virtual void test2cC()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 02 03", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(ConfigFixedParams), "size=2", "version=3"))
		//			   ));
		//		}

		//
		////test2cD() 
		//
		//		public virtual void test2cD()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 03 02", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(GlobalFixedParams), "size=2", "version=2"))
		//			   ));
		//		}

		//
		////test2cE() 
		//
		//		public virtual void test2cE()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 04 03", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(PowerFixedParams), "size=2", "version=3"))
		//			   ));
		//		}

		//
		////test2cF() 
		//
		//		public virtual void test2cF()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 05 01", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(RefillFixedParams), "size=2", "version=1"))
		//			   ));
		//		}

		//
		////test2cG() 
		//
		//		public virtual void test2cG()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 06 01", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(SafeFixedParams), "size=2", "version=1"))
		//			   ));
		//		}

		//
		////test2cH() 
		//
		//		public virtual void test2cH()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 08 03", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(TpCommFixedParams), "size=2", "version=3"))
		//			   ));
		//		}

		//
		////test2cI() 
		//
		//		public virtual void test2cI()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 09 03", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(CoaxCommFixedParams), "size=2", "version=3"))
		//			   ));
		//		}

		//
		////test2cJ() 
		//
		//		public virtual void test2cJ()
		//		{
		//			smallReplyEncodeMesg("ac 00 06 0c 03 02 04 12 34", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",0x6), new MakeParam("data", make(typeof(IrShelfFixedParams), "size=6", "version=3", "depth=2", "width=4", "inactiveDflt=0x1234"))
		//			   ));
		//		}

		//
		////test2cK() 
		//
		//		public virtual void test2cK()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 0d 03", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(BluetoothCommFixedParams), "size=2", "version=3"))
		//			   ));
		//		}

		//
		////test2cL() 
		//
		//		public virtual void test2cL()
		//		{
		//			smallReplyEncodeMesg("ac 00 05 10 03 01 01 01", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",5), new MakeParam("data", make(typeof(DoorFixedParams), "size=5", "version=3", "hasLock=true", "hasLights=true", "lockType=1"))
		//			   ));
		//		}

		//
		////test2cM() 
		//
		//		public virtual void test2cM()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 11 03", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(ChillerFixedParams), "size=2", "version=3"))
		//			   ));
		//		}

		//
		////test2cN() 
		//
		//		public virtual void test2cN()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 12 03", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(SafePlaceFixedParams), "size=2", "version=3"))
		//			   ));
		//		}

		//
		////test2cO() 
		//
		//		public virtual void test2cO()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 13 03", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(XPortCommFixedParams), "size=2", "version=3"))
		//			   ));
		//		}

		//
		////test2cP() 
		//
		//		public virtual void test2cP()
		//		{
		//			smallReplyEncodeMesg("ac 00 02 14 03", makeMesg(typeof(GetFixedParamsReply), new MakeParam("result", MesgResults.OK), new MakeParam("size",2), new MakeParam("data", make(typeof(WiPortCommFixedParams), "size=2", "version=3"))
		//			   ));
		//		}

		//
		////test2d() 
		//
		//		public virtual void test2d()
		//		{
		//			smallReplyEncodeMesg("ad 00 00", makeMesg(typeof(VirtualRefillingReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test2e() 
		//
		//		public virtual void test2e()
		//		{
		//			smallReplyEncodeMesg("ae 00 00", makeMesg(typeof(WarmResetReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test2f() 
		//
		//		public virtual void test2f()
		//		{
		//			smallReplyEncodeMesg("af 00 12 12 34 00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff", makeMesg(typeof(GetFlashReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", Limits.FLASH_DATA_SIZE+2), new MakeParam("flashAddress", 0x1234), new MakeParam("flashData", parseHexBytes("00 11 22 33 44 55 66 77 88 99 aa bb cc dd ee ff"))
		//			   ));
		//		}

		//
		////test30() 
		//
		//		public virtual void test30()
		//		{
		//			smallReplyEncodeMesg("b0 00 1c 11 11 22 22 33 33 44 44 55 55 66 66 77 77 01 01 02 02 03 03 04 04 05 05 06 06 07 07", makeMesg(typeof(GetConfigInfoReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 14 * 2), new MakeParam("data", make(typeof(ConfigInfo), new MakeParam("RamAddresses", new int[]{0x1111, 0x2222, 0x3333, 0x4444}), new MakeParam("FlashAddresses", new int[]{0x5555, 0x6666, 0x7777}), new MakeParam("RamSizes", new int[]{0x0101, 0x0202, 0x0303, 0x0404}), new MakeParam("FlashSizes", new int[]{0x0505, 0x0606, 0x0707})
		//					   ))));
		//		}

		//
		////test31() 
		//
		//		public virtual void test31()
		//		{
		//			smallReplyEncodeMesg("b1 00 00", makeMesg(typeof(PutExternalEventReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test32() 
		//
		//		public virtual void test32()
		//		{
		//			smallReplyEncodeMesg("b2 00 00", makeMesg(typeof(SetLightLevelsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test34() 
		//
		//		public virtual void test34()
		//		{
		//			smallReplyEncodeMesg("b4 00 03 01 02 03", makeMesg(typeof(EventsFromBarReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 3), new MakeParam("ackID", 0x030201)
		//			   ));
		//		}

		//
		////test35() 
		//
		//		public virtual void test35()
		//		{
		//			smallReplyEncodeMesg("b5 00 00", makeMesg(typeof(RewindEventSpoolerReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test36A() 
		//
		//		public virtual void test36A()
		//		{
		//			smallReplyEncodeMesg("b6 00 01 01", makeMesg(typeof(BluetoothTestReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 1), new MakeParam("LastResult", BluetoothTestReply.LAST_RESULT_ERR)
		//			   ));
		//		}

		//
		////test36B() 
		//
		//		public virtual void test36B()
		//		{
		//			smallReplyEncodeMesg("b6 00 01 01", makeMesg(typeof(BluetoothTestReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 1), new MakeParam("LastResult", BluetoothTestReply.LAST_RESULT_ERR)
		//			   ));
		//		}

		//
		////test37() 
		//
		//		public virtual void test37()
		//		{
		//			smallReplyEncodeMesg("b7 00 0c 32 30 30 38 30 35 31 36 31 32 34 35", makeMesg(typeof(GetModuleDateReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 12), new MakeParam("ModuleDate", "200805161245")
		//			   ));
		//		}

		//
		////test38() 
		//
		//		public virtual void test38()
		//		{
		//			smallReplyEncodeMesg("b8 00 00", makeMesg(typeof(SetVendTimeReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test39() 
		//
		//		public virtual void test39()
		//		{
		//			smallReplyEncodeMesg("b9 00 00", makeMesg(typeof(RegisterBarReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test3a() 
		//
		//		public virtual void test3a()
		//		{
		//			smallReplyEncodeMesg("ba 00 00", makeMesg(typeof(SetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}

		//
		////test3b() 
		//
		//		public virtual void test3b()
		//		{

		//			smallReplyEncodeMesg("bb 00 1a 31 32 33 34 00 00 00 00 00 00 00 00 00 00 00 00 b6 d0 01 00 b4 00 03 01 02 03", makeMesg(typeof(IPCommReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 26), new MakeParam("barID", "1234"), new MakeParam("seqN", 0x0001d0b6), new MakeParam("data", makeMesg(typeof(EventsFromBarReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 3), new MakeParam("ackID", 0x030201)
		//					   ))));
		//		}

		//
		////test3c() 
		//
		//		public virtual void test3c()
		//		{
		//			smallReplyEncodeMesg("bc 00 00", makeMesg(typeof(SetGipPowerReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0)
		//			   ));
		//		}


		//test3d() 

		public virtual void test3d()
		{
			smallReplyEncodeMesg("bd 00 02 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(HelloReply), new MakeParam("result", MesgResults.OK), new MakeParam("size", 2), new MakeParam("misconfigured", false), new MakeParam("directConnected", false), new MakeParam("barAddress", 0x1234)
			   ));
		}

		//
		////test3e() ,java.io.UnsupportedEncodingException
		//
		//		public virtual void test3e()
		//		{
		//			smallReplyEncodeMesg("be 00 1d 00 01 01 03 00 00 01 00 00 01 03 00 01 01 02 00 6d 69 6e 69 62 61 72 73 31 00 00 00 00", makeMesg(typeof(GetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("01 03 00 00 01 00 00 01 03 00 01 01 02 00 6d 69 6e 69 62 61 72 73 31 00 00 00 00"))
		//			   ));

		//			smallReplyEncodeMesg("be 00 1d 1b 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 11 22 33 44 55 66 77", makeMesg(typeof(GetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0x1b), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 11 22 33 44 55 66 77"))
		//			   ));

		//			smallReplyEncodeMesg("be 00 1d 36 01 88 99 aa bb cc dd 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", makeMesg(typeof(GetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0x36), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("88 99 aa bb cc dd 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00"))
		//			   ));

		//			smallReplyEncodeMesg("be 00 1d 51 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00", makeMesg(typeof(GetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x1d), new MakeParam("offset", 0x51), new MakeParam("moreFollows", 1), new MakeParam("paramData", parseHexBytes("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00"))
		//			   ));

		//			smallReplyEncodeMesg("be 00 07 6c 00 00 00 00 b7 d7", makeMesg(typeof(GetWiFiParamsReply), new MakeParam("result",MesgResults.OK), new MakeParam("size", 0x07), new MakeParam("offset", 0x6c), new MakeParam("moreFollows", 0), new MakeParam("paramData", parseHexBytes("00 00 00 b7 d7"))
		//			   ));
		//		}
		private int barID;
		private int gipNumber;
		private int pluginAddress;
		private int seqN;
		private List<ShelfInfo> LstShlfInfo = new();
		public SmallReplyEncodeTest(int barId, int gipN, int pluginAddrs, int seqNumber, List<ShelfInfo> Lstshlf)
		{
			gipNumber = gipN;
			pluginAddress = pluginAddrs;
			barID = barId;
			seqN = seqNumber;
			LstShlfInfo = Lstshlf;
		}

		/// <summary>
		/// Register bar Reply
		/// </summary>
		/// <returns></returns>
		public virtual sbyte[] TestRegisterBar()
		{
			sbyte[] bFinalEncoded = smallReplyEncodeMesg("02 bb 00 17 32 33 30 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 b9 00 00 11 5e 03",
				AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommReply),
				new MakeParam("result", MesgResults.OK),
				/*new MakeParam("size", 0),*/
				new MakeParam("BarID", barID.ToString()),
				new MakeParam("seqN", seqN),

				new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
				makeMesg(typeof(RegisterBarReply),
					new MakeParam("result", MesgResults.OK)
					//,
					//new MakeParam("barAddress", barID),
					//new MakeParam("gipN", gipNumber),
					//new MakeParam("pluginAddress", pluginAddress)
				))));
			byte[] inputBytes = (byte[])(Array)bFinalEncoded;
			string strHex = BitConverter.ToString(inputBytes).Replace("-", " ");
			return bFinalEncoded;
		}

		/// <summary>
		/// Events From Bar
		/// </summary>
		/// <param name="ackID"></param>
		/// <returns></returns>
		public virtual sbyte[] TestEventsFromBar(int ackID)
		{
			sbyte[] bFinalEncoded = smallReplyEncodeMesg("02 bb 00 1a 32 33 30 00 00 00 00 00 00 00 00 00 00 00 00 00 02 00 00 00 b4 00 1b 03 00 00 00 d6 7d 03",
				AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommReply),
				new MakeParam("result", MesgResults.OK),
				/*new MakeParam("size", 0),*/
				new MakeParam("BarID", barID.ToString()),
				new MakeParam("seqN", seqN),
				new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
				makeMesg(typeof(EventsFromBarReply),
					new MakeParam("result", MesgResults.OK),
					new MakeParam("size", 3), 
					new MakeParam("ackID", ackID)
				//new MakeParam("barAddress", barID),
				//new MakeParam("gipN", gipNumber),
				//new MakeParam("pluginAddress", pluginAddress)
				))));

			return bFinalEncoded;
		}



		//============================= helpers =============================
		
	
		public static sbyte[] smallReplyEncodeMesg(string expectedBytes, Mesg mesg)
		{
			sbyte[] bExpected = SmallCmdEncodeTest.parseHexsbytes(expectedBytes);
			sbyte[] bEncoded = mesg.encode();
			////console.Write(compareByteArrays(bExpected, bEncoded));
			//Assert.assertTrue(Arrays.equals(bExpected, bEncoded));
			return bEncoded;
		}
	}

} 