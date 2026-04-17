using ConfigurationBsnsOps;
using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.flexibar.barcommadapter.webmessage;
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.utility;
using Microsoft.VisualStudio.Services.Common;
using Microsoft.VisualStudio.Services.Users;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using RefillBsnsOps;
using S5NTP.BarCommandBsnsOps;
using S5NTP.ErrorPublisher;
using S5NTP.RoomsBsnsOps;
using System.Data;
using System.Net;
using UserBsnsOps;

namespace FlexiBarStub4.barcommadapter
{
    public class UDPFormatter
    {
        private static ApplicationDefaults _appDflts;
        internal BarCommandOps brcmndops;
        internal ConfigurationOps cnFgOps;
        //public static BarCmdWrpr currentBarCmdObj { get; set; }
        internal List<RmBarModelInfo> lstBarInfo = new();
        internal RoomPmsInfo crntPMSInfo = new();
        internal StatusValue[] initialStatus;
        internal EventOps evntOps = new(Helper.getConfig());
        internal RoomsOps rmOps;
        internal static BarOps barOps;
        internal RefillOps rflOps;
        internal List<NTPS5.BsnsOps.Model.Events.RoomRefillData> lstRmRfldt = new();
        internal static string userName = string.Empty;
        public UDPFormatter()
        {
            _appDflts = new();
            _appDflts = Helper.getConfig();
            brcmndops = new(_appDflts);
            cnFgOps = new(_appDflts);
            evntOps = new(_appDflts);
            rmOps = new(_appDflts);
            barOps = new(_appDflts);
            rflOps = new(_appDflts);
        }

        /// <summary>
        /// entry point to process the UI commands on demand
        /// get List<RoomComModel> from DB based on selected RoomIds
        /// batch out the even (in Device.roomToSendCmdEven) and odd (in Device.roomToSendCmdOdd) roomids and hand over to next method
        /// KRTK - 12/28/2023 - MS-43 - Added user ID for event generation
        /// </summary>
        /// <param name="BrCmd"></param>
        /// <returns></returns>
        public List<Comretvalues> SendBarCommands(BarCmdWrpr BrCmd)
        {
            List<Comretvalues> LstCmrt = new();
            string[] LstRmIds;
            List<RoomComModel> LstRmObj = new();
            Device.currentBarCmdObj = BrCmd;
            userName = GetUserNameFromID(Device.currentBarCmdObj.UserID);
            try
            {
                Device.barsToReflectCmdSts = new();
                //Device.barsToInitialize = new();
                Device.barsToInitiateCmds = new();
                //Device.barsInProcessQueryPluginStatus = new();
                //Device.barsToQueryPluginMap = new();
                Device.roomToSendCmdEven = new();
                Device.roomToSendCmdOdd = new();

                if (BrCmd.BCW_RmIds != null)
                {
                    LstRmObj = barOps.Get_AllBarinfo_RmStr(BrCmd.BCW_RmIds);
                    LstRmObj.ForEach(w => w.UserID = BrCmd.UserID);

                    //separate Even Room objects
                    List<RoomComModel> listEvn = LstRmObj.Where(w => w.RoomId % 2 == 0).ToList();
                    Device.roomToSendCmdEven.AddRange(listEvn);
                    //separate Odd Room Objects
                    List<RoomComModel> listOdd = LstRmObj.Where(w => w.RoomId % 2 != 0).ToList();
                    Device.roomToSendCmdOdd.AddRange(listOdd);

                    if (listEvn.Count > 0)
                    {
                        Task.Factory.StartNew(async () =>
                        {
                            await ProcessBarAction(true).ConfigureAwait(continueOnCapturedContext: false);
                        });
                    }
                    //Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
                    if (listOdd.Count > 0)
                    {
                        Task.Factory.StartNew(async () =>
                        {
                            await ProcessBarAction(false).ConfigureAwait(continueOnCapturedContext: false);
                        });
                    }
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SendBarCommands", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [SendBarCommands : UDPFormatter] " + ex.Message);
            }
            return LstCmrt;
        }

        /// <summary>
        /// Get the All Bar Info for selected rooms
        /// </summary>
        private void GetAllBarInfoFrInitiateCmd(bool evnFlag)
        {
            List<RoomComModel> roomComMdlLst = new();
            List<Bar> Lstbars = new();
            Bar? crntBr = new();
            try
            {
                if (evnFlag)
                    roomComMdlLst = Device.roomToSendCmdEven;
                else
                    roomComMdlLst = Device.roomToSendCmdOdd;

                foreach (RoomComModel rm in roomComMdlLst)
                {
                    try
                    {
                        crntBr = (Device.myAllBars.Count > 0 && !Device.myAllBars.First().ErrorDesc.Contains("-1")) ? Device.getAllMyBars().Single(s => s.Bar_barId == rm.RC_RmBarId) : null;

                        if (crntBr != null && !crntBr.ErrorDesc.Contains("-1"))
                        {
                            if (crntBr.Bar_parentRoom == null)
                                crntBr = LogicalBar.queryByBarId(rm.RC_RmBarId);
                        }
                    }
                    catch
                    {
                        crntBr = LogicalBar.queryByBarId(rm.RC_RmBarId);
                    }

                    if (crntBr == null)
                        crntBr = LogicalBar.queryByBarId(rm.RC_RmBarId);

                    if (!crntBr.ErrorDesc.Contains("-1"))
                    {
                        Lstbars.Add(crntBr);
                    }
                }
                Device.barsToInitiateCmds[Device.currentBarCmdObj.BCW_CmdTyp] = Lstbars;
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetAllBarInfoFrSelectedRm", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [GetAllBarInfoFrSelectedRm : UDPFormatter] " + ex.Message);
            }
        }

