using FlexiBarStub4.utility;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using System.Collections.Concurrent;
using System.Net.Sockets;

namespace FlexiBarStub4.DataOperations
{
    public static class Device
    {
        public static int totalThreadCount = 0;

        public static int totalQueueCount = 0;

        /// <summary>
        /// Carries used port list for both send and receive
        /// </summary>
        public static int[] myPortList = new[] { 10002, 10003 };

        //dedicated for KeepAlive outgoing
        public static int KeepAlivePort = 11002;
        public static int RegPort = 11001;

        public static List<Socket> mySockets = new List<Socket>();
        public static Socket myKeepAliveSockets = new(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        public static Socket myRegSockets = new(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);

        private static BarOps barOps = new(CommQueueManager.getBarConfig());

        /// <summary>
        /// holds the bar list which are selected for UI commands to be sent
        /// </summary>
        public static ConcurrentDictionary<string, List<Bar>> barsToInitiateCmds = new();

        /// <summary>
        /// holds Odd RoomID objects -- 
        /// during UI command processing - batching out the selected rooms in the concepts of odd/even for faster process
        /// </summary>
        public static List<RoomComModel> roomToSendCmdOdd = new();

        /// <summary>
        /// holds Even RoomID objects
        /// during UI command processing - batching out the selected rooms in the concepts of odd/even for faster process
        /// </summary>
        public static List<RoomComModel> roomToSendCmdEven = new();

        // Used for test and release logic ;  We send out a test and list the bar being tested here. When a successful test comes back,
        // if the bar is listed in this table we will release it and remove it from the table.  We will also remove
        // from the table in the event of a comm failure.
        public static Dictionary<string, string> myBarsToReleaseAfterTest = new();

        ///// <summary>
        ///// Holds the BarWebmesg details for a selected bar before IR process
        ///// </summary>
        //public static ConcurrentDictionary<string, BarWebMesg> barsToInitialize = new();

        ///// <summary>
        ///// Holds the barwebmesg details for a bar during IR process
        ///// </summary>
        //public static ConcurrentDictionary<string, List<BarWebMesg>> cmdToSendToBar = new();

        ///// <summary>
        ///// Holds plugin info to be queried for GetStatus Commands
        ///// </summary>
        //public static ConcurrentDictionary<string, List<List<PluginStatus>>> barsToQueryPluginMap = new();

        /// <summary>
        /// holds the plugin info and received status value during GetStatus/GetFixedParams
        /// </summary>
        public static ConcurrentDictionary<string, DateTime> barsInProcessQueryPluginStatus = new();

        /// <summary>
        /// Holds Reply status for each bar during any UI command -- same value sent back to UI when asked
        /// this holds the result untill unless next UI command is fired by user
        /// </summary>
        public static ConcurrentDictionary<string, BarCommandInProcess_SS> barsToReflectCmdSts = new();

        /// <summary>
        /// holds the released bar info once IR is done
        /// </summary>
        public static List<Bar> myReleasedBar = new();

        /// <summary>
        /// hold refill events (Refill_start_event + Location_report_event + Refill_End_Event) once its received from bar 
        /// and processed as a separate batch
        /// </summary>
        //public static Dictionary<string, List<BarEvent>> LstRefillEvents = new();

        /// <summary>
        /// Contains bar info during registation once getmodelname command is triggered
        /// purpose of adding this - as getmodelname reply triggers other sunsequent command to bar and during registration this was not happening - to fix that adding the values to a collection so that it will hint the same method to trigeer the subsequent commands
        /// to bar
        /// </summary>
        public static ConcurrentDictionary<string, Bar> barsDuringRegistration = new();

        /// <summary>
        /// holds the real time value for which command has been triggered from UI along with other required info
        /// </summary>
        public static BarCmdWrpr currentBarCmdObj = new();

        /// <summary>
        /// once release() method is fired during IR - it getting called multiple times which was causing old data(incorrect) overridden in DB 
        /// So once release() is fired -- then mark this as true -- 
        /// which restrict the multiple call to this
        /// </summary>
        public static bool releaseCheck = false;

        /// <summary>
        /// Collection of Sale To Send to PMS(key is saleId)
        /// </summary>
        public static ConcurrentDictionary<int, Sale> saleCollectionFrPms = new();

        /// <summary>
        /// No longer used
        /// </summary>
        public static bool FirstResetEventFlg = false;

        //Get all bars from DB -- reset the same data in every time interval
        public static List<Bar> myAllBars = new();

        /// <summary>
        /// Collects the Event Ids for all shelf events
        /// as processing the shelf event separately not to slow the flow while capturing sale
        /// in classic flow there is a check for event id processed to avoid processing same id more than once
        /// now that shelf events are processed separtely we cannot do it sequentially.
        /// in this way chances of having same id process multiple times is high.
        /// this collection will hold the shelf event ids for a bar till refillend event received for the same bar        
        /// 
        /// This collection needs to be cleared when refillend event received for a bar
        /// </summary>
        public static ConcurrentDictionary<string, List<int>> mySaleIdCollector = new();

        /// <summary>
        /// Holds All Command and Reply transaction with server and Bar and update to DB in defined time interval
        /// </summary>
        public static List<BarCommandInProcess_SS> LstCmdObj = new();

        /// <summary>
        /// Holds latest time of register bar command received from each bar 
        /// </summary>
        public static Dictionary<string, DateTime> registerCmdCollection = new();

        public static Dictionary<string, DateTime> barsDoorOpenTooLongTimeouts = new();

        public static Dictionary<string, bool> refilProcessIndicator = new();

        public static List<UdpReceiveResult> myInitialIncomingQueue = new();

        public static Dictionary<string, bool> myIPCollector = new();


        /// <summary>
        /// this is called during GetStatus/GetFixedParam reply received from bar
        /// its job check through barsToQueryPluginMap collection for each plugin and mark it is success for the same and maintaint the count
        /// Once all are success in this collection then trigger release() if required 
        /// update the command status to success or other required status for the same bar in barsToReflectCmdSts
        /// </summary>
        /// <param name="pBar"></param>
        /// <param name="gipAddress"></param>
        /// <param name="gipNumber"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        //public static CommandStatus updateAndCheckPluginStatus(Bar pBar, int gipAddress, int gipNumber, CommandStatus status)
        //{
        //    try
        //    {
        //        List<List<PluginStatus>> allstatus = barsToQueryPluginMap[pBar.Bar_barId];
        //        DateTime date;
        //        if (allstatus != null)
        //        {
        //            List<PluginStatus> gipstatus = allstatus[gipNumber - 1];
        //            gipstatus[gipAddress - 1].setInitialized(true);
        //            //TDO plugin bar, gip number, gip address,
        //            Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] INR-DEBUG: updateAndCheckPluginStatus for barId=" + pBar.Bar_barId + " Initializing Gip Number " + gipNumber + " Gip Address " + gipAddress.ToString());

        //            bool finished = true;
        //            if (status != null)
        //            {
        //                status.status = StatusValue.PLUGINS_INITIALIZING;
        //            }
        //            else
        //            {
        //                status = new CommandStatus();
        //                status.setRoom(pBar.Bar_barId);
        //                status.status = StatusValue.PLUGINS_INITIALIZING;
        //            }
        //            foreach (List<PluginStatus> gip in barsToQueryPluginMap[pBar.Bar_barId])
        //            {
        //                int pluginsToQueryCount = gip.Count;
        //                int pluginSuccessCount = 0;
        //                int pluginFailCount = 0;
        //                foreach (PluginStatus plugin in gip)
        //                {
        //                    Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] checking plugin for status " + plugin.isInitialized() + "  " + plugin.getPlugin());
        //                    if (plugin.isInitialized() == false)
        //                    {
        //                        // Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] INR-DEBUG: updateAndCheckPluginStatus for barId=" + pBar.Bar_barId + " found uninitialized plugin Gip Number " + gipNumber + " Gip Address " + gipAddress.ToString());
        //                        finished = false;
        //                        pluginFailCount++;
        //                    }
        //                    else
        //                    {
        //                        pluginSuccessCount++;
        //                    }
        //                }
        //                Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] INR-DEBUG: BarId=" + pBar.Bar_barId + " Gip Number " + gipNumber + " gip Address " + gipAddress + " updateAndCheckPluginStatus. pluginsToQuery=" + pluginsToQueryCount + "; pluginSuccesCount=" + pluginSuccessCount + "; pluginFailCount=" + pluginFailCount.ToString());
        //            }

        //            if (finished)
        //            {
        //                Bar aLogicalbar = LogicalBar.queryByBarId(pBar.Bar_barId);
        //                bool releaseCheck = false;
        //                Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] INR-DEBUG: updateAndCheckPluginStatus is Finished and Successful for barId=" + pBar.Bar_barId + " ; " + getBarsInProcessQueryPluginStatus().Count + " bars still in getBarsInProcessQueryPluginStatus".ToString());

        //                //SMR - 12/21/2023 - CHEck for iR command object as this was creating pause in immediate menu change from individual edit room screen because another checkin/out command will be triggered based on PMS status from the same screen - resulting change in currentBarCmdObj.BCW_CmdTyp during the process of IR
        //                //if only InitialiseRelease command is fired then -- check LogicalBar.checkAndReleaseIfNeeded();
        //                if (currentBarCmdObj.BCW_CmdTyp == Constants.InitialiseRelease || currentBarCmdObj.BCW_CmdTyp == Constants.Reset   || currentBarCmdObj.BCW_CmdTyp == Constants.Initialise)
        //                {
        //                    Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] Current UI Command is : " + currentBarCmdObj.BCW_CmdTyp + " And the actual BarID is: " + pBar.Bar_barId + " and picked bar info for: " + aLogicalbar.Bar_barId);
        //                    if (aLogicalbar.Bar_stageState != Stage.RELEASED)
        //                    {
        //                        Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] Release Process Started For Bar ID : " + aLogicalbar.Bar_barId);
        //                        releaseCheck = LogicalBar.checkAndReleaseIfNeeded(aLogicalbar);
        //                        if (releaseCheck)
        //                        {
        //                            barsToReflectCmdSts[aLogicalbar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);

        //                            //currentBarCmdObj.BCW_CmdTyp = "";

        //                            barsInProcessQueryPluginStatus.TryRemove(pBar.Bar_barId, out date);
        //                        }
        //                    }
        //                    // SMR - 02/09/2024 - Added for MS-214
        //                    else
        //                    {
        //                        if(currentBarCmdObj.BCW_CmdTyp == Constants.Reset)
        //                        {
        //                            Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] As bar is already released and we have receive reset event; so we are reinserting the inventory for bar" + aLogicalbar.Bar_barId);

        //                            LogicalBar.populateRoomLocationsFromMenu(aLogicalbar);

        //                            LogicalBar.SetTheLockStatus(aLogicalbar);

        //                            //currentBarCmdObj.BCW_CmdTyp = "";

        //                            barsInProcessQueryPluginStatus.TryRemove(pBar.Bar_barId, out date);

        //                            barsToReflectCmdSts[aLogicalbar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);
        //                        }                                
        //                    }
        //                }
        //                //if(currentBarCmdObj.BCW_CmdTyp == Constants.Reset)
        //                //{
        //                //    LogicalBar.populateRoomLocationsFromMenu(aLogicalbar);
        //                //    currentBarCmdObj.BCW_CmdTyp = "";
        //                //}
        //                if (currentBarCmdObj.BCW_CmdTyp == Constants.Polling)
        //                {
        //                    Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] Current UI Command is : " + currentBarCmdObj.BCW_CmdTyp + " And the actual BarID is: " + pBar.Bar_barId + " and picked bar info for: " + aLogicalbar.Bar_barId);
        //                    Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] Polling Process Completed For Bar ID : " + aLogicalbar.Bar_barId);
        //                    //releaseCheck = LogicalBar.checkAndReleaseIfNeeded();

        //                    barsToReflectCmdSts[aLogicalbar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);

        //                    barsInProcessQueryPluginStatus.TryRemove(pBar.Bar_barId, out date);
        //                }

        //                if (status != null)
        //                {
        //                    status.status = StatusValue.SUCCESSFUL;
        //                }
        //                else
        //                {
        //                    status = new CommandStatus();
        //                    status.setRoom(pBar.Bar_barId);
        //                    status.status = StatusValue.SUCCESSFUL;
        //                }
        //                //Alarm.clearAllSetsByBarId(barId);
        //                barsToQueryPluginMap.Remove(pBar.Bar_barId, out allstatus);
        //            }
        //        }
        //        else
        //        {
        //            barsInProcessQueryPluginStatus.TryRemove(pBar.Bar_barId, out date);

        //            if (status != null)
        //            {
        //                status.status = StatusValue.COMM_FAILED;
        //            }
        //            else
        //            {
        //                status = new CommandStatus();
        //                status.setRoom(pBar.Bar_barId);
        //                status.status = StatusValue.COMM_FAILED;
        //            }
        //            Constants.CmdLogger.Debug(": [updateAndCheckPluginStatus : Device] ERROR: Message handled from bar that has no plugins in  progress " + pBar.Bar_barId.ToString());
        //            barsToReflectCmdSts[pBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.COMM_FAILED);
        //        }
        //        //barsToQueryPluginMap.Remove(pBar.Bar_barId, out allstatus);
        //        //barsInProcessQueryPluginStatus.TryRemove(pBar.Bar_barId, out date);
        //    }
        //    catch (Exception ex)
        //    {
        //        S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
        //        DataSet dstDB = new();
        //        dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - [updateAndCheckPluginStatus : Device]", ex.GetType().FullName);
        //        Constants.CmdLogger.Error(": [updateAndCheckPluginStatus : Device] " + ex.Message);
        //    }

        //    return status;
        //}

        public static ConcurrentDictionary<string, DateTime> getBarsInProcessQueryPluginStatus()
        {
            return barsInProcessQueryPluginStatus;
        }

        /// <summary>
        /// get all bar info from DB and hold it at cache level --- 
        /// used to reduce frequent DB calls
        /// </summary>
        /// <returns></returns>
        public static List<Bar> getAllMyBars()
        {
            if (myAllBars.Count == 0)
                myAllBars = barOps.GetAllBarInfoForBarStageState(new NTPS5.BsnsOps.Model.Events.Bar { Bar_stageState = Stage.DEFAULT });
            return myAllBars;
        }

        /// <summary>
        /// Update the cache in a timely basis -- used this in triggers 
        /// </summary>
        public static void updateAllMyBars()
        {
            myAllBars = barOps.GetAllBarInfoForBarStageState(new NTPS5.BsnsOps.Model.Events.Bar { Bar_stageState = Stage.DEFAULT });
            Constants.TGRLogger.Debug("[ updateAllMyBars : Device ] : Static variable for All Bars Updated");
        }
    }
}
