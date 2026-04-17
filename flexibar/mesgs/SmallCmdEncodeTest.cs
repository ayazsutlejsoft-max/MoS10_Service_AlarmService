//using com.minibar.flexibar.mesgs;
using FlexiBarStub4.flexibar.barcommadapter;
using FlexiBarStub4.flexibar.barevents;
using FlexiBarStub4.flexibar.pluginparams;
using FlexiBarStub4.flexibar.util;
using static FlexiBarStub4.flexibar.barevents.ShelfEvent;
using RefillEvent = FlexiBarStub4.flexibar.barevents.RefillEvent;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class ShelfInfo
    {
        public int sensorN { get; set; }
        public int gipNumber { get; set; }
        public int gipAddress { get; set; }
    }

    public class SmallCmdEncodeTest
    {
        private int barID;
        private int gipNumber;
        private int pluginAddress;
        private int seqN;
        private List<ShelfInfo> LstShlfInfo = new();
        public SmallCmdEncodeTest(int barId, int gipN, int pluginAddrs, int seqNumber, List<ShelfInfo> Lstshlf)
        {
            gipNumber = gipN;
            pluginAddress = pluginAddrs;
            barID = barId;
            seqN = seqNumber;
            LstShlfInfo = Lstshlf;
        }

        ///<summary>
        ///SMR - 20/09/2022
        ///This region - formulates the UDP packets using command classes
        ///returns sbyte[]
        ///No longer need to use - as it we need the class object out, conversion to udp bytes is happening at barcommqueue level 
        ///while sending commands out
        /// </summary>
        #region SmallCmdEncoder
        /// <summary>
        /// Hello Command
        /// </summary>
        //public virtual sbyte[] Test3d()
        //{
        //    return smallCmdEncodeMesg("3d 00 02 12 34",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(HelloCmd),
        //        new MakeParam("barAddress", barID),
        //        new MakeParam("size", 2),
        //        new MakeParam("result", 0)
        //       ));
        //    //	smallCmdDecodeMesg("3d 00 02 12 34", AllBarToolsUnitTests.makeMesg(HelloCmd.class, new MakeParam[]{new MakeParam("result", 0), new MakeParam("size", 2), new MakeParam("barAddress", 4660)}));
        //}
        ///// <summary>
        ///// AcknowledgeEvent
        ///// </summary>
        //public virtual sbyte[] TestAcknowledgeEvent(int AckId)
        //{
        //    //return smallCmdEncodeMesg("01 00 03 01 02 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(AcknowledgeEventsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("AckEventId", 0x030201)
        //    //   ));

        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 21 32 33 30 00 00 00 00 00 00 00 00 00 00 00 00 00 7f 77 1b 03 00 28 00 0a 00 e6 01 02 01 00 1b 03 12 00 00 0b 4d 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 30),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendToPhysicalCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            new MakeParam("gipN", gipNumber),
        //            new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 7),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //                    makeMesg(typeof(AcknowledgeEventsCmd),
        //                     new MakeParam("result", MesgResults.OK),
        //                     new MakeParam("AckEventId", AckId),
        //                     new MakeParam("seqN", seqN)
        //                    )))))
        //        );
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Comm Test
        ///// </summary>
        //public virtual sbyte[] TestCommTest()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("3b 00 1e 31 32 33 34 35 00 00 00 00 00 00 00 00 00 00 00 78 56 34 12 28 00 07 12 34 02 03 16 00 00",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("size", 30),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),

        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendToPhysicalCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("gipN", gipNumber),
        //            new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 7),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //            makeMesg(typeof(GetBarTimeCmd),
        //                new MakeParam("result", MesgResults.OK)
        //                       ))))
        //        ));
        //    return bFinalEncoded;
        //}
        ///// <summary>
        ///// Cold Reset - Reset Bar
        ///// </summary>
        //public virtual sbyte[] Test07_old()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("07 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ColdResetCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
        //       ));
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Cold Reset - Reset Bar
        ///// </summary>
        //public virtual sbyte[] TestColdReset()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 9a 1e 04 00 28 00 07 07 d4 01 04 07 00 00 76 14 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 30),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendToPhysicalCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            new MakeParam("gipN", gipNumber),
        //            new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 7),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //                    makeMesg(typeof(ColdResetCmd),
        //                    new MakeParam("seqN", seqN),
        //                    new MakeParam("result", MesgResults.OK)
        //                    )))))
        //        );
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// IP Command - get events from bar
        ///// </summary>
        //public virtual sbyte[] Test3bB()
        //{
        //    //BarEvent[] barArry = new BarEvent[]
        //    //                    {
        //    //                        new RefillEvent(0x0b,0x00002d,0x0010c4cd,1,6,RefillEvent.REFILL_START_EVENT),
        //    //                        new RefillEvent(0x0b,0x00002e,0x0010c4e0,1,6,RefillEvent.REFILL_END_EVENT),
        //    //                        new ShelfEvent(0x0c,0x00002f,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
        //    //                        new ShelfEvent(0x0c,0x000030,0x0010c4e0,3,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
        //    //                        new ShelfEvent(0x0c,0x000031,0x0010c4e0,3,2,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),6),
        //    //                        new ShelfEvent(0x0c,0x000032,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),2),
        //    //                        new ShelfEvent(0x0c,0x000033,0x0010c4e0,3,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),4),
        //    //                        new ShelfEvent(0x0c,0x000034,0x0010c4e0,3,2,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
        //    //                        new ShelfEvent(0x0c,0x000035,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),3),
        //    //                        new ShelfEvent(0x0c,0x000036,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),4),
        //    //                        new ShelfEvent(0x0c,0x000037,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),5),
        //    //                        new ShelfEvent(0x0c,0x000038,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),6),
        //    //                        new ShelfEvent(0x0c,0x000039,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),7),
        //    //                        new ShelfEvent(0x0c,0x00003a,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),8)
        //    //                    };

        //    //BarEvent[] barArry = new BarEvent[]
        //    //                    {
        //    //                        new RefillEvent(0x0b,0x00002d,0x0010c4cd,gipNumber,pluginAddress,RefillEvent.REFILL_START_EVENT),
        //    //                        new RefillEvent(0x0b,0x00002e,0x0010c4e0,gipNumber,pluginAddress,RefillEvent.REFILL_END_EVENT),
        //    //                        new ShelfEvent(0x0c,0x00002f,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
        //    //                        new ShelfEvent(0x0c,0x000030,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
        //    //                        new ShelfEvent(0x0c,0x000031,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),6),
        //    //                        new ShelfEvent(0x0c,0x000032,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),2),
        //    //                        new ShelfEvent(0x0c,0x000033,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),4),
        //    //                        new ShelfEvent(0x0c,0x000034,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
        //    //                        new ShelfEvent(0x0c,0x000035,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),3),
        //    //                        new ShelfEvent(0x0c,0x000036,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),4),
        //    //                        new ShelfEvent(0x0c,0x000037,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),5),
        //    //                        new ShelfEvent(0x0c,0x000038,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),6),
        //    //                        new ShelfEvent(0x0c,0x000039,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),7),
        //    //                        new ShelfEvent(0x0c,0x00003a,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),8)
        //    //                    };

        //    flexibar.barevents.BarEvent[] barArry = new flexibar.barevents.BarEvent[]
        //                       {
        //        new RefillEvent(0x0b, 0x00002d, 0x0010c4cd, gipNumber, pluginAddress, RefillEvent.REFILL_START_EVENT),
        //                            new RefillEvent(0x0b, 0x00002e, 0x0010c4e0, gipNumber, pluginAddress, RefillEvent.REFILL_END_EVENT),
        //                            new ShelfEvent(0x0c, 0x00002f, 0x0010c4e0, gipNumber, pluginAddress, Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY), 1) };
        //    if (LstShlfInfo.Count > 0)
        //    {
        //        foreach (ShelfInfo slf in LstShlfInfo)
        //        {
        //            barArry.Append(new ShelfEvent(0x0c, 0x000030, 0x0010c4e0, slf.gipNumber, slf.gipAddress, Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY), slf.sensorN));
        //        }
        //    }

        //    return smallCmdEncodeMesg("3b 40 d0 31 32 33 34 00 00 00 00 00 00 00 00 00 00 00 00 b6 d0 01 00 "
        //        + "34 40 b9 f8 c4 10 00 0e " + "0b 2d 00 00 04 cd c4 10 00 01 06 01 "
        //        + "0b 2e 00 00 04 e0 c4 10 00 01 06 02 "
        //        + "0c 2f 00 00 07 e0 c4 10 00 02 01 01 01 "
        //        + "0c 30 00 00 07 e0 c4 10 00 03 01 01 01 "
        //        + "0c 31 00 00 07 e0 c4 10 00 03 02 01 06 "
        //        + "0c 32 00 00 07 e0 c4 10 00 02 01 01 02 "
        //        + "0c 33 00 00 07 e0 c4 10 00 03 01 01 04 "
        //        + "0c 34 00 00 07 e0 c4 10 00 03 02 01 01 "
        //        + "0c 35 00 00 07 e0 c4 10 00 02 01 01 03 "
        //        + "0c 36 00 00 07 e0 c4 10 00 02 01 01 04 "
        //        + "0c 37 00 00 07 e0 c4 10 00 02 01 01 05 "
        //        + "0c 38 00 00 07 e0 c4 10 00 02 01 01 06 "
        //        + "0c 39 00 00 07 e0 c4 10 00 02 01 01 07 "
        //        + "0c 3a 00 00 07 e0 c4 10 00 02 01 01 08",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //            new MakeParam("directConnected", false),
        //            new MakeParam("misconfigured", true),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barID", barID),
        //            new MakeParam("seqN", seqN),
        //            new MakeParam("data",
        //                AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(EventsFromBarCmd),
        //                    new MakeParam("directConnected", false),
        //                    new MakeParam("misconfigured", true),
        //                    new MakeParam("result", MesgResults.OK),
        //                    new MakeParam("barTime", 0x0010c4f8),
        //                    new MakeParam("nEvents", 0x0e),
        //                    new MakeParam("EventDataSize", 2 * (0x0b + 1) + 12 * (0x0c + 1)),
        //                    new MakeParam("events", barArry.ToList())
        //               ))));
        //}

        ///// <summary>
        ///// Testing set lock intention cmd class
        ///// </summary>
        //public virtual sbyte[] Test29()
        //{
        //    //smallCmdEncodeMesg("29 00 04 02 03 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLockIntentionCmd), new MakeParam("result", MesgResults.OK), new MakeParam("IntendedState", SetLockIntentionCmd.INTENDED_LOCKED), new MakeParam("Requestor", SetLockIntentionCmd.REQ_FROM_COMM_FAIL), new MakeParam("Timeout", 0x1234)
        //    //   ));

        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("29 00 04 02 03 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLockIntentionCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("IntendedState", SetLockIntentionCmd.INTENDED_NONE),
        //        new MakeParam("Requestor", SetLockIntentionCmd.REQ_FROM_BS),
        //        new MakeParam("Timeout", 0x1234)
        //       ));
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Release Bar
        ///// </summary>
        ///// <returns></returns>
        //public virtual sbyte[] TestRelease()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 4c 26 04 00 26 00 09 07 d4 29 00 04 01 00 00 00 fe 10 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", 51969),
        //        new MakeParam("size", 32),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendBroadcastCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //             new MakeParam("seqN", 4),
        //            //new MakeParam("gipN", gipNumber),
        //            //new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 9),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //            makeMesg(typeof(SetLockIntentionCmd),
        //                new MakeParam("result", MesgResults.OK),
        //                new MakeParam("Requestor", SetLockIntentionCmd.REQ_FROM_BS),
        //                new MakeParam("IntendedState", SetLockIntentionCmd.INTENDED_NONE),
        //                new MakeParam("seqN", seqN),
        //                new MakeParam("size", 4),
        //                new MakeParam("Timeout", 0x1234)
        //                       ))))
        //        ));
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Get Model Name
        ///// config Plugin (LU[3])
        ///// Gip(1) - virtual
        ///// </summary>
        ///// <returns></returns>
        //public virtual sbyte[] TestGetModelName()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 74 1a 00 00 28 00 07 07 d4 01 1b 03 0e 00 00 b0 d3 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 30),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendToPhysicalCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            new MakeParam("gipN", gipNumber),
        //            new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 7),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //                    makeMesg(typeof(GetModelNameCmd),
        //                    new MakeParam("seqN", seqN),
        //                    new MakeParam("result", MesgResults.OK)
        //                    )))))
        //        );
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Set lock intention - locked/unlocked
        ///// lockFlg - true (locked) // false(unloacked)
        ///// </summary>
        ///// <returns></returns>
        //public virtual sbyte[] TestSetLockIntention(bool lockFlg)
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 8b f0 00 00 26 00 09 07 d4 29 00 04 02 00 00 00 92 55 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 32),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendBroadcastCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            //new MakeParam("gipN", gipNumber),
        //            //new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 9),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //                    makeMesg(typeof(SetLockIntentionCmd),
        //                     new MakeParam("result", MesgResults.OK),
        //                     new MakeParam("Requestor", SetLockIntentionCmd.REQ_FROM_BS),
        //                     new MakeParam("IntendedState", lockFlg ? SetLockIntentionCmd.INTENDED_LOCKED : SetLockIntentionCmd.INTENDED_UNLOCKED),
        //                     new MakeParam("seqN", seqN),
        //                     new MakeParam("size", 4)
        //                    )))))
        //        );
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Get Events
        ///// </summary>
        ///// <returns></returns>
        //public virtual sbyte[] TestGetEvents()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1f 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 91 f0 00 00 0a 00 08 00 00 18 00 00 00 00 00 cc b8 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 31),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(GetEventsCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            //new MakeParam("gipN", gipNumber),
        //            //new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 8),
        //            new MakeParam("FirstEventId", 24),
        //            new MakeParam("AckEventId", 0)
        //            )))
        //        );
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Get Status
        ///// </summary>
        ///// <returns></returns>
        //public virtual sbyte[] TestGetStatus(int gipNum, int plugin)
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 94 f0 00 00 28 00 07 07 d4 02 02 16 00 00 60 fd 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 30),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendToPhysicalCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            new MakeParam("gipN", gipNum),
        //            new MakeParam("pluginAddress", plugin),
        //            new MakeParam("size", 7),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //                    makeMesg(typeof(GetStatusCmd),
        //                     new MakeParam("result", MesgResults.OK),
        //                     new MakeParam("seqN", seqN)
        //                    )))))
        //        );
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Test GetEventsCmd
        ///// </summary>
        //public virtual sbyte[] test0a()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("0a 00 08 aa bb 12 34 56 78 9a bc", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetEventsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("barAddress", 0x00aabb), new MakeParam("FirstEventId", 0x563412), new MakeParam("AckEventId", 0xbc9a78)
        //       ));
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Test GetModelNameCmd
        ///// </summary>
        //public virtual void test0e()
        //{
        //    smallCmdEncodeMesg("0e 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetModelNameCmd), new MakeParam("result", MesgResults.OK)
        //       ));
        //}

        ///// <summary>
        ///// Test Set Light levels
        ///// </summary>
        //public virtual void test32()
        //{
        //    smallCmdEncodeMesg("32 00 04 01 08 01 07", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLightLevelsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("InteriorChange", 1), new MakeParam("InteriorLevel", 8), new MakeParam("ExteriorChange", 1), new MakeParam("ExteriorLevel", 7)
        //       ));
        //}

        ///// <summary>
        ///// Set Light Levels
        ///// </summary>
        ///// <returns></returns>
        //public virtual sbyte[] TestSetLightLevel()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 22 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 ad ee 01 00 28 00 0b 07 d4 07 1b 03 32 00 04 01 0a 01 0a 3f 09 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 34),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendToPhysicalCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            new MakeParam("gipN", gipNumber),
        //            new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 7),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //                    makeMesg(typeof(SetLightLevelsCmd),
        //                     new MakeParam("result", MesgResults.OK),
        //                     new MakeParam("InteriorChange", 1),
        //                     new MakeParam("InteriorLevel", 10),
        //                     new MakeParam("ExteriorChange", 1),
        //                     new MakeParam("ExteriorLevel", 10),
        //                     new MakeParam("size", 4),
        //                     new MakeParam("seqN", seqN)
        //                    )))))
        //        );
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Get Plugin Addresses
        ///// </summary>
        ///// <returns></returns>
        //public virtual sbyte[] TestGetPluginAddresses()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 b6 ee 01 00 28 00 07 07 d4 01 1b 03 12 00 00 de a6 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 30),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendToPhysicalCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            new MakeParam("gipN", gipNumber),
        //            new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 7),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //                    makeMesg(typeof(GetPluginAddressesCmd),
        //                     new MakeParam("result", MesgResults.OK)
        //                    )))))
        //        );
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Clear Reset Flag
        ///// </summary>
        ///// <returns></returns>
        //public virtual sbyte[] TestClearResetFlag()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 33 30 00 00 00 00 00 00 00 00 00 00 00 00 00 76 77 1b 03 00 28 00 07 00 e6 01 02 05 00 00 da 3f 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 30),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendToPhysicalCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            new MakeParam("gipN", gipNumber),
        //            new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 7),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //                    makeMesg(typeof(ClearResetFlagCmd),
        //                     new MakeParam("result", MesgResults.OK)
        //                    )))))
        //        );
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Get Fixed Params
        ///// </summary>
        ///// <param name="gipNum"></param>
        ///// <param name="plugin"></param>
        ///// <returns></returns>
        //public virtual sbyte[] TestGetFixedParams(int gipNum, int plugin)
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 33 30 00 00 00 00 00 00 00 00 00 00 00 00 00 2a 78 1b 03 00 28 00 07 00 e6 01 02 2c 00 00 f8 bc 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 30),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendToPhysicalCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            new MakeParam("gipN", gipNum),
        //            new MakeParam("pluginAddress", plugin),
        //            new MakeParam("size", 7),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //                    makeMesg(typeof(GetFixedParamsCmd),
        //                     new MakeParam("result", MesgResults.OK),
        //                     new MakeParam("seqN", seqN)
        //                    )))))
        //        );
        //    return bFinalEncoded;
        //}

        ///// <summary>
        ///// Save settable Params 
        ///// </summary>
        ///// <returns></returns>
        //public virtual sbyte[] TestSavsettableParams()
        //{
        //    sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 bb 51 0c 00 28 00 07 00 c9 01 1b 03 25 00 00 5f 57 03",
        //        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
        //        new MakeParam("result", MesgResults.OK),
        //        new MakeParam("BarID", barID.ToString()),
        //        new MakeParam("seqN", seqN),
        //        new MakeParam("size", 30),
        //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //        makeMesg(typeof(SendToPhysicalCmd),
        //            new MakeParam("result", MesgResults.OK),
        //            new MakeParam("barAddress", barID),
        //            new MakeParam("seqN", seqN),
        //            new MakeParam("gipN", gipNumber),
        //            new MakeParam("pluginAddress", pluginAddress),
        //            new MakeParam("size", 7),
        //            new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
        //                    makeMesg(typeof(SaveSettableParamsCmd),
        //                     new MakeParam("result", MesgResults.OK),
        //                     new MakeParam("seqN", seqN)
        //                    )))))
        //        );
        //    return bFinalEncoded;
        //}

        #endregion

        /// <summary>
        /// Hello Command
        /// </summary>
        public virtual sbyte[] Test3d()
        {
            HelloCmd msg = (HelloCmd)AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(HelloCmd),
                new MakeParam("barAddress", barID),
                new MakeParam("size", 2),
                new MakeParam("result", 0)
               );
            msg.BarAddress = msg.myBarAddress;
            return smallCmdEncodeMesg("3d 00 02 12 34",
               msg);
            //	smallCmdDecodeMesg("3d 00 02 12 34", AllBarToolsUnitTests.makeMesg(HelloCmd.class, new MakeParam[]{new MakeParam("result", 0), new MakeParam("size", 2), new MakeParam("barAddress", 4660)}));
        }
        /// <summary>
        /// AcknowledgeEvent
        /// </summary>
        public virtual Mesg TestAcknowledgeEvent(int AckId)
        {
            //return smallCmdEncodeMesg("01 00 03 01 02 03", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(AcknowledgeEventsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("AckEventId", 0x030201)
            //   ));

            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 21 32 33 30 00 00 00 00 00 00 00 00 00 00 00 00 00 7f 77 1b 03 00 28 00 0a 00 e6 01 02 01 00 1b 03 12 00 00 0b 4d 03",
              return  AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 30),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendToPhysicalCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    new MakeParam("gipN", gipNumber),
                    new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 7),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                            makeMesg(typeof(AcknowledgeEventsCmd),
                             new MakeParam("result", MesgResults.OK),
                             new MakeParam("AckEventId", AckId),
                             new MakeParam("seqN", seqN)
                            ))))
                );
           // return bFinalEncoded;
        }

        /// <summary>
        /// Comm Test
        /// </summary>
        public virtual Mesg TestCommTest()
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("3b 00 1e 31 32 33 34 35 00 00 00 00 00 00 00 00 00 00 00 78 56 34 12 28 00 07 12 34 02 03 16 00 00",
            //    AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
            //    new MakeParam("result", MesgResults.OK),
            //    new MakeParam("size", 30),
            //    new MakeParam("BarID", barID.ToString()),
            //    new MakeParam("seqN", seqN),

            //    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
            //    makeMesg(typeof(SendToPhysicalCmd),
            //        new MakeParam("result", MesgResults.OK),
            //        new MakeParam("barAddress", barID),
            //        new MakeParam("gipN", gipNumber),
            //        new MakeParam("pluginAddress", pluginAddress),
            //        new MakeParam("size", 7),
            //        new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
            //        makeMesg(typeof(GetBarTimeCmd),
            //            new MakeParam("result", MesgResults.OK)
            //                   ))))
            //    ));
            
              return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("size", 30),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),

                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendToPhysicalCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("gipN", gipNumber),
                    new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 7),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                    makeMesg(typeof(GetBarTimeCmd),
                        new MakeParam("result", MesgResults.OK)
                               ))))
                );
        }
        /// <summary>
        /// Cold Reset - Reset Bar
        /// </summary>
        public virtual sbyte[] Test07_old()
        {
            sbyte[] bFinalEncoded = smallCmdEncodeMesg("07 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(ColdResetCmd), new MakeParam("result", MesgResults.OK), new MakeParam("size", 0)
               ));
            return bFinalEncoded;
        }

        /// <summary>
        /// Cold Reset - Reset Bar
        /// </summary>
        public virtual Mesg TestColdReset()
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 9a 1e 04 00 28 00 07 07 d4 01 04 07 00 00 76 14 03",
                return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 30),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendToPhysicalCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    new MakeParam("gipN", gipNumber),
                    new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 7),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                            makeMesg(typeof(ColdResetCmd),
                            new MakeParam("seqN", seqN),
                            new MakeParam("result", MesgResults.OK)
                            )))))
                ;
            //return bFinalEncoded;
        }

        /// <summary>
        /// IP Command - get events from bar
        /// </summary>
        public virtual sbyte[] Test3bB()
        {
            //BarEvent[] barArry = new BarEvent[]
            //                    {
            //                        new RefillEvent(0x0b,0x00002d,0x0010c4cd,1,6,RefillEvent.REFILL_START_EVENT),
            //                        new RefillEvent(0x0b,0x00002e,0x0010c4e0,1,6,RefillEvent.REFILL_END_EVENT),
            //                        new ShelfEvent(0x0c,0x00002f,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
            //                        new ShelfEvent(0x0c,0x000030,0x0010c4e0,3,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
            //                        new ShelfEvent(0x0c,0x000031,0x0010c4e0,3,2,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),6),
            //                        new ShelfEvent(0x0c,0x000032,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),2),
            //                        new ShelfEvent(0x0c,0x000033,0x0010c4e0,3,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),4),
            //                        new ShelfEvent(0x0c,0x000034,0x0010c4e0,3,2,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
            //                        new ShelfEvent(0x0c,0x000035,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),3),
            //                        new ShelfEvent(0x0c,0x000036,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),4),
            //                        new ShelfEvent(0x0c,0x000037,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),5),
            //                        new ShelfEvent(0x0c,0x000038,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),6),
            //                        new ShelfEvent(0x0c,0x000039,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),7),
            //                        new ShelfEvent(0x0c,0x00003a,0x0010c4e0,2,1,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),8)
            //                    };

            //BarEvent[] barArry = new BarEvent[]
            //                    {
            //                        new RefillEvent(0x0b,0x00002d,0x0010c4cd,gipNumber,pluginAddress,RefillEvent.REFILL_START_EVENT),
            //                        new RefillEvent(0x0b,0x00002e,0x0010c4e0,gipNumber,pluginAddress,RefillEvent.REFILL_END_EVENT),
            //                        new ShelfEvent(0x0c,0x00002f,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
            //                        new ShelfEvent(0x0c,0x000030,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
            //                        new ShelfEvent(0x0c,0x000031,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),6),
            //                        new ShelfEvent(0x0c,0x000032,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),2),
            //                        new ShelfEvent(0x0c,0x000033,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),4),
            //                        new ShelfEvent(0x0c,0x000034,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),1),
            //                        new ShelfEvent(0x0c,0x000035,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),3),
            //                        new ShelfEvent(0x0c,0x000036,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),4),
            //                        new ShelfEvent(0x0c,0x000037,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),5),
            //                        new ShelfEvent(0x0c,0x000038,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),6),
            //                        new ShelfEvent(0x0c,0x000039,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),7),
            //                        new ShelfEvent(0x0c,0x00003a,0x0010c4e0,gipNumber,pluginAddress,Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY),8)
            //                    };

            flexibar.barevents.BarEvent[] barArry = new flexibar.barevents.BarEvent[]
                               {
                new RefillEvent(0x0b, 0x00002d, 0x0010c4cd, gipNumber, pluginAddress, RefillEvent.REFILL_START_EVENT),
                                    new RefillEvent(0x0b, 0x00002e, 0x0010c4e0, gipNumber, pluginAddress, RefillEvent.REFILL_END_EVENT),
                                    new ShelfEvent(0x0c, 0x00002f, 0x0010c4e0, gipNumber, pluginAddress, Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY), 1) };
            if (LstShlfInfo.Count > 0)
            {
                foreach (ShelfInfo slf in LstShlfInfo)
                {
                    barArry.Append(new ShelfEvent(0x0c, 0x000030, 0x0010c4e0, slf.gipNumber, slf.gipAddress, Array.IndexOf((SubType[])Enum.GetValues(typeof(SubType)), SubType.EMPTY), slf.sensorN));
                }
            }

            return smallCmdEncodeMesg("3b 40 d0 31 32 33 34 00 00 00 00 00 00 00 00 00 00 00 00 b6 d0 01 00 "
                + "34 40 b9 f8 c4 10 00 0e " + "0b 2d 00 00 04 cd c4 10 00 01 06 01 "
                + "0b 2e 00 00 04 e0 c4 10 00 01 06 02 "
                + "0c 2f 00 00 07 e0 c4 10 00 02 01 01 01 "
                + "0c 30 00 00 07 e0 c4 10 00 03 01 01 01 "
                + "0c 31 00 00 07 e0 c4 10 00 03 02 01 06 "
                + "0c 32 00 00 07 e0 c4 10 00 02 01 01 02 "
                + "0c 33 00 00 07 e0 c4 10 00 03 01 01 04 "
                + "0c 34 00 00 07 e0 c4 10 00 03 02 01 01 "
                + "0c 35 00 00 07 e0 c4 10 00 02 01 01 03 "
                + "0c 36 00 00 07 e0 c4 10 00 02 01 01 04 "
                + "0c 37 00 00 07 e0 c4 10 00 02 01 01 05 "
                + "0c 38 00 00 07 e0 c4 10 00 02 01 01 06 "
                + "0c 39 00 00 07 e0 c4 10 00 02 01 01 07 "
                + "0c 3a 00 00 07 e0 c4 10 00 02 01 01 08",
                AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                    new MakeParam("directConnected", false),
                    new MakeParam("misconfigured", true),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barID", barID),
                    new MakeParam("seqN", seqN),
                    new MakeParam("data",
                        AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(EventsFromBarCmd),
                            new MakeParam("directConnected", false),
                            new MakeParam("misconfigured", true),
                            new MakeParam("result", MesgResults.OK),
                            new MakeParam("barTime", 0x0010c4f8),
                            new MakeParam("nEvents", 0x0e),
                            new MakeParam("EventDataSize", 2 * (0x0b + 1) + 12 * (0x0c + 1)),
                            new MakeParam("events", barArry.ToList())
                       ))));
        }

        /// <summary>
        /// Testing set lock intention cmd class
        /// </summary>
        public virtual sbyte[] Test29()
        {
            //smallCmdEncodeMesg("29 00 04 02 03 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLockIntentionCmd), new MakeParam("result", MesgResults.OK), new MakeParam("IntendedState", SetLockIntentionCmd.INTENDED_LOCKED), new MakeParam("Requestor", SetLockIntentionCmd.REQ_FROM_COMM_FAIL), new MakeParam("Timeout", 0x1234)
            //   ));

            sbyte[] bFinalEncoded = smallCmdEncodeMesg("29 00 04 02 03 12 34", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLockIntentionCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("IntendedState", SetLockIntentionCmd.INTENDED_NONE),
                new MakeParam("Requestor", SetLockIntentionCmd.REQ_FROM_BS),
                new MakeParam("Timeout", 0x1234)
               ));
            return bFinalEncoded;
        }

        /// <summary>
        /// Release Bar
        /// </summary>
        /// <returns></returns>
        public virtual Mesg TestRelease()
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 4c 26 04 00 26 00 09 07 d4 29 00 04 01 00 00 00 fe 10 03",
                return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 32),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendBroadcastCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                     new MakeParam("seqN", seqN),
                    //new MakeParam("gipN", gipNumber),
                    //new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 9),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                    makeMesg(typeof(SetLockIntentionCmd),
                        new MakeParam("result", MesgResults.OK),
                        new MakeParam("Requestor", SetLockIntentionCmd.REQ_FROM_BS),
                        new MakeParam("IntendedState", SetLockIntentionCmd.INTENDED_NONE),
                        new MakeParam("seqN", seqN),
                        new MakeParam("size", 4),
                        new MakeParam("Timeout", 0x1234)
                               ))))
                );
            //return bFinalEncoded;
        }

        /// <summary>
        /// Get Model Name
        /// config Plugin (LU[3])
        /// Gip(1) - virtual
        /// </summary>
        /// <returns></returns>
        public virtual Mesg TestGetModelName()
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 74 1a 00 00 28 00 07 07 d4 01 1b 03 0e 00 00 b0 d3 03",
            return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 30),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendToPhysicalCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    new MakeParam("gipN", gipNumber),
                    new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 7),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                            makeMesg(typeof(GetModelNameCmd),
                            new MakeParam("seqN", seqN),
                            new MakeParam("result", MesgResults.OK)
                            ))))
                );
          //  return bFinalEncoded;
        }

        /// <summary>
        /// Set lock intention - locked/unlocked
        /// lockFlg - true (locked) // false(unloacked)
        /// </summary>
        /// <returns></returns>
        public virtual Mesg TestSetLockIntention(bool lockFlg)
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 20 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 8b f0 00 00 26 00 09 07 d4 29 00 04 02 00 00 00 92 55 03",
              return  AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 32),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendBroadcastCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    //new MakeParam("gipN", gipNumber),
                    //new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 9),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                            makeMesg(typeof(SetLockIntentionCmd),
                             new MakeParam("result", MesgResults.OK),
                             new MakeParam("Requestor", SetLockIntentionCmd.REQ_FROM_BS),
                             new MakeParam("IntendedState", lockFlg ? SetLockIntentionCmd.INTENDED_LOCKED : SetLockIntentionCmd.INTENDED_UNLOCKED),
                             new MakeParam("seqN", seqN),
                             new MakeParam("size", 4)
                            ))))
                );
           // return bFinalEncoded;
        }

        /// <summary>
        /// Get Events
        /// </summary>
        /// <returns></returns>
        public virtual Mesg TestGetEvents()
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1f 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 91 f0 00 00 0a 00 08 00 00 18 00 00 00 00 00 cc b8 03",
            return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 31),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(GetEventsCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    //new MakeParam("gipN", gipNumber),
                    //new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 8),
                    new MakeParam("FirstEventId", 24),
                    new MakeParam("AckEventId", 0)
                    ))
                );
            //return bFinalEncoded;
        }

        /// <summary>
        /// Get Status
        /// </summary>
        /// <returns></returns>
        public virtual Mesg TestGetStatus(int gipNum, int plugin)
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 94 f0 00 00 28 00 07 07 d4 02 02 16 00 00 60 fd 03",
               return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 30),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendToPhysicalCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    new MakeParam("gipN", gipNum),
                    new MakeParam("pluginAddress", plugin),
                    new MakeParam("size", 7),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                            makeMesg(typeof(GetStatusCmd),
                             new MakeParam("result", MesgResults.OK),
                             new MakeParam("seqN", seqN)
                            ))))
                );
            //return bFinalEncoded;
        }

        /// <summary>
        /// Test GetEventsCmd
        /// </summary>
        public virtual sbyte[] test0a()
        {
            sbyte[] bFinalEncoded = smallCmdEncodeMesg("0a 00 08 aa bb 12 34 56 78 9a bc", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetEventsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("barAddress", 0x00aabb), new MakeParam("FirstEventId", 0x563412), new MakeParam("AckEventId", 0xbc9a78)
               ));
            return bFinalEncoded;
        }

        /// <summary>
        /// Test GetModelNameCmd
        /// </summary>
        public virtual void test0e()
        {
            smallCmdEncodeMesg("0e 00 00", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(GetModelNameCmd), new MakeParam("result", MesgResults.OK)
               ));
        }

        /// <summary>
        /// Test Set Light levels
        /// </summary>
        public virtual void test32()
        {
            smallCmdEncodeMesg("32 00 04 01 08 01 07", AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetLightLevelsCmd), new MakeParam("result", MesgResults.OK), new MakeParam("InteriorChange", 1), new MakeParam("InteriorLevel", 8), new MakeParam("ExteriorChange", 1), new MakeParam("ExteriorLevel", 7)
               ));
        }

        /// <summary>
        /// Set Light Levels
        /// </summary>
        /// <returns></returns>
        public virtual Mesg TestSetLightLevel()
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 22 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 ad ee 01 00 28 00 0b 07 d4 07 1b 03 32 00 04 01 0a 01 0a 3f 09 03",
            return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 34),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendToPhysicalCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    new MakeParam("gipN", gipNumber),
                    new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 7),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                            makeMesg(typeof(SetLightLevelsCmd),
                             new MakeParam("result", MesgResults.OK),
                             new MakeParam("InteriorChange", 1),
                             new MakeParam("InteriorLevel", 10),
                             new MakeParam("ExteriorChange", 1),
                             new MakeParam("ExteriorLevel", 10),
                             new MakeParam("size", 4),
                             new MakeParam("seqN", seqN)
                            ))))
                );
           // return bFinalEncoded;
        }

        /// <summary>
        /// Get Plugin Addresses
        /// </summary>
        /// <returns></returns>
        public virtual Mesg TestGetPluginAddresses()
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 30 30 34 00 00 00 00 00 00 00 00 00 00 00 00 b6 ee 01 00 28 00 07 07 d4 01 1b 03 12 00 00 de a6 03",
            return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 30),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendToPhysicalCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    new MakeParam("gipN", gipNumber),
                    new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 7),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                            makeMesg(typeof(GetPluginAddressesCmd),
                             new MakeParam("result", MesgResults.OK)
                            ))))
                );
          //  return bFinalEncoded;
        }

        /// <summary>
        /// Clear Reset Flag
        /// </summary>
        /// <returns></returns>
        public virtual Mesg TestClearResetFlag()
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 33 30 00 00 00 00 00 00 00 00 00 00 00 00 00 76 77 1b 03 00 28 00 07 00 e6 01 02 05 00 00 da 3f 03",
                return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 30),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendToPhysicalCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    new MakeParam("gipN", gipNumber),
                    new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 7),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                            makeMesg(typeof(ClearResetFlagCmd),
                             new MakeParam("result", MesgResults.OK)
                            ))))
                );
           // return bFinalEncoded;
        }

        /// <summary>
        /// Get Fixed Params
        /// </summary>
        /// <param name="gipNum"></param>
        /// <param name="plugin"></param>
        /// <returns></returns>
        public virtual Mesg TestGetFixedParams(int gipNum, int plugin)
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 33 30 00 00 00 00 00 00 00 00 00 00 00 00 00 2a 78 1b 03 00 28 00 07 00 e6 01 02 2c 00 00 f8 bc 03",
            return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 30),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendToPhysicalCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    new MakeParam("gipN", gipNum),
                    new MakeParam("pluginAddress", plugin),
                    new MakeParam("size", 7),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                            makeMesg(typeof(GetFixedParamsCmd),
                             new MakeParam("result", MesgResults.OK),
                             new MakeParam("seqN", seqN)
                            ))))
                );
           // return bFinalEncoded;
        }

        /// <summary>
        /// Save settable Params 
        /// </summary>
        /// <returns></returns>
        public virtual Mesg TestSavsettableParams()
        {
            //sbyte[] bFinalEncoded = smallCmdEncodeMesg("02 3b 00 1e 32 30 31 00 00 00 00 00 00 00 00 00 00 00 00 00 bb 51 0c 00 28 00 07 00 c9 01 1b 03 25 00 00 5f 57 03",
            return AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(IPCommCmd),
                new MakeParam("result", MesgResults.OK),
                new MakeParam("BarID", barID.ToString()),
                new MakeParam("seqN", seqN),
                new MakeParam("size", 30),
                new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                makeMesg(typeof(SendToPhysicalCmd),
                    new MakeParam("result", MesgResults.OK),
                    new MakeParam("barAddress", barID),
                    new MakeParam("seqN", seqN),
                    new MakeParam("gipN", gipNumber),
                    new MakeParam("pluginAddress", pluginAddress),
                    new MakeParam("size", 7),
                    new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                            makeMesg(typeof(SaveSettableParamsCmd),
                             new MakeParam("result", MesgResults.OK),
                             new MakeParam("seqN", seqN)
                            ))))
                );
            //return bFinalEncoded;
        }

        public void test2bJ() 
        {
            smallCmdEncodeMesg(
			"2b 00 15 0c 02 11 22 33 44 55 67 68 78 89 12 34 56 78 01 02 03 04 05 01",
            AllBarToolsUnitTests.AllBarToolsUnitTests.makeMesg(typeof(SetParamsCmd),
				new MakeParam("result", MesgResults.OK),
				new MakeParam("data", AllBarToolsUnitTests.AllBarToolsUnitTests.
                    makeMesg(typeof(IrShelfSettableParams),
						new MakeParam("version", 2),
						new MakeParam("T0", 0x11),
						new MakeParam("T1", 0x22),
						new MakeParam("PgaPower1", 0x33),
						new MakeParam("PgaPower2", 0x44),
						new MakeParam("CmpPower", 0x55),
						new MakeParam("Sensitivity", 0x6768),
						new MakeParam("Inactive", 0x7889),
						new MakeParam("Pga1GainLow", 0x12),
						new MakeParam("Pga1GainHigh", 0x34),
						new MakeParam("Pga2GainLow", 0x56),
						new MakeParam("Pga2GainHigh", 0x78),
						new MakeParam("CmpThresholdLow", 0x01),
						new MakeParam("CmpThresholdHigh", 0x02),
						new MakeParam("DebounceScans", 0x03),
						new MakeParam("VendTimeout", 0x04),
						new MakeParam("OccludeTime", 0x05),
						new MakeParam("InitialRefillRequired", 1)
					)
				)
			)
		);
	}

    /// <summary>
    /// Encode Message to check get the bar appropriate byte[]
    /// </summary>
    /// <param name="expectedsbytes"></param>
    /// <param name="mesg"></param>
    /// <returns></returns>
    private static sbyte[] smallCmdEncodeMesg(string expectedsbytes, Mesg mesg)
        {
            // mesg.IsReply = false;
            string abc = ((System.Delegate)mesg.decodeResult).Target.ToString();
            sbyte[] bExpected = parseHexsbytes(expectedsbytes);            
            sbyte[] bEncoded = mesg.encode();
            ////console.Write(AllBarToolsUnitTests.AllBarToolsUnitTests.comparesbyteArrays(bExpected, bEncoded));
            //Assert.assertTrue(Arrays.equals(bExpected, bEncoded));

            //return BarFraming.frame(bEncoded);
            return bEncoded;
        }


        /// <summary>
        /// Hex encoding for sample hardcode values
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static sbyte[] parseHexsbytes(string s)
        {
            string[] ss = s.Split(' ');
            sbyte[] res = new sbyte[ss.Length];
            int i = 0;
            foreach (string t in ss)
            {
                try
                {
                    res[i++] = (sbyte)Convert.ToInt32(t, 16);
                }
                catch (System.FormatException ex)
                {
                    throw new Exception("Invalid hex sbyte: <" + t + ">");
                }
            }
            return res;
        }


    }

}