        /// <summary>
        /// Process Bar Commands on selected bars
        /// based on selected UI command type DML operation is different
        /// Common method for all type of UI command process
        /// KRTK - 12/28/2023 - MS-43 - Added user ID for event generation
        /// </summary>
        private async Task ProcessBarAction(bool evnFlag)
        {
            try
            {
                int userId = 0;
                //Add initial command status for each bar/each commnd 
                List<CommandStatus> roomStatusList = new List<CommandStatus>();
                //Get Bar Objects for all rooms
                GetAllBarInfoFrInitiateCmd(evnFlag);

                //if (evnFlag)
                //    initialStatus = new StatusValue[Device.roomToSendCmdEven.Count];
                //else
                //    initialStatus = new StatusValue[Device.roomToSendCmdOdd.Count];

                //Array.Fill(initialStatus, StatusValue.INITIAL);

                //Generate Command Status for all selected bars
                if (evnFlag)
                {
                    userId = Device.roomToSendCmdEven.First().UserID;
                    roomStatusList = generateStatusObjects(Device.roomToSendCmdEven);
                }
                else
                {
                    userId = Device.roomToSendCmdOdd.First().UserID;
                    roomStatusList = generateStatusObjects(Device.roomToSendCmdOdd);
                }

                //FRontdesk/PMS Specific Commands
                if (!String.IsNullOrEmpty(Device.currentBarCmdObj.BCS_SubCmdType) && Device.currentBarCmdObj.BCS_SubCmdType != "")
                {
                    if (Device.currentBarCmdObj.BCS_SubCmdType == Constants.CheckIn)
                    {
                        List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(roomStatusList);
                        barList.First().UserID = userId;
                        await manualCheckInAsync(barList, roomStatusList).ConfigureAwait(false);
                    }
                    else if (Device.currentBarCmdObj.BCS_SubCmdType == Constants.CheckOut)
                    {
                        List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(roomStatusList);
                        barList.First().UserID = userId;
                        await manualCheckOut(barList, roomStatusList).ConfigureAwait(false);
                    }
                }

                //Room Bulk edit for room status change
                if (!String.IsNullOrEmpty(Device.currentBarCmdObj.BCS_CmdSrc) && Device.currentBarCmdObj.BCS_CmdSrc != "")
                {
                    if (Device.currentBarCmdObj.BCS_CmdSrc == Constants.BulkRoomEdit)
                    {
                        if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.SecurityUnlock)
                        {
                            List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(roomStatusList);
                            barList.First().UserID = userId;
                            logicalBarSecurityLock(barList, roomStatusList, LockValue.UNLOCK, "USER", Constants.BulkRoomEdit, userId);
                            //_ = unlockBars(roomStatusList);
                        }
                        //Security Lock
                        else if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.SecurityLock)
                        {
                            List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(roomStatusList);
                            barList.First().UserID = userId;
                            logicalBarSecurityLock(barList, roomStatusList, LockValue.LOCK, "USER", Constants.BulkRoomEdit, userId);
                            //_ = lockBars(roomStatusList);
                        }
                    }
                }
                //Generic Bar Commands
                //InitialiseRelease
                else if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.InitialiseRelease)
                {
                    Device.releaseCheck = false;
                    InitialiseAndReleaseBars(roomStatusList, userId);

                    List<Bar> filteredBarInfo = new();
                    lstRmRfldt = new();
                    //Update refill reason in bar table - based on skip refill for selected bars
                    foreach (CommandStatus roomStatus in roomStatusList)
                    {
                        try
                        {
                            Thread.Sleep(Constants.waitTime);//Added to allow Hibernate to process and store data for LogicalBar objects before this loop tries to update the LogicalBar table again. // Previously, hibernate couldn't handle the updates fast enough and wouldn't update the database correctly.
                        }
                        catch (Exception e)
                        {
                            S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                            DataSet dstDB = new();
                            dstDB = ErrorPublish.ErrorPublish(e, "Internal Server Error - ProcessBarAction", e.GetType().FullName);
                            Constants.CmdLogger.Error(": [ProcessBarAction : UDPFormatter] " + e.Message);
                        }

                        //get all released bars -- from memory cache
                        if (Device.getAllMyBars().Count > 0)
                        {
                            foreach (Bar bar in Device.getAllMyBars())
                            {
                                if (bar.Bar_parentRoom != null)
                                {
                                    //pick matching bar info from list based on room number and put into a filtered list
                                    if (bar.Bar_parentRoom.RoomNumber == roomStatus.room)
                                    {
                                        filteredBarInfo.Add(bar);
                                    }
                                }
                            }
                        }

                        //if filtered list is > 0, then update the status and refill reason based on BCW_SkipRfl
                        //BCW_SkipRfl ==> 1 - checked , 2 - unchecked
                        if (filteredBarInfo.Count > 0)
                        {
                            bool updtFlag = false;
                            Task.Factory.StartNew(() =>
                            {
                                while (!updtFlag)
                                {
                                    if (Device.currentBarCmdObj.BCW_SkipRfl == 1)
                                    {
                                        filteredBarInfo.ForEach(delegate (Bar bar)
                                        {
                                            if (Device.barsToReflectCmdSts.ContainsKey(bar.Bar_barId))
                                            {
                                                if (Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.status == StatusValue.SUCCESSFUL)
                                                {
                                                    DateTime bypassTimestamp = DateTime.Now;
                                                    bar.Bar_refillReason = (Reason.NO_REASON);
                                                    bar.Bar_lastRefilled = (bypassTimestamp); //set currentDate
                                                    bar.Bar_refilledBy = 0;
                                                    bar.Bar_myLastExternalEventTimeStamp = (Clock.currentTimeMillis());
                                                    bar.Bar_myLastProcessedEventId = (0);
                                                    LogicalBar.update(bar, "[UDPFormatter : InitialiseReleaseUICommand]");
                                                }
                                            }
                                        });
                                        updtFlag = true;
                                    }
                                    else if (Device.currentBarCmdObj.BCW_SkipRfl == 2)
                                    {
                                        filteredBarInfo.ForEach(delegate (Bar bar)
                                        {
                                            if (Device.barsToReflectCmdSts.ContainsKey(bar.Bar_barId))
                                            {
                                                if (Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.status == StatusValue.SUCCESSFUL)
                                                {
                                                    DateTime bypassTimestamp = DateTime.Now;
                                                    bar.Bar_refillReason = (Reason.REQUIRED);
                                                    bar.Bar_myLastExternalEventTimeStamp = (0);
                                                    //Setting the externaltimestamp here to 0 allows the server to detect that since the bar
                                                    // has not "had an event register" (due to the external event timestamp reported in the bar messages is saved in this column when reported),
                                                    // the bar will have to come up for LAST_VISIT_TOO_OLD forcing a refill.
                                                    // Please see LogicalBar::getRefillReason for more details. See Skip Initial Refill logic for more details
                                                    bar.Bar_myLastProcessedEventId = (0);
                                                    LogicalBar.update(bar, "[UDPFormatter : InitialiseReleaseUICommand]");
                                                    Constants.CmdLogger.Debug(": [ProcessBarAction : UDPFormatter] Refill Reason Updated as Required for Bar: " + bar.Bar_barId);

                                                    //Add the Bar and Room info to RoomRefillData
                                                    lstRmRfldt.Add(new NTPS5.BsnsOps.Model.Events.RoomRefillData
                                                    {
                                                        RoomId = bar.Bar_parentRoom.RoomId,
                                                        Barid = bar.Barid,
                                                        RRfDt_Status = RoomRefillDataStatus.NOT_VISITED,
                                                        RRfDt_Reason = Reason.LAST_VISIT_TOO_OLD
                                                    });
                                                }
                                            }

                                        });
                                        updtFlag = true;
                                    }
                                }
                                //Save Room Refilll Data where IR skip refill is not checked
                                if (lstRmRfldt.Count > 0)
                                {
                                    rflOps.SvRmRflDt(lstRmRfldt);
                                }
                            }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);

                        }
                    }
                }
                //Suspend
                else if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.SuspendBar)
                {
                    suspendBars(roomStatusList, userId);
                }
                //Release
                else if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.Release)
                {
                    releaseBars(roomStatusList, userId);
                    List<Bar> filteredBarInfo = new();
                    lstRmRfldt = new();
                    //Update refill reason in bar table - based on skip refill for selected bars
                    foreach (CommandStatus roomStatus in roomStatusList)
                    {
                        try
                        {
                            Thread.Sleep(Constants.waitTime);//Added to allow Hibernate to process and store data for LogicalBar objects before this loop tries to update the LogicalBar table again. // Previously, hibernate couldn't handle the updates fast enough and wouldn't update the database correctly.
                        }
                        catch (Exception e)
                        {
                            S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                            DataSet dstDB = new();
                            dstDB = ErrorPublish.ErrorPublish(e, "Internal Server Error - ProcessBarAction", e.GetType().FullName);
                            Constants.CmdLogger.Error(": [ProcessBarAction : UDPFormatter] " + e.Message);
                        }

                        //get all released bars -- from memory cache
                        if (Device.getAllMyBars().Count > 0)
                        {
                            foreach (Bar bar in Device.getAllMyBars())
                            {
                                if (bar.Bar_parentRoom != null)
                                {
                                    //pick matching bar info from list based on room number and put into a filtered list
                                    if (bar.Bar_parentRoom.RoomNumber == roomStatus.room)
                                    {
                                        filteredBarInfo.Add(bar);
                                    }
                                }
                            }
                        }

                        //if filtered list is > 0, then update the status and refill reason based on BCW_SkipRfl
                        //BCW_SkipRfl ==> 1 - checked , 2 - unchecked
                        if (filteredBarInfo.Count > 0)
                        {
                            filteredBarInfo.ForEach(delegate (Bar bar)
                            {
                                DateTime bypassTimestamp = DateTime.Now;
                                bar.Bar_refillReason = (Reason.LAST_VISIT_TOO_OLD);
                                bar.Bar_myLastExternalEventTimeStamp = (0);
                                //Setting the externaltimestamp here to 0 allows the server to detect that since the bar
                                // has not "had an event register" (due to the external event timestamp reported in the bar messages is saved in this column when reported),
                                // the bar will have to come up for LAST_VISIT_TOO_OLD forcing a refill.
                                // Please see LogicalBar::getRefillReason for more details. See Skip Initial Refill logic for more details
                                bar.Bar_myLastProcessedEventId = (0);
                                LogicalBar.update(bar, "[UDPFormatter : Release]");

                                //Add the Bar and Room info to RoomRefillData
                                lstRmRfldt.Add(new NTPS5.BsnsOps.Model.Events.RoomRefillData
                                {
                                    RoomId = bar.Bar_parentRoom.RoomId,
                                    Barid = bar.Barid,
                                    RRfDt_Status = RoomRefillDataStatus.NOT_VISITED,
                                    RRfDt_Reason = Reason.LAST_VISIT_TOO_OLD
                                });
                            });

                            //Save Room Refilll Data where IR skip refill is not checked
                            if (lstRmRfldt.Count > 0)
                            {
                                rflOps.SvRmRflDt(lstRmRfldt);
                            }
                        }
                    }
                }
                //Security Unlock
                else if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.SecurityUnlock)
                {
                    List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(roomStatusList);
                    barList.First().UserID = userId;
                    logicalBarSecurityLock(barList, roomStatusList, LockValue.UNLOCK, "USER", "", userId);
                    //_ = unlockBars(roomStatusList);
                }
                //Security Lock
                else if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.SecurityLock)
                {
                    List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(roomStatusList);
                    barList.First().UserID = userId;
                    logicalBarSecurityLock(barList, roomStatusList, LockValue.LOCK, "USER", "", userId);
                    //_ = lockBars(roomStatusList);
                }
                //CommTest(GetBarTime)
                else if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.CommTest)
                {
                    getBarTimeBars(roomStatusList);
                }
                //Reset(ColdReset)
                else if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.Reset)
                {
                    coldResetBars(roomStatusList, userId);
                }
                //Initialise
                else if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.Initialise)
                {
                    //Using the same IR method for now -- need to check in details
                    InitialiseAndReleaseBars(roomStatusList, userId);
                }
                //Polling
                else if (Device.currentBarCmdObj.BCW_CmdTyp == Constants.Polling)
                {
                    pollBars(roomStatusList);
                }

                if (evnFlag)
                    Device.roomToSendCmdEven = new();
                else
                    Device.roomToSendCmdOdd = new();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - ProcessBarAction", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [ProcessBarAction : UDPFormatter] " + ex.Message);
                if (evnFlag)
                    Device.roomToSendCmdEven = new();
                else
                    Device.roomToSendCmdOdd = new();
            }
        }

        /// <summary>
        /// generate Command Status object list for selected rooms
        /// </summary>
        /// <param name="bars"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        private static List<CommandStatus> generateStatusObjects(List<RoomComModel> bars)
        {
            List<CommandStatus> result = new List<CommandStatus>();
            try
            {
                int count = 0;
                if (bars.Count > 0)
                {
                    foreach (RoomComModel rm in bars)
                    {
                        CommandStatus rs = new CommandStatus();
                        rs.setRoom(rm.RoomNumber);
                        rs.barId = rm.RC_RmBarId;
                        rs.status = StatusValue.INITIAL;
                        result.Add(rs);
                        count++;
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - generateStatusObjects", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [generateStatusObjects : UDPFormatter] " + ex.Message);
            }

            return result;
        }

        /// <summary>
        /// attach bar info, initial command status to barsToReflectCmdSts(global static variable) to rely the selected command status to UI
        /// </summary>
        /// <param name="currentBar"></param>
        private static void AttachCommandStatsForBar(Bar currentBar)
        {
            try
            {
                if (!Device.barsToReflectCmdSts.ContainsKey(currentBar.Bar_barId))
                {
                    Device.barsToReflectCmdSts[currentBar.Bar_barId] = new BarCommandInProcess_SS
                    {
                        BCS_Session = Helper.GetCommandToken() == null ? null : Helper.GetCommandToken(),
                        BCS_CmdStsVal = new CommandStatus
                        {
                            barId = currentBar.Bar_barId,
                            room = currentBar.Bar_parentRoom.RoomNumber,
                            status = StatusValue.GENERATED_MESSAGE
                        }
                    };
                }
                else
                {
                    Device.barsToReflectCmdSts[currentBar.Bar_barId] = new BarCommandInProcess_SS
                    {
                        BCS_Session = Helper.GetCommandToken() == null ? null : Helper.GetCommandToken(),
                        BCS_CmdStsVal = new CommandStatus
                        {
                            barId = currentBar.Bar_barId,
                            room = currentBar.Bar_parentRoom.RoomNumber,
                            status = StatusValue.GENERATED_MESSAGE
                        }
                    };

                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - AttachCommandStatsForBar", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [AttachCommandStatsForBar : UDPFormatter] " + ex.Message);
            }

        }

        /// <summary>
        /// Start processing Initialise Release for selected bars
        /// if bars are already released - skip it
        /// if bars are misconfigured or modek is not attached - updare staus as BAR_MODEL_FAIL then suspend the bar
        /// if bar is registered but does not have IP --- skip it
        /// if bar is perfectly registered and stage is Tested - then add the same to Device.barsToInitialize and Device.myBarsToReleaseAfterTest
        /// </summary>
        /// <param name="roomStatusList"></param>
        private void InitialiseAndReleaseBars(List<CommandStatus> roomStatusList, int userID)
        {
            try
            {
                //Fetch bars which are awaiting for initalise command
                List<Bar> pBars = Device.barsToInitiateCmds[Device.currentBarCmdObj.BCW_CmdTyp];
                Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
                //foreach (CommandStatus status in roomStatusList)
                //{
                //    //due to search time for list, invert the status here to make it successful when a bar is serviced
                //    status.status = StatusValue.COMM_FAILED;
                //    barmap[status.getBarId()] = status;
                //}

                foreach (Bar currentBar in pBars)
                {
                    AttachCommandStatsForBar(currentBar);
                    //if the bar is misconfigured this cmd will go automatically to comm fail
                    if (!currentBar.ErrorDesc.Contains("-1") && !String.IsNullOrEmpty(currentBar.BarModel_Name) && LogicalBar.getProblems(currentBar).FindIndex(f => f.BarPrblm_Reason != Problem.MISCONFIGURED) > 0)
                    {
                        Constants.CmdLogger.Debug("[ TestAndReleaseBars : UDPFormatter ] : Bar Misconfigured:  " + currentBar.Bar_barId);
                        foreach (CommandStatus status in roomStatusList)
                        {
                            //due to search time for list, invert the status here to make it successful when a bar is serviced
                            status.status = StatusValue.BAR_MODEL_FAIL;
                            barmap[status.getBarId()] = status;
                            Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.BAR_MODEL_FAIL);
                        }
                        //Suspendbar
                        suspendBar(currentBar);
                    }
                    else
                    {
                        barmap[currentBar.Bar_barId] = new CommandStatus { barId = currentBar.Bar_barId, room = currentBar.Bar_barId, status = StatusValue.INITIAL };

                        Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.INITIAL);

                        //if bars are already in released state - then skip the initialse command
                        if (!currentBar.Bar_stageState.Equals(Stage.RELEASED))
                        {
                            //SMR - removeProblem - perform on currentBar via Logicalbar class which connects to current DB returned data 
                            //though we are minimizing the DB for each call -- Need to contain All Logical problems at initial level and use it through out and keep on updating during other operation

                            //LOGGER.debug("TestAndReleaseBars Begin Initializing:  " + currentBar.getBarId());
                            LogicalBar.removeProblem(currentBar, Problem.LOGICAL_CONFIG_INCOMPLETE);

                            //TODO added timer around update for currentBar
                            //timeUpdate(currentBar);

                            //Collect GetModelNamemesg for all the selected bars - First Loop
                            if (!String.IsNullOrEmpty(currentBar.Bar_ipAddress))
                            {
                                GetModelNameWebMesg modelNameMesg = new GetModelNameWebMesg(currentBar.Bar_barId, new IPEndPoint(IPAddress.Parse(currentBar.Bar_ipAddress), 0), "NONE");
                                if (barmap[currentBar.Bar_barId].status != null)
                                {
                                    barmap[currentBar.Bar_barId].isCompoundMessage = true;
                                }
                                else
                                {
                                    barmap[currentBar.Bar_barId] = new CommandStatus();
                                    barmap[currentBar.Bar_barId].isCompoundMessage = true;
                                }

                                modelNameMesg.CommandStatus = (barmap[currentBar.Bar_barId]);
                                Device.barsToInitialize[currentBar.Bar_barId] = modelNameMesg;
                                Device.myBarsToReleaseAfterTest[currentBar.Bar_barId] = "InitialiseRelease";

                                //SMR - 04/29/2024
                                Events evnt = new Events
                                {
                                    Event_UserID = userID,
                                    Event_Type = "InitialiseRelease",
                                    Event_RoomID = Convert.ToInt32(currentBar.Bar_parentRoom.RoomId),
                                    Event_RoomNumber = currentBar.Bar_parentRoom.RoomNumber,
                                    Event_UserName = String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName, // user.User_FirstName,
                                    Event_DoorCode = "NONE",
                                    Event_SafeCode = "NONE",
                                    Event_Desc = "IR has been initiated for bar " + currentBar.Bar_barId + " by user " + (String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName),
                                    Event_CreateTime = DateTime.Now
                                };
                                evntOps.Events_Save(evnt);
                            }
                            else
                            {
                                barmap.Remove(currentBar.Bar_barId);

                                Constants.CmdLogger.Debug(": IP Address not found for barid : " + currentBar.Bar_barId);
                            }

                        }
                        else
                        {
                            // LOGGER.debug("TestAndReleaseBars Already Initialized:  " + currentBar.getBarId());
                            barmap[currentBar.Bar_barId].status = StatusValue.SUCCESSFUL; //Bar was already initialized and Released
                            Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);
                        }
                    }
                }
                //Send Get Model Name Cmd first for All the bars
                PutFirstCmdOfInitialiseToQueueIR();

                Device.barsToInitiateCmds = new();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - InitialiseAndReleaseBars", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [InitialiseAndReleaseBars : UDPFormatter] " + ex.Message);
            }
        }

        /// <summary>
        /// Send Get Model Name Cmd first for All the bars - in one cycle
        /// Once thats Done - Send SetLightLevel for all the bars - in once cycle
        /// </summary>
        private void PutFirstCmdOfInitialiseToQueueIR()
        {
            try
            {

                if (Device.barsToInitialize.Count > 0)
                {
                    Device.barsToInitialize.ForEach(async delegate (KeyValuePair<string, BarWebMesg> webmsg)
                    {
                        Task.Factory.StartNew(() =>
                        {
                            Bar? currentBar = new();
                            IPEndPoint remoteIP = null;
                            try
                            {
                                currentBar = (Device.myAllBars.Count > 0 && !Device.myAllBars.First().ErrorDesc.Contains("-1")) ? Device.getAllMyBars().Single(s => s.Bar_barId == webmsg.Key) : null;
                            }
                            catch
                            {
                                currentBar = LogicalBar.queryByBarId(webmsg.Key);
                            }

                            if (currentBar == null)
                                currentBar = LogicalBar.queryByBarId(webmsg.Key);

                            BarWebMesg barWbmsgVal = (BarWebMesg)webmsg.Value;

                            Constants.CmdLogger.Debug(": Bar info found for barid : " + webmsg.Key);
                            //Put webmsg in the queue to send to bar
                            CommQueueManager.getMyBarCommQueue().webPut(barWbmsgVal);

                            if (webmsg.Value is GetModelNameWebMesg)
                            {
                                GetModelNameWebMesg msg = (GetModelNameWebMesg)webmsg.Value;
                                remoteIP = msg.IpAddress;
                            }
                            Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.QUERYING_BAR_MODEL);
                            Thread.Sleep(Constants.oneThousand);//For Testing - can remove to speed the process

                            // set the light levels manually, because some bars do not automatically retain their light level state
                            // after a reset/power cycle
                            List<BarOptions> barOptnList = cnFgOps.GetBarOptionsDtls();
                            List<BarPhysicalPlugin> LstPhysicalPlgn = BarPhysicalPluginPrcsMdl.GetBarPhyPluginInfoByBarId(currentBar.Bar_barId);

                            if (LstPhysicalPlgn.Count > 0)
                            {
                                foreach (BarPhysicalPlugin phy in LstPhysicalPlgn)
                                {
                                    if (phy.BarPhy_ChildObj is List<BarPhyPluginDoor>)
                                    {
                                        SetLightLevelWebMesg lightMesg = new SetLightLevelWebMesg(phy.GipNumber, phy.GipAddress, currentBar.Bar_barId, remoteIP, 1, barOptnList.First().IntrLghtLvl, 1, barOptnList.First().ExtrLghtLvl);

                                        CommandStatus lightCommandStatus = new CommandStatus();
                                        lightCommandStatus.room = currentBar.Bar_barId;

                                        // not sure about StatusValue.INITIAL here, I'm just using what setLightLevelsForBars was already using
                                        lightCommandStatus.status = StatusValue.INITIAL;
                                        lightMesg.CommandStatus = (lightCommandStatus);


                                        if (Device.cmdToSendToBar.ContainsKey(webmsg.Key))
                                            Device.cmdToSendToBar[webmsg.Key].Add(lightMesg);
                                        else
                                            Device.cmdToSendToBar[webmsg.Key] = new List<BarWebMesg> { lightMesg };

                                        CommQueueManager.getMyBarCommQueue().webPut(lightMesg);

                                        Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.REPLY_RECEIVED);
                                    }
                                }
                            }
                            //Thread.Yield();
                        }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
                    });
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - PutFirstCmdOfInitialiseToQueue", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [PutFirstCmdOfInitialiseToQueue : UDPFormatter] " + ex.Message);
            }

        }

        /// <summary>
        /// Security Unlock
        /// Use this method only for user initiated security lock
        /// this is being called during manual Check in /PMS checkin
        /// if globally it is selected as NO_LOCK, skip the flow
        /// if request commes from Front_desk and globally its not no_lock -- then send unlock command
        /// if globaly LockDuringCheckin and not from Front_desk - then send lock command
        /// if globaly UnlockDuringCheckin and not from Front_desk - then send unlock command
        /// </summary>
        /// <param name="pRequestingUser"></param>
        /// <param name="cmdSts"></param>
        /// <param name="pBar"></param>
        /// <param name="pLckSts"></param>
        public static void securityUnlock(string pRequestingUser, CommandStatus cmdSts, Bar pBar, BarLockSts pLckSts)
        {
            BarOps aBarOps = new(Helper.getConfig());
            try
            {

                string lockPolicy = CommQueueManager.getMyGlobalOpts().getHotelLockPolicy();
                string unlockBarsDebugString = "Current Lock Policy: " + lockPolicy + " | LOGICALBAR - UNLOCK REQUEST RECEIVED from " + pRequestingUser + " for Bar(s): ";

                unlockBarsDebugString += cmdSts.getBarId() + " ";

                Constants.CmdLogger.Debug(": [securityUnlock : UDPFormatter] " + unlockBarsDebugString);

                string[] roomNumbers = new string[1];
                roomNumbers[0] = pBar.Bar_barId;

                if (lockPolicy.Equals(Constants.MCS_NOLOCK))
                {
                    Constants.CmdLogger.Error(": [securityLock] LOGICALBAR - LOCK REQUEST cannot be processed as Current Lock Pollicy is: " + lockPolicy);
                    return;
                }

                // Check nightime lock settings
                //bool nightLock = false;
                // if (CommQueueManager.getMyGlobalOpts().getEnableNightTimeLock())
                //     nightLock = true;

                // if (!nightLock)
                // {
                try
                {
                    if (Device.currentBarCmdObj.BCS_CmdSrc == "FRONT_DESK")
                    {
                        unlockBars(cmdSts, pBar);
                        pBar.Bar_myLockStatus = pLckSts;
                    }
                    else
                    {
                        if (lockPolicy == Constants.LockDuringCheckIn)
                        {
                            Constants.CmdLogger.Error(": [securityUnlock : UDPFormatter] Lock Policy is : " + lockPolicy + " so sending Lock Command even when Room is occupied.");
                            lockBars(cmdSts, pBar);
                            pBar.Bar_myLockStatus = BarLockSts.LOCKED;
                        }
                        else
                        {
                            Constants.CmdLogger.Error(": [securityUnlock : UDPFormatter] Lock Policy is : " + lockPolicy + " so sending unlock Command even when Room is occupied.");
                            unlockBars(cmdSts, pBar);
                            pBar.Bar_myLockStatus = pLckSts;
                        }
                    }
                    // LogicalBar.update(pBar, "[LogicalBar : securityUnlock]");
                    aBarOps.UpdateBarLockSts(pBar);

                }
                catch (Exception e)
                {
                    Constants.CmdLogger.Error(": [securityUnlock : UDPFormatter] LOGICALBAR - UNLOCK REQUEST RECEIVED from " + pRequestingUser + " Error Received.");
                    return;
                }
                // }
                //else if (nightLock)
                //{
                //    if (!CommQueueManager.getMyGlobalOpts().getSystemType().Equals(Constants.mcs))
                //    {
                //        // Event event = new Event("Lock Unlocked", this.getBarId(), pRequestingUser, "NONE", "NONE", "bar " + this.getBarId() + " Bar Lock Unlocked");
                //        //event.save();
                //        Constants.CmdLogger.Debug(": [securityUnlock : UDPFormatter] Security Unlock of " + pBar.Bar_barId + " rejected because bar is under nighttime lock.");
                //    }
                //}
                //LogicalBar.update(pBar);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - securityUnlock", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [securityUnlock : UDPFormatter] " + ex.Message);
            }
        }

        /// <summary>
        /// call executeUnlockbars for selected bar
        /// </summary>
        /// <param name="pCmdSts"></param>
        /// <param name="pBar"></param>
        /// <returns></returns>
        public static void unlockBars(CommandStatus pCmdSts, Bar pBar)
        {
            Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
            try
            {
                barmap[pCmdSts.barId] = pCmdSts;
                Device.barsToReflectCmdSts[pCmdSts.barId].BCS_CmdStsVal = pCmdSts;

                executeUnlockbars(pBar, barmap);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - unlockBars", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [unlockBars : UDPFormatter] " + ex.Message);
            }
            //   return pCmdSts;
        }

        /// <summary>
        /// Send unlock command to Queue for selected bar
        /// </summary>
        /// <param name="bar"></param>
        /// <param name="barmap"></param>
        private static void executeUnlockbars(Bar bar, Dictionary<string, CommandStatus> barmap)
        {
            try
            {
                //AttachCommandStatsForBar(currentBar);
                Task.Factory.StartNew(() =>
                {
                    try
                    {
                        IPEndPoint ipAddress = new IPEndPoint(IPAddress.Parse(bar.Bar_ipAddress), 0);
                        SetLockIntentionWebMesg lockMesg = new SetLockIntentionWebMesg(SetLockIntentionWebMesg.INTENDED_UNLOCKED, bar.Bar_barId, ipAddress);
                        if (barmap != null)
                        {
                            lockMesg.CommandStatus = barmap[bar.Bar_barId];
                        }
                        CommQueueManager.getMyBarCommQueue().webPut(lockMesg);
                        Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.status = StatusValue.SUCCESSFUL;
                    }
                    catch (Exception e)
                    {
                        Constants.CmdLogger.Error(": [executeUnlockbars : UDPFormatter] Could not unlock room " + bar.Bar_barId + ": Unknown Host Exception " + e);
                        barmap[bar.Bar_barId].status = StatusValue.COMM_FAILED;
                    }
                }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - executeUnlockbars", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [executeUnlockbars : UDPFormatter] " + ex.Message);
            }
        }

        /// <summary>
        /// Security Lock
        /// Use this method only for user initiated security lock
        /// this is being called during manual Check out /PMS checkout
        /// if globally it is selected as NO_LOCK, skip the flow
        /// </summary>
        /// <param name="pRequestingUser"></param>
        /// <param name="cmdSts"></param>
        /// <param name="pBar"></param>
        /// <param name="pLckSts"></param>
        public static void securityLock(string pRequestingUser, CommandStatus cmdSts, Bar pBar, BarLockSts pLckSts)
        {
            BarOps brOps = new(Helper.getConfig());
            try
            {
                string lockPolicy = CommQueueManager.getMyGlobalOpts().getHotelLockPolicy();
                string lockBarsDebugString = "Current Lock Policy: " + lockPolicy + " | LOGICALBAR - LOCK REQUEST RECEIVED from " + pRequestingUser + " for Bar(s): ";

                lockBarsDebugString += cmdSts.getBarId() + " ";
                Constants.CmdLogger.Debug(": [securityLock : UDPFormatter] " + lockBarsDebugString);
                // Find hotel security policy.
                if (lockPolicy.Equals(Constants.MCS_NOLOCK))
                {
                    Constants.CmdLogger.Error(": [securityLock] LOGICALBAR - LOCK REQUEST cannot be processed as Current Lock Pollicy is: " + lockPolicy);
                    return;
                }

                try
                {
                    lockBars(cmdSts, pBar);
                }
                catch (Exception e)
                {
                    Constants.CmdLogger.Error(": [securityLock : UDPFormatter] LOGICALBAR - LOCK REQUEST RECEIVED from " + pRequestingUser + " Error Received. ");
                    return;
                }

                pBar.Bar_myLockStatus = pLckSts;
                if (pRequestingUser != null && pRequestingUser.Equals(Constants.pms_lock))
                { //if the message is a lock pms change message
                  //this.getParentRoom().setStatus(Constants.occupied); //Security Lock for Occupied Rooms from the PMS initiated change message
                  //this.getParentRoom().update();
                }
                //LogicalBar.update(pBar, "[LogicalBar : securityLock]");
                brOps.UpdateBarLockSts(pBar);
                Constants.CmdLogger.Debug(": [securityLock : UDPFormatter] LOGICALBAR - LOCK REQUEST RECEIVED from " + pRequestingUser + " FINISHED.");
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - securityLock", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [securityLock : UDPFormatter] " + ex.Message);
            }

        }

        /// <summary>
        /// execute lock command for selected bar
        /// </summary>
        /// <param name="pCmdSts"></param>
        /// <param name="pBar"></param>
        public static void lockBars(CommandStatus pCmdSts, Bar pBar)
        {
            Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
            try
            {
                barmap[pCmdSts.barId] = pCmdSts;
                Device.barsToReflectCmdSts[pCmdSts.barId].BCS_CmdStsVal = pCmdSts;
                executeLockCommand(pBar, barmap);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - lockBars", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [lockBars : UDPFormatter] " + ex.Message);
            }

            // return pCmdSts;
        }

        /// <summary>
        /// send lock command to send queue for selected bar
        /// </summary>
        /// <param name="bar"></param>
        /// <param name="barmap"></param>
        private static void executeLockCommand(Bar bar, Dictionary<string, CommandStatus> barmap)
        {
            try
            {
                Task.Factory.StartNew(() =>
                {
                    try
                    {
                        IPEndPoint ipAddress = new IPEndPoint(IPAddress.Parse(bar.Bar_ipAddress), 0);
                        SetLockIntentionWebMesg lockMesg = new SetLockIntentionWebMesg(SetLockIntentionWebMesg.INTENDED_LOCKED, bar.Bar_barId,
                                ipAddress);
                        if (barmap != null)
                        {
                            lockMesg.CommandStatus = barmap[bar.Bar_barId];
                        }
                        CommQueueManager.getMyBarCommQueue().webPut(lockMesg);
                        Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.status = StatusValue.SUCCESSFUL;
                    }
                    catch (Exception e)
                    {
                        Constants.CmdLogger.Error(": [executeLockCommand : UDPFormatter] Could not lock room " + bar.Bar_barId + ": Unknown Host Exception " + e);
                        barmap[bar.Bar_barId].status = StatusValue.COMM_FAILED;
                    }
                }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - executeLockCommand", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [executeLockCommand : UDPFormatter] " + ex.Message);
            }
        }

        /// <summary>
        /// Remove from released bar collections if IR fail
        /// </summary>
        /// <param name="pBar"></param>
        public static void suspendBar(Bar pBar)
        {
            if (Device.myReleasedBar.Count > 0)
            {
                if (Device.myReleasedBar.Contains(pBar))
                    Device.myReleasedBar.Remove(pBar);
            }
        }

        /// <summary>
        /// Suspend Bars From UI
        /// update the stagestate to suspened for selected bars and also inserts data to events table
        /// update 
        /// </summary>
        /// <param name="pBars"></param>
        public static void suspendBars(List<CommandStatus> pBars, int userID)
        {
            try
            {
                List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(pBars);
                EventOps eventops = new(_appDflts);
                Comretvalues cmrt = new();
                //barList = Bar.queryByBarStatusIds(pBars);
                Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
                int i = 0;
                foreach (CommandStatus status in pBars)
                {
                    pBars[i++].setStatus(StatusValue.INITIAL);
                    status.setStatus(StatusValue.INITIAL);
                    barmap[status.getBarId()] = status;
                    Device.barsToReflectCmdSts[status.getBarId()] = new BarCommandInProcess_SS
                    {
                        BCS_BarID = Convert.ToInt32(status.getBarId()),
                        BCS_RoomId = status.getRoom(),
                        BCS_CmdStsVal = status
                    };
                    //barList.Add(LogicalBar.queryByBarId(status.barId));
                }
                if (barList.Count > 0 && !barList.First().ErrorDesc.Contains("-1"))
                {
                    foreach (Bar currentBar in barList)
                    {
                        Task.Factory.StartNew(() =>
                        {
                            AttachCommandStatsForBar(currentBar);
                            LogicalBar.suspend(currentBar);
                            suspendBar(currentBar);
                            barmap[currentBar.Bar_barId].status = StatusValue.SUCCESSFUL;
                            BarCommandInProcess_SS cmdSts = Device.barsToReflectCmdSts[currentBar.Bar_barId];
                            cmdSts.BCS_CmdStsVal.setStatus(barmap[currentBar.Bar_barId].status);
                            Device.barsToReflectCmdSts[currentBar.Bar_barId] = cmdSts;

                            //ADH-- 04/25/2024 Inserts Data to Events table for suspended bar
                            Events evnt = new();
                            evnt.Event_UserID = userID;
                            evnt.Event_RoomID = currentBar.Bar_parentRoom.RoomId;
                            evnt.Event_RoomNumber = currentBar.Bar_parentRoom.RoomNumber;
                            evnt.Event_UserName = String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName;
                            evnt.Event_Type = "Suspended Bar";
                            evnt.Event_DoorCode = "NONE";
                            evnt.Event_SafeCode = "NONE";
                            evnt.Event_CreateTime = DateTime.Now;
                            evnt.Event_Desc = "Bar ID: " + currentBar.Bar_barId + " is suspended, reported by " + (String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName);

                            cmrt = eventops.Events_Save(evnt);

                            //Thread.Yield();
                        }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
                    }
                }
                else
                {
                    foreach (CommandStatus status in pBars)
                    {
                        Device.barsToReflectCmdSts[status.getBarId()].BCS_CmdStsVal.setStatus(StatusValue.OTHER_ERROR);
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - suspendBars", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [suspendBars : UDPFormatter] " + ex.Message);
            }
            // return pBars;
        }

        /// <summary>
        /// Release the selected bar from UI and also inserts data to events table
        /// </summary>
        /// <param name="pBars"></param>
        /// <returns></returns>
        public static void releaseBars(List<CommandStatus> pBars, int userID)
        {
            EventOps eventops = new(_appDflts);
            UserOps userops = new(_appDflts);
            Comretvalues cmrt = new();
            try
            {
                List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(pBars);
                // barList = LogicalBar.queryByBarStatusIds(pBars);
                Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
                int i = 0;
                foreach (CommandStatus status in pBars)
                {
                    pBars[i++].setStatus(StatusValue.INITIAL);
                    status.setStatus(StatusValue.INITIAL);
                    barmap[status.getBarId()] = status;
                    Device.barsToReflectCmdSts[status.getBarId()] = new BarCommandInProcess_SS
                    {
                        BCS_BarID = Convert.ToInt32(status.getBarId()),
                        BCS_RoomId = status.getRoom(),
                        BCS_CmdStsVal = status
                    };
                    //barList.Add(LogicalBar.queryByBarId(status.barId));
                }
                if (barList.Count > 0 && !barList.First().ErrorDesc.Contains("-1"))
                {
                    foreach (Bar currentBar in barList)
                    {
                        Task.Factory.StartNew(() =>
                        {
                            AttachCommandStatsForBar(currentBar);
                            LogicalBar.release(currentBar);
                            //string lockPolicy = CommQueueManager.getMyGlobalOpts().getHotelLockPolicy();
                            //int occupancy = 0;
                            //occupancy = currentBar.Bar_parentRoom.RoomSts;
                            //if (occupancy && lockPolicy.Equals("SMARTCUBE_UNLOCK_ON_CHECKIN"))
                            //{ //Room: Occupied + Unlock on Checkin
                            //    LogicalBar.securityUnlock("SYSTEM", currentBar.Bar_barId);
                            //}
                            //else if (!occupancy && lockPolicy.Equals("SMARTCUBE_UNLOCK_ON_CHECKIN"))
                            //{ //Room: Vacant + Lock on Checkin
                            //    currentBar.securityLock("SYSTEM");
                            //}
                            //else if (occupancy && lockPolicy.Equals("SMARTCUBE_SECURITY_LOCK_ON_CHECKIN"))
                            //{ //Room: Occupied + Lock on Checkin
                            //    currentBar.securityLock("SYSTEM");
                            //}
                            //else if (!occupancy && lockPolicy.Equals("SMARTCUBE_SECURITY_LOCK_ON_CHECKIN"))
                            //{ //Room: Vaccant + Lock on Checkin
                            //    currentBar.securityLock("SYSTEM");
                            //}
                            //else
                            //{ // MCS_NOLOCK - no locking or
                            //  //TODO must determine behaviour in the future.
                            //}
                            barmap[currentBar.Bar_barId].status = StatusValue.SUCCESSFUL;
                            BarCommandInProcess_SS cmdSts = Device.barsToReflectCmdSts[currentBar.Bar_barId];
                            cmdSts.BCS_CmdStsVal.setStatus(barmap[currentBar.Bar_barId].status);
                            Device.barsToReflectCmdSts[currentBar.Bar_barId] = cmdSts;
                            //OcclusionCheckData.deleteRow(currentBar.getBarId()); //delete off all the OCD related rows of the bar

                            //ADH - 04/25/2024Inserts Data to Events table for released bar
                            Events evnt = new();
                            evnt.Event_UserID = userID;
                            evnt.Event_RoomID = currentBar.Bar_parentRoom.RoomId;
                            evnt.Event_RoomNumber = currentBar.Bar_parentRoom.RoomNumber;
                            evnt.Event_UserName = String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName; // user.User_FirstName;
                            evnt.Event_Type = "Released Bar";
                            evnt.Event_DoorCode = "NONE";
                            evnt.Event_SafeCode = "NONE";
                            evnt.Event_CreateTime = DateTime.Now;
                            evnt.Event_Desc = "Bar ID: " + currentBar.Bar_barId + " is released, reported by " + (String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName);
                            cmrt = eventops.Events_Save(evnt);

                            //Thread.Yield();
                        }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
                    }
                }
                else
                {
                    foreach (CommandStatus status in pBars)
                    {
                        Device.barsToReflectCmdSts[status.getBarId()].BCS_CmdStsVal.setStatus(StatusValue.OTHER_ERROR);
                    }
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - releaseBars", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [releaseBars : UDPFormatter] " + ex.Message);
            }

            //return pBars;
        }

        /// <summary>
        /// send getbattime (commtest) command to sender queue for selected bars
        /// </summary>
        /// <param name="pBars"></param>
        /// <returns></returns>
        public static void getBarTimeBars(List<CommandStatus> pBars)
        {
            try
            {
                List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(pBars);
                Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
                int i = 0;
                foreach (CommandStatus status in pBars)
                {
                    pBars[i++].setStatus(StatusValue.INITIAL);
                    status.setStatus(StatusValue.INITIAL);
                    barmap[status.getBarId()] = status;
                    Device.barsToReflectCmdSts[status.getBarId()] = new BarCommandInProcess_SS
                    {
                        BCS_BarID = Convert.ToInt32(status.getBarId()),
                        BCS_RoomId = status.getRoom(),
                        BCS_CmdStsVal = status
                    };
                }
                if (barList.Count > 0 && !barList.First().ErrorDesc.Contains("-1"))
                {
                    foreach (Bar currentBar in barList)
                    {
                        Task.Factory.StartNew(() =>
                        {
                            AttachCommandStatsForBar(currentBar);
                            if (!String.IsNullOrEmpty(currentBar.Bar_ipAddress))
                            {
                                IPEndPoint ipAddress = new IPEndPoint(IPAddress.Parse(currentBar.Bar_ipAddress), 0);
                                GetBarTimeWebMesg timeMesg = new GetBarTimeWebMesg(currentBar.Bar_barId,
                            ipAddress, 0);
                                timeMesg.commandStatus = (barmap[currentBar.Bar_barId]);
                                CommQueueManager.getMyBarCommQueue().webPut(timeMesg);
                                barmap[currentBar.Bar_barId].status = StatusValue.GENERATED_MESSAGE;
                            }
                            else
                            {
                                barmap[currentBar.Bar_barId].status = StatusValue.COMM_FAILED;
                                Constants.CmdLogger.Debug(": Could not get bar time from room " + currentBar.Bar_barId);
                            }

                            //Thread.Yield();
                        }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
                    }
                }
                else
                {
                    foreach (CommandStatus status in pBars)
                    {
                        Device.barsToReflectCmdSts[status.getBarId()].BCS_CmdStsVal.setStatus(StatusValue.OTHER_ERROR);
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarTimeBars", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [getBarTimeBars : UDPFormatter] " + ex.Message);
            }

            // return pBars;
        }

        /// <summary>
        /// send coldreset (reset_bar) command to sender queue for selected bars
        /// </summary>
        /// <param name="pBars"></param>
        /// <returns></returns>
        public static void coldResetBars(List<CommandStatus> pBars, int userID)
        {
            try
            {
                List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(pBars);
                Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
                int i = 0;
                EventOps eventops = new(_appDflts);
                UserOps userops = new(_appDflts);
                Comretvalues cmrt = new();
                foreach (CommandStatus status in pBars)
                {
                    pBars[i++].setStatus(StatusValue.INITIAL);
                    status.setStatus(StatusValue.INITIAL);
                    barmap[status.getBarId()] = status;
                    Device.barsToReflectCmdSts[status.getBarId()] = new BarCommandInProcess_SS
                    {
                        BCS_BarID = Convert.ToInt32(status.getBarId()),
                        BCS_RoomId = status.getRoom(),
                        BCS_CmdStsVal = status
                    };
                }
                if (barList.Count > 0 && !barList.First().ErrorDesc.Contains("-1"))
                {
                    foreach (Bar currentBar in barList)
                    {
                        Task.Factory.StartNew(() =>
                        {
                            AttachCommandStatsForBar(currentBar);
                            if (!String.IsNullOrEmpty(currentBar.Bar_ipAddress))
                            {
                                Device.refilProcessIndicator[currentBar.Bar_barId] = false; //refill starts
                                IPEndPoint ipAddress = new IPEndPoint(IPAddress.Parse(currentBar.Bar_ipAddress), 0);
                                ColdResetWebMesg resetMesg = new ColdResetWebMesg(currentBar.Bar_barId,
                        ipAddress);
                                resetMesg.CommandStatus = (barmap[currentBar.Bar_barId]);
                                barmap[currentBar.Bar_barId].status = StatusValue.GENERATED_MESSAGE;
                                barmap[currentBar.Bar_barId].isCompoundMessage = false;
                                CommQueueManager.getMyBarCommQueue().webPut(resetMesg);

                                //ADH - 04/25/2024 Inserts Data to Events table for cold reset bar
                                Events evnt = new();
                                evnt.Event_UserID = userID;
                                evnt.Event_RoomID = currentBar.Bar_parentRoom.RoomId;
                                evnt.Event_RoomNumber = currentBar.Bar_parentRoom.RoomNumber;
                                evnt.Event_UserName = String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName;
                                evnt.Event_Type = "Reset";
                                evnt.Event_DoorCode = "NONE";
                                evnt.Event_SafeCode = "NONE";
                                evnt.Event_CreateTime = DateTime.Now;
                                evnt.Event_Desc = "Bar ID: " + currentBar.Bar_barId + " is reset, reported by " + (String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName);
                                cmrt = eventops.Events_Save(evnt);

                                //SMR - 11/06/2023 - Update the Bar_resetState to PROCESSING_RESET once ColdReset is fired from UI 
                                //currentBar.Bar_resetState = ResetProcessingState.PROCESSING_RESET;
                                //LogicalBar.update(currentBar, "[LogicalBar : coldResetBars]");
                            }
                            //Thread.Yield();
                        }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
                    }
                }
                else
                {
                    foreach (CommandStatus status in pBars)
                    {
                        Device.barsToReflectCmdSts[status.getBarId()].BCS_CmdStsVal.setStatus(StatusValue.OTHER_ERROR);
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - coldResetBars", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [coldResetBars : UDPFormatter] " + ex.Message);
            }

            // return pBars;
        }

        /// <summary>
        /// Send PollBar commands (GetEventsWebMesg, getstatus and followed by getfixedparams) commands to queue for selected bars
        /// same flow what happens once getpluginaddress reply is received -- here only commands generated for IRshelf plugins
        /// </summary>
        /// <param name="pBars"></param>
        /// <returns></returns>
        public static void pollBars_old(List<CommandStatus> pBars)
        {
            BarMdlLogcalPlugin lPluginMdlObj = new();
            int gip, addrs = 0;
            List<PluginStatus> statusList = new List<PluginStatus>();
            List<PluginStatus> EmptyStatusList = new List<PluginStatus>();
            List<List<PluginStatus>> gipStatuses = new List<List<PluginStatus>>();
            List<List<PluginStatus>> FinalgipStatuses = new List<List<PluginStatus>>();
            Device.barsToQueryPluginMap = new System.Collections.Concurrent.ConcurrentDictionary<string, List<List<PluginStatus>>>();
            Device.barsInProcessQueryPluginStatus = new System.Collections.Concurrent.ConcurrentDictionary<string, DateTime>();
            BarCommandOps brcmndops = new(Helper.getConfig());
            GetPluginStatusWebMesg newStatusMesg = new();
            try
            {
                List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(pBars);
                Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
                int i = 0;
                //foreach (CommandStatus status in pBars)
                //{
                //    pBars[i++].setStatus(StatusValue.INITIAL);
                //    status.setStatus(StatusValue.INITIAL);
                //    barmap[status.getBarId()] = status;
                //    Device.barsToReflectCmdSts[status.getBarId()] = new BarCommandInProcess_SS
                //    {
                //        BCS_BarID = Convert.ToInt32(status.getBarId()),
                //        BCS_RoomId = status.getRoom(),
                //        BCS_CmdStsVal = status
                //    };
                //}
                if (barList.Count > 0 && !barList.First().ErrorDesc.Contains("-1"))
                {
                    foreach (Bar currentBar in barList)
                    {
                        Thread.Sleep(1000);
                        AttachCommandStatsForBar(currentBar);
                        Task.Factory.StartNew(() =>
                        {
                            //lock (currentBar)
                            //{
                            gipStatuses = new();
                            FinalgipStatuses = new();


                            if (!String.IsNullOrEmpty(currentBar.Bar_ipAddress))
                            {
                                IPEndPoint ipAddress = new IPEndPoint(IPAddress.Parse(currentBar.Bar_ipAddress), 0);
                                int firstEvent = currentBar.Bar_myLastProcessedEventId;
                                int ackEventId = 0;
                                GetEventsWebMesg getEventsMsg = new GetEventsWebMesg(currentBar.Bar_barId, ipAddress,
                                    firstEvent, ackEventId, false, false, 0, 0, 0, 0, null);
                                Constants.CmdLogger.Debug(": Created getEventsMsg for Bar " + currentBar.Bar_barId + " Msg: " + getEventsMsg.ToString());
                                CommandStatus status = new CommandStatus();
                                status.room = currentBar.Bar_parentRoom.RoomNumber;
                                status.status = StatusValue.INITIAL;
                                Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.INITIAL);
                                getEventsMsg.commandStatus = (status);
                                CommQueueManager.getMyBarCommQueue().webPut(getEventsMsg); //send off the GET_EVENTS message for the bar

                                List<BarModelLogicalPlugin> lPlugin = lPluginMdlObj.GetIrShlfPluginInfo(currentBar.Bar_barId);
                                List<BarModelLogicalPlugin> lPlugin1 = lPlugin.GroupBy(g => g.BarLogPlgn_GipN).Select(s => s.First()).ToList();

                                int oldGip = 0;
                                int count = 0;
                                foreach (BarModelLogicalPlugin lgcl in lPlugin1)
                                {
                                    gip = lgcl.BarLogPlgn_GipN;
                                    addrs = lgcl.BarLogPlgn_GipAddr;

                                    int gipCount = lPlugin.Where(g => g.BarLogPlgn_GipN == gip).Count();

                                    if (gipCount > 0)
                                    {
                                        gipStatuses = new();
                                        if (!Device.barsToQueryPluginMap.ContainsKey(currentBar.Bar_barId))
                                        {
                                            for (int index = 0; index < gipCount; index++)
                                            {
                                                statusList = new List<PluginStatus>();
                                                for (int statusIndex = 0; statusIndex < gipCount; statusIndex++)
                                                {
                                                    statusList.Add(new PluginStatus(statusIndex, false));
                                                }
                                                gipStatuses.Add(statusList);
                                            }
                                            Device.barsToQueryPluginMap[currentBar.Bar_barId] = gipStatuses;
                                            Device.barsInProcessQueryPluginStatus[currentBar.Bar_barId] = DateTime.Now;
                                        }
                                        else
                                        {
                                            for (int index = 0; index < gipCount; index++)
                                            {
                                                statusList = new List<PluginStatus>();
                                                for (int statusIndex = 0; statusIndex < gipCount; statusIndex++)
                                                {

                                                    statusList.Add(new PluginStatus(statusIndex, false));
                                                }
                                                gipStatuses.Add(statusList);
                                            }
                                            Device.barsToQueryPluginMap[currentBar.Bar_barId].AddRange(gipStatuses);
                                            Device.barsInProcessQueryPluginStatus[currentBar.Bar_barId] = DateTime.Now;
                                        }

                                        int totalGips = gipStatuses.Count;
                                        int addressesOnThisGip = 0;

                                        for (int gipNumber = 1; gipNumber <= totalGips; gipNumber++)
                                        {
                                            addressesOnThisGip = gipStatuses[gipNumber - 1].Count;

                                            int gipAddress = 0;

                                            for (int currentgipAddress = 1; currentgipAddress <= addressesOnThisGip; currentgipAddress++)
                                            {
                                                newStatusMesg = new GetPluginStatusWebMesg(currentBar.Bar_barId, new IPEndPoint(IPAddress.Parse(currentBar.Bar_ipAddress), 0), gipNumber, currentgipAddress, null);
                                                //console.WriteLine("GetStatus");
                                                SmallCmd<SmallReply> smCmd = new SendToPhysicalCmd(Convert.ToInt32(currentBar.Bar_barId), gipNumber, currentgipAddress, new GetStatusCmd());
                                                IPCommCmd ipCmd = new IPCommCmd(Convert.ToInt32(currentBar.Bar_barId).ToString(), smCmd);

                                                newStatusMesg.commandStatus = new CommandStatus { status = StatusValue.PLUGINS_INITIALIZING };
                                                CommQueueManager.getMyBarCommQueue().webPut(newStatusMesg);

                                                Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.PLUGINS_INITIALIZING);

                                                Constants.CmdLogger.Debug(": [UDPFormatter : PollBar] Adding GetPluginStatusMsg to outbound queue for barId = " + currentBar.Bar_barId + " GIP = " + gipNumber + " and Address = " + currentgipAddress);

                                                //  Need to slow down the rate at which status message are sent to the bar (esp for multiThreded solution) on per bar basis
                                                //Thread.Sleep(CommQueueManager.getMyGlobalOpts().getGetPluginAddressesSleep());
                                            }
                                            //    if (count == 0)
                                            //    {
                                            //        statusList = new();
                                            //        for (int statusIndex = 0; statusIndex < gipCount; statusIndex++)
                                            //        {
                                            //            statusList.Add(new PluginStatus(statusIndex, false));
                                            //        }
                                            //        gipStatuses.Add(statusList);
                                            //        oldGip = gip;

                                            //    }
                                            //    else
                                            //    {
                                            //        if (oldGip != gip)
                                            //        {
                                            //            statusList = new();
                                            //            for (int statusIndex = 0; statusIndex < gipCount; statusIndex++)
                                            //            {
                                            //                statusList.Add(new PluginStatus(statusIndex, false));
                                            //            }
                                            //            oldGip = gip;
                                            //            gipStatuses.Add(statusList);
                                            //        }
                                            //    }
                                            //}
                                            //count++;

                                            //        GetPluginStatusWebMesg newStatusMesg = null;
                                            //Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.PLUGINS_INITIALIZING);
                                            //newStatusMesg = new GetPluginStatusWebMesg(currentBar.Bar_barId, ipAddress, gip, addrs, null);
                                            //CommQueueManager.getMyBarCommQueue().webPut(newStatusMesg);
                                        }

                                        //if (!Device.barsToQueryPluginMap.ContainsKey(currentBar.Bar_barId))
                                        //{
                                        //    //Adding this empty object to avoid index out of bound error during process ing the replies at Device.updateAndCheckPluginStatus
                                        //    FinalgipStatuses.Add(EmptyStatusList);
                                        //    FinalgipStatuses.AddRange(gipStatuses);
                                        //    Device.barsToQueryPluginMap[currentBar.Bar_barId] = FinalgipStatuses;
                                        //    Device.barsInProcessQueryPluginStatus[currentBar.Bar_barId] = DateTime.Now;
                                        //}
                                        //else
                                        //{
                                        //    Device.barsToQueryPluginMap[currentBar.Bar_barId].Add(statusList);
                                        //    Device.barsInProcessQueryPluginStatus[currentBar.Bar_barId] = DateTime.Now;
                                        //}
                                    }
                                }
                            }
                            else
                            {
                                foreach (CommandStatus status in pBars)
                                {
                                    Device.barsToReflectCmdSts[status.getBarId()].BCS_CmdStsVal.setStatus(StatusValue.OTHER_ERROR);
                                }
                            }
                            //}

                            //Thread.Yield();
                        }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
                    }

                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - pollBars", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [pollBars : UDPFormatter] " + ex.Message);
            }

            // return pBars;
        }

        /// <summary>
        /// Send PollBar commands (GetEventsWebMesg, getstatus and followed by getfixedparams) commands to queue for selected bars
        /// same flow what happens once getpluginaddress reply is received -- here only commands generated for IRshelf plugins
        /// </summary>
        /// <param name="pBars"></param>
        /// <returns></returns>
        public static void pollBars(List<CommandStatus> pBars)
        {
            BarMdlLogcalPlugin lPluginMdlObj = new();
            int gip, addrs = 0;
            List<PluginStatus> statusList = new List<PluginStatus>();
            List<PluginStatus> EmptyStatusList = new List<PluginStatus>();
            List<List<PluginStatus>> gipStatuses = new List<List<PluginStatus>>();
            List<List<PluginStatus>> FinalgipStatuses = new List<List<PluginStatus>>();
            Device.barsToQueryPluginMap = new System.Collections.Concurrent.ConcurrentDictionary<string, List<List<PluginStatus>>>();
            Device.barsInProcessQueryPluginStatus = new System.Collections.Concurrent.ConcurrentDictionary<string, DateTime>();
            BarCommandOps brcmndops = new(Helper.getConfig());
            GetPluginStatusWebMesg newStatusMesg = new();
            try
            {
                List<Bar> barList = barOps.GetListOfBarUsingCommandStatus(pBars);
                Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
                int i = 0;
                //foreach (CommandStatus status in pBars)
                //{
                //    pBars[i++].setStatus(StatusValue.INITIAL);
                //    status.setStatus(StatusValue.INITIAL);
                //    barmap[status.getBarId()] = status;
                //    Device.barsToReflectCmdSts[status.getBarId()] = new BarCommandInProcess_SS
                //    {
                //        BCS_BarID = Convert.ToInt32(status.getBarId()),
                //        BCS_RoomId = status.getRoom(),
                //        BCS_CmdStsVal = status
                //    };
                //}
                if (barList.Count > 0 && !barList.First().ErrorDesc.Contains("-1"))
                {
                    foreach (Bar currentBar in barList)
                    {
                        Thread.Sleep(1000);
                        AttachCommandStatsForBar(currentBar);
                        Task.Factory.StartNew(() =>
                        {
                            //lock (currentBar)
                            //{
                            gipStatuses = new();
                            FinalgipStatuses = new();


                            if (!String.IsNullOrEmpty(currentBar.Bar_ipAddress))
                            {
                                IPEndPoint ipAddress = new IPEndPoint(IPAddress.Parse(currentBar.Bar_ipAddress), 0);
                                int firstEvent = currentBar.Bar_myLastProcessedEventId;
                                int ackEventId = 0;
                                GetEventsWebMesg getEventsMsg = new GetEventsWebMesg(currentBar.Bar_barId, ipAddress,
                                    firstEvent, ackEventId, false, false, 0, 0, 0, 0, null);
                                Constants.CmdLogger.Debug(": Created getEventsMsg for Bar " + currentBar.Bar_barId + " Msg: " + getEventsMsg.ToString());
                                CommandStatus status = new CommandStatus();
                                status.room = currentBar.Bar_parentRoom.RoomNumber;
                                status.status = StatusValue.INITIAL;
                                Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.INITIAL);
                                getEventsMsg.commandStatus = (status);
                                CommQueueManager.getMyBarCommQueue().webPut(getEventsMsg); //send off the GET_EVENTS message for the bar

                                List<BarModelLogicalPlugin> lPlugin = lPluginMdlObj.GetIrShlfPluginInfo(currentBar.Bar_barId);
                                List<BarModelLogicalPlugin> lPlugin1 = lPlugin.GroupBy(g => g.BarLogPlgn_GipN).Select(s => s.First()).ToList();

                                int oldGip = 0;

                                if (lPlugin1.Count > 0)
                                {
                                    Device.barsToQueryPluginMap[currentBar.Bar_barId] = new List<List<PluginStatus>>()
                                    {
                                        //Empty
                                        new List<PluginStatus>(){ }
                                    };
                                    foreach (BarModelLogicalPlugin bml in lPlugin1)
                                    {
                                        int mainGip = bml.BarLogPlgn_GipN;
                                        List<BarModelLogicalPlugin> lstAddrs = lPlugin.Where(l => l.BarLogPlgn_GipN == mainGip).ToList();

                                        if (lstAddrs.Count > 0)
                                        {
                                            statusList = new List<PluginStatus>();
                                            int count = 0;
                                            foreach (BarModelLogicalPlugin plgnAddrs in lstAddrs)
                                            {
                                                gip = bml.BarLogPlgn_GipN;
                                                addrs = plgnAddrs.BarLogPlgn_GipAddr;

                                                statusList.Add(new PluginStatus(count++, false));


                                                newStatusMesg = new GetPluginStatusWebMesg(currentBar.Bar_barId, new IPEndPoint(IPAddress.Parse(currentBar.Bar_ipAddress), 0), gip, addrs, null);
                                                //console.WriteLine("GetStatus");
                                                SmallCmd<SmallReply> smCmd = new SendToPhysicalCmd(Convert.ToInt32(currentBar.Bar_barId), gip, addrs, new GetStatusCmd());
                                                IPCommCmd ipCmd = new IPCommCmd(Convert.ToInt32(currentBar.Bar_barId).ToString(), smCmd);

                                                newStatusMesg.commandStatus = new CommandStatus { status = StatusValue.PLUGINS_INITIALIZING };
                                                CommQueueManager.getMyBarCommQueue().webPut(newStatusMesg);

                                                Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.PLUGINS_INITIALIZING);

                                                Constants.CmdLogger.Debug(": [UDPFormatter : PollBar] Adding GetPluginStatusMsg to outbound queue for barId = " + currentBar.Bar_barId + " GIP = " + gip + " and Address = " + addrs);
                                            }
                                            Device.barsToQueryPluginMap[currentBar.Bar_barId].Add(statusList);

                                        }

                                    }
                                }
                                //Device.barsToQueryPluginMap[currentBar.Bar_barId] = new List<List<PluginStatus>>()
                                //    {
                                //        //Empty
                                //            new List<PluginStatus>()
                                //            {
                                //            },
                                //        //Cold Cube
                                //        new List<PluginStatus>()
                                //        {
                                //             new PluginStatus(0, false),
                                //             new PluginStatus(1, false)
                                //        },
                                //        //Door
                                //        new List<PluginStatus>()
                                //        {
                                //             new PluginStatus(0, false),
                                //             new PluginStatus(1, false)
                                //        },
                                //        //Ambient
                                //        new List<PluginStatus>()
                                //        {
                                //             new PluginStatus(0, false)
                                //        },
                                //        //Water Sensor
                                //        new List<PluginStatus>()
                                //        {
                                //             new PluginStatus(0, false),
                                //             new PluginStatus(1, false)
                                //        },
                                //    };
                                //foreach (BarModelLogicalPlugin lgcl in lPlugin)
                                //{
                                //    gip = lgcl.BarLogPlgn_GipN;
                                //    addrs = lgcl.BarLogPlgn_GipAddr;


                                //    newStatusMesg = new GetPluginStatusWebMesg(currentBar.Bar_barId, new IPEndPoint(IPAddress.Parse(currentBar.Bar_ipAddress), 0), gip, addrs, null);
                                //    //console.WriteLine("GetStatus");
                                //    SmallCmd<SmallReply> smCmd = new SendToPhysicalCmd(Convert.ToInt32(currentBar.Bar_barId), gip, addrs, new GetStatusCmd());
                                //    IPCommCmd ipCmd = new IPCommCmd(Convert.ToInt32(currentBar.Bar_barId).ToString(), smCmd);

                                //    newStatusMesg.commandStatus = new CommandStatus { status = StatusValue.PLUGINS_INITIALIZING };
                                //    CommQueueManager.getMyBarCommQueue().webPut(newStatusMesg);

                                //    Device.barsToReflectCmdSts[currentBar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.PLUGINS_INITIALIZING);

                                //    Constants.CmdLogger.Debug(": [UDPFormatter : PollBar] Adding GetPluginStatusMsg to outbound queue for barId = " + currentBar.Bar_barId + " GIP = " + gip + " and Address = " + addrs);
                                //}
                            }
                            else
                            {
                                foreach (CommandStatus status in pBars)
                                {
                                    Device.barsToReflectCmdSts[status.getBarId()].BCS_CmdStsVal.setStatus(StatusValue.OTHER_ERROR);
                                }
                            }
                            //}

                            //Thread.Yield();
                        }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
                    }

                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - pollBars", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [pollBars : UDPFormatter] " + ex.Message);
            }

            // return pBars;
        }


        ///<summary>
        ///during UI Security lock/unlock this is being used
        ///during lock - if any location state has inspectmode on -- then dont send unlock command -- show error as INSPECT_MODE_BAR_NOT_LOCKED
        ///@param barList  A list of bars(rooms ) to security lock.
        ///@param cmdStatusList The array of commands and their status, reported to the UI.
        ///@param lockSwitch determines whether to lock or unlock the bar
        ///@result cmdStatusList The result of execution of commands, or set to successful.
        /// KRTK - 12/26/2023 - MS-43 - Added event generation on successfully locking and unlocking bar
        /// </summary>
        private static void logicalBarSecurityLock(List<Bar> barList, List<CommandStatus> cmdStatusList, LockValue lockSwitch, string requestingUser, string CmdSrc, int userID)
        {
            EventOps evntOp = new(Helper.getConfig());
            UserOps usrOps = new(Helper.getConfig());
            BarOps aBarOps = new(Helper.getConfig());
            int indexBarToCmd = 0;
            Room_new theRoom = null;
            bool barInInspectMode = false;
            List<CommandStatus> result = cmdStatusList;
            Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
            try
            {
                foreach (Bar bar in barList)
                {
                    Task.Factory.StartNew(() =>
                    {
                        AttachCommandStatsForBar(bar);
                        indexBarToCmd = barList.IndexOf(bar);
                        theRoom = bar.Bar_parentRoom;

                        if (CmdSrc == Constants.BulkRoomEdit)
                        {
                            List<Bar> barlist = new List<Bar> { bar };
                            try
                            {
                                if (lockSwitch == LockValue.UNLOCK)
                                {
                                    //  UN-lockBars                   UNLOCK
                                    executeUnlockbars(bar, null);
                                    bar.Bar_myLockStatus = BarLockSts.UNLOCKED;
                                    cmdStatusList[indexBarToCmd].setStatus(StatusValue.SUCCESSFUL);
                                    Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);
                                    //writeEvent(Constants.SECURITY_UNLOCKED, requestingUser, bar.getBarId());
                                    Events lockedEvent = new Events
                                    {
                                        Event_UserID = userID,
                                        Event_Type = "Unlock",
                                        Event_RoomID = Convert.ToInt32(bar.Bar_parentRoom.RoomId),
                                        Event_RoomNumber = bar.Bar_parentRoom.RoomNumber,
                                        Event_UserName = String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName,
                                        Event_DoorCode = "NONE",
                                        Event_SafeCode = "NONE",
                                        Event_Desc = "bar " + bar.Bar_barId + " is unlocked during Room Bulk Edit and lock status is unlocked ",
                                        Event_CreateTime = DateTime.Now
                                    };
                                    evntOp.Events_Save(lockedEvent);
                                }
                                else
                                {
                                    barInInspectMode = isBarInInspectMode(bar);
                                    // 	LockValue lockValue = new LockValue;
                                    if (lockSwitch == LockValue.LOCK && barInInspectMode == false)
                                    {
                                        // LOCK BAR
                                        executeLockCommand(bar, null);
                                        bar.Bar_myLockStatus = BarLockSts.LOCKED;
                                        cmdStatusList[indexBarToCmd].setStatus(StatusValue.SUCCESSFUL);
                                        Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);
                                        //writeEvent(Constants.SECURITY_LOCKED, requestingUser, bar.getBarId());
                                        Events lockedEvent = new Events
                                        {
                                            Event_UserID = userID,
                                            Event_Type = "Lock",
                                            Event_RoomID = Convert.ToInt32(bar.Bar_parentRoom.RoomId),
                                            Event_RoomNumber = bar.Bar_parentRoom.RoomNumber,
                                            Event_UserName = String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName,
                                            Event_DoorCode = "NONE",
                                            Event_SafeCode = "NONE",
                                            Event_Desc = "bar " + bar.Bar_barId + " is locked during Room Bulk Edit and lock status is locked ",
                                            Event_CreateTime = DateTime.Now
                                        };
                                        evntOp.Events_Save(lockedEvent);

                                    }
                                    else if (lockSwitch == LockValue.LOCK && barInInspectMode)
                                    {
                                        cmdStatusList[indexBarToCmd].setStatus(StatusValue.INSPECT_MODE_BAR_NOT_LOCKED);
                                        Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.INSPECT_MODE_BAR_NOT_LOCKED);
                                    }
                                }
                                //LogicalBar.update(bar, "[LogicalBar : logicalBarSecurityLock]");
                                aBarOps.UpdateBarLockSts(bar);
                            }
                            catch (Exception e)
                            {
                                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                                DataSet dstDB = new();
                                dstDB = ErrorPublish.ErrorPublish(e, "Internal Server Error - logicalBarSecurityLock", e.GetType().FullName);
                                Constants.CmdLogger.Error(": [logicalBarSecurityLock : UDPFormatter] " + e.Message);
                                cmdStatusList[indexBarToCmd].setStatus(StatusValue.COMM_FAILED);
                                Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.COMM_FAILED);
                            }
                        }
                        else
                        {
                            if (theRoom.RoomSts != 1) //vaccant
                            {
                                cmdStatusList[indexBarToCmd].setStatus(StatusValue.VACANT);
                                Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.VACANT);
                            }
                            else
                            { // the room is occupied
                                List<Bar> barlist = new List<Bar> { bar };
                                try
                                {
                                    if (lockSwitch == LockValue.UNLOCK)
                                    {
                                        //  UN-lockBars                   UNLOCK
                                        executeUnlockbars(bar, null);
                                        bar.Bar_myLockStatus = BarLockSts.SECURITY_UNLOCKED;
                                        cmdStatusList[indexBarToCmd].setStatus(StatusValue.SUCCESSFUL);
                                        Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);
                                        //writeEvent(Constants.SECURITY_UNLOCKED, requestingUser, bar.getBarId());
                                        Events lockedEvent = new Events
                                        {
                                            Event_UserID = userID,
                                            Event_Type = "Security Unlock",
                                            Event_RoomID = Convert.ToInt32(bar.Bar_parentRoom.RoomId),
                                            Event_RoomNumber = bar.Bar_parentRoom.RoomNumber,
                                            Event_UserName = String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName,
                                            Event_DoorCode = "NONE",
                                            Event_SafeCode = "NONE",
                                            // KRTK - 03/13/2024 - MS-305 - Changed event desc as per CR
                                            Event_Desc = "Bar " + bar.Bar_barId + " security unlock",
                                            Event_CreateTime = DateTime.Now
                                        };
                                        evntOp.Events_Save(lockedEvent);
                                    }
                                    else
                                    {
                                        barInInspectMode = isBarInInspectMode(bar);
                                        // 	LockValue lockValue = new LockValue;
                                        if (lockSwitch == LockValue.LOCK && barInInspectMode == false)
                                        {
                                            // LOCK BAR
                                            executeLockCommand(bar, null);
                                            bar.Bar_myLockStatus = BarLockSts.SECURITY_LOCKED;
                                            cmdStatusList[indexBarToCmd].setStatus(StatusValue.SUCCESSFUL);
                                            Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);
                                            //writeEvent(Constants.SECURITY_LOCKED, requestingUser, bar.getBarId());
                                            Events lockedEvent = new Events
                                            {
                                                Event_UserID = userID,
                                                Event_Type = "Security Lock",
                                                Event_RoomID = Convert.ToInt32(bar.Bar_parentRoom.RoomId),
                                                Event_RoomNumber = bar.Bar_parentRoom.RoomNumber,
                                                Event_UserName = String.IsNullOrEmpty(userName) ? GetUserNameFromID(userID) : userName,
                                                Event_DoorCode = "NONE",
                                                Event_SafeCode = "NONE",
                                                // KRTK - 03/13/2024 - MS-305 - Changed event desc as per CR
                                                Event_Desc = "Bar " + bar.Bar_barId + " security lock",
                                                Event_CreateTime = DateTime.Now
                                            };
                                            evntOp.Events_Save(lockedEvent);

                                        }
                                        else if (lockSwitch == LockValue.LOCK && barInInspectMode)
                                        {
                                            cmdStatusList[indexBarToCmd].setStatus(StatusValue.INSPECT_MODE_BAR_NOT_LOCKED);
                                            Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.INSPECT_MODE_BAR_NOT_LOCKED);
                                        }
                                    }
                                    //LogicalBar.update(bar, "[LogicalBar : logicalBarSecurityLock]");
                                    aBarOps.UpdateBarLockSts(bar);
                                }
                                catch (Exception e)
                                {
                                    S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                                    DataSet dstDB = new();
                                    dstDB = ErrorPublish.ErrorPublish(e, "Internal Server Error - logicalBarSecurityLock", e.GetType().FullName);
                                    Constants.CmdLogger.Error(": [logicalBarSecurityLock : UDPFormatter] " + e.Message);
                                    cmdStatusList[indexBarToCmd].setStatus(StatusValue.COMM_FAILED);
                                    Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.COMM_FAILED);
                                }
                            }
                        }
                        //Thread.Yield();
                    }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
                }

            }
            catch (Exception ioobe)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ioobe, "Internal Server Error - logicalBarSecurityLock", ioobe.GetType().FullName);
                Constants.CmdLogger.Error(": [logicalBarSecurityLock : UDPFormatter] " + ioobe.Message);
            }
            //return cmdStatusList;
        }

        /** Check to see if the bar has any sensors in the inspect state
         * @param bar to check
         * @result boolean The result of execution of commands, or set to successful.
         */
        private static bool isBarInInspectMode(Bar bar)
        {
            bool isInInspectMode = false;
            RmBarInvntryLocation RmBarInvLc = new();
            RoomBarInventoryLocation theLocation = new();
            List<RoomBarInventoryLocation> lstRmInvLct = RmBarInvLc.getAllRoomInventoryLocationByBarId(bar.Bar_barId);
            if (lstRmInvLct.Count > 0 && !lstRmInvLct.First().ErrorDesc.Contains("-1"))
            {
                foreach (RoomBarInventoryLocation currentInventoryLocation in lstRmInvLct)
                {
                    if (currentInventoryLocation.RmBrInvLc_InspctMde == 2)
                    {
                        isInInspectMode = true; //Inspect Command Functionality AC05: The bar should remain unlocked if a security lock command is sent to the room while it is in Inspect Mode
                        Constants.CmdLogger.Debug(": [isBarInInspectMode : UDPFormatter] Bar " + bar.Bar_barId + " currently has sensors that are in Inspect Mode.The Security Lock command will be ignored.");
                        break;
                    }
                }
            }

            return isInInspectMode;
        }

        /// <summary>
        /// Perform manual check in command for selected rooms
        /// KRTK - 12/28/2023 - MS-43 - Added user ID for event generation
        /// </summary>
        /// <param name="barList"></param>
        /// <param name="roomStatusList"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task manualCheckInAsync(List<Bar> barList, List<CommandStatus> roomStatusList)
        {
            Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
            Room_new theRoom = new();
            bool error = false;
            RoomPmsInfo pmsInfo = new();
            RoomsOps rmOps = new(Helper.getConfig());
            try
            {
                foreach (Bar bar in barList)
                {
                    await Task.Factory.StartNew(() =>
                    {
                        AttachCommandStatsForBar(bar);
                        theRoom = bar.Bar_parentRoom;
                        if (!theRoom.ErrorDesc.Contains("-1"))
                        {
                            pmsInfo = theRoom.PmsInfo;
                            //If request comes from PMS then Dont do the status check
                            if (String.IsNullOrEmpty(Device.currentBarCmdObj.BCS_CmdSrc) && Device.currentBarCmdObj.BCS_CmdSrc != "PMS")
                            {
                                if (theRoom.RoomSts == 1)//Occupied Room - Dont perform Lock/Unlock
                                {
                                    //error = true;
                                    //break;
                                }
                            }
                        }
                        if (error)
                        {
                            Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.ALREADY_OCCUPIED);
                        }
                        else
                        {
                            //Update the Room Status - Occupied 
                            //if already PMS info is present which is not occupied then insert new with Occupied status, check in and check out date
                            if (pmsInfo != null)
                            {
                                if (!pmsInfo.ErrorDesc.Contains("-1"))
                                {
                                    if (pmsInfo.RmPms_Sts != 1)
                                    {
                                        RoomPmsInfo pms = new RoomPmsInfo { RmPms_Sts = 1, RmPms_CheckIn = DateTime.Now, RmPms_CheckOut = DateTime.Now.AddHours(24) };
                                        theRoom.PmsInfo = pms;
                                    }
                                }
                                //if request comes from PMS Do not override the status update to DB as this has been handled at PMS listener level
                                if (!String.IsNullOrEmpty(Device.currentBarCmdObj.BCS_CmdSrc) && Device.currentBarCmdObj.BCS_CmdSrc != "PMS")
                                {
                                    theRoom.UserID = barList.First().UserID;
                                    //KRTK - 02/21/2024 - [MS-209] - To check-in regardless of the protocol
                                    theRoom.PmsInfo.RmPms_GuestProf = 2;
                                    rmOps.SaveRoomPmsInfo_new(theRoom);
                                    Alarm.checkGuestLocationInUseAtCheckin(theRoom, 1);
                                }
                            }
                            else
                            {
                                RoomPmsInfo pms = new RoomPmsInfo { RmPms_Sts = 1, RmPms_CheckIn = DateTime.Now, RmPms_CheckOut = DateTime.Now.AddHours(24) };
                                theRoom.PmsInfo = pms;
                                //if request comes from PMS Do not override the status update to DB as this has been handled at PMS listener level
                                if (!String.IsNullOrEmpty(Device.currentBarCmdObj.BCS_CmdSrc) && Device.currentBarCmdObj.BCS_CmdSrc != "PMS")
                                {
                                    theRoom.UserID = barList.First().UserID;
                                    rmOps.SaveRoomPmsInfo_new(theRoom);
                                    Alarm.checkGuestLocationInUseAtCheckin(theRoom, 1);
                                }

                            }

                            CommandStatus status = new CommandStatus();
                            status.room = bar.Bar_parentRoom.RoomNumber;
                            status.barId = bar.Bar_barId;
                            status.status = StatusValue.INITIAL;
                            securityUnlock("SYSTEM", status, bar, BarLockSts.UNLOCKED);
                        }
                    }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
                }
                error = false;
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - manualCheckIn", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [manualCheckIn : UDPFormatter] " + ex.Message);
            }
        }

        /// <summary>
        /// Perform manual check in command for selected rooms
        /// KRTK - 12/28/2023 - MS-43 - Added user ID for event generation
        /// </summary>
        /// <param name="barList"></param>
        /// <param name="roomStatusList"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task manualCheckOut(List<Bar> barList, List<CommandStatus> roomStatusList)
        {
            Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
            Room_new theRoom = new();
            bool error = false;
            RoomPmsInfo pmsInfo = new();
            RoomsOps rmOps = new(Helper.getConfig());
            try
            {
                foreach (Bar bar in barList)
                {
                    await Task.Factory.StartNew(() =>
                    {
                        AttachCommandStatsForBar(bar);
                        theRoom = bar.Bar_parentRoom;
                        if (!theRoom.ErrorDesc.Contains("-1"))
                        {
                            pmsInfo = theRoom.PmsInfo;
                            //If request comes from PMS then Dont do the status check
                            if (String.IsNullOrEmpty(Device.currentBarCmdObj.BCS_CmdSrc) && Device.currentBarCmdObj.BCS_CmdSrc != "PMS")
                            {
                                if (theRoom.RoomSts != 1) //Vacant Room - Dont perform Lock/Unlock
                                {
                                    error = true;
                                    //break;
                                }
                            }

                        }
                        if (error)
                        {
                            Device.barsToReflectCmdSts[bar.Bar_barId].BCS_CmdStsVal.setStatus(StatusValue.VACANT);
                        }
                        else
                        {
                            //Update the Room Status - Vacant
                            //For Occupied room, update the value as vacant and check out date as current time
                            if (pmsInfo != null)
                            {
                                if (!pmsInfo.ErrorDesc.Contains("-1"))
                                {
                                    if (pmsInfo.RmPms_Sts == 1)
                                    {
                                        theRoom.PmsInfo.RmPms_Sts = 0;
                                        theRoom.PmsInfo.RmPms_CheckOut = DateTime.Now;
                                    }
                                    //if request comes from PMS Do not override the status update to DB as this has been handled at PMS listener level
                                    if (!String.IsNullOrEmpty(Device.currentBarCmdObj.BCS_CmdSrc) && Device.currentBarCmdObj.BCS_CmdSrc != "PMS")
                                    {
                                        theRoom.UserID = barList.First().UserID;
                                        rmOps.SaveRoomPmsInfo_new(theRoom);
                                        Alarm.checkGuestLocationInUseAtCheckin(theRoom, 2);

                                    }
                                }
                            }
                            CommandStatus status = new CommandStatus();
                            status.room = bar.Bar_parentRoom.RoomNumber;
                            status.barId = bar.Bar_barId;
                            status.status = StatusValue.INITIAL;
                            securityLock("SYSTEM", status, bar, BarLockSts.LOCKED);
                        }
                    }, TaskCreationOptions.RunContinuationsAsynchronously).ConfigureAwait(false);
                }
                error = false;
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - manualCheckIn", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [manualCheckIn : UDPFormatter] " + ex.Message);
            }
        }


        /// <summary>
        /// SMR - 01/18/2024 - once barmodel data is saved, take IRshelf info for one barmodel
        /// pick all the bars attached with the respective model id and send SetIrShelfSensitivityWebMesg to all attached bars
        /// </summary>
        /// <param name="pLstIrShlf"></param>
        /// <param name="pBarmdlId"></param>
        public void SetSensitivityLevel(List<BarModelLogicalPluginIrShelf> pLstIrShlf, int pBarmdlId)
        {
            BarOps barOps = new(Helper.getConfig());
            List<Bar> LstBars = new List<Bar>();

            try
            {
                if (pBarmdlId != 0 && pLstIrShlf.Count > 0)
                {
                    LstBars = barOps.GetBardetailsAttachedtoBarMdl(pBarmdlId);
                    if (LstBars.Count > 0 && !String.IsNullOrEmpty(LstBars.First().Bar_barId))
                    {
                        //separate Even bar objects
                        List<Bar> listEvn = LstBars.Where(w => w.Barid % 2 == 0).ToList();
                        //separate Odd bar Objects
                        List<Bar> listOdd = LstBars.Where(w => w.Barid % 2 != 0).ToList();
                        if (listEvn.Count > 0)
                        {
                            Task.Factory.StartNew(async () =>
                            {
                                Constants.ConfigLogger.Debug("[SetSensitivityLevel : UDPFormatter] Even Barid are collected for " + pBarmdlId.ToString());
                                await TriggerSensitityLvl(pLstIrShlf, listEvn, "Even").ConfigureAwait(false);
                            }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                        }
                        //Task.Delay(2000).ConfigureAwait(continueOnCapturedContext: false);                       
                        if (listOdd.Count > 0)
                        {
                            Task.Factory.StartNew(async () =>
                            {
                                Constants.ConfigLogger.Debug("[SetSensitivityLevel : UDPFormatter] Odd Barid are collected for " + pBarmdlId.ToString());
                                await TriggerSensitityLvl(pLstIrShlf, listEvn, "Odd").ConfigureAwait(false);
                            }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                        }
                    }
                    else
                    {
                        Constants.ConfigLogger.Debug("[SetSensitivityLevel : UDPFormatter] No bars are attached to bar model id " + pBarmdlId.ToString());
                    }
                }
                else
                {
                    Constants.ConfigLogger.Error("[SetSensitivityLevel : UDPFormatter] Either BarModelId or IrShelf info is not correct");
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SetSensitivityLevel", ex.GetType().FullName);
                Constants.ConfigLogger.Error(": [SetSensitivityLevel : UDPFormatter] " + ex.Message);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pLstIrShlf"></param>
        /// <param name="LstBars"></param>
        /// <param name="EvnOddFlg"></param>
        /// <returns></returns>
        public async Task TriggerSensitityLvl(List<BarModelLogicalPluginIrShelf> pLstIrShlf, List<Bar> LstBars, string EvnOddFlg)
        {
            IPEndPoint barAddress = null;
            Constants.ConfigLogger.Debug("[TriggerSensitityLvl : UDPFormatter] Sensitivity level is set to trigger for " + EvnOddFlg + " collection");
            try
            {
                List<List<Bar>> equalPartitionLst = ListExtensions.ChunkBy(LstBars, 100);

                if (equalPartitionLst.Count > 0)
                {
                    Constants.ConfigLogger.Debug("[TriggerSensitityLvl : UDPFormatter] IRShelf list is divided in to sublist of 100 objects each to process in different threads.");
                    foreach (List<Bar> subBrLst in equalPartitionLst)
                    {
                        if (subBrLst.Count > 0)
                        {
                            await Task.Factory.StartNew(async () =>
                            {
                                foreach (Bar br in subBrLst)
                                {
                                    await Task.Factory.StartNew(async () =>
                                    {
                                        if (!String.IsNullOrEmpty(br.Bar_ipAddress))
                                        {
                                            //AttachCommandStatsForBar(br);
                                            barAddress = new IPEndPoint(IPAddress.Parse(br.Bar_ipAddress), 0);

                                            foreach (BarModelLogicalPluginIrShelf irShlf in pLstIrShlf)
                                            {
                                                int prctngIndx = irShlf.BarLogPlgnIR_Sensitivity.IndexOf('%');
                                                //Generates payload object
                                                Constants.ConfigLogger.Debug("[SetSensitivityLevel : UDPFormatter] Generates IrShelfSettableParams payload object for bar " + br.Bar_barId);
                                                pluginparams.IrShelfSettableParams newParams = new pluginparams.IrShelfSettableParams
                                                {
                                                    T0 = Convert.ToInt32(irShlf.BarLogPlgnIR_T0),
                                                    T1 = Convert.ToInt32(irShlf.BarLogPlgnIR_T1),
                                                    PgaPower1 = irShlf.BarLogPlgnIR_PgaPower1 == "Mid" ? (irShlf.BarLogPlgnIR_PgaPower1 == "High" ? 3 : 2) : 1,
                                                    PgaPower2 = irShlf.BarLogPlgnIR_PgaPower2 == "Mid" ? (irShlf.BarLogPlgnIR_PgaPower1 == "High" ? 3 : 2) : 1,
                                                    CmpPower = irShlf.BarLogPlgnIR_CmpPower == "Mid" ? (irShlf.BarLogPlgnIR_PgaPower1 == "High" ? 3 : 2) : 1,
                                                    Sensitivity = Helper.getBitConversion(irShlf.BarLogPlgnIR_Sensitivity.Remove(prctngIndx, prctngIndx + 1)),
                                                    Inactive = 0,
                                                    GainAmp1Low = Helper.checkValue(Convert.ToDecimal(irShlf.BarLogPlgnIR_GainAmp1Low)),
                                                    GainAmp1High = Helper.checkValue(Convert.ToDecimal(irShlf.BarLogPlgnIR_GainAmp1High)),
                                                    GainAmp2Low = Helper.checkValue(Convert.ToDecimal(irShlf.BarLogPlgnIR_GainAmp2Low)),
                                                    GainAmp2High = Helper.checkValue(Convert.ToDecimal(irShlf.BarLogPlgnIR_GainAmp2High)),
                                                    CmpThresholdLow = Helper.getThreshold(irShlf.BarLogPlgnIR_CmpThresholdLow),
                                                    CmpThresholdHigh = Helper.getThreshold(irShlf.BarLogPlgnIR_CmpThresholdHigh),
                                                    DebounceScans = Convert.ToInt32(irShlf.BarLogPlgnIR_DebounceScans),
                                                    VendTimeout = Convert.ToInt32(irShlf.BarLogPlgnIR_VendTime),
                                                    OccludeTime = Convert.ToInt32(irShlf.BarLogPlgnIR_OccludeTime),
                                                    InitialRefillRequired = irShlf.BarLogPlgnIR_InitialRefillRequired == "false" ? 0 : 1
                                                };
                                                Constants.ConfigLogger.Debug("[SetSensitivityLevel : UDPFormatter] Create SetIrShelfSensitivityWebMesg webMessage for bar " + br.Bar_barId);
                                                SetIrShelfSensitivityWebMesg paramsWebMesg = new SetIrShelfSensitivityWebMesg(br, irShlf.GipNumber, irShlf.GipAddress, barAddress, newParams);//Create webMessage

                                                Constants.ConfigLogger.Debug("[SetSensitivityLevel : UDPFormatter] Saved SetIrShelfSensitivityWebMesg webMessage in outgoing queue for bar " + br.Bar_barId);
                                                CommQueueManager.getMyBarCommQueue().webPut(paramsWebMesg);

                                                Constants.ConfigLogger.Info("[SetSensitivityLevel : UDPFormatter] Sending set parameters to bar " + br.Bar_barId + " for plugin " + "irShelfPlugin" + " gipNumber: " + irShlf.GipNumber + " gipAddress: " + irShlf.GipAddress);
                                            }
                                        }
                                        else
                                        {
                                            Constants.ConfigLogger.Debug("[SetSensitivityLevel : UDPFormatter] No IP Address attached to bar id " + br.Bar_barId);
                                        }
                                        //Thread.Yield();
                                    }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                                    await Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
                                }
                                //Thread.Yield();
                            }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                        }
                        else
                        {
                            Constants.ConfigLogger.Debug("[TriggerSensitityLvl : UDPFormatter] IRShelf Sublist list count is 0");
                        }
                        Task.Delay(Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["Delay"])).ConfigureAwait(continueOnCapturedContext: false);
                    }
                }
                else
                {
                    Constants.ConfigLogger.Debug("[TriggerSensitityLvl : UDPFormatter] IRShelf list is not able divide into 5 equal partitions");
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - TriggerSensitityLvl", ex.GetType().FullName);
                Constants.ConfigLogger.Error(": [TriggerSensitityLvl : UDPFormatter] " + ex.Message);
            }

        }

        /// <summary>
        /// SMR - 02/01/2024 - once baroption values are saved - 
        /// pick all the released bars and send SetLightLevelWebMesg, SetVendTimeoutWebMesg commands to those
        /// </summary>
        /// <param name="pBarOptObj"></param>
        public void SetBarOptionsValuesforAllBars(BarOptions pBarOptObj)
        {
            BarOps barOps = new(Helper.getConfig());
            List<BarIrShlfDoorPlugin> LstBars = new List<BarIrShlfDoorPlugin>();
            List<BarIrShlfDoorPlugin> LstBarWithDoorPlgns = new List<BarIrShlfDoorPlugin>();
            List<BarIrShlfDoorPlugin> LstBarWithIrShlfPlgns = new List<BarIrShlfDoorPlugin>();
            try
            {
                LstBars = barOps.GetBarIrShelfDoorPluginDetails();
                if (LstBars.Count == 0)
                {
                    Constants.ConfigLogger.Debug(": [SetBarOptionsValuesforAllBars : UDPFormatter] No bar data retreived for this operations, so skipping it");
                }
                else
                {
                    if (LstBars.First().Barid > 0)
                    {
                        //separate Even bar objects
                        List<BarIrShlfDoorPlugin> listEvn = LstBars.Where(w => w.Barid % 2 == 0).ToList();
                        if (listEvn.Count > 0)
                        {
                            Task.Factory.StartNew(() =>
                            {
                                Constants.ConfigLogger.Debug("[SetBarOptionsValuesforAllBars : UDPFormatter] Even Barids are collected for Door Plugin light level set");
                                //if lightleves are getter than 0 than send SetVendTimeoutWebMesg to all Door plugin of all bars
                                //if (pBarOptObj.IntrLghtLvl > 0 && pBarOptObj.ExtrLghtLvl > 0)
                                //{
                                LstBarWithDoorPlgns = LstBars.Where(w => w.Bar_PluginType == "doorPlugin").ToList();
                                setLightLevelsForBars(LstBarWithDoorPlgns, pBarOptObj.IntrLghtLvl, pBarOptObj.ExtrLghtLvl);
                                //}
                                // Thread.Yield();
                            }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                            Task.Delay(Constants.oneThousand).ConfigureAwait(continueOnCapturedContext: false);
                            //if vend time is getter than 0 than send SetVendTimeoutWebMesg to all IRShelves attached to all bars
                            Task.Factory.StartNew(() =>
                            {
                                Constants.ConfigLogger.Debug("[SetBarOptionsValuesforAllBars : UDPFormatter] Even Barids are collected for IR Plugin vend time set");
                                if (pBarOptObj.BarOptn_VndTmOut > 0)
                                {
                                    LstBarWithIrShlfPlgns = LstBars.Where(w => w.Bar_PluginType == "irShelfPlugin").ToList();
                                    setVendTimeoutForBars(LstBarWithIrShlfPlgns, pBarOptObj.BarOptn_VndTmOut);
                                }
                                // Thread.Yield();
                            }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                        }
                        //Task.Delay(2000).ConfigureAwait(continueOnCapturedContext: false);
                        //separate Odd bar Objects
                        List<BarIrShlfDoorPlugin> listOdd = LstBars.Where(w => w.Barid % 2 != 0).ToList();
                        if (listOdd.Count > 0)
                        {
                            Task.Factory.StartNew(() =>
                            {
                                Constants.ConfigLogger.Debug("[SetBarOptionsValuesforAllBars : UDPFormatter] Even Barids are collected for IR Plugin vend time set");
                                //if lightleves are getter than 0 than send SetVendTimeoutWebMesg to all Door plugin of all bars
                                if (pBarOptObj.IntrLghtLvl > 0 && pBarOptObj.ExtrLghtLvl > 0)
                                {
                                    LstBarWithDoorPlgns = LstBars.Where(w => w.Bar_PluginType == "doorPlugin").ToList();
                                    setLightLevelsForBars(LstBarWithDoorPlgns, pBarOptObj.IntrLghtLvl, pBarOptObj.ExtrLghtLvl);
                                }
                                //Thread.Yield();
                            }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                            Task.Delay(Constants.oneThousand).ConfigureAwait(continueOnCapturedContext: false);
                            //if vend time is getter than 0 than send SetVendTimeoutWebMesg to all IRShelves attached to all bars
                            Task.Factory.StartNew(() =>
                            {
                                Constants.ConfigLogger.Debug("[SetBarOptionsValuesforAllBars : UDPFormatter] Odd Barids are collected for IR Plugin vend time set");
                                if (pBarOptObj.BarOptn_VndTmOut > 0)
                                {
                                    LstBarWithIrShlfPlgns = LstBars.Where(w => w.Bar_PluginType == "irShelfPlugin").ToList();
                                    setVendTimeoutForBars(LstBarWithIrShlfPlgns, pBarOptObj.BarOptn_VndTmOut);
                                }
                                //Thread.Yield();
                            }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                        }
                    }
                    else
                    {
                        Constants.ConfigLogger.Debug(": [SetBarOptionsValuesforAllBars : UDPFormatter] No bar data retreived for this operations, so skipping it");
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - SetBarOptionsValuesforAllBars", ex.GetType().FullName);
                Constants.ConfigLogger.Error(": [SetBarOptionsValuesforAllBars : UDPFormatter] " + ex.Message);
            }
        }

        /// <summary>
        /// SMR - 02/01/2024 - if vend time is getter than 0 than send SetVendTimeoutWebMesg to all IRShelves attached to all bars
        /// </summary>
        /// <param name="LstBarWithIrShlfPlgns"></param>
        /// <param name="pVendTime"></param>
        private void setVendTimeoutForBars(List<BarIrShlfDoorPlugin> LstBarWithIrShlfPlgns, int pVendTime)
        {
            IPEndPoint barAddress = null;
            try
            {
                if (LstBarWithIrShlfPlgns.Count > 0)
                {
                    List<List<BarIrShlfDoorPlugin>> equalPartitionLst = ListExtensions.ChunkBy(LstBarWithIrShlfPlgns, 100);

                    if (equalPartitionLst.Count > 0)
                    {
                        Constants.ConfigLogger.Debug("[setVendTimeoutForBars : UDPFormatter] DoorPlugin list is divided in to sublist of 100 objects each to process in different threads.");
                        foreach (List<BarIrShlfDoorPlugin> subList in equalPartitionLst)
                        {
                            if (subList.Count > 0)
                            {
                                Task.Factory.StartNew(async () =>
                                {
                                    foreach (BarIrShlfDoorPlugin currentBar in subList)
                                    {
                                        await Task.Factory.StartNew(() =>
                                        {
                                            if (!String.IsNullOrEmpty(currentBar.Bar_IpAddress))
                                            {
                                                barAddress = new IPEndPoint(IPAddress.Parse(currentBar.Bar_IpAddress), 0);
                                                SetVendTimeoutWebMesg vendMesg = new SetVendTimeoutWebMesg(currentBar.GipNumber, currentBar.GipAddress, currentBar.Bar_BarId,
                                                        barAddress, pVendTime);

                                                Constants.ConfigLogger.Debug("[setVendTimeoutForBars : UDPFormatter] Saved SetVendTimeoutWebMesg webMessage in outgoing queue for bar " + currentBar.Bar_BarId);
                                                CommQueueManager.getMyBarCommQueue().webPut(vendMesg);
                                            }
                                            else
                                            {
                                                Constants.ConfigLogger.Debug("[setVendTimeoutForBars : UDPFormatter] No IP Address attached to bar id " + currentBar.Bar_BarId);
                                            }

                                            //Thread.Yield();
                                        }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                                        await Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
                                    }
                                    //Thread.Yield();
                                }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                            }
                            else
                            {
                                Constants.ConfigLogger.Debug("[setVendTimeoutForBars : UDPFormatter] DoorPlugin Sublist list count is 0");
                            }
                            Task.Delay(Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["Delay"])).ConfigureAwait(continueOnCapturedContext: false);
                        }
                    }
                    else
                    {
                        Constants.ConfigLogger.Debug("[setVendTimeoutForBars : UDPFormatter] IRShelf list is not able divide into 5 equal partitions");
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - setVendTimeoutForBars", ex.GetType().FullName);
                Constants.ConfigLogger.Error(": [setVendTimeoutForBars : UDPFormatter] " + ex.Message);
            }
        }

        /// <summary>
        /// SMR - 02/01/2024 - if lightleves are getter than 0 than send SetVendTimeoutWebMesg to all Door plugin of all bars
        /// </summary>
        /// <param name="LstBarWithDoorPlgns"></param>
        /// <param name="pVendTime"></param>
        private void setLightLevelsForBars(List<BarIrShlfDoorPlugin> LstBarWithDoorPlgns, int pIntrLvl, int pExtrLvl)
        {
            IPEndPoint barAddress = null;
            try
            {
                if (LstBarWithDoorPlgns.Count > 0)
                {
                    List<List<BarIrShlfDoorPlugin>> equalPartitionLst = ListExtensions.ChunkBy(LstBarWithDoorPlgns, 100);
                    if (equalPartitionLst.Count > 0)
                    {
                        Constants.ConfigLogger.Debug("[setLightLevelsForBars : UDPFormatter] IRShelf list is divided in to sublist of 100 objects each to process in different threads.");
                        foreach (List<BarIrShlfDoorPlugin> subList in equalPartitionLst)
                        {
                            if (subList.Count > 0)
                            {
                                Task.Factory.StartNew(async () =>
                                {
                                    foreach (BarIrShlfDoorPlugin currentBar in subList)
                                    {
                                        await Task.Factory.StartNew(async () =>
                                        {
                                            if (!String.IsNullOrEmpty(currentBar.Bar_IpAddress))
                                            {
                                                barAddress = new IPEndPoint(IPAddress.Parse(currentBar.Bar_IpAddress), 0);
                                                SetLightLevelWebMesg lightMesg = new SetLightLevelWebMesg(currentBar.GipNumber, currentBar.GipAddress, currentBar.Bar_BarId, barAddress, 1, pIntrLvl, 1, pExtrLvl);

                                                Constants.ConfigLogger.Debug("[setLightLevelsForBars : UDPFormatter] Saved SetLightLevelWebMesg webMessage in outgoing queue for bar " + currentBar.Bar_BarId + " with interior value as " + pIntrLvl + " and exterior as " + pExtrLvl);
                                                CommQueueManager.getMyBarCommQueue().webPut(lightMesg);
                                            }
                                            else
                                            {
                                                Constants.ConfigLogger.Debug("[setLightLevelsForBars : UDPFormatter] No IP Address attached to bar id " + currentBar.Bar_BarId);
                                            }

                                            //Thread.Yield();
                                        }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                                        await Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
                                    }
                                    //Thread.Yield();
                                }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);
                            }
                            else
                            {
                                Constants.ConfigLogger.Debug("[setLightLevelsForBars : UDPFormatter] IRShelf Sublist list count is 0");
                            }
                            Task.Delay(Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["Delay"])).ConfigureAwait(continueOnCapturedContext: false);
                        }
                    }
                    else
                    {
                        Constants.ConfigLogger.Debug("[setLightLevelsForBars : UDPFormatter] IRShelf list is not able divide into 5 equal partitions");
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - setLightLevelsForBars", ex.GetType().FullName);
                Constants.ConfigLogger.Error(": [setLightLevelsForBars : UDPFormatter] " + ex.Message);
            }
        }

        /// <summary>
        /// SMR - 04/29/2024 - get userName from userID
        /// this method is created to use it once to get userName everyTime there is an UI call and assign it to a global variable which will be used from multiple methods for event insertion
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        private static string GetUserNameFromID(int userID)
        {
            string userName = string.Empty;
            UserOps userops = new(_appDflts);
            List<Users> LstUsers = new();
            try
            {
                LstUsers = userops.GetUserInformation(new Users { UserID = userID });
                userName = LstUsers.First().User_FirstName;
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - GetUserNameFromID", ex.GetType().FullName);
            }
            return userName;
        }
    }
}
