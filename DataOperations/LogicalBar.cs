using DocumentFormat.OpenXml.Office.Word;
using DocumentFormat.OpenXml.Wordprocessing;
using FlexiBarStub4.barcommadapter.barevents;
using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.utility;
using MenuBsnsOps;
using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using RefillBsnsOps;
using S5NTP.ErrorPublisher;
using S5NTP.ResourcesBsnsOps;
using System;
using System.Data;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using UserBsnsOps;
using static FlexiBarStub4.flexibar.pluginstatus.IrShelfStatus;
using MenuChangeEvent = FlexiBarStub4.barcommadapter.barevents.MenuChangeEvent;
using RefillEndEvent = FlexiBarStub4.barcommadapter.barevents.RefillEndEvent;

namespace FlexiBarStub4.DataOperations
{
    public class LogicalBar //: NTPS5.BsnsOps.Model.Events.Bar
    {
        private static ApplicationDefaults _appDflts;
        // A system that tracks the ticks in a bar, calculates
        // a rate, and returns an estimated real time for information from a bar, since bar 'time' is tracked
        // as a number of ticks. Uses myEventBaseTimeTicks and myEventBaseTimeMillis above.
        public static EventTimeCalculator myEventTimeCalculator { get; set; }
        //public static Device Bar_physicalDevice { get; set; }
        //private List<RoomBarInventoryLocation> roomLocations;   // mapping of product and sensor state to a location (shelf, x, y)in the bar.
        //private List<RoomBarInventory> roomBarInventoryList;    // updated for multi bar support: now a LogicalBar has a list of RoomBarInventory

        public static List<Bar> aBarLst = new List<Bar>();
        public static Bar aBarObj = new();
        private static BarOps aBarOps;
        private static MenuOps mnuops;
        private static UserOps userops;
        private static InventoryOps invOps;
        public RoomPrcsMdl Bar_RoomMdlPrs = new();
        private static Dictionary<string, int> Bar_SyncBarIds = new Dictionary<string, int>();
        private static int numLeftEmpty = 0;
        private static int numRefilled = 0;
        private static string RefillBarId = "";


        public LogicalBar()
        {
            _appDflts = Helper.getConfig();
        }

        //Method to get Logical Bar Details from DB - SP call needs to be added
        public static Bar queryByBarId(string pBarId)
        {
            aBarOps = new(Helper.getConfig());

            if (!string.IsNullOrEmpty(pBarId))
            {
                Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
                //if ((String.IsNullOrEmpty(aBarObj.ErrorDesc) || aBarObj.ErrorDesc.Contains("-1")))
                aBarObj = aBarOps.GetBarDtlsByBarId(new Bar { Bar_barId = pBarId })[0];
                //string query = "from LogicalBar where barId = '" + pBarId + "'";
            }
            else
            {
                Constants.CmdLogger.Debug(": [queryByBarId : LogicalBar] : bar id is blank so skipping the db call");
            }
            return aBarObj;
        }

        public static void barCommsRecovered(string pBarId)
        {
            Bar pBar = queryByBarId(pBarId);
            commsRecovered(pBar);
        }

        /// <summary>
        /// Alarm related operation is done here - revisit
        /// </summary>
        /// <param name="pCurrentBar"></param>
        public static void commsRecovered(Bar pCurrentBar)
        {
            if ((getProblems(pCurrentBar).FindIndex(f => f.BarPrblm_Reason == Problem.COMM_FAILED) != -1))
            {
                Alarm.recoverBarsCommDownSet(pCurrentBar.Bar_barId);
                removeProblem(pCurrentBar, Problem.COMM_FAILED);//remove problem from logicalbarProblems table
                //update(pCurrentBar, "[LogicalBar : commsRecovered]");//update logical bar
            }
        }

        public static void setCurrentTime(int pEventTickTime, long pClockTimeInMilliseconds, Bar pBar)
        {
            myEventTimeCalculator = new EventTimeCalculator(pBar);
            bool updateBar = false;
            try
            {
                if (pBar.Bar_myEventBaseTimeTicks == -1 || pEventTickTime < pBar.Bar_myEventBaseTimeTicks)
                {
                    pBar.Bar_myEventBaseTimeTicks = pEventTickTime;
                    pBar.Bar_myEventBaseTimeTicks = (int)pClockTimeInMilliseconds;
                    string ab = pClockTimeInMilliseconds.ToString();
                    updateBar = true;
                }
            }
            catch (Exception e)
            {
                pBar.Bar_myEventBaseTimeTicks = pEventTickTime;
                pBar.Bar_myEventBaseTimeMillis = pClockTimeInMilliseconds;
                updateBar = true;
            }
            if (updateBar)
            {
                update(pBar, "[LogicalBar : setCurrentTime]");
            }
            myEventTimeCalculator.setCurrentTime(pEventTickTime, pClockTimeInMilliseconds, pBar.Bar_myEventBaseTimeTicks, pBar.Bar_myEventBaseTimeMillis);
        }

        [MethodImpl(MethodImplOptions.Synchronized)]
        public static bool update(Bar pBar, string source)
        {
            bool updtFlag = false;
            try
            {
                Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
                Constants.CmdLogger.Debug(": [update : LogicalBar] : Bar Update is called from " + source);
                if (!String.IsNullOrEmpty(pBar.Bar_barId) && pBar.Bar_barId != "")
                {
                    Constants.CmdLogger.Debug(": [update : LogicalBar] : StageState of bar " + pBar.Bar_barId + " before update: " + (Stage)pBar.Bar_stageState);
                    aBarOps = new(Helper.getConfig());
                    if (Device.myReleasedBar.Count > 0)
                    {
                        //already released bars - dont update the stagestate unless its suspend/release command
                        if (Device.myReleasedBar.Contains(pBar))
                        {
                            Bar releasedBar = Device.myReleasedBar.First(f => f.Bar_barId == pBar.Bar_barId);
                            if (pBar.Bar_stageState != Stage.SUSPENDED || pBar.Bar_stageState != Stage.RELEASED)
                            {
                                //except suspend and release - if any other stage comes then update back to release
                                pBar.Bar_stageState = Stage.RELEASED;
                            }
                        }
                    }
                    Comretvalues cmrt = aBarOps.SaveBarInfo(pBar);

                    Constants.CmdLogger.Debug(": [update : LogicalBar] : Bar " + pBar.Bar_barId + " update has been called | " + " Updated Stage is: " + pBar.Bar_stageState + " |  Last Processed EventId is " + pBar.Bar_myLastProcessedEventId + " | Last External Event TimeStamp is: " + pBar.Bar_myLastExternalEventTimeStamp + " | Update Flag is: " + cmrt.Comm_ErrorDesc.ToString());

                    if (!cmrt.Comm_ErrorDesc.Contains("-1"))
                        updtFlag = true;
                    else
                        updtFlag = false;

                    //SMR  - 09/29/2023 - Refresh the Bar info in memory cache - 
                    if (updtFlag)
                    {
                        Task.Factory.StartNew(() =>
                        {
                            try
                            {
                                if (Device.myAllBars.Find(b => b.Bar_barId == pBar.Bar_barId) != null)
                                {
                                    Bar curntObj = Device.myAllBars.Where(i => i.Bar_barId == pBar.Bar_barId).First();
                                    int indx = Device.myAllBars.IndexOf(curntObj);
                                    Device.myAllBars[indx] = pBar;
                                }
                            }
                            catch (Exception ex)
                            {
                                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                                DataSet dstDB = new();
                                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - update", "LogicalBar - update");
                                Constants.CmdLogger.Error(": [update : Logicalbar] " + ex.Message);
                            }
                            Thread.Yield();
                        }, TaskCreationOptions.AttachedToParent);
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - update", "LogicalBar - update");
                Constants.CmdLogger.Error(": [update : Logicalbar] " + ex.Message);
            }

            return updtFlag;
        }
        //RD -- Called from release() method -- hard wire status to Release --- as in the other default mehtod status is getting changed to Tested.....
        //11/06/2023
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static bool update(Bar pBar, bool blnreleased)
        {
            bool updtFlag = false;
            //Refresh the Bar info in memory cache
            // Device.myAllBars = aBarOps.GetAllBarInfoForBarStageState(new NTPS5.BsnsOps.Model.Events.Bar { Bar_stageState = Stage.DEFAULT });
            try
            {
                aBarOps = new(Helper.getConfig());

                pBar.Bar_stageState = Stage.RELEASED;
                //Comretvalues cmrt = aBarOps.SaveBarInfo(pBar);            Commented RD 11/06/2023 and calling specific update path --
                Comretvalues cmrt = aBarOps.UpdateBarReleaseInfo(pBar);

                Constants.CmdLogger.Debug(": [update : LogicalBar] : Bar update has been called... | " + pBar.Bar_stageState.ToString() + "  pBar.Bar_myLastProcessedEventId - " + pBar.Bar_myLastProcessedEventId + "  pBar.Bar_myLastExternalEventTimeStamp - " + pBar.Bar_myLastExternalEventTimeStamp + " " + cmrt.Comm_ErrorDesc.ToString());

                if (!cmrt.Comm_ErrorDesc.Contains("-1"))
                    updtFlag = true;
                else
                    updtFlag = false;
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - update", "LogicalBar - update");
                Constants.CmdLogger.Error(": [update : Logicalbar] " + ex.Message);
            }
            return updtFlag;
        }
        public static void finishReset(Bar pBar)
        {
            //LOGGER.debug("bar " + barId + " finish reset");
            pBar.Bar_resetState = (ResetProcessingState.NOT_PROCESSING_RESET);
            pBar.Bar_lastResetTime = DateTime.Now;
            update(pBar, "[LogicalBar : finishReset]");
        }

        public static bool isWaitingForResetEvent(Bar pBar)
        {
            bool result = false;
            Bar testedBar = pBar;
            if (testedBar != null)
            {
                if (pBar.Bar_resetState == ResetProcessingState.WAITING_FOR_RESET_EVENT)
                {
                    result = true;
                }
            }
            return result;
        }

        // this isn't really an accessor though it looks like one. If the bar isn't yet referenced 
        // we'll try to pull it from the database. 
        //public Bar getPhysicalBar()
        //{

        //    if (myPhysicalBar == null)
        //    {
        //        setPhysicalBar();
        //    }

        //    return myPhysicalBar;
        //}

        //public void setPhysicalBar()
        //{
        //    if (myPhysicalBar == null && oLogicalBar.barId != null)
        //    {
        //        List<Bar> barList = BarProcessMdl.queryByBarId(oLogicalBar.barId);
        //        foreach (Bar currentBar in barList)
        //        {
        //            myPhysicalBar = currentBar;
        //        }

        //        if (myPhysicalBar != null)
        //        {
        //            BarProcessMdl.initializePlugins(myPhysicalBar);
        //        }
        //        else
        //        {
        //            //LOGGER.debug ("LogicalBar::getPhysicalBar() - Physical Bar is null for barId = " + barId );
        //        }
        //        barList = null;
        //    }
        //}

        public static bool isProcessingReset(Bar pBar)
        {
            bool result = false;
            Bar testedBar = pBar;
            if (testedBar != null)
            {
                if (testedBar.Bar_resetState == ResetProcessingState.PROCESSING_RESET)
                {
                    result = true;
                }
            }
            return result;
        }

        public static bool isReleasedPoll(Bar pBar)
        {
            bool result = false;
            try
            {
                if (pBar.Bar_stageState == Stage.RELEASED)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
            }
            catch (Exception e)
            {
            }
            return result;
        }

        public static bool isReleasedNoPoll(Bar pBar)
        {
            bool result = false;
            try
            {
                if (pBar.Bar_stageState == Stage.RELEASED_NOPOLL)
                {
                    result = true;
                }
                else
                {
                    result = false;
                }
            }
            catch (Exception e)
            {
            }
            return result;
        }

        public static void startReset(Bar pBar)
        {
            if (pBar != null)
            {
                pBar.Bar_resetState = ResetProcessingState.PROCESSING_RESET;
                pBar.Bar_lastResetTime = DateTime.Now;
                //update(pBar);
            }
            pBar.Bar_myEventBaseTimeTicks = -1;
            pBar.Bar_myEventBaseTimeMillis = -1;
            //clearTimeBase(pBar);
            pBar.Bar_myLastExternalEventTimeStamp = 0;
            pBar.Bar_myLastProcessedEventId = 0;
            update(pBar, "[LogicalBar : startReset]");
        }

        public static void clearTimeBase(Bar pBar)
        {
            setTimeBase(pBar, -1, -1);
        }

        public static void setTimeBase(Bar pbar, int pBaseTimeTicks, long pBaseMillis)
        {
            pbar.Bar_myEventBaseTimeTicks = pBaseTimeTicks;
            pbar.Bar_myEventBaseTimeMillis = pBaseMillis;
            update(pbar, "[LogicalBar : setTimeBase]");
        }

        public static Room_new getParentRoom(Bar pBar)
        {
            return pBar.Bar_parentRoom;
        }

        public static bool checkAndReleaseIfNeeded(Bar pBar)
        {
            bool wasUntested = false;
            string releaseBar = null;
            bool barReleased = false;            

            try
            {
                wasUntested = setTestedIfUntestedAndReturnBoolean(pBar);
                if (Device.myBarsToReleaseAfterTest.ContainsKey(pBar.Bar_barId))
                    releaseBar = Device.myBarsToReleaseAfterTest[pBar.Bar_barId];
                if (releaseBar != null)
                {
                    barReleased = release(pBar);
                    Device.myBarsToReleaseAfterTest.Remove(pBar.Bar_barId);
                }
                //else
                //{
                //    populateRoomLocationsFromMenu(pBar);
                //}
            }
            catch (Exception ex)
            {
                Constants.CmdLogger.Error("[ checkAndReleaseIfNeeded : LogicalBar ] : Release check failed for bar : " + pBar.Bar_barId + " Ex: " + ex.Message);
            }

            return barReleased;
        }

        // return true if the state was tested and we have flipped it to untested,
        // else return false and do nothing.
        public static bool setTestedIfUntestedAndReturnBoolean(Bar pBar)
        {
            BarOps brOps = new(Helper.getConfig());
            if (pBar.Bar_stageState == Stage.UNTESTED)
            {
                pBar.Bar_stageState = (Stage.TESTED);
                aBarOps.UpdateBarStgReset(pBar);
                return true;
            }
            else
            {
                return false;
            }
        }

        public static void populateRoomLocationsFromMenu(Bar pBar)
        {
            invOps = new(Helper.getConfig());
            try
            {
                Task.Factory.StartNew(() =>
                {
                    if (pBar.Bar_RmMenu_MenuId != 0)
                    { //we have a menu we want to change to.
                        Comretvalues cmrt = invOps.InsertRoomBarInventorylocation(pBar);
                        if (!cmrt.Comm_ErrorDesc.Contains("-1"))
                            Constants.CmdLogger.Debug("[ populateRoomLocationsFromMenu : LogicalBar ] : Inventory details is attached to  " + pBar.Bar_barId);
                        else
                            Constants.CmdLogger.Debug("[ populateRoomLocationsFromMenu : LogicalBar ] : Inventory details attachement failed for bar : " + pBar.Bar_barId);

                        // if (pBar.Bar_refillReason != Reason.REQUIRED)
                        //   pBar.Bar_refillReason = (Reason.NO_REASON);
                        // update(pBar);
                    }
                }, CancellationToken.None, TaskCreationOptions.DenyChildAttach, System.Threading.Tasks.TaskScheduler.Default);

            }
            catch (Exception e)
            {
                Constants.CmdLogger.Debug(": " + e.Message);
            }
            if (!CommQueueManager.getMyGlobalOpts().getSystemType().Equals(Constants.MCS))
            { //Smartcube
                //internalPopulateRoomLocationsFromMenu();
            }
        }

        public static bool release(Bar pBar)
        {
            bool taskCompltd = false;
            Bar physicalBar = pBar;
            try
            {
                physicalBar.Bar_stageState = (Stage.RELEASED);
                if (Device.currentBarCmdObj != null)
                {
                    if ((Device.currentBarCmdObj.BCW_CmdTyp == Constants.InitialiseRelease || Device.currentBarCmdObj.BCW_CmdTyp == Constants.Release) && Device.currentBarCmdObj.BCW_SkipRfl == 1)
                    {
                        DateTime bypassTimestamp = DateTime.Now;
                        physicalBar.Bar_refillReason = (Reason.NO_REASON);
                        physicalBar.Bar_lastRefilled = (bypassTimestamp); //set currentDate
                        physicalBar.Bar_refilledBy = 0;
                        physicalBar.Bar_myLastExternalEventTimeStamp = (Clock.currentTimeMillis());
                        physicalBar.Bar_myLastProcessedEventId = (0);
                    }
                    else if ((Device.currentBarCmdObj.BCW_CmdTyp == Constants.InitialiseRelease || Device.currentBarCmdObj.BCW_CmdTyp == Constants.Release) && Device.currentBarCmdObj.BCW_SkipRfl == 2)
                    {
                        DateTime bypassTimestamp = DateTime.Now;
                        physicalBar.Bar_refillReason = (Reason.REQUIRED);
                        physicalBar.Bar_myLastExternalEventTimeStamp = (0);
                        //Setting the externaltimestamp here to 0 allows the server to detect that since the bar
                        // has not "had an event register" (due to the external event timestamp reported in the bar messages is saved in this column when reported),
                        // the bar will have to come up for LAST_VISIT_TOO_OLD forcing a refill.
                        // Please see LogicalBar::getRefillReason for more details. See Skip Initial Refill logic for more details
                        physicalBar.Bar_myLastProcessedEventId = (0);
                    }
                }
                taskCompltd = update(physicalBar, true);
                if (taskCompltd)
                {
                    Constants.CmdLogger.Debug("[ release : LogicalBar ] : Released Bar : " + physicalBar.Bar_barId);
                    populateRoomLocationsFromMenu(physicalBar); //Revisit
                                                                // this.initializeRoomLocations(); //Create RoomInventory location details for selected room and bar id
                    Device.myReleasedBar.Add(physicalBar);

                    SetTheLockStatus(physicalBar);
                   // bool pmsstatus = (SaleMsgnrToPms.getPMSLinkDown());
                    
                }
                else
                {
                    Constants.CmdLogger.Debug("[ release : LogicalBar ] : Bar DB update is not happen for released status, for bar  : " + physicalBar.Bar_barId + " so terminating other process");
                }

            }
            catch (Exception ex)
            {
                Constants.CmdLogger.Error("[ release : LogicalBar ] : Release is not completed for Bar ID :  " + physicalBar.Bar_barId + " " + ex.Message);
            }
            return taskCompltd;
        }

        /// <summary>
        /// SMR - 01/03/2024 - change the lock status of bar post IR, Release and reset
        /// </summary>
        /// <param name="physicalBar"></param>
        public static void SetTheLockStatus(Bar physicalBar)
        {
            // bool pmsstatus = (SaleMsgnrToPms.getPMSLinkDown());

            if (getParentRoom(physicalBar).RoomSts == 1 && CommQueueManager.getMyGlobalOpts().getHotelLockPolicy().Equals("SMARTCUBE_UNLOCK_ON_CHECKIN"))
            {
                Constants.CmdLogger.Debug("[ release : LogicalBar ] : Unlock Command Triggered while Releasing, Bar ID is:  " + physicalBar.Bar_barId);
                securityUnlock(Constants.SYSTEM, physicalBar, BarLockSts.SECURITY_UNLOCKED); // SECURITY_UNLOCKED on UI
            }
            else if (getParentRoom(physicalBar).RoomSts != 1 && CommQueueManager.getMyGlobalOpts().getHotelLockPolicy().Equals("SMARTCUBE_UNLOCK_ON_CHECKIN"))
            {
                Constants.CmdLogger.Debug("[ release : LogicalBar ] : Lock Command Triggered while Releasing, Bar ID is:  " + physicalBar.Bar_barId);
                securityLock(Constants.SYSTEM, physicalBar, BarLockSts.LOCKED); // LOCKED on UI
            }
            else if (getParentRoom(physicalBar).RoomSts == 1 && CommQueueManager.getMyGlobalOpts().getHotelLockPolicy().Equals("SMARTCUBE_SECURITY_LOCK_ON_CHECKIN"))
            {
                Constants.CmdLogger.Debug("[ release : LogicalBar ] : Lock Command Triggered while Releasing, Bar ID is:  " + physicalBar.Bar_barId);
                securityLock(Constants.SYSTEM, physicalBar, BarLockSts.SECURITY_LOCKED); // SECURITY_LOCKED on UI
            }
            else if (getParentRoom(physicalBar).RoomSts != 1 && CommQueueManager.getMyGlobalOpts().getHotelLockPolicy().Equals("SMARTCUBE_SECURITY_LOCK_ON_CHECKIN"))
            {
                Constants.CmdLogger.Debug("[ release : LogicalBar ] : Unlock Command Triggered while Releasing, Bar ID is:  " + physicalBar.Bar_barId);
                securityLock(Constants.SYSTEM, physicalBar, BarLockSts.LOCKED); // LOCKED on UI
            }
            else
            { //MCS_NOLOCK
              //SMR - 02/05/2024 - if none of the above check satisfy then lock the bar as per default set (requested by MB team)
              //PMS check = PMS offline - UNLOCK and PMS online - LOCK

                //securityUnlock(Constants.SYSTEM, physicalBar, BarLockSts.UNLOCKED); //should never happen for s3
                //if (pmsstatus)
                //{
                //    Constants.CmdLogger.Debug("[ release : LogicalBar ] : unlock Command Triggered while Releasing as PMS is offline, Bar ID is:  " + physicalBar.Bar_barId);
                //    securityUnlock(Constants.SYSTEM, physicalBar, BarLockSts.UNLOCKED);
                //}
                //else
                //{
                //Constants.CmdLogger.Debug("[ release : LogicalBar ] : lock Command Triggered while Releasing as PMS is online, Bar ID is:  " + physicalBar.Bar_barId);
                Constants.CmdLogger.Debug("[ release : LogicalBar ] : lock Command Triggered while Releasing, Bar ID is:  " + physicalBar.Bar_barId);
                securityLock(Constants.SYSTEM, physicalBar, BarLockSts.LOCKED);
                //}
            }
        }

        // Use this method only for system initiated security lock
        public static void securityUnlock(string pRequestingUser, Bar pBar, BarLockSts pLckSts)
        {
            CommandStatus status = new CommandStatus();
            status.room = getParentRoom(pBar).RoomNumber;
            status.barId = pBar.Bar_barId;
            status.status = StatusValue.INITIAL;
            List<CommandStatus> dummy = new List<CommandStatus>();
            dummy.Add(status);
            securityUnlock(pRequestingUser, dummy, pBar, pLckSts);
        }

        // Use this method only for system initiated security lock
        public static void securityLock(string pRequestingUser, Bar pBar, BarLockSts pLckSts)
        {
            CommandStatus status = new CommandStatus();
            status.room = getParentRoom(pBar).RoomNumber;
            status.barId = pBar.Bar_barId;
            status.status = StatusValue.INITIAL;
            List<CommandStatus> dummy = new List<CommandStatus>();
            dummy.Add(status);
            securityLock(pRequestingUser, dummy, pBar, pLckSts);
        }

        public static void suspend(Bar pBar)
        {
            BarOps brOps = new(Helper.getConfig());
            pBar.Bar_stageState = Stage.SUSPENDED;
            brOps.UpdateBarStgReset(pBar);
            //update(pBar, "[LogicalBar : suspend]");
        }

        //Security Unlock
        // Use this method only for user initiated security lock
        public static void securityUnlock(string pRequestingUser, List<CommandStatus> pBars, Bar pBar, BarLockSts pLckSts)
        {
            aBarOps = new(Helper.getConfig());
            try
            {

                string lockPolicy = CommQueueManager.getMyGlobalOpts().getHotelLockPolicy();
                string unlockBarsDebugString = "Current Lock Policy: " + lockPolicy + " | LOGICALBAR - UNLOCK REQUEST RECEIVED from " + pRequestingUser + " for Bar(s): ";
                if (pBars != null && pBars.Count > 0)
                {
                    foreach (CommandStatus bar in pBars)
                    {
                        unlockBarsDebugString += bar.getBarId() + " ";
                    }
                }

                Constants.CmdLogger.Debug(": [securityUnlock : LogicalBar] " + unlockBarsDebugString);

                string[] roomNumbers = new string[1];
                roomNumbers[0] = pBar.Bar_barId;

                // Check nightime lock settings
                bool nightLock = false;
                if (CommQueueManager.getMyGlobalOpts().getEnableNightTimeLock())
                    nightLock = true;

                if (!nightLock)
                {
                    try
                    {
                        unlockBars(pBars);
                        pBar.Bar_myLockStatus = pLckSts;
                        update(pBar, "[LogicalBar : securityUnlock"); // this is throwing an exception when I try to change a room status from Vacant to Occupied, other room updates (like guest account number) work fine
                                                                      //status = pBar.Bar_parentRoom.PmsInfo.RmPms_Sts;
                                                                      // this.update();
                    }
                    catch (Exception e)
                    {
                        Constants.CmdLogger.Debug(": [securityUnlock : LogicalBar] LOGICALBAR - UNLOCK REQUEST RECEIVED from " + pRequestingUser + " Error Received.");
                        return;
                    }
                }
                else if (nightLock)
                {
                    if (!CommQueueManager.getMyGlobalOpts().getSystemType().Equals(Constants.mcs))
                    {
                        // Event event = new Event("Lock Unlocked", this.getBarId(), pRequestingUser, "NONE", "NONE", "bar " + this.getBarId() + " Bar Lock Unlocked");
                        //event.save();
                        Constants.CmdLogger.Debug(": [securityUnlock : LogicalBar] Security Unlock of " + pBar.Bar_barId + " rejected because bar is under nighttime lock.");
                    }
                }
                //LogicalBar.update(pBar, "[LogicalBar : securityUnlock]");
                aBarOps.UpdateBarLockSts(pBar);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - securityUnlock", ex.GetType().FullName);
                Constants.CmdLogger.Debug(": [securityUnlock : LogicalBar] " + ex.Message);
            }
        }

        public static List<CommandStatus> unlockBars(List<CommandStatus> pBars)
        {
            try
            {
                List<Bar> barList = aBarOps.GetListOfBarUsingCommandStatus(pBars);
                Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
                foreach (CommandStatus status in pBars)
                {
                    Bar currentBar = LogicalBar.queryByBarId(status.getBarId());
                    //barList.Add(currentBar);
                    barmap[currentBar.Bar_barId] = status;
                }
                executeUnlockbars(barList, barmap);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - unlockBars", ex.GetType().FullName);
                Constants.CmdLogger.Debug(": [unlockBars : LogicalBar] " + ex.Message);
            }
            return pBars;
        }

        private static void executeUnlockbars(List<Bar> barList, Dictionary<string, CommandStatus> barmap)
        {
            try
            {
                foreach (Bar currentBar in barList)
                {
                    try
                    {
                        IPEndPoint ipAddress = new IPEndPoint(IPAddress.Parse(currentBar.Bar_ipAddress), 0);
                        SetLockIntentionWebMesg lockMesg = new SetLockIntentionWebMesg(SetLockIntentionWebMesg.INTENDED_UNLOCKED, currentBar.Bar_barId,
                                ipAddress);
                        if (barmap != null)
                        {
                            lockMesg.CommandStatus = barmap[currentBar.Bar_barId];
                        }
                        CommQueueManager.getMyBarCommQueue().webPut(lockMesg);
                    }
                    catch (Exception e)
                    {
                        Constants.CmdLogger.Debug(": [executeUnlockbars : LogicalBar] Could not unlock room " + currentBar.Bar_barId + ": Unknown Host Exception " + e);
                        barmap[currentBar.Bar_barId].status = StatusValue.COMM_FAILED;
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - executeUnlockbars", ex.GetType().FullName);
                Constants.CmdLogger.Debug(": [executeUnlockbars : LogicalBar] " + ex.Message);
            }
        }

        //Security Lock
        public static void securityLock(string pRequestingUser, List<CommandStatus> pBars, Bar pBar, BarLockSts pLckSts)
        {
            aBarOps = new(Helper.getConfig());
            try
            {
                string lockPolicy = CommQueueManager.getMyGlobalOpts().getHotelLockPolicy();
                string lockBarsDebugString = "Current Lock Policy: " + lockPolicy + " | LOGICALBAR - LOCK REQUEST RECEIVED from " + pRequestingUser + " for Bar(s): ";
                if (pBars != null && pBars.Count > 0)
                {
                    foreach (CommandStatus bar in pBars)
                    {
                        lockBarsDebugString += bar.getBarId() + " ";
                    }
                }
                Constants.CmdLogger.Debug(": [securityLock : LogicalBar] " + lockBarsDebugString);
                // Find hotel security policy.
                if (lockPolicy.Equals(Constants.MCS_NOLOCK))
                {
                    return;
                }

                try
                {
                    lockBars(pBars);
                }
                catch (Exception e)
                {
                    Constants.CmdLogger.Debug(": [securityLock : LogicalBar] LOGICALBAR - LOCK REQUEST RECEIVED from " + pRequestingUser + " Error Received. ");
                    return;
                }

                pBar.Bar_myLockStatus = pLckSts;
                if (pRequestingUser != null && pRequestingUser.Equals(Constants.pms_lock))
                { //if the message is a lock pms change message
                  //this.getParentRoom().setStatus(Constants.occupied); //Security Lock for Occupied Rooms from the PMS initiated change message
                  //this.getParentRoom().update();
                }
                //LogicalBar.update(pBar, "[LogicalBar : securityLock]");
                aBarOps.UpdateBarLockSts(pBar);
                Constants.CmdLogger.Debug(": [securityLock : LogicalBar] LOGICALBAR - LOCK REQUEST RECEIVED from " + pRequestingUser + " FINISHED.");
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - securityLock", ex.GetType().FullName);
                Constants.CmdLogger.Debug(": [securityLock : LogicalBar] " + ex.Message);
            }

        }

        public static List<CommandStatus> lockBars(List<CommandStatus> pBars)
        {
            try
            {
                List<Bar> barList = aBarOps.GetListOfBarUsingCommandStatus(pBars);
                Dictionary<string, CommandStatus> barmap = new Dictionary<string, CommandStatus>();
                foreach (CommandStatus status in pBars)
                {
                    Bar currentBar = LogicalBar.queryByBarId(status.getBarId());
                    //barList.Add(currentBar);
                    barmap[currentBar.Bar_barId] = status;
                }
                executeLockCommand(barList, barmap);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - lockBars", ex.GetType().FullName);
                Constants.CmdLogger.Debug(": [lockBars : LogicalBar] " + ex.Message);
            }

            return pBars;
        }

        private static void executeLockCommand(List<Bar> barList, Dictionary<string, CommandStatus> barmap)
        {
            try
            {
                foreach (Bar currentBar in barList)
                {
                    try
                    {
                        IPEndPoint ipAddress = new IPEndPoint(IPAddress.Parse(currentBar.Bar_ipAddress), 0);
                        SetLockIntentionWebMesg lockMesg = new SetLockIntentionWebMesg(SetLockIntentionWebMesg.INTENDED_LOCKED, currentBar.Bar_barId,
                                ipAddress);
                        if (barmap != null)
                        {
                            lockMesg.CommandStatus = barmap[currentBar.Bar_barId];
                        }
                        CommQueueManager.getMyBarCommQueue().webPut(lockMesg);
                    }
                    catch (Exception e)
                    {
                        Constants.CmdLogger.Debug(": [executeLockCommand : LogicalBar] Could not lock room " + currentBar.Bar_barId + ": Unknown Host Exception " + e);
                        barmap[currentBar.Bar_barId].status = StatusValue.COMM_FAILED;
                    }

                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - executeLockCommand", ex.GetType().FullName);
                Constants.CmdLogger.Debug(": [executeLockCommand : LogicalBar] " + ex.Message);
            }
        }

        public static void handleEvents(List<FlexiBarStub4.barcommadapter.barevents.BarEvent> pEventList, Bar pBar)
        {
            Bar physicalBar = pBar;
            bool differentBarDetected = false;
            Bar differentBar = null;
            Bar targetBar = null;
            bool skipRefillEvents = false;
            long currentRefillTimestamp = 0;
            bool isUnscheduledRefill = false;
            RefillOps rflOps = new(Helper.getConfig());
            int RefillerId = 0;

            try
            {
                foreach (FlexiBarStub4.barcommadapter.barevents.BarEvent currentEvent in pEventList)
                {
                    if (currentEvent is FlexiBarStub4.barcommadapter.barevents.RefillStartEvent)
                    {
                        Constants.CmdLogger.Debug(": Refill Start Event " + physicalBar.Bar_barId.ToString());
                        FlexiBarStub4.barcommadapter.barevents.RefillStartEvent refillEvent = (FlexiBarStub4.barcommadapter.barevents.RefillStartEvent)currentEvent;
                        RefillerId = refillEvent.getUserId();
                        try
                        {
                            targetBar = physicalBar;
                            if (!(refillEvent.getBarId().ToString().Equals(physicalBar.Bar_barId)))
                            {
                                differentBarDetected = true;
                                Bar currentBar = queryByBarId(refillEvent.getBarId().ToString());
                                if (currentBar.ErrorDesc.Contains("-1"))
                                {
                                    Constants.CmdLogger.Debug(": Detected different bar id" + refillEvent.getBarId() + "But no data present for this. So discarding it.");
                                    return;
                                }
                                // updating lastprocessevent id as 0 in DB
                                currentBar.Bar_myLastProcessedEventId = 0;
                                bool updtFlg = update(currentBar, "[LogicalBar : handleEvents]");
                                differentBar = currentBar;
                                targetBar = differentBar;
                                RefillBarId = differentBar.Bar_barId;
                            }
                        }
                        catch (Exception e)
                        {
                            Constants.CmdLogger.Error(": " + e.Message);
                        }

                        //SMR - 15/07/2023 - As soon as refill start event comes - fire reset event to avoid Error: "discarding event 40 ; because less than last processed eventId = : 40"
                        //this generally happens if refill events comes before reset events,
                        //general flow for refill event process
                        //----------------------------------------------
                        //Reset event received from bar, Server sends a clear reset command to bar again to the reset its states and once reply received for the same, update the lastprocesseventid for the same bar as 0 so that it processes following refill events successfully.
                        //Sometimes the events are not receiving in the same order which causes the above error. Even if we forcefully send clear reset command as soon as refill event received irrespective of the order, the acknowledgement from bar is little delay as it follows the queue pattern to send and receive.
                        //So irrespective of bar acknowledges the clear reset command, updating lastprocessevent id as 0 in DB 
                        //Need to validate later based on future bugs(if any)
                        physicalBar = queryByBarId(refillEvent.getBarId().ToString());
                        if (!physicalBar.ErrorDesc.Contains("-1"))
                        {
                            //ClearResetFlagWebMesg resetMesg = new ClearResetFlagWebMesg(physicalBar.Bar_barId, IPEndPoint.Parse(physicalBar.Bar_ipAddress));
                            //CommandStatus status = new CommandStatus();
                            //status.room = physicalBar.Bar_barId;
                            //status.status = StatusValue.INITIAL;
                            //resetMesg.CommandStatus = status;
                            //CommQueueManager.getMyBarCommQueue().webPut(resetMesg);

                            // updating lastprocessevent id as 0 in DB
                            physicalBar.Bar_myLastProcessedEventId = 0;
                            physicalBar.Bar_myLstSalePrcsdEvntId = 0;
                            bool updtFlg = update(physicalBar, "[LogicalBar : handleEvents]");
                            RefillBarId = physicalBar.Bar_barId;
                        }

                        //  Check if this is an unscheduled refill
                        if (refillEvent.getRefillId() == 65535)
                        { //every time there is a unscheduled refill. This number is the refill ID number. Representative of one less than 2 to the 16th power, which is the highest number that can be represented by an unsigned 16-bit binary number Representative of one less than 2 to the 16th power, which is the highest number that can be represented by an unsigned 16-bit binary number
                            isUnscheduledRefill = true;
                        }

                        if (!isUnscheduledRefill)
                        {
                            //  Check if the refill has already been processed
                            Room_new rmObj = getParentRoom(physicalBar);
                            NTPS5.BsnsOps.Model.Events.RoomRefillData refillData = RoomRefillData.getRRDByRoomNo_BarIdAndRefillID(rmObj.RoomId, physicalBar.Barid, 0);

                            bool refillAlreadyProcessed = false;
                            if (refillData != null)
                            {
                                //SMR - this status check need to be done for a specific bar - not for Room
                                //Currently Status 1(Not Complete) 2(Completed)
                                refillAlreadyProcessed = refillData.RRfDt_Status.ToString().Equals(Constants.notVisited) ? false : true;
                            }
                            else
                            {
                                refillAlreadyProcessed = true;
                                Constants.CmdLogger.Debug(": Detected a refill event when the bar is not currently scheduled for a refill.  Assuming it is out of date.");
                            }

                            long newEventTimeStamp = refillEvent.getTimestamp();
                            currentRefillTimestamp = newEventTimeStamp;

                            if (refillAlreadyProcessed)
                            {
                                Constants.CmdLogger.Debug(": Discarding all Refill internal events payload from " + physicalBar.Bar_barId.ToString() + " ; it is older than the last processed event of this type for that bar.");
                                skipRefillEvents = true;
                                //isUnscheduledRefill = true;
                                Device.refilProcessIndicator[physicalBar.Bar_barId] = false;
                            }

                        }
                        else
                        {
                            Constants.CmdLogger.Debug(": Detected an UNSCHEDULED REFILL.  Processing evnts ...");
                        }
                    }

                    if (currentEvent is FlexiBarStub4.barcommadapter.barevents.ShelfEvent)
                    {
                        ShelfEvent shlfEvnt = (ShelfEvent)currentEvent;
                        if (shlfEvnt.SubCode == 7)
                            Constants.CmdLogger.Debug(": [ handleEvents ] - processing sale info for " + physicalBar.Bar_barId);
                    }

                    if (differentBarDetected)
                    { // if mailbag, call proper method on the mailbag bar, but still ack and update data for UP bar
                        if (!skipRefillEvents)
                        {
                            handleEvent(differentBar, currentEvent, true, isUnscheduledRefill, RefillerId);
                            if (currentEvent.getEventId() > 0)
                            {
                                differentBar.Bar_myLastProcessedEventId = currentEvent.getEventId();
                                //setLastProcessedEventId(currentEvent.getEventId());
                            }
                            update(differentBar, "[LogicalBar : handleEvents]");
                        }
                        // if we get the menu change event then we process it first then ensure succeeding events are ignored.
                        if (currentEvent is FlexiBarStub4.barcommadapter.barevents.MenuChangeEvent)
                        {
                            skipRefillEvents = true;
                        }
                    }
                    else
                    {
                        if (!skipRefillEvents)
                        {
                            Constants.CmdLogger.Debug(": Not a refill event " + physicalBar.Bar_barId.ToString());
                            handleEvent(physicalBar, currentEvent, false, isUnscheduledRefill, RefillerId);
                        }
                        // if we get the menu change event then we process it first then ensure succeeding events are ignored.
                        if (currentEvent is FlexiBarStub4.barcommadapter.barevents.MenuChangeEvent)
                        {
                            skipRefillEvents = true;
                        }
                    }

                    if (currentEvent is FlexiBarStub4.barcommadapter.barevents.RefillEndEvent || currentEvent is FlexiBarStub4.barcommadapter.barevents.DndEvent)
                    {
                        //  Fail safe to set LastExternalTimestamp for bar that sent the REFILL_START event
                        if (!skipRefillEvents)
                        {
                            if (currentRefillTimestamp != 0)
                            {
                                physicalBar.Bar_myLastExternalEventTimeStamp = currentRefillTimestamp;
                                //setLastExternalEventTimeStamp(currentRefillTimestamp);
                                currentRefillTimestamp = 0;
                            }
                        }

                        differentBarDetected = false;
                        differentBar = null;
                        skipRefillEvents = false;
                    }
                }
                update(physicalBar, "[LogicalBar : handleEvents]");
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - handleEvents", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [handleEvents : LogicalBar] " + ex.Message);
            }
        }

        /// <summary>
        /// Send Acknowledge Event cmd to Bar every time event received from bar - even for mailbagging
        /// </summary>
        /// <param name="physicalBar"></param>
        /// <param name="eventId"></param>
        public static void acknowledgeEvent(Bar physicalBar, int pEventId)
        {
            IPEndPoint ipAddress = new IPEndPoint(IPAddress.Any, 0);
            try
            {
                if(pEventId > 0)
                {
                    //  If there is no Bar to respond to, ignore
                    if (String.IsNullOrEmpty(physicalBar.Bar_barId))
                    {
                        return;
                    }
                    try
                    {
                        ipAddress = new IPEndPoint(IPAddress.Parse(physicalBar.Bar_ipAddress), 0);
                    }
                    catch (Exception e)
                    {
                        Constants.CmdLogger.Error("IP Address throws an excception " + e.Message.ToString());
                    }

                    if (ipAddress != null)
                    {
                        AcknowledgeEventsWebMesg ackMsg = new AcknowledgeEventsWebMesg(physicalBar.Bar_barId, ipAddress, pEventId, false);
                        Constants.CmdLogger.Debug("Acknowledging message: " + ackMsg.ToString());

                        CommandStatus rs = new CommandStatus();
                        rs.room = physicalBar.Bar_barId;
                        rs.status = StatusValue.INITIAL;
                        ackMsg.CommandStatus = (rs);

                        CommQueueManager.getMyBarCommQueue().webPut(ackMsg);
                    }
                }                
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - acknowledgeEvent", ex.GetType().FullName);
                Constants.CmdLogger.Error(": [acknowledgeEvent : LogicalBar] " + ex.Message);
            }
        }

        /**
	     * Should be allowed to go to zero for LAST_VISIT_TOO_OLD.
	     * 07/05/2020 added guard to check for Reason.REQUIRED (initial refill) and Refill.LAST_VISIT_TOO_OLD to prevent clearing the refill reason before it is refilled
	     * @param pLastExternalEventTimeStamp
	     */
        //public static void setLastExternalEventTimeStamp(long pLastExternalEventTimeStamp)
        //{
        //    if (pLastExternalEventTimeStamp != null)
        //    { //0 as a value is valid to signify that the bar has yet to be refilled after being released by the system.
        //        aBarObj.Bar_myLastExternalEventTimeStamp = pLastExternalEventTimeStamp;
        //    }
        //}

        //public static void setLastProcessedEventId(int pLastProcessedEventId)
        //{
        //    aBarObj.Bar_myLastProcessedEventId = pLastProcessedEventId;
        //}

        public static void handleEvent(Bar pBar, FlexiBarStub4.barcommadapter.barevents.BarEvent pEvent, bool mailBagEvent, bool isUnscheduledRefill, int refillerId)
        {
            int eventId = 0;
            Bar oLogicalBar = new();
            if (pEvent.getEventId() != null)
            {
                eventId = pEvent.getEventId();
            }

            if (pBar.Bar_myLastProcessedEventId != null)
            {
                if (mailBagEvent)
                { //Mailbag events have eventId of the UP bar not the original DOWN bar, so increment for DOWN bar.
                    pBar.Bar_myLastProcessedEventId++;
                }
                else
                {
                    if (eventId != 0)
                    {
                        if (pBar.Bar_myLastProcessedEventId >= eventId)
                        {
                            //eventSynchFailed();
                            Constants.CmdLogger.Debug(": Bar " + pBar.Bar_barId.ToString() + " discarding event " + eventId + " ; because less than last processed eventId = : " + pBar.Bar_myLastProcessedEventId + " | BarEvent Type: " + returnEventTypeDescription(pEvent));
                            return;
                        }
                        else
                        {
                            //eventSynchRecovered();
                            pBar.Bar_myLastProcessedEventId = eventId;
                        }
                    }

                }

                if (pEvent is FlexiBarStub4.barcommadapter.barevents.InternalEvent)
                {
                    Constants.CmdLogger.Debug(": Handle Internal Event " + pBar.Bar_barId.ToString());
                    handleInternalEvent(pBar, (FlexiBarStub4.barcommadapter.barevents.InternalEvent)pEvent);
                    update(pBar, "[LogicalBar : handleEvent InternalEvent]");
                }
                else if (pEvent is FlexiBarStub4.barcommadapter.barevents.ExternalEvent)
                {
                    handleExternalEvent(pBar, (FlexiBarStub4.barcommadapter.barevents.ExternalEvent)pEvent, mailBagEvent, isUnscheduledRefill, refillerId);
                    update(pBar, "[LogicalBar : handleEvent ExternalEvent]");
                }
                else
                {
                    Constants.CmdLogger.Debug(": Bar " + pBar.Bar_barId + " discarding External event " + eventId + " ; because less than last LastExternalEventTimeStamp = : " + pBar.Bar_myLastExternalEventTimeStamp);
                    return;
                }
            }
        }

        //public static long getLastExternalEventTimeStamp()
        //{
        //    if (aBarObj.Bar_myLastExternalEventTimeStamp == null)
        //    {
        //        return 0;
        //    }
        //    return aBarObj.Bar_myLastExternalEventTimeStamp;
        //}

        public static bool isReleased(Bar pBar)
        {
            if (pBar.Bar_stageState == Stage.RELEASED ||
                pBar.Bar_stageState == Stage.RELEASED_NOPOLL)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static void handleInternalEvent(Bar pBar, FlexiBarStub4.barcommadapter.barevents.InternalEvent pEvent)
        {
            int ticks1 = 0;
            int eventTime2 = 0;
            try
            {
                if (pBar.Bar_stageState != Stage.SUSPENDED)
                {
                    //eventTime = 
                    eventTime2 = pEvent.getEventTime(); // time in bar ticks.
                    if (eventTime2 != null)
                    {
                        ticks1 = eventTime2;
                    }

                    //  Gracefully handle case when LogicalBar::LastExternalEventTimeStamp is null
                    long timestamp = myEventTimeCalculator.eventTimeToRealTime(ticks1);
                    //long timestamp = (long)(ticks1);

                    Constants.CmdLogger.Debug(": Event Type: " + pEvent.ToString() + " Event Timestamp: " + timestamp + " DB TimeStamp: " + pBar.Bar_myLastExternalEventTimeStamp);

                    if (pBar.Bar_myLastExternalEventTimeStamp != 0)
                    {
                        if (timestamp > pBar.Bar_myLastExternalEventTimeStamp)
                        {
                            Constants.CmdLogger.Debug(": Handling internal event " + pEvent.ToString() + " timestamp: " + timestamp);
                        }
                        else if (CommQueueManager.getMyGlobalOpts().getUdpBarPollingOn() && pEvent.getEventId() == pBar.Bar_myLastProcessedEventId)
                        {
                            //Help process polled events from a misconfigured bar
                            Constants.CmdLogger.Debug(": Handling internal event " + pBar.Bar_myLastProcessedEventId + " " + pBar.Bar_barId + " " + pEvent.ToString());
                        }
                        else
                        {
                            Constants.CmdLogger.Debug(": Discarding internal event " + pEvent.ToString() + " due to expired external event timestamp!!!");
                            return;
                        }
                    }
                    //NTPS5.BsnsOps.Model.Events.LogicalBar parentLogicalBar = BarProcessMdl.getLogicalBar();
                    if (pBar.Bar_refillReason == null && pBar.Bar_myLastExternalEventTimeStamp == 0L)
                    {
                        pBar.Bar_refillReason = Reason.LAST_VISIT_TOO_OLD;
                    }
                    if (pBar.Bar_myIsInHhuRefillMode != null && !pBar.Bar_myIsInHhuRefillMode && pBar.Bar_refillReason == Reason.REQUIRED || pBar.Bar_refillReason == Reason.LAST_VISIT_TOO_OLD)
                    { //and bar not been initial refill/last visit is long time ago
                        Constants.CmdLogger.Debug(": Not updating Bar " + pBar.Bar_barId + " external timestamp ");
                    }
                    else
                    { //if the bar does not need initial refill or visiting OR the bar has other higher refill reason than LAST_VISIT_TOO_OLD we update the timestamp.
                      // External Timestamp controls if bar comes up for Reason.LAST_VISIT_TOO_OLD (lowest refill priority)
                      //if the bar is either IN refill and IS Reason.REQUIRED or Reason.C OR NOT in refill but other refill reason (Reason.MISSING_PRODUCT etc.)
                        pBar.Bar_myLastExternalEventTimeStamp = (timestamp);
                    }
                    update(pBar, "[LogicalBar : handleInternalEvent]");

                    int gipNumber = pEvent.getGipNumber();
                    int gipAddress = pEvent.getGipAddress();
                    BarPhysicalPlugin targetPlugin = getPlugin(pBar, gipNumber, gipAddress);
                    if (gipNumber == 0 || gipAddress == 0 || targetPlugin == null)
                    {
                        Constants.CmdLogger.Debug(": Discarding internal event " + pEvent.ToString() + " : gip address or number or plugin is null " + pBar.Bar_barId.ToString());
                        return;
                    }

                    if (pBar.Bar_refillReason == Reason.REQUIRED)
                    {
                        Constants.CmdLogger.Debug(": Ignoring internal event due to Initial Refill for bar: " + pBar.Bar_barId);
                        return;
                    }
                    else
                    {
                        Constants.CmdLogger.Debug(": Got BarPhysicalPlugin Type for GIP Number " + gipNumber + " and GIP Address " + gipAddress + " of bar : " + pBar.Bar_barId.ToString());
                        if (pEvent is ShelfEvent)
                        {
                            Constants.CmdLogger.Debug(": [ handleInternalEvent ] Got BarPhysicalPlugin Type for GIP Number" + gipNumber + " and GIP Address " + gipAddress + " and processing sale event for: " + pBar.Bar_barId.ToString());
                        }
                        BarPhysicalPluginPrcsMdl.handleEvent(pEvent, timestamp, pBar, targetPlugin);
                    }

                    //  Always ACK the events received from the bar that sent them (even if mailbagged from another bar
                    acknowledgeEvent(pBar, pEvent.getEventId());

                }
                else
                {
                    Constants.CmdLogger.Debug(": Bar is in Suspended mode so skipping the process for  " + pBar.Bar_barId.ToString());
                }
            }
            catch (Exception e)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(e, "Internal Server Error - handleInternalEvent", e.GetType().FullName);
            }

        }

        private static void handleExternalEvent(Bar pBar, FlexiBarStub4.barcommadapter.barevents.ExternalEvent pEvent, bool mailBagEvent, bool isUnscheduledRefill, int refillerId)
        {
            long timestamp = 0;
            int ticks = 0;
            BarOps brOps = new(Helper.getConfig());
            try
            {
                int eventTime = pEvent.getEventTime(); // time in bar ticks.
                if (eventTime != null)
                {
                    ticks = eventTime;
                }
                timestamp = myEventTimeCalculator.eventTimeToRealTime(ticks);
                if (!mailBagEvent)
                {
                    Constants.CmdLogger.Debug(": Handling external event " + pEvent.ToString() + " timestamp: " + timestamp);
                }
                else
                {
                    Constants.CmdLogger.Debug(": Handling MailbagEvent external event " + pEvent.ToString() + " timestamp: " + timestamp);
                }

                //we want to process refill starts and refill ends in the same area as much as possible to avoid confusion.
                //unfortunately the bars are inconsistent with how they send the refill start and refill end events. Sometimes they come in as internal events
                //therefore they get processed in the handleEvent in BarPhysicalPluginRefill while there are times they come in as an external event so they come through here.
                //The difference of an internal event and an external event is that one has an event ID. This update was made after the JW Marriott San Francisco Refill Issue of 2019

                if (pEvent is barcommadapter.barevents.RefillStartEvent)
                { //Refill Start Event that comes in as an ExternalEvent
                    handleRefillStartEvent(pEvent, isUnscheduledRefill, pBar);
                }

                if (pEvent is barcommadapter.barevents.RefillEndEvent)
                { //Refill End Event that comes in as an ExternalEvent
                    handleRefillEndEvent(pEvent, pBar, isUnscheduledRefill, refillerId);
                }

                if (pEvent is barcommadapter.barevents.AdHocSaleEvent)
                { //Refill End Event that comes in as an ExternalEvent
                    handleAdHocSaleEvent(pEvent, pBar);
                }

                //Location Report Event
                if (pEvent is barcommadapter.barevents.LocationReportEvent)
                {
                    barcommadapter.barevents.LocationReportEvent lrEvent = (barcommadapter.barevents.LocationReportEvent)pEvent;
                    if (pBar.Bar_myIsInHhuRefillMode)
                    {
                        try
                        {
                            BarRefillTracker refillTracker = BarRefillTracker.getBarRefillTracker();
                            if (refillTracker.haveBarShelfEventsOccurredSinceLastRefill(pBar.Bar_barId))
                            { //this checks to see if shelf events have occurred since the last refill time
                                Constants.CmdLogger.Debug(": Location Report Event will be ignored due to newer shelf events. BarRefillTracker.haveBarShelfEventsOccurredSinceLastRefill is TRUE. Location Report Event : " + lrEvent.ToString());
                                Alarm.reportBarRefillEnd(pBar.Bar_barId);
                                pBar.Bar_status = NTPS5.BsnsOps.Model.Events.BarStatus.READY;
                                brOps.UpdateBarStgReset(pBar);
                                //update(pBar, "[LogicalBar : handleExternalEvent LocationReportEvent]");
                                Constants.CmdLogger.Info(refillTracker.ToString());
                                List<sbyte> reportArray = lrEvent.LocationData.ToList();// get the byte array from the event
                                foreach (sbyte dataByte in reportArray)
                                { //convert to searchable list
                                    if (dataByte == (Byte.Parse(Constants.occlusionByte)))
                                    {
                                        handleLocationReportEvent(lrEvent, mailBagEvent, isUnscheduledRefill, pBar);
                                        break;
                                    }
                                }
                                return; //do not process location report events if the bar is already processed
                            }
                        }
                        catch (Exception e)
                        { //Interrupted Exception
                            S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                            DataSet dstDB = new();
                            dstDB = ErrorPublish.ErrorPublish(e, "Internal Server Error - handleExternalEvent", "LogicalBar - handleExternalEvent");
                        }
                        handleLocationReportEvent(lrEvent, mailBagEvent, isUnscheduledRefill, pBar);
                        Constants.CmdLogger.Debug(": Handling LocationReportEvent '" + lrEvent.ToString() + "'");
                    }
                    else
                    {
                        Constants.CmdLogger.Debug(": Not processing location report events");
                    }

                }

                //DND Event
                if (pEvent is DndEvent)
                {
                    handleDndEvent((DndEvent)pEvent, pBar);
                }

                //GRS Event
                if (pEvent is GrsEvent)
                {
                    handleGrsEvent((GrsEvent)pEvent, pBar);
                }

                //Menu Change Event
                if (pEvent is MenuChangeEvent)
                {
                    handleMenuChangeEvent((MenuChangeEvent)pEvent, pBar);
                }

                //  Always ACK the events received from the bar that sent them (even if mailbagged from another bar
                acknowledgeEvent(pBar, pEvent.getEventId());
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - handleExternalEvent", "LogicalBar - handleExternalEvent");
                Constants.CmdLogger.Debug(": " + ex.Message);
            }
        }


        /// <summary>
        /// SMR - 19/08/2023 - MENUCHANGE Event from bar
        /// </summary>
        /// <param name="pEvent"></param>
        /// <param name="pBar"></param>
        /// <exception cref="NotImplementedException"></exception>
        public static void handleMenuChangeEvent(MenuChangeEvent pEvent, Bar pBar)
        {
            long timestamp = 0, ticks = 0, eventTime = 0, barID = 0;
            EventOps evntOps = new(Helper.getConfig());
            Bar lBar = new();
            Room_new? parentRoom = new();
            try
            {
                Constants.CmdLogger.Debug(": handleMenuChangeEvent : MenuChange Event has started for bar " + pBar.Bar_barId);
                eventTime = pEvent.getEventTime(); //time in bar ticks.
                if (eventTime != 0)
                {
                    ticks = eventTime;
                }
                timestamp = myEventTimeCalculator.eventTimeToRealTime(ticks);

                lBar = pBar;

                parentRoom = pBar.Bar_parentRoom;

                //we only process menu change if the current menu is different from the desired menu
                if (pBar.Bar_RmMenu_MenuId != pBar.Bar_DesiredMenuID)
                {
                    //MenuChange event insert
                    Events dndEvent = new Events
                    {
                        Event_Type = "Menu Changed",
                        Event_RoomID = parentRoom.RoomId,
                        Event_RoomNumber = parentRoom.RoomNumber,
                        Event_UserName = "BAR",
                        Event_DoorCode = Constants.none,
                        Event_SafeCode = Constants.none,
                        Event_Desc = "Menu Changed in Bar " + lBar.Bar_barId,
                        Event_CreateTime = DateTime.Now
                    };
                    evntOps.Events_Save(dndEvent);

                    //Process MenuChange Event on server
                    processMenuChange(lBar, true, lBar.Bar_DesiredMenuID, parentRoom.RoomNumber, "BAR");

                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - handleMenuChangeEvent", "LogicalBar - handleMenuChangeEvent");
                Constants.CmdLogger.Error(": " + ex.Message);
            }
        }



        /// <summary>
        /// SMR - 19/07/2023 - DNDEvent From Bar
        /// </summary>
        /// <param name="pEvent"></param>
        public static void handleDndEvent(DndEvent pEvent, Bar pBar)
        {
            long timestamp = 0, ticks = 0, eventTime = 0, barID = 0;
            Bar lBar = new();
            Room_new? parentRoom = new();
            UserOps usrOps = new(Helper.getConfig());
            Users targetUser = new();
            EventOps evntOps = new(Helper.getConfig());
            List<NTPS5.BsnsOps.Model.Events.RoomRefillData> refillDataLst = new();
            BarOps brOps = new(Helper.getConfig());
            try
            {
                barID = pEvent.BarID;

                lBar = LogicalBar.queryByBarId(barID.ToString());

                Constants.CmdLogger.Debug(": DND Event process has started for Bar: " + lBar.Bar_barId);
                eventTime = pEvent.getEventTime(); //time in bar ticks.
                if (eventTime != 0)
                {
                    ticks = eventTime;
                }

                timestamp = myEventTimeCalculator.eventTimeToRealTime(ticks);

                parentRoom = lBar.Bar_parentRoom;

                targetUser = usrOps.GetUserInformation(new Users { UserID = pEvent.UserID })[0];

                if (targetUser.ErrorDesc.Contains("-1"))
                    return;

                //DND event insert
                Events dndEvent = new Events
                {
                    Event_Type = Constants.doNotDisturb,
                    Event_RoomID = parentRoom.RoomId,
                    Event_RoomNumber = parentRoom.RoomNumber,
                    Event_UserName = targetUser.User_FirstName,
                    Event_DoorCode = Constants.none,
                    Event_SafeCode = Constants.none,
                    Event_Desc = Constants.doNotDisturbstring,
                    Event_CreateTime = DateTime.Now
                };
                evntOps.Events_Save(dndEvent);

                //Room Activity insert
                dndEvent = new Events
                {
                    Event_Type = "RoomToCheckUpdateActivity",
                    Event_RoomID = parentRoom.RoomId,
                    Event_RoomNumber = parentRoom.RoomNumber,
                    Event_UserName = targetUser.User_FirstName,
                    Event_DoorCode = Constants.none,
                    Event_SafeCode = Constants.none,
                    Event_Desc = "Changing Recent Activity from " + parentRoom.RoomSts + " to " + Constants.doNotDisturb,
                    Event_CreateTime = DateTime.Now
                };
                evntOps.Events_Save(dndEvent);

                refillDataLst = RoomRefillData.getAllRRDByRoomNumberAndBarId(parentRoom.RoomId, lBar.Barid);

                if (refillDataLst.Count > 0 && !refillDataLst[0].ErrorDesc.Contains("-1"))
                {
                    foreach (NTPS5.BsnsOps.Model.Events.RoomRefillData rrd in refillDataLst)
                    {
                        if (rrd.RRfDt_Status == RoomRefillDataStatus.NOT_VISITED)
                        {
                            rrd.RRfDt_Status = RoomRefillDataStatus.DND;
                            RoomRefillData.updateSingleRoomRefillData(rrd);
                            lBar.Bar_lastRefilled = DateTime.Now;
                            lBar.Bar_refilledBy = pEvent.UserID;
                            //update(lBar, "[LogicalBar : handleDndEvent]");
                            brOps.UpdateBarStgReset(lBar);
                            Constants.CmdLogger.Debug(": DND Event handled for Bar: " + lBar.Bar_barId);
                        }
                        else
                        {
                            Constants.CmdLogger.Debug(": Discarding DND event due to Bar: " + lBar.Bar_barId + " already marked as: " + rrd.RRfDt_Status_str);
                        }
                    }
                }
                Constants.CmdLogger.Debug(": DND Event process has completed for Bar: " + lBar.Bar_barId);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - handleDndEvent", "LogicalBar - handleDndEvent");
                Constants.CmdLogger.Debug(": " + ex.Message);
            }
        }

        /// <summary>
        /// SMR - 19/07/2023 - GRSEvent From Bar
        /// </summary>
        /// <param name="pEvent"></param>
        public static void handleGrsEvent(GrsEvent pEvent, Bar pBar)
        {
            long timestamp = 0, ticks = 0, eventTime = 0, barID = 0;
            Bar lBar = new();
            Room_new? parentRoom = new();
            UserOps usrOps = new(Helper.getConfig());
            Users targetUser = new();
            EventOps evntOps = new(Helper.getConfig());
            List<NTPS5.BsnsOps.Model.Events.RoomRefillData> refillDataLst = new();
            DateTime creationDate = new DateTime();
            BarOps brOps = new(Helper.getConfig());
            try
            {
                eventTime = pEvent.getEventTime(); //time in bar ticks.
                if (eventTime != 0)
                {
                    ticks = eventTime;
                }

                timestamp = myEventTimeCalculator.eventTimeToRealTime(ticks);

                barID = pEvent.getBarID();

                lBar = pBar;

                parentRoom = pBar.Bar_parentRoom;

                targetUser = usrOps.GetUserInformation(new Users { UserID = pEvent.getUserID() })[0];

                if (targetUser.ErrorDesc.Contains("-1"))
                    return;

                try
                {
                    timestamp = getEventTimeCalculator(lBar).eventTimeToRealTime(lBar.Bar_myLastExternalEventTimeStamp);
                    DateTime creationTime = new DateTime(timestamp);
                    String creationString = Formats.dateAndTimeMCSEvents(creationTime);
                    creationDate = Formats.dateAndTimeMCSEvents(creationString);
                }
                catch (Exception e)
                {
                    Constants.CmdLogger.Debug(": Error in getting time during GRSEventHandler" + e.StackTrace); ;
                }

                //DND event insert
                Events grsEvent = new Events
                {
                    Event_Type = Constants.guestRefusedService,
                    Event_RoomID = parentRoom.RoomId,
                    Event_RoomNumber = parentRoom.RoomNumber,
                    Event_UserName = targetUser.User_FirstName,
                    Event_DoorCode = Constants.none,
                    Event_SafeCode = Constants.none,
                    Event_Desc = Constants.doNotDisturbstring + " reported by " + targetUser.User_FirstName,
                    Event_CreateTime = creationDate
                };
                evntOps.Events_Save(grsEvent);

                //Room Activity insert
                grsEvent = new Events
                {
                    Event_Type = "RoomToCheckUpdateActivity",
                    Event_RoomID = parentRoom.RoomId,
                    Event_RoomNumber = parentRoom.RoomNumber,
                    Event_UserName = targetUser.User_FirstName,
                    Event_DoorCode = Constants.none,
                    Event_SafeCode = Constants.none,
                    Event_Desc = "Changing Recent Activity from " + parentRoom.RoomSts + " to " + Constants.guestRefusedService,
                    Event_CreateTime = DateTime.Now
                };
                evntOps.Events_Save(grsEvent);

                refillDataLst = RoomRefillData.getAllRRDByRoomNumberAndBarId(parentRoom.RoomId, lBar.Barid);

                if (refillDataLst.Count > 0 && !refillDataLst[0].ErrorDesc.Contains("-1"))
                {
                    foreach (NTPS5.BsnsOps.Model.Events.RoomRefillData rrd in refillDataLst)
                    {
                        if (rrd.RRfDt_Status == RoomRefillDataStatus.NOT_VISITED)
                        {
                            rrd.RRfDt_Status = RoomRefillDataStatus.GRS;
                            RoomRefillData.updateSingleRoomRefillData(rrd);
                            lBar.Bar_lastRefilled = DateTime.Now;
                            lBar.Bar_refilledBy = pEvent.getUserID();
                            //update(lBar, "[LogicalBar : handleGrsEvent]");
                            brOps.UpdateBarStgReset(lBar);
                            Constants.CmdLogger.Debug(": GRS Event handled for Bar: " + lBar.Bar_barId);
                        }
                        else
                        {
                            Constants.CmdLogger.Debug(": Discarding GRS event due to Bar: " + lBar.Bar_barId + " already marked as: " + rrd.RRfDt_Status_str);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - handleGrsEvent", "LogicalBar - handleGrsEvent");
                Constants.CmdLogger.Debug(": " + ex.Message);
            }
        }

        /// <summary>
        /// SMR - 19/07/2023 - AdhocSale Event
        /// </summary>
        /// <param name="pBarEvent"></param>
        /// <param name="pBar"></param>
        /// <returns></returns>
        public static long handleAdHocSaleEvent(barcommadapter.barevents.BarEvent pBarEvent, Bar pBar)
        {
            long ProcessedCheck = -1;
            userops = new(Helper.getConfig());
            mnuops = new(Helper.getConfig());
            try
            {
                barcommadapter.barevents.AdHocSaleEvent pEvent = (barcommadapter.barevents.AdHocSaleEvent)pBarEvent;
                long timestamp = 0;
                int ticks = 0;
                int eventTime = pEvent.getEventTime(); // time in bar ticks.
                if (eventTime != null)
                {
                    ticks = eventTime;
                }

                timestamp = myEventTimeCalculator.eventTimeToRealTime(ticks);

                int productQty = pEvent.ProductQty;
                int roomID = pEvent.RoomID;
                // we can't assume this room is the same as the one which received the message because of mailbagging.
                Bar br = queryByBarId(pBar.Bar_barId);

                Room_new targetRoom = br.Bar_parentRoom;

                if (targetRoom == null) { return ProcessedCheck; }
                if (targetRoom.ErrorDesc.Contains("-1")) { return ProcessedCheck; }

                Product prd = new();
                prd.PrdId = pEvent.ProductID;

                List<Product> products = new();
                products = mnuops.GetProductInfo(prd);
                prd = products.First();

                Users user = new();
                List<Users> LstUsers = new();
                user.UserID = pEvent.UserID;
                LstUsers = userops.GetUserInformation(user);
                user = LstUsers.First();

                if (CommQueueManager.getMyGlobalOpts().getSystemType().Equals("MCS"))
                {
                    if (CommQueueManager.getMyGlobalOpts().getPmsTransactionType().Equals(Constants.TOTAL_CHECK))
                    {
                        ProcessedCheck = SalePrcsMdl.generateSale(br.Bar_parentRoom, prd, pEvent.ProductQty, user.User_FirstName, true, br, CommQueueManager.getMyGlobalOpts().getNextMcsCheckAndIncrement() is null ? 0 : (long)CommQueueManager.getMyGlobalOpts().getNextMcsCheckAndIncrement(), new BarLocation(), helper_repository.datetimedefault());
                    }
                    else
                    { //INDIVIDUAL_SALE
                        for (int j = 1; j < pEvent.ProductQty; j++)
                        {
                            ProcessedCheck = SalePrcsMdl.generateSale(br.Bar_parentRoom, prd, j, user.User_FirstName, true, br, 0, new BarLocation(), helper_repository.datetimedefault());
                        }
                    }
                }
                else
                { //SmartCube
                    Constants.CmdLogger.Debug(" LogicalBar Ad Hoc Sale for Bar: " + pBar.Bar_barId + " for Product: " + prd.Prd_Name);
                    ProcessedCheck = SalePrcsMdl.generateSale(br.Bar_parentRoom, prd, pEvent.ProductQty, user.User_FirstName, true, br, 0, new BarLocation(), helper_repository.datetimedefault());
                }


            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - handleAdHocSaleEvent", "LogicalBar - handleAdHocSaleEvent");
                Constants.CmdLogger.Debug(": " + ex.Message);
            }
            return ProcessedCheck;
        }

        /**
	 * The refill start marks the beginning of a refill. this.setIsInHhuRefillMode(new Boolean(true)); is the most important line here.
	 * @param pEvent Either a ExternalEvent and BarEvent that gets passed by either tablet or bar.
	 * @param isUnscheduledRefill True if thee refill is an unscheduled refill
	 */
        public static void handleRefillStartEvent(barcommadapter.barevents.BarEvent pEvent, bool isUnscheduledRefill, Bar pBar)
        {
            RefillOps rflOps = new(Helper.getConfig());
            Refill isOpenRefill = null;
            BarRefillTracker refillTracker = BarRefillTracker.getBarRefillTracker();
            try
            {
                if (pEvent is barcommadapter.barevents.RefillStartEvent)
                {
                    Constants.CmdLogger.Debug("[handleRefillStartEvent] : Refill Start Event process has started for this bar " + pBar.Bar_barId);
                    // MGR: NOTE: The RefillStart here seem to be when a refill is actually saved.
                    barcommadapter.barevents.RefillStartEvent sEvent = (barcommadapter.barevents.RefillStartEvent)pEvent;
                    if (sEvent.getBarId() != Convert.ToInt32(pBar.Bar_barId))
                    {
                        pBar = queryByBarId(sEvent.getBarId().ToString());
                    }
                    if (sEvent.getRefillId() == 0)
                    {
                        Room_new rmObj = getParentRoom(pBar);
                        Refillroom refillData = new();

                        //SMR - Currently getting all the Refills and based on RoomID checking for data existance -- Need to optimise it and get only Refill info for a specific bar
                        List<Refill> allRefills = rflOps.GetRefillDataRooms(new Refill { RefillId = 0 });

                        if (allRefills.Count > 0 && !allRefills.First().ErrorDesc.Contains("-1"))
                        {
                            foreach (Refill rf in allRefills)
                            {
                                List<Refillroom> rmInfoLst = rf.Roominfo;

                                if (rmInfoLst != null)
                                {
                                    if (rmInfoLst.Count > 0)
                                    {
                                        rmInfoLst = rmInfoLst.Where(w => w.RflRm_RoomID == rmObj.RoomId && w.RflRm_Sts != 2).ToList();
                                        if (rmInfoLst.Count > 0)
                                        {
                                            isOpenRefill = rf;
                                        }
                                        break;
                                    }
                                }
                            }
                        }

                        if (isOpenRefill != null)
                        {
                            if (isOpenRefill.ErrorDesc.Contains("-1"))
                                isOpenRefill = null;
                        }

                    }
                    else
                    {
                        isOpenRefill = rflOps.GetRefillDataRooms(new Refill { RefillId = sEvent.getRefillId() })[0];
                        if (isOpenRefill.ErrorDesc.Contains("-1"))
                            isOpenRefill = null;
                    }



                    Constants.CmdLogger.Debug(": Refill Plugin processing Refill Start : " + sEvent.ToString());

                    if (isOpenRefill == null && !isUnscheduledRefill)
                    { // if there are no open refills with the ID and the refill is Scheduled
                        //FlexiBarStub4.Helper.Constants.CmdLogger.Debug(": No open refills with reported RefillStartEvent ID: " + sEvent.getRefillId(), Helper.Helper.TracePath);

                        //pBar.Bar_myIsInHhuRefillMode = false;//Set to false to prevent processing data from invalid refill events
                        //LogicalBar.update(pBar);
                        //return;

                        pBar.Bar_myIsInHhuRefillMode = true; //indicates we will process the suceeding RefillEndEvent; the RefillEndEvent has the nested Location Report Events
                                                             // this.initializeRefillTypeIndicators();
                                                             // Room myRoom = getParentRoom(pBar.Bar_barId);
                                                             //myRoom.update();
                    }
                    else if (isOpenRefill == null)
                    {
                        pBar.Bar_myIsInHhuRefillMode = true; //indicates we will process the suceeding RefillEndEvent; the RefillEndEvent has the nested Location Report Events
                                                             // this.initializeRefillTypeIndicators();
                                                             // Room myRoom = getParentRoom(pBar.Bar_barId);
                    }
                    else
                    {
                        if (isOpenRefill.Refill_IsActive != 2)
                        {
                            pBar.Bar_myIsInHhuRefillMode = true; //indicates we will process the suceeding RefillEndEvent; the RefillEndEvent has the nested Location Report Events
                                                                 // this.initializeRefillTypeIndicators();
                                                                 //Room myRoom = getParentRoom(pBar.Bar_barId);
                                                                 //myRoom.update();
                        }
                    }
                    Constants.CmdLogger.Debug(": [handleRefillStartEvent] HHU REFILL MODE : " + pBar.Bar_myIsInHhuRefillMode);
                    initializeRefillTypeIndicators(pBar);
                    update(pBar, "[LogicalBar : handleRefillStartEvent]");
                    Constants.CmdLogger.Debug("[handleRefillStartEvent] : Refill Start Event process has completed for this bar " + pBar.Bar_barId);
                    //refillTracker.updateLastRefillStartForBar(pBar.Bar_barId, (double)sEvent.getEventTime() * 1000);
                    refillTracker.updateLastRefillStartForBar(pBar.Bar_barId, (double)DateTimeOffset.FromUnixTimeMilliseconds((long)sEvent.getEventTime()).ToUnixTimeMilliseconds());
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - handleRefillStartEvent", "LogicalBar - handleRefillStartEvent");
                Constants.CmdLogger.Debug(": Internal Server Error - handleRefillStartEvent");
            }

        }

        /**
	     * There are two types of BarEvents that get sent here. One is a "ExternalEvent" that gets sent from the LogicalBar#handleExternalEvent
	     * The other is a regular "BarEvent" from the BarPhysicalPluginRefill#handleEvent which has a BarId in the event
	     * Here marks whether we process the refill location events for a bar. We do not process a bar that has generated shelf events after being refilled BUT has yet to send the server the refill end events.
	     * @param pEvent Either a ExternalEvent and BarEvent that gets passed by either tablet or bar.
	     */
        public static void handleRefillEndEvent(barcommadapter.barevents.BarEvent pEvent, Bar pBar, bool isUnscheduledRefill, int refillerId)
        {
            EventOps evntOps = new(Helper.getConfig());
            Events evnt = new();
            DateTime creationDate = new DateTime();
            List<NTPS5.BsnsOps.Model.Events.RoomRefillData> refillDataLst = new();
            List<NTPS5.BsnsOps.Model.Events.RoomRefillData> refillDtLstByRefiilID = new();
            UserOps usrOps = new(Helper.getConfig());
            try
            {
                Constants.CmdLogger.Debug("[handleRefillEndEvent] : Refill End Event process has started for this bar " + pBar.Bar_barId);
                if (pEvent is barcommadapter.barevents.RefillEndEvent)
                {
                    Constants.CmdLogger.Debug(": [handleRefillEndEvent] HHU REFILL MODE : " + pBar.Bar_myIsInHhuRefillMode);
                    if (pBar.Bar_myIsInHhuRefillMode)
                    {
                        //SMR - making sure the params bar object is same as Refillstart bar object 
                        //if does not match then - pull latest data from DB
                        //if (RefillBarId != "")
                        //{
                        //    if (RefillBarId != pBar.Bar_barId)
                        //    {
                        //        pBar = queryByBarId(RefillBarId);
                        //    }
                        //}

                        // MGR: NOTE: The RefillEnd here seem to be when a refill is actually saved.
                        barcommadapter.barevents.RefillEndEvent eEvent = (barcommadapter.barevents.RefillEndEvent)pEvent;

                        Constants.CmdLogger.Debug(": Refill Plugin processing Refill End : " + eEvent.ToString());
                        //Alarm.reportBarRefillEnd(this.getBarId());
                        //set the rrd status specifically to NONE; will get updated later if necessary; if newer shelf events occurred, we should at least mark that the room was visited
                        //			this.updateRefillStatus(this.getParentRoom().getRoomNumber(), this.getLastScheduledRefiller(), new Date(), Constants.visitedRefilledNone);//TODO removed -  should be set earlier in the refill, we process refill end events for all test cases
                        try
                        {
                            BarRefillTracker refillTracker = BarRefillTracker.getBarRefillTracker();
                            if (refillTracker.haveBarShelfEventsOccurredSinceLastRefill(pBar.Bar_barId))
                            { //this checks to see if shelf events have occurred since the last refill time
                                Constants.CmdLogger.Debug(": [handleRefillEndEvent] : Refill End Event will be ignored due to newer shelf events. BarRefillTracker.haveBarShelfEventsOccurredSinceLastRefill is TRUE.");
                                //Alarm.reportBarRefillEnd(this.getBarId());
                                if (pBar.Bar_refillReason.Equals(Reason.REQUIRED))
                                {
                                    pBar.Bar_refillReason = (Reason.NO_REASON); //clear initial refill

                                    pBar.Bar_myIsInHhuRefillMode = false;
                                }
                                pBar.Bar_lastRefilled = DateTime.Now;
                                if (Device.LstRefillEvents.ContainsKey(pBar.Bar_barId))
                                    Device.LstRefillEvents.Remove(pBar.Bar_barId);
                                // Device.FirstResetEventFlg = false;                                

                                Constants.CmdLogger.Debug(": [handleRefillEndEvent] REFILL REASON : " + pBar.Bar_refillReason.ToString());

                                update(pBar, "[LogicalBar : handleRefillEndEvent]");
                                //The logic above creates a problem. If the refill events have yet to be reported by a bar but newer shelf events have been
                                //reported to the server for the very same refilled items then the sensors which have been refilled by the attendant is now NOT going to reset to the proper READY state.
                                //This has the potential to lose sales on the sensor as a sale made on one of the non-reset sensors will not generate a sale and the
                                //guest can potentially walk away with having 2 of the same product for the price of 1.
                                //  FlexiBarStub4.Helper.Constants.CmdLogger.Debug(": " + refillTracker.ToString(), Helper.Helper.TracePath);
                            }
                            else
                            {
                                refillTracker.barHasBeenRefilled(pBar.Bar_barId);
                                //OcclusionCheckData.deleteRow(this.barId);
                            }
                            Constants.CmdLogger.Debug(": [handleRefillEndEvent] : " + refillTracker.ToString());

                            if (pBar.Bar_myLockStatus.Equals(BarLockSts.SECURITY_LOCKED) || pBar.Bar_myLockStatus.Equals(BarLockSts.LOCKED))
                            {

                                Events saleEvent = new Events
                                {
                                    Event_Type = "Unlock For Refill",
                                    Event_RoomID = pBar.Bar_parentRoom.RoomId,
                                    Event_RoomNumber = pBar.Bar_parentRoom.RoomNumber,
                                    Event_UserName = Constants.SYSTEM,
                                    Event_DoorCode = Constants.NONE,
                                    Event_SafeCode = Constants.NONE,
                                    Event_Desc = "Bar " + pBar.Bar_barId + " was Unlocked For Refill",
                                    Event_CreateTime = DateTime.Now
                                };
                                evntOps.Events_Save(saleEvent);
                            }

                            evaluateRefillType(ref pBar);

                            if (pBar.Bar_refillReason.Equals(Reason.REQUIRED))
                            {
                                pBar.Bar_refillReason = (Reason.NO_REASON); //clear initial refill

                                pBar.Bar_myIsInHhuRefillMode = false;
                            }

                            try
                            {
                                //long newtimestamp = getEventTimeCalculator(pBar).eventTimeToRealTime(pBar.Bar_myLastExternalEventTimeStamp);
                                //DateTime creationTime = new DateTime(newtimestamp);
                                //String creationString = Formats.dateAndTimeMCSEvents(creationTime);
                                //creationDate = Formats.dateAndTimeMCSEvents(creationString);

                                creationDate = DateTime.Now;
                            }
                            catch (Exception e)
                            {
                                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                                DataSet dstDB = new();
                                dstDB = ErrorPublish.ErrorPublish(e, "Internal Server Error - handleRefillEndEvent", "LogicalBar - handleRefillEndEvent");
                            }

                            // DND case : customer does not wish to be disturbed; for this case, we do not overwrite the DND status
                            // VISITED_REFILLED_SOME case : either partial refill in place or partial refill and the refiller did a partial refill of the bar before the bar was scheduled for refill
                            // VISITED_REFILL_ALL case: similar case to VISITED_REFILLED_SOME but all items were refilled in both scenarios
                            // VISITED_REFILLED case: went into room then attendant backed out or did not refill any items on bar
                            RoomRefillDataStatus status;
                            if (pBar.Bar_currentRefillType == BarRefillType.NONE /*&& !this.getStageStatus().equals(Constants.doNotDisturb) && !this.getStageStatus().equals(Constants.visitedRefilledALL) && !this.getStageStatus().equals(Constants.visitedRefilledSome)*/)
                            {
                                evnt = new Events
                                {
                                    Event_Type = "Bar Refill None",
                                    Event_RoomID = pBar.Bar_parentRoom.RoomId,
                                    Event_RoomNumber = pBar.Bar_parentRoom.RoomNumber,
                                    Event_UserName = pBar.Bar_lastScheduledRefiller,
                                    Event_DoorCode = Constants.NONE,
                                    Event_SafeCode = Constants.NONE,
                                    Event_Desc = "Bar was refilled but no sold products were refilled.",
                                    Event_CreateTime = creationDate
                                };
                                evntOps.Events_Save(evnt);
                                status = RoomRefillDataStatus.VISITED_NOT_REFILLED;
                                //TBD - SMR
                                //RmBarInvntryLocation.resetBarSpecialLocations(pBar);//reset the special locations of a bar only. Do not reset any par levels.
                                //TechnicalBrowserServlet.resetBarSpecialLocations(this.getBarId()); //reset the special locations of a bar only. Do not reset any par levels.
                            }
                            else if (pBar.Bar_currentRefillType == BarRefillType.PARTIAL)
                            {
                                if (isBarFull(pBar.Bar_barId))
                                {
                                    evnt = new Events
                                    {
                                        Event_Type = "Bar Refill All",
                                        Event_RoomID = pBar.Bar_parentRoom.RoomId,
                                        Event_RoomNumber = pBar.Bar_parentRoom.RoomNumber,
                                        Event_UserName = "BAR",
                                        Event_DoorCode = Constants.NONE,
                                        Event_SafeCode = Constants.NONE,
                                        Event_Desc = "Bar was refilled up to par levels, but may not be to capacity.",
                                        Event_CreateTime = creationDate
                                    };
                                    evntOps.Events_Save(evnt);
                                    status = RoomRefillDataStatus.VISITED_REFILLED_ALL;//TODO: refill all for a bar not at capacity?
                                    //TBD - SMR
                                    //TechnicalBrowserServlet.resetBarSpecialLocations(this.getBarId()); //reset the special locations of a bar only. Do not reset any par levels.

                                }
                                else
                                {
                                    evnt = new Events
                                    {
                                        Event_Type = "Bar Refill Some",
                                        Event_RoomID = pBar.Bar_parentRoom.RoomId,
                                        Event_RoomNumber = pBar.Bar_parentRoom.RoomNumber,
                                        Event_UserName = "BAR",
                                        Event_DoorCode = Constants.NONE,
                                        Event_SafeCode = Constants.NONE,
                                        Event_Desc = "Bar was refilled but not all missing products were replaced.",
                                        Event_CreateTime = creationDate
                                    };
                                    evntOps.Events_Save(evnt);
                                    status = RoomRefillDataStatus.VISITED_REFILLED_SOME;//TODO: refill all for a bar not at capacity?
                                    //TBD - SMR
                                    //TechnicalBrowserServlet.resetBarSpecialLocations(this.getBarId()); //reset the special locations of a bar only. Do not reset any par levels.
                                }
                            }
                            else if (pBar.Bar_currentRefillType == BarRefillType.FULL)
                            {
                                evnt = new Events
                                {
                                    Event_Type = "Bar Refill All",
                                    Event_RoomID = pBar.Bar_parentRoom.RoomId,
                                    Event_RoomNumber = pBar.Bar_parentRoom.RoomNumber,
                                    Event_UserName = "BAR",
                                    Event_DoorCode = Constants.NONE,
                                    Event_SafeCode = Constants.NONE,
                                    Event_Desc = "Bar was refilled and all missing products were replaced.",
                                    Event_CreateTime = creationDate
                                };
                                evntOps.Events_Save(evnt);
                                status = RoomRefillDataStatus.VISITED_REFILLED_ALL;
                                InventoryStockManager.resetBarInventory(pBar.Bar_barId, pBar.Bar_lastScheduledRefiller); //reset the par levels of a bar to full level
                                Constants.CmdLogger.Debug("Resetting All Bar " + pBar.Bar_barId + " sensors to READY due to VISITED REFILL ALL RefillEvent. Querying if sales present past the current time: " + SalePrcsMdl.doesBarHaveSalePastDate(pBar, DateTime.Now));
                            }
                            else
                            {
                                evnt = new Events
                                {
                                    Event_Type = "Bar Refill None",
                                    Event_RoomID = pBar.Bar_parentRoom.RoomId,
                                    Event_RoomNumber = pBar.Bar_parentRoom.RoomNumber,
                                    Event_UserName = "BAR",
                                    Event_DoorCode = Constants.NONE,
                                    Event_SafeCode = Constants.NONE,
                                    Event_Desc = "Bar was refilled but no sold products were refilled.",
                                    Event_CreateTime = creationDate
                                };
                                evntOps.Events_Save(evnt);
                                status = RoomRefillDataStatus.VISITED_NOT_REFILLED;
                                //TBD - SMR
                                //TechnicalBrowserServlet.resetBarSpecialLocations(this.getBarId()); //reset the special locations of a bar only. Do not reset any par levels.
                            }

                            updateRefillStatus(pBar, status);

                            pBar.Bar_myIsInHhuRefillMode = false;
                            //Alarm.reportBarRefillEnd(this.getBarId());
                            pBar.Bar_lastRefilled = DateTime.Now;
                            //pBar.Bar_refillReason = Reason.NO_REASON;//we know for sure that the bar was visited at this point
                            Device.LstRefillEvents.Remove(pBar.Bar_barId);
                            // In case of unscheduled refill, there will not be a refiller in our table
                            refillDataLst = RoomRefillData.getAllRRDByRoomNumberAndBarId(pBar.Bar_parentRoom.RoomId, pBar.Barid);
                            Refill myRefill = null;
                            if (refillDataLst.Count > 0 && !refillDataLst[0].ErrorDesc.Contains("-1"))
                            {
                                string userName = Constants.bar;
                                NTPS5.BsnsOps.Model.Events.RoomRefillData? RRD = refillDataLst.Where(one => one.Barid == pBar.Barid && one.RRfDt_IsConfirmed == 0).OrderBy(o => o.RRfDt_Id).FirstOrDefault();
                                if (RRD != null)
                                {
                                    myRefill = new();
                                    //RRD.RRfDt_IsConfirmed = 1;
                                    RRD.RRfDt_Status = status;
                                    Comretvalues cmrt1 = RoomRefillData.updateSingleRoomRefillData(RRD);
                                    if (!cmrt1.Comm_ErrorDesc.Contains("-1"))
                                        Constants.CmdLogger.Debug("Update of RoomRefillData is success for bar: " + pBar.Bar_barId + " with status " + status);
                                    else
                                        Constants.CmdLogger.Debug("Update of RoomRefillData is failed for bar: " + pBar.Bar_barId + " with status " + status);

                                    //Update AttendantRefillEvents - SMR
                                    List<AttendantRefillEvents> LstAttendantRflEvnts = RoomRefillData.getAttenDantRefill(new AttendantRefillEvents { AttdntREnt_RoomID = pBar.Bar_parentRoom.RoomId, AttdntREnt_RefillId = RRD.RefillId });
                                    if (LstAttendantRflEvnts.Count > 0 && !LstAttendantRflEvnts.First().ErrorDesc.Contains("-1"))
                                    {
                                        Constants.CmdLogger.Debug("Attendant activity data are being picked for Room: " + pBar.Bar_parentRoom.RoomId + " and refill id " + RRD.RefillId);
                                        AttendantRefillEvents? AttndRflevnt = LstAttendantRflEvnts.FirstOrDefault(evnt => evnt.AttdntREnt_RoomID == RRD.RoomId && evnt.AttdntREnt_BarId == RRD.Barid && evnt.AttdntREnt_EndTimeStamp.ToString().Contains("0001"));
                                        if (AttndRflevnt != null)
                                        {
                                            Constants.CmdLogger.Debug("Open refill data for Attendant activity is picked for Room: " + pBar.Bar_parentRoom.RoomId + " and refill id " + RRD.RefillId);
                                            AttndRflevnt.AttdntREnt_RoomSts = status;
                                            AttndRflevnt.AttdntREnt_EndTimeStamp = DateTime.Now;
                                            Comretvalues cmrt = RoomRefillData.saveAttendantRefillEvents(new List<AttendantRefillEvents> { AttndRflevnt });
                                            if (!cmrt.Comm_ErrorDesc.Contains("-1"))
                                                Constants.CmdLogger.Debug("Update of AttendantRefillEvent is success for bar: " + pBar.Bar_barId + " with status " + status);
                                            else
                                                Constants.CmdLogger.Debug("Update of AttendantRefillEvent is failed for bar: " + pBar.Bar_barId + " with status " + status);
                                        }
                                        else
                                        {
                                            Constants.CmdLogger.Debug("No Open refill data for Attendant activity for Room: " + pBar.Bar_parentRoom.RoomId + " and refill id " + RRD.RefillId);
                                        }
                                    }
                                    else
                                    {
                                        Constants.CmdLogger.Debug("No Attendant activity data for Room: " + pBar.Bar_parentRoom.RoomId + " and refill id " + RRD.RefillId);
                                    }
                                }
                            }

                            //Update external event timestamp for refill events for a mailbag
                            Constants.CmdLogger.Debug("Updating the lastExternalEventTimeStamp value in DB for this bar " + pBar.Bar_barId);
                            if (pEvent is RefillEndEvent && ((RefillEndEvent)pEvent).getTimestamp() != 0)
                            {
                                pBar.Bar_myLastExternalEventTimeStamp = (((RefillEndEvent)pEvent).getTimestamp());
                            }

                            if (myRefill != null)
                            {
                                //MS-149 - SMR - 01/17/2024 - commented below line
                                //pBar.Bar_refilledBy = (myRefill.Refill_RefillerId);
                                //pBar.Bar_refillReason = (Reason.NO_REASON);
                                pBar.Bar_lastRefilled = DateTime.Now;

                            }
                            //pBar.Bar_myLstSalePrcsdEvntId = 0;
                            //pBar.Bar_myLstSalePrcsdEvntId = 0;
                            //MS-149 - SMR - 01/17/2024 - for scheduled refill - picking user id from refill start event
                            pBar.Bar_refilledBy = refillerId;
                            update(pBar, "[LogicalBar : handleRefillEndEvent]");
                            // Finished processing the most recent refill data, now setting the last refill date, time.
                            BarRefillTracker.getBarRefillTracker().updateLastRefillTimeForBar(pBar.Bar_barId);
                            //empty sale id collector
                            //Device.mySaleIdCollector[pBar.Bar_barId] = new();

                        }
                        catch (Exception ex)
                        { //Interrupted Exception
                            S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                            DataSet dstDB = new();
                            dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - handleRefillEndEvent", "LogicalBar - handleRefillEndEvent");
                            Constants.CmdLogger.Error(": Internal Server Error - handleRefillEndEvent");
                        }
                    }
                    else
                    {
                        Constants.CmdLogger.Debug("Refill Plugin discarding refill end event. Not in a current refill. ");
                    }
                    Constants.CmdLogger.Debug("[handleRefillEndEvent] : Refill End Event process has completed for this bar " + pBar.Bar_barId);
                }
                Device.refilProcessIndicator[pBar.Bar_barId] = false; //refill completes
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - handleRefillEndEvent", "LogicalBar - handleRefillEndEvent");
                Constants.CmdLogger.Error(": Internal Server Error - handleRefillEndEvent");
            }
        }

        public static Bar initializeRefillTypeIndicators(Bar pBar)
        {
            pBar.Bar_currentRefillType = (BarRefillType.NONE);
            numLeftEmpty = 0;
            numRefilled = 0;

            return pBar;
        }

        private static void updateRefillStatus(Bar pBar, RoomRefillDataStatus status)
        {
            List<NTPS5.BsnsOps.Model.Events.RoomRefillData> refillDataLst = new();
            List<NTPS5.BsnsOps.Model.Events.RoomRefillData> refillDtLstByRefiilID = new();
            try
            {
                refillDataLst = RoomRefillData.getAllRRDByRoomNumberAndBarId(pBar.Bar_parentRoom.RoomId, pBar.Barid);
                if (refillDataLst.Count > 0 && !refillDataLst[0].ErrorDesc.Contains("-1"))
                {
                    NTPS5.BsnsOps.Model.Events.RoomRefillData RRD = refillDataLst.Where(one => one.Barid == pBar.Barid && one.RRfDt_IsConfirmed == 0).OrderBy(o => o.RRfDt_Id).FirstOrDefault();
                    if (RRD != null)
                    {
                        if (!CommQueueManager.getMyGlobalOpts().getSystemType().Equals(Constants.mcs)) //SMARTCUBE
                        {
                            //RRD.RRfDt_IsConfirmed = 1; //Confirmed
                            if (status.Equals(RoomRefillDataStatus.VISITED_NOT_REFILLED) && (RRD.RRfDt_Status.Equals(RoomRefillDataStatus.VISITED_REFILLED_ALL) || RRD.RRfDt_Status.Equals(RoomRefillDataStatus.VISITED_REFILLED_SOME)))
                            {
                                ////do not re-write the Refill_All or Refill_Some status when Refill_End event arrives;
                            }
                            else if (status.Equals(RoomRefillDataStatus.NOT_VISITED) && RRD.RRfDt_Status.Equals(RoomRefillDataStatus.DND))
                            {
                                //do not re-write the DND status; a dnd'd room should stay dnd because was already "visited"
                            }
                            else
                            {
                                if (RRD.Barid == pBar.Barid)
                                {
                                    RRD.RRfDt_Status = status;
                                }
                            }
                            RoomRefillData.updateSingleRoomRefillData(RRD);
                            int RefillID = RRD.RefillId;
                            refillDtLstByRefiilID = RoomRefillData.getAllRefillList(RefillID);
                            if (refillDtLstByRefiilID.Count > 0 && !refillDtLstByRefiilID.First().ErrorDesc.Contains("-1"))
                            {
                                foreach (NTPS5.BsnsOps.Model.Events.RoomRefillData rrd in refillDtLstByRefiilID)
                                {
                                    if (rrd.RRfDt_IsConfirmed == 0)
                                        break;
                                }
                            }
                        }
                        else //MCS
                        {
                            //All cases are in place to prevent the refillData from getting overwritten from the roomStatus for certain cases
                            if (status.Equals(RoomRefillDataStatus.NOT_VISITED) && RRD.RRfDt_Status.Equals(RoomRefillDataStatus.DND))
                            {
                                //do not re-write the DND status; a dnd'd room should stay dnd because was already "visited"
                            }
                            else if (status.Equals(RoomRefillDataStatus.NOT_VISITED) && (RRD.RRfDt_Status.Equals(RoomRefillDataStatus.VISITED_NOT_REFILLED) || RRD.RRfDt_Status.Equals(RoomRefillDataStatus.VISITED_REFILLED_SOME) || RRD.RRfDt_Status.Equals(RoomRefillDataStatus.VISITED_REFILLED_ALL)))
                            {
                                //do not override
                            }
                            else if (status.Equals(RoomRefillDataStatus.VISITED_NOT_REFILLED) && (RRD.RRfDt_Status.Equals(RoomRefillDataStatus.VISITED_REFILLED_SOME) || RRD.RRfDt_Status.Equals(RoomRefillDataStatus.VISITED_REFILLED_ALL)))
                            {
                                //do not override
                            }
                            else if (status.Equals(RoomRefillDataStatus.VISITED_REFILLED_SOME) && RRD.RRfDt_Status.Equals(RoomRefillDataStatus.VISITED_REFILLED_ALL))
                            {
                                //do not override
                            }
                            else if (status.Equals(RRD.RRfDt_Status))
                            {
                                //State did no change, no need to update
                            }
                            else
                            {
                                //not_visited => visitedRefilled(none, some, all).
                                if (RRD.Barid == pBar.Barid)
                                {
                                    RRD.RRfDt_Status = (status);
                                    RoomRefillData.updateSingleRoomRefillData(RRD);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - updateRefillStatus", "LogicalBar - updateRefillStatus");
                Constants.CmdLogger.Error(": Internal Server Error - updateRefillStatus");
            }
        }

        /**
	     * Checks the RBIL values of a bar after it has been refilled and updated to see if any of the sensors aren't refilled.
	     * Return true if all product sensors are READY and false if at least one is still missing.
	     * @return
	     */
        private static bool isBarFull(string barID)
        {
            List<RoomBarInventoryLocation> lstRmInvLct = new();
            RmBarInvntryLocation RmBarInvLc = new();
            try
            {
                lstRmInvLct = RmBarInvLc.getAllRoomInventoryLocationByBarId(barID);
                if (lstRmInvLct.Count > 0)
                {
                    int count = lstRmInvLct.RemoveAll(r => r.RmBrInvLc_RmLocSte == LocationState.UNDEFINED
                                                        || r.RmBrInvLc_RmLocSte == LocationState.EXTENDED_PRODUCT
                                                        || r.RmBrInvLc_RmLocSte == LocationState.GUEST_LOCATION
                                                        || r.RmBrInvLc_RmLocSte == LocationState.GUEST_LOCATION_IN_USE);

                    int snsrCount = lstRmInvLct.Count(c => (c.RmBrInvLc_RmLocSte != LocationState.READY));

                    if (snsrCount > 0)
                        return false;
                }

                //foreach (RoomBarInventoryLocation location in lstRmInvLct)
                //{
                //    if ((!location.RmBrInvLc_SensorState.Equals((int)LocationState.UNDEFINED)
                //            || !location.RmBrInvLc_SensorState.Equals((int)LocationState.EXTENDED_PRODUCT)
                //            || !location.RmBrInvLc_SensorState.Equals((int)LocationState.GUEST_LOCATION)
                //            || !location.RmBrInvLc_SensorState.Equals((int)LocationState.GUEST_LOCATION_IN_USE))
                //       && !(location.RmBrInvLc_SensorState.Equals((int)LocationState.READY)
                //            || location.RmBrInvLc_SensorState.Equals((int)LocationState.REPLACED)))
                //    {
                //        return false;
                //    }
                //}
            }
            catch (Exception ex)
            {
                Constants.CmdLogger.Debug(": [isBarFull] : " + "Error while fetching sensorstate info for bar : " + barID);
            }
            return true;
        }


        /*This method is called whenever we get a LOCATION_REPORT event.  This is any change to the shelf states
		during a refill.  This can originate from the bar itself (BarCommQueue) or from the HHU (during synch).*/
        private static void handleLocationReportEvent(barcommadapter.barevents.LocationReportEvent pEvent, bool mailBagEvent, bool isUnscheduledRefill, Bar pBar)
        {
            int shelfIndex = 0, offset = 0;
            BarMdlLogcalPlugin lPluginMdlObj = new();
            List<BarModelLogicalPlugin> lPluginlst = new();
            BarModelLogicalPlugin lPlugin = new();
            List<BarPhysicalPlugin> LstphysicalPlugin = new();
            List<BarPhyPluginIrShelf> LstphysicalIrPlugin = new();
            BarPhysicalPlugin physicalPlugin = new();
            RmBarInvntryLocation RmBarInvLc = new();
            RoomBarInventoryLocation theLocation = new();
            try
            {

                Thread.Sleep(Constants.oneThousand);
                Constants.CmdLogger.Debug(": [handleLocationReportEvent] - Processing Location Report has started for : " + pBar.Bar_barId);
                //SMR - making sure the params bar object is same as Refillstart bar object 
                //if does not match then - pull latest data from DB
                //if (RefillBarId != "")
                //{
                //    if (RefillBarId != pBar.Bar_barId)
                //    {
                //        pBar = queryByBarId(RefillBarId);
                //    }
                //}

                try
                {
                    shelfIndex = Convert.ToInt32(pEvent.Shelf);
                }
                catch (Exception e)
                {
                    return;
                }
                lPluginlst = lPluginMdlObj.GetIrShlfPluginInfo(pBar.Bar_barId);
                if (lPluginlst.Count == 0)
                {
                    return;
                }
                Constants.CmdLogger.Debug(": Got Bar Logical Plugin details " + pBar.Bar_barId);
                lPlugin = lPluginlst.Find(f => f.BarLogPlgn_UnitIndex == shelfIndex);
                if (lPlugin != null)
                {
                    LstphysicalPlugin = BarPhysicalPluginPrcsMdl.GetBarPhyPluginInfoByBarId(pBar.Bar_barId);
                    if (LstphysicalPlugin.Count > 0)
                    {
                        foreach (BarPhysicalPlugin currentPlugin in LstphysicalPlugin)
                        {
                            //LOGGER.trace("examining plugin. plugin gipnumber = " + currentPlugin.getGipNumber() +                                      " number = " + gipNumber + " plugin address = " + currentPlugin.getGipAddress() +                                      " address = " + gipAddress);

                            //fetch physical plugin obj based on selected gipN and GipAddr
                            if (currentPlugin.GipNumber.Equals(lPlugin.BarLogPlgn_GipN) &&
                                currentPlugin.GipAddress.Equals(lPlugin.BarLogPlgn_GipAddr))
                            {
                                physicalPlugin = currentPlugin;
                                break;
                                //LOGGER.debug("found plugin");
                            }
                        }

                        if (physicalPlugin.BarPhy_ChildObj == null)
                        {
                            return;
                        }

                        LstphysicalIrPlugin = (List<BarPhyPluginIrShelf>)physicalPlugin.BarPhy_ChildObj;

                        //List<RoomBarInventory> lstRmInvLct = RmBarInvLc.getAllRoomInventory(aBarObj.Barid);
                        // iterate over each reported location and update the associated roombarinventorylocation and physical
                        // sensor. For each sensor, determine if a void sale , an attendant sale , or other
                        // should be generated. Then set the state to either READY or EMPTY.
                        sbyte[] locationData = pEvent.LocationData;

                        //  Check if we received a full set of sensor statuses and update if necessary
                        if (locationData.Length < lPlugin.BarLogPgn_Depth * lPlugin.BarLogPgn_Width)
                        {
                            locationData = updateLocationDataArray(locationData, lPlugin, pBar);
                        }

                        initializeRoomLocations(pBar);

                        for (int i = 0; i < locationData.Length; i++)
                        {
                            sbyte cellData = locationData[i];
                            ReportedLocationState reportedState = ReportedLocationState.fromCode(cellData);
                            int[] xycoords = lPluginMdlObj.getSensorXY(i + 1, lPlugin); // sensors is indiced starting at one.
                            int x = xycoords[0];
                            int y = xycoords[1];
                            string shelfName = lPlugin.BarLogPlgn_Name;
                            //irSensorList.get(i).setState(reportedState.isPresent() ? Constants.ten : emptyOrdinal); //Update physicalPluginIrSensor after a refill its either Ready (10) or Empty(18)
                            Constants.CmdLogger.Debug(": Processing Location Report [LogicalBar]: " + shelfName + " " + x + " " + y + " " + reportedState + " for Bar: " + pBar.Bar_barId); ;
                            processRoomBarInventoryLocationHhuReport(shelfName, x, y, reportedState, mailBagEvent, isUnscheduledRefill, pBar);

                            if (cellData == 1 || cellData == 3 || cellData == 2)
                            {
                                LstphysicalIrPlugin[i].BarPhyIR_ShlfSnsrState = Convert.ToInt32(FsmState.InnerEnum.READY_TO_SELL);
                            }
                            else if (cellData == 0)
                            {
                                LstphysicalIrPlugin[i].BarPhyIR_ShlfSnsrState = Convert.ToInt32(FsmState.InnerEnum.EMPTY);
                            }

                            // LstphysicalIrPlugin[i].BarPhyIR_ShlfSnsrState = Convert.ToInt32(cellData);
                            BarPhysicalPluginPrcsMdl.updateSingleIRShelf(LstphysicalIrPlugin[i]);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - handleLocationReportEvent", "LogicalBar - handleLocationReportEvent");
                Constants.CmdLogger.Debug(": " + ex.Message);
            }
        }

        public static sbyte[] updateLocationDataArray(sbyte[] locationData, BarModelLogicalPlugin logicalIrPlugin, Bar pBar)
        {
            int counter = 0, totalSensors = 0;
            sbyte[] newLocationData = null;
            try
            {
                BarMdlLogcalPlugin lPluginMdlObj = new();
                totalSensors = logicalIrPlugin.BarLogPgn_Depth * logicalIrPlugin.BarLogPgn_Width;
                newLocationData = new sbyte[totalSensors];

                // Iterate through all sensors we are aware of and update the locationData array for any EXTENDED_PRODUCTS or GLs
                for (int i = 0; i < totalSensors; i++)
                {
                    int[] xycoords = lPluginMdlObj.getSensorXY(i + 1, logicalIrPlugin);
                    int x = xycoords[0];
                    int y = xycoords[1];
                    string shelfName = logicalIrPlugin.BarLogPlgn_Name;
                    Constants.CmdLogger.Debug(": Processing updateLocationDataArray() for shelfName = " + shelfName + " X = " + x + " Y = " + y + " for Bar: " + pBar.Bar_barId);

                    // Get state of sensor
                    LocationState? prevState = getPrevStateOfSensor(shelfName, x, y, pBar);

                    try
                    {
                        if (prevState != null)
                        {
                            if (prevState == LocationState.GUEST_LOCATION || prevState == LocationState.GUEST_LOCATION_IN_USE || prevState == LocationState.EXTENDED_PRODUCT)
                            {
                                // Since these are NULL locations from the Bar's perspective, indicate no change
                                newLocationData[i] = ReportedLocationState.toCode(ReportedLocationState.PRESENT);
                            }
                            else
                            {
                                // Valid location staus from Bar, so interleave it with our updated data array
                                if (counter < locationData.Length)
                                {
                                    newLocationData[i] = locationData[counter++];
                                }
                                else
                                {
                                    Constants.CmdLogger.Debug(": Error - Trying to access past end of locationData array. locationData length = " + locationData.Length);
                                }
                            }
                        }

                    }
                    catch (Exception e)
                    {
                        //Console.WriteLine(e.ToString());
                        //Console.Write(e.StackTrace);
                        Constants.CmdLogger.Error(": [updateLocationDataArray] " + e.Message);
                    }

                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - updateLocationDataArray", "LogicalBar - updateLocationDataArray");
                Constants.CmdLogger.Error(": [updateLocationDataArray] " + ex.Message);
            }
            return newLocationData;
        }

        public static LocationState? getPrevStateOfSensor(string pShelfName, int pX, int pY, Bar pBar)
        {
            bool foundLocation = false;
            RoomBarInventoryLocation theLocation = null;
            LocationState? prevState = null;
            //List<RoomBarInventoryLocation> lstRmInvLct = new();
            RmBarInvntryLocation RmBarInvLc = new();
            try
            {

                theLocation = new RoomBarInventoryLocation
                {
                    RmBrInvLc_BarID = pBar.Barid,
                    RmBrInvLc_BarLocInfo = new BarLocation
                    {
                        BarLoc_ShelfName = pShelfName,
                        BarLoc_PositionX = pX,
                        BarLoc_PositionY = pY
                    }
                };

                theLocation = RmBarInvLc.getPrdSensorState(theLocation);
                if (theLocation.ErrorDesc != "-1")
                    prevState = theLocation.RmBrInvLc_RmLocSte;

                //BarLocationMdlPrc pLocation = new BarLocationMdlPrc(new BarLocation
                //{
                //    BarModel_Name = pBar.BarModel_Name,
                //    BarLoc_ShelfName = pShelfName,
                //    BarLoc_PositionX = pX,
                //    BarLoc_PositionY = pY
                //});
                //lstRmInvLct = RmBarInvLc.getAllRoomInventoryLocationByBarId(pBar.Bar_barId);
                //if (lstRmInvLct.Count > 0 && lstRmInvLct.First().ErrorDesc.Contains("-1"))
                //{
                //    Constants.CmdLogger.Debug(": No Inventory Details Found For Bar: " + pBar.Bar_barId.ToString());
                //    return null;
                //}
                //for (int i = 0; i < lstRmInvLct.Count && !foundLocation; i++)
                //{
                //    RoomBarInventoryLocation currentInventoryLocation = lstRmInvLct[i];
                //    //currentInventoryLocation.MenuLocation.initializeLocation();
                //    BarLocation currentBarLocation = currentInventoryLocation.RmBrInvLc_BarLocInfo;
                //    if (currentBarLocation.Equals(pLocation))
                //    {
                //        Constants.CmdLogger.Debug(": Bar Location is matching with  RoomBarInventoryLocation " + pBar.Bar_barId.ToString());
                //        theLocation = currentInventoryLocation;
                //        foundLocation = true;
                //        break;
                //    }
                //}
                //if (theLocation == null)
                //{
                //    return null;
                //}
                //prevState = theLocation.RmBrInvLc_RmLocSte;
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getPrevStateOfSensor", "LogicalBar - getPrevStateOfSensor");
                Constants.CmdLogger.Debug(": " + ex.Message);
            }
            return prevState;
        }

        // Given a reported location state from an HHU at shelf:x:y, generate a corrective sale or void as necessary and
        // modify the state. Passing in a hashmap consisting of all roombarinventory associated with this room so we 
        // don't have to generate additional database accesses to pull them each time.
        public static void processRoomBarInventoryLocationHhuReport(string pShelfName, int pX, int pY, ReportedLocationState currState, bool mailBagEvent, bool isUnscheduledRefill, Bar pBar)
        {
            bool foundLocation = false;
            RoomBarInventoryLocation theLocation = null;
            LocationState? prevState = null;
            List<RoomBarInventoryLocation> lstRmInvLct = new();
            RmBarInvntryLocation RmBarInvLc = new();
            EventOps evntOps = new(Helper.getConfig());
            SaleOps saleOps = new(Helper.getConfig());
            List<Sale> lstSale = new();
            Sale occlusionCheckData = new();
            bool foundSomethingThatWasNotTheActualProduct = false;
            //BarLocation location = new BarLocation
            //{
            //    BarModel_Name = pBar.BarModel_Name,
            //    BarLoc_ShelfName = pShelfName,
            //    BarLoc_PositionX = pX,
            //    BarLoc_PositionY = pY
            //};
            try
            {
                //BarLocationMdlPrc pLocation = new BarLocationMdlPrc(location);

                RoomBarInventoryLocation newLocation = new RoomBarInventoryLocation
                {
                    RmBrInvLc_BarID = pBar.Barid,
                    RmBrInvLc_BarLocInfo = new BarLocation
                    {
                        BarLoc_ShelfName = pShelfName,
                        BarLoc_PositionX = pX,
                        BarLoc_PositionY = pY
                    }
                };
                theLocation = RmBarInvLc.getSingleRoomInventoryLocationByBarLoc(newLocation);


                //lstRmInvLct = RmBarInvLc.getAllRoomInventoryLocationByBarId(pBar.Bar_barId);
                //if (lstRmInvLct.Count > 0 && lstRmInvLct.First().ErrorDesc.Contains("-1"))
                //{
                //    Constants.CmdLogger.Debug(": No Inventory Details Found For Bar: " + pBar.Bar_barId.ToString());
                //    return;
                //}
                //for (int i = 0; i < lstRmInvLct.Count && !foundLocation; i++)
                //{
                //    RoomBarInventoryLocation currentInventoryLocation = lstRmInvLct[i];
                //    //currentInventoryLocation.MenuLocation.initializeLocation();
                //    BarLocation currentBarLocation = currentInventoryLocation.RmBrInvLc_BarLocInfo;
                //    if (pLocation.Equals(currentBarLocation))
                //    {
                //        Constants.CmdLogger.Debug(": Bar Location is matching with  RoomBarInventoryLocation " + pBar.Bar_barId.ToString());
                //        theLocation = currentInventoryLocation;
                //        foundLocation = true;
                //        break;
                //    }
                //}
                if (theLocation == null)
                {
                    return;
                }

                //theLocation = new RoomBarInventoryLocation
                //{
                //    RmBrInvLc_BarID = pBar.Barid,
                //    RmBrInvLc_BarLocInfo = new BarLocation
                //    {
                //        BarLoc_ShelfName = pShelfName,
                //        BarLoc_PositionX = pX,
                //        BarLoc_PositionY = pY
                //    }
                //};

                //theLocation = RmBarInvLc.getPrdSensorState(theLocation);
                //if (theLocation.ErrorDesc != "-1")
                //    prevState = theLocation.RmBrInvLc_RmLocSte;
                //else
                //    return;
                lock (theLocation)
                {
                    prevState = theLocation.RmBrInvLc_RmLocSte;
                    Constants.CmdLogger.Debug(": Location Report for Shelf: " + pShelfName + " " + pX + " " + pY + " currentState: " + currState + " prevState: " + prevState + " for Bar: " + pBar.Bar_barId + " in Room: " + pBar.Bar_parentRoom.RoomNumber);

                    // Protect any GuestLocation and EXTENDED_PRODUCT reserved sensors
                    if (prevState == LocationState.GUEST_LOCATION || prevState == LocationState.GUEST_LOCATION_IN_USE || prevState == LocationState.EXTENDED_PRODUCT)
                    {
                        Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : Protect any GuestLocation and EXTENDED_PRODUCT reserved sensors");
                        Constants.CmdLogger.Debug(":[Before SaveUpdatedLocationState] 3 Old Sensor state: " + theLocation.RmBrInvLc_RmLocSte);
                        if (/*theLocation.getMenuLocation().getProductName().equalsIgnoreCase(Constants.undefined) && */prevState == LocationState.GUEST_LOCATION_IN_USE)
                        {
                            //Set the GuestLocation to no in use after a refill. Any Guest items should have been removed.
                            theLocation.RmBrInvLc_RmLocSte = (LocationState.GUEST_LOCATION);
                            Constants.CmdLogger.Debug(":[After SaveUpdatedLocationState] 3 New Sensor state: " + theLocation.RmBrInvLc_RmLocSte);
                            RmBarInvLc.SaveUpdatedLocationState(theLocation, LocationState.GUEST_LOCATION, pBar.Bar_barId);
                        }
                        return;
                    }

                    // Update counters to determine refillType
                    if (currState == ReportedLocationState.REMOVED)
                    {
                        Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : Update counters to determine refillType");
                        Events saleEvent = new Events
                        {
                            Event_Type = "Product Removed During Refill",
                            Event_RoomID = pBar.Bar_parentRoom.RoomId,
                            Event_RoomNumber = pBar.Bar_parentRoom.RoomNumber,
                            Event_UserName = "SYSTEM",
                            Event_DoorCode = "NONE",
                            Event_SafeCode = "NONE",
                            Event_Desc = "A valid product at: " + pShelfName + " " + pX + " " + pY + " " + " was removed during refill.",
                            Event_CreateTime = DateTime.Now
                        };
                        evntOps.Events_Save(saleEvent);

                        //eventMap.put(myEvent.getId(), myEvent.getTimeStamp());
                        pBar.Bar_currentRefillType = BarRefillType.PARTIAL;
                    }
                    else if (currState == ReportedLocationState.SOLD_LEFT_EMPTY)
                    {
                        Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : Checking for current state against ReportedLocationState.SOLD_LEFT_EMPTY");
                        numLeftEmpty++;
                    }
                    else if (currState == ReportedLocationState.SOLD)
                    {
                        Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : Checking for current state against ReportedLocationState.SOLD");
                        numRefilled++;
                    }

                    //Unscheduled refill cases
                    if (isUnscheduledRefill)
                    {
                        Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : Unscheduled refill cases");

                        string productName = theLocation.RmBrInvLc_ProdInfo.Prd_Name;
                        if ((prevState == LocationState.READY || prevState == LocationState.REPLACED) && currState == ReportedLocationState.PRESENT)
                        { //Restocking
                            Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : Unscheduled refill cases || Restocking");
                            Constants.CmdLogger.Debug(":[Before SaveUpdatedLocationState] 4 Old Sensor state: " + theLocation.RmBrInvLc_RmLocSte);
                            theLocation.RmBrInvLc_RmLocSte = (LocationState.READY); //after a restocking, all should be ready to vend

                            Constants.CmdLogger.Debug(":[After SaveUpdatedLocationState] 4 New Sensor state: " + theLocation.RmBrInvLc_RmLocSte);
                            RmBarInvLc.SaveUpdatedLocationState(theLocation, LocationState.READY, pBar.Bar_barId);

                            Constants.CmdLogger.Debug(": Restocked product detected for " + productName + " for Bar ID: " + pBar.Bar_barId);
                            return;
                        }// else is a normal Attendant Unscheudled Refill; continue on...
                    }

                    //get sale info from Sensor positions and barmodel id
                    lstSale = saleOps.GetSaleFromXY(new Sale
                    {
                        BarLoc_PositionX = pX,
                        BarLoc_PositionY = pY,
                        BarLoc_ShelfName = pShelfName,
                        BarModelID = pBar.Bar_RmBar_BarModelID,
                        Bar_BarId = pBar.Barid
                    });

                    if (lstSale.Count > 0)
                    {
                        if (!lstSale.First().ErrorDesc.Contains("-1"))
                            occlusionCheckData = lstSale.First();
                    }

                    // check for void sale
                    if (currState == ReportedLocationState.PRESENT || currState == ReportedLocationState.REMOVED)//PRESENT or REMOVED
                    {
                        Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : check for void sale");
                        //SOLD or OCCLUDED or EMPTY (special case for when clear bottle / liquid is not registered by sensor)
                        // this is an invalid sale. Find the last sale in this bar corresponding to this product which
                        // is not voided and void it.
                        if (prevState == LocationState.SOLD || prevState == LocationState.OCCLUDED || prevState == LocationState.EMPTY)
                        {
                            Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : check for void sale || SOLD or OCCLUDED or EMPTY (special case for when clear bottle / liquid is not registered by sensor)");
                            DateTime? lastRefilledDateOfRoom = pBar.Bar_lastRefilled;
                            if (lastRefilledDateOfRoom == null || lastRefilledDateOfRoom.ToString().Contains("0001") || occlusionCheckData.ErrorDesc != null)//if refilling the room for the first time ever
                            {
                                Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : check for void sale || if refilling the room for the first time ever");
                                //fetch the room object based on the check
                                if (!occlusionCheckData.ErrorDesc.Contains("-1"))
                                {
                                    Constants.CmdLogger.Debug(":First time occlusion :  Making Occlusion for Product " + occlusionCheckData.Product_Name + " And for bar [" + pBar.Bar_barId + "] and Shelf Name " + pShelfName + " " + pX + " " + pY);
                                    markOcclusion(occlusionCheckData, pX, pY, pShelfName, pBar);
                                }
                            }
                            else if (lastRefilledDateOfRoom != null && occlusionCheckData.Sale_SaleTimeStamp > (Convert.ToDateTime(lastRefilledDateOfRoom)))//if the timestamp of the check is after the last known refill, we can occlude this check
                            {
                                Constants.CmdLogger.Debug(":Making Occlusion for Product " + occlusionCheckData.Product_Name + " And for bar [" + pBar.Bar_barId + "] and Shelf Name " + pShelfName + " " + pX + " " + pY);
                                markOcclusion(occlusionCheckData, pX, pY, pShelfName, pBar);
                            }
                            else
                            {
                                if (lastRefilledDateOfRoom != null)
                                {
                                    Constants.CmdLogger.Debug(": Attempted to occlude sale id " + occlusionCheckData.SaleId + " but timestamp (" + occlusionCheckData.Sale_SaleTimeStamp + ") is past last known refill date of the room (" + lastRefilledDateOfRoom + ")");
                                }
                                else
                                { // Not the first refill but no previous valid refill.
                                    Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : check for void sale || Not the first refill but no previous valid refill.");
                                    markOcclusion(occlusionCheckData, pX, pY, pShelfName, pBar);
                                }
                            }
                            //  If the previous LocationState is SOLD, that means the attendant replaced the item, so update inventory for return
                            //  If the previous LocationState is OCCLUDED that means the guest replaced the item and we have already processed the inventory change
                            if (prevState != LocationState.OCCLUDED && prevState != LocationState.REPLACED)
                            {
                                Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : check for void sale || If the previous LocationState is SOLD or OCCLUDED");
                                InventoryStockManager.processProductReturned(theLocation.RmBrInvLc_ProdInfo, 1, pBar);
                            }
                        }
                        // Check for/clear BarSaleWhileSecurityLocked and BarVacantSale
                        vacantSaleRecovered(pBar);
                        securityLockSaleRecovered(pBar);
                    }

                    // this is the Corrective Sale block **************************************************************************
                    // this happens when a customer picks up an item and puts something else back
                    // in this case currState will be "SOLD" or "SOLD_LEFT_EMPTY" and prevState will be "REPLACED"
                    // this would happen if a customer tries to 'trick' the bar by taking a coke, and replacing it quickly with
                    // a moldy sandwich.  The qty in the bar before AND after the replacement should be the same, but the sale
                    // always decrements the qty in the bar, so we need to manually bump it back up by one here
                    // NOTE: currState will be SOLD if the attendant had enough product on hand to refill this sensor location
                    // NOTE: currState will be SOLD_LEFT_EMPTY if the attendant left this sensor location empty, but still marked it as "Not Present"

                    // LocationState : READY OR REPLACED
                    // ReportedLocationState: PRESENT OR REMOVED
                    //Logic here: If the bar reports a sensor (See location data array) as SOLD or SOLD_LEFT_EMPTY + db reports the roomLocationState in RBIL as READY (vendable) = Corrective Sale
                    if (!(currState == ReportedLocationState.PRESENT || currState == ReportedLocationState.REMOVED) && (prevState == LocationState.READY || prevState == LocationState.REPLACED))
                    {
                        Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : Corrective Sale block");
                        Product product = theLocation.RmBrInvLc_ProdInfo;
                        if (!product.ErrorDesc.Contains("-1"))
                        {
                            Room_new room = pBar.Bar_parentRoom;
                            if (mailBagEvent)
                            {
                                Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : MailBag true");
                                /*INSPECT MODE CHECK - UPDATE 02/18/2020 "Inspect" means that any sale generated by shelf events on the "inspected" product sensor is meant to be ignored by the server. This is activated by the manager/superuser on products.
                                 * Clear Inspect will allow all sensors for a bar to be listened to once more.
                                 * */
                                //if the sensor is NOT in inspect mode, generate the sale
                                if (theLocation.RmBrInvLc_InspctMde == 1)
                                {
                                    Constants.CmdLogger.Debug(": LogicalBar Corrective MailBag Sale - Processing processRoomBarInventoryLocationChange for shelfName = " + pShelfName + " X = " + pX + " Y = " + pY + " for Bar: " + pBar.Bar_barId + " for Product: " + product.Prd_Name + " oldState: " + prevState + " newState: " + currState);
                                    SalePrcsMdl.generateSale(room, product, 1, "BAR (via Mailbag)", pBar, 0, theLocation.RmBrInvLc_BarLocInfo, helper_repository.datetimedefault());
                                }
                                else
                                {
                                    Constants.CmdLogger.Debug(": LogicalBar Corrective MailBag Sale IGNORED DUE TO INSPECT MODE for shelfName = " + pShelfName + " X = " + pX + " Y = " + pY + " for Bar: " + pBar.Bar_barId + " for Product: " + product.Prd_Name + " oldState: " + prevState + " newState: " + currState);
                                }
                            }
                            else
                            {
                                Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : MailBag false");
                                if (theLocation.RmBrInvLc_InspctMde == 1 && pBar.Bar_refillReason != Reason.REQUIRED)
                                { //if the sensor is NOT in inspect mode, generate the sale
                                    Constants.CmdLogger.Debug(": LogicalBar Corrective Attendant Sale - Processing processRoomBarInventoryLocationChange for shelfName = " + pShelfName + " X = " + pX + " Y = " + pY + " for Bar: " + pBar.Bar_barId + " for Product: " + product.Prd_Name + " oldState: " + prevState + " newState: " + currState);
                                    SalePrcsMdl.generateSale(room, product, 1, "ATTENDANT", pBar, 0, theLocation.RmBrInvLc_BarLocInfo, helper_repository.datetimedefault()); //todo modify for Total Check vs Ind. Sale
                                }
                                else
                                {
                                    Constants.CmdLogger.Debug(": LogicalBar Corrective Attendant Sale IGNORED DUE TO INSPECT MODE for shelfName = " + pShelfName + " X = " + pX + " Y = " + pY + " for Bar: " + pBar.Bar_barId + " for Product: " + product.Prd_Name + " oldState: " + prevState + " newState: " + currState);
                                }
                            }

                            if (!(currState == ReportedLocationState.SOLD_LEFT_EMPTY))
                            { // currState == "SOLD"
                              // here, the attendant had enough stock with them to replace the product, so we adjust stock levels accordingly
                                Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] :  currState == SOLD || here, the attendant had enough stock with them to replace the product, so we adjust stock levels accordingly");
                                InventoryStockManager.processBarRefill(product, 1, room, pBar);
                            }
                            foundSomethingThatWasNotTheActualProduct = true; // set a flag, so that we don't call InventoryStockManager.processReplacementAlreadySold below, which would decrement the hotel qty in stock again... we are already decrementing it here via InventoryStockManager.processBarRefill
                        }
                    }
                    // end Corrective Sale block **********************************************************************************

                    if (currState == ReportedLocationState.SOLD && prevState == LocationState.REPLACED && !foundSomethingThatWasNotTheActualProduct)
                    {
                        Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : the customer returns a product back to the sensor way after the vend time. only decrement the stock");
                        // case where the customer returns a product back to the sensor way after the vend time.
                        // We need to only decrement the stock because at this point, our bar has the right quantity already and a sale has already been generated.
                        InventoryStockManager.processReplacementAlreadySold(theLocation.RmBrInvLc_ProdInfo, 1, pBar);
                    }

                    // reset state and increment product menu location, if necessary. 	
                    LocationState newState = LocationState.EMPTY;

                    //SMR - 01/17/2024 - MS-143 - if prev state is Ready but during refill, product is removed - then mark the sensor state as empty and reduce the quantity in bar
                    if (prevState == LocationState.READY && currState == ReportedLocationState.REMOVED)
                    {
                        Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : if prev state is Ready but during refill, product is removed - then mark the sensor state as empty and reduce the quantity in bar");
                        newState = LocationState.EMPTY;
                        InventoryStockManager.processProductRemoved(theLocation.RmBrInvLc_ProdInfo, 1, pBar);
                    }

                    if (currState == ReportedLocationState.PRESENT || currState == ReportedLocationState.SOLD)
                    {
                        Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : currState == ReportedLocationState.PRESENT || currState == ReportedLocationState.SOLD");

                        // the location state should always be READY if there is currently something on this sensor
                        newState = LocationState.READY;
                        if (!(prevState == LocationState.REPLACED || prevState == LocationState.OCCLUDED))
                        {
                            Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : !(prevState == LocationState.REPLACED || prevState == LocationState.OCCLUDED)");
                            if (theLocation.RmBrInvLc_ExpDt.ToString().Contains("0001-01-01"))
                            {
                                Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : Expiration Date Update");
                                // Set the expiration date from now
                                //SMR - 09/20/2023
                                DateTime currentTime = DateTime.Now;
                                DateTime expirationDate = DateTime.Now;
                                try
                                {
                                    Product prdInfp = theLocation.RmBrInvLc_ProdInfo;
                                    if (prdInfp != null)
                                    {
                                        if (!string.IsNullOrEmpty(prdInfp.Prd_ExprtnPrd) && !prdInfp.Prd_ExprtnPrd.Contains("Never"))
                                        {
                                            int expDayCount = Convert.ToInt32(prdInfp.Prd_ExprtnPrd.Split(' ')[0].Trim()); //get the no of days
                                            theLocation.RmBrInvLc_ExpDt = expirationDate.AddDays(expDayCount);
                                        }
                                    }
                                }
                                catch (Exception ex)//in theory, expiration codes should never be null - this could be tied in based on the bar model of a bar
                                {
                                    Constants.CmdLogger.Debug(": processRoomBarInventoryLocationHhuReport: Error in setting expiration date for Bar " + pBar.Bar_barId);
                                }

                            }
                            if (currState == ReportedLocationState.SOLD)
                            {
                                Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : currState == ReportedLocationState.SOLD || BarRefillType.PARTIAL");
                                InventoryStockManager.processBarRefill(theLocation.RmBrInvLc_ProdInfo, 1, pBar.Bar_parentRoom, pBar);
                                pBar.Bar_currentRefillType = BarRefillType.PARTIAL;
                            }
                            // Special case where a product is marked as occluded by mistake when it was not previously sold.  Should be treated as a normal refill
                            if (prevState == LocationState.EMPTY && currState == ReportedLocationState.PRESENT)
                            {
                                Constants.CmdLogger.Debug(": processRoomBarInventoryLocationHhuReport: Unexpected occlusion reported on refill.  Treating as normal refill to maintain stock quantities.");
                                InventoryStockManager.processBarRefill(theLocation.RmBrInvLc_ProdInfo, 1, pBar.Bar_parentRoom, pBar);
                                pBar.Bar_currentRefillType = BarRefillType.PARTIAL;
                            }
                        }// end !(prevState == LocationState.REPLACED || prevState == LocationState.OCCLUDED)
                        //else if (currState == ReportedLocationState.REMOVED)
                        //{
                        //    newState = LocationState.EMPTY;
                        //    InventoryStockManager.processProductRemoved(theLocation.RmBrInvLc_ProdInfo, 1, pBar);
                        //}
                        else if (prevState == LocationState.REPLACED)
                        {
                            Constants.CmdLogger.Debug(" [processRoomBarInventoryLocationHhuReport] : Change sensor state to Replaced");
                            newState = LocationState.READY;
                        }
                        //SMR - this may not required as there is no occlusion table anymore
                        //if (newState == LocationState.READY && occlusionCheckData != null)
                        //{ //if there is a vendable item on the sensor and there exists an OCD table row for previous item sold
                        //    OcclusionCheckData.deleteRowByBarAndSaleID(this.getBarId(), String.valueOf(occlusionCheckData.getId())); //delete the row from the table because the sensor is ready for vend
                        //}
                    }//end currState == ReportedLocationState.PRESENT || currState == ReportedLocationState.SOLD                    

                    //SMR - 12/09/2023 - during refill, the new state is assigned to main object but yet DB wont update, so creating a new class object having same info with new modified state and locking both new and old sensor state object so that data pointer wont change
                    Constants.CmdLogger.Debug(":[Before SaveUpdatedLocationState] 5 Old Sensor state: " + theLocation.RmBrInvLc_RmLocSte + " For bar " + pBar.Bar_barId);
                    theLocation.RmBrInvLc_RmLocSte = newState;


                    RoomBarInventoryLocation newinvLoction = new RoomBarInventoryLocation
                    {
                        RmBrInvLcId = theLocation.RmBrInvLcId,
                        RmBrInvLc_BrMnuLocId = theLocation.RmBrInvLc_BrMnuLocId,
                        RmBrInvLc_RmLocSte = newState,
                        RmBrInvLc_BarID = theLocation.RmBrInvLc_BarID,
                        RmBrInvLc_ExpLstRfld = theLocation.RmBrInvLc_ExpLstRfld,
                        RmBrInvLc_ExpDt = theLocation.RmBrInvLc_ExpDt,
                        RmBrInvLc_InspctMde = theLocation.RmBrInvLc_InspctMde,
                        BarMenuId = theLocation.BarMenuId,
                        RmBrInvId = theLocation.RmBrInvId
                    };

                    Constants.CmdLogger.Debug(":[After SaveUpdatedLocationState] 5 New Sensor state: " + newinvLoction.RmBrInvLc_RmLocSte + " For bar " + pBar.Bar_barId);

                    Constants.CmdLogger.Debug(":[Before SaveUpdatedLocationState] 5 Modified Sensor state: " + newState + " For bar " + pBar.Bar_barId);
                    lock (newinvLoction)
                    {
                        // RmBarInvLc.SaveUpdatedLocationState(newinvLoction);

                        RmBarInvLc.UpdateSensorStatePostRefill(newinvLoction, newState, pBar.Bar_barId);
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - processRoomBarInventoryLocationHhuReport", "LogicalBar - processRoomBarInventoryLocationHhuReport");
                Constants.CmdLogger.Error(": " + ex.Message);
            }
        }

        /**
         * Consolidates the 2 methods for occluding logic.
         * @param occlusionCheckData		This is a Sale object with data regarding the occluded sale.
         * @param pX						X location of the sensor.
         * @param pY						Y location of the sensor.
         * @param pShelfName				Name of Shelf
         */
        private static void markOcclusion(Sale occlusionCheckData, int pX, int pY, string pShelfName, Bar pBar)
        {
            processCheckOcclusion(occlusionCheckData, pBar);
            // OcclusionCheckData.deleteRow(barId, pX, pY, pShelfName);//remove occluded sale from occlusioncheckdata table
        }

        /**
         * This should be the only method called to process occlusions and occlude a check.
         * @param theSale		Sale whose check will be occluded.
         *                      TODO Possibly revised for Total Check transaction type. - dev cya
         */
        public static void processCheckOcclusion(Sale theSale, Bar pBar)
        {
            EventOps evntOps = new(Helper.getConfig());
            if (theSale != null)
            {
                if (!SalePrcsMdl.isPending(theSale))
                {
                    Constants.CmdLogger.Debug(": voidPostedCheck for " + theSale.Product_Name);
                    SalePrcsMdl.voidPostedCheck(theSale, "HHU", true);
                }
                else
                {
                    Constants.CmdLogger.Debug(": voidCheck for " + theSale.Product_Name);
                    SalePrcsMdl.voidCheck(theSale, "HHU", true);
                }
                // KRTK - 03/08/2024 - MS-305 - Capatalized "check" in event description
                Events saleEvent = new Events
                {
                    Event_Type = "Occlusion",
                    Event_RoomID = pBar.Bar_parentRoom.RoomId,
                    Event_RoomNumber = pBar.Bar_parentRoom.RoomNumber,
                    Event_UserName = "SYSTEM",
                    Event_DoorCode = "NONE",
                    Event_SafeCode = "NONE",
                    Event_Desc = "Product: " + theSale.Product_Name + " with Check no. " + theSale.Sale_McsCheck,
                    Event_CreateTime = DateTime.Now
                };
                evntOps.Events_Save(saleEvent);
            }
        }

        /**
	     * This method centralizes how we initiate a menu change for a bar. FOR SMARTCUBE SYSTEM.
	     * Process both immediate and non-immediate menu change logic
	     * @param referenceBar                This is the bar whose menu will be changed.
	     * @param immediateMenuUpdate        Set true for Immediate and otherwise for Non-immediate menu change.
	     * @param desiredMenu                The menu chosen by the user to set the bar to.
	     * @param roomNumber                The room number of the logical bar.
	     * @param requestingUser            The user requesting the update
	     */
        private static void processMenuChange(Bar lBar, bool immediateMenuUpdate, int bar_DesiredMenuID, string? roomNumber, string requestingUser)
        {
            //BarCmdWrpr brCmdWpr = new();
            //UDPFormatter updFrmtr = new();
            BarOps brOps = new(Helper.getConfig());
            try
            {
                if (immediateMenuUpdate) //this will be always true
                {
                    lBar.Bar_DesiredMenuID = 0;
                    lBar.Bar_RmMenu_MenuId = bar_DesiredMenuID;
                    lBar.Bar_RmMenu_PrfmMenuChng = 0;
                    lBar.Bar_refillReason = Reason.NO_REASON;

                    //write separate bar table update having specific fields only
                    Comretvalues cmrt = brOps.UpdateDesiredMenuChange(lBar);
                    // }

                    //if (cmrt.Comm_ErrorDesc != null && !cmrt.Comm_ErrorDesc.Contains("-1"))
                    //{
                    //lBar.Bar_stageState = Stage.SUSPENDED;
                    //Constants.CmdLogger.Debug(": processMenuChange : Marking bar " + lBar.Bar_barId + " as suspended before internal IR");
                    //update(lBar);

                    //Task.Delay(1000);

                    //Constants.CmdLogger.Debug(": processMenuChange : New menuID is saved for bar " + lBar.Bar_barId);

                    //if (Device.myReleasedBar.Count > 0)
                    //{
                    //    if (Device.myReleasedBar.Contains(lBar))
                    //        Device.myReleasedBar.Remove(lBar);
                    //}

                    //Constants.CmdLogger.Debug(": processMenuChange : Send internal IR command for bar " + lBar.Bar_barId);
                    //Task.Delay(1000);
                    ////Run IR to sync the RoomInventory and par levels for the specific bars
                    //brCmdWpr = new BarCmdWrpr
                    //{
                    //    Token = "rs2wyy5jd",
                    //    BCW_RmIds = lBar.Bar_parentRoom.RoomId.ToString(),
                    //    BCW_CmdTyp = Constants.InitialiseRelease,
                    //    BCW_SkipRfl = 1
                    //};

                    //Task.Factory.StartNew(() =>
                    //{
                    //    updFrmtr.SendBarCommands(brCmdWpr);
                    //}, TaskCreationOptions.AttachedToParent);

                    // Constants.CmdLogger.Debug(": processMenuChange : Send internal IR command for bar " + lBar.Bar_barId + " has been started");


                }
                //else
                //{
                //    lBar.Bar_DesiredMenuID = bar_DesiredMenuID;
                //    lBar.Bar_RmMenu_PrfmMenuChng = 1;
                //    lBar.Bar_RmMenu_MenuId = lBar.Bar_RmMenu_MenuId;
                //    //write separate bar table update having specific fields only
                //    brOps.UpdateDesiredMenuChange(lBar);
                //}
                //update(lBar);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - processMenuChange", "LogicalBar - processMenuChange");
                Constants.CmdLogger.Error(": [LogicalBar - processMenuChange]" + ex.Message);
            }
        }

        public static void addProblem(Problem pProblem, Bar pBar)
        {
            aBarOps = new BarOps(Helper.getConfig());
            try
            {
                if (pBar.Bar_problems != null)
                {
                    pBar.Bar_problems.Add(new BarProblems { BarPrblm_BarId = pBar.Barid, BarPrblm_Bar_Barid = pBar.Bar_barId, BarPrblm_Reason = pProblem });
                }
                else
                {
                    pBar.Bar_problems = new List<BarProblems> { (new BarProblems { BarPrblm_BarId = pBar.Barid, BarPrblm_Bar_Barid = pBar.Bar_barId, BarPrblm_Reason = pProblem }) };
                }

                if (pBar.Bar_problems.Count > 0)
                {
                    Comretvalues cmrt = aBarOps.SvBarProblems(pBar.Bar_problems);
                    Constants.CmdLogger.Debug(": [LogicalBar - addProblem] " + cmrt.Comm_ErrorDesc);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - addProblem", "LogicalBar - addProblem");
                Constants.CmdLogger.Error(": [LogicalBar - addProblem] " + ex.Message);
            }
            //update(pBar, "[LogicalBar : addProblem]");
        }

        public static void evaluateRefillType(ref Bar pBar)
        {
            //  If a product was removed during refill we log an event and REFILL_TYPE will be PARTIAL.
            if (pBar.Bar_currentRefillType != BarRefillType.NONE)
            {
                return;
            }

            if ((numRefilled < 1) && (numLeftEmpty > 0))
            {
                pBar.Bar_currentRefillType = (BarRefillType.NONE);
            }
            else if ((numRefilled > 0) && (numLeftEmpty < 1))
            {
                pBar.Bar_currentRefillType = (BarRefillType.FULL);
            }
            else if ((numRefilled > 0) && (numLeftEmpty > 0))
            {
                pBar.Bar_currentRefillType = (BarRefillType.PARTIAL);
            }
        }

        //public static bool isReleasedPoll(Bar pBar)
        //{
        //    if (pBar.Bar_stageState == Stage.RELEASED)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}

        //public static bool isReleasedNoPoll(Bar pBar)
        //{
        //    if (pBar.Bar_stageState == Stage.RELEASED_NOPOLL)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}

        internal static void setLastResetTime(DateTime date)
        {
            throw new NotImplementedException();
        }

        //public static List<BarPhysicalPlugin> getPlugins(string pBarId)
        //{
        //    _appDflts = FlexiBarStub4.Helper.Helper.getConfig();
        //    aBarOps = new(_appDflts);
        //    List<BarPhysicalPlugin>  LstBarPhyPlgin = aBarOps.GetBarPhysicalPluginDtls(pBarId);
        //    return LstBarPhyPlgin;
        //}

        public static BarPhysicalPlugin getPlugin(Bar pBar, int pGipNumber, int pGipAddress)
        {
            BarPhysicalPlugin result = null;
            //		this.initializePlugins(); 
            if (pGipNumber == null || pGipAddress == null)
            {
                return null;
            }
            string gipNumber = pGipNumber.ToString();
            string gipAddress = pGipAddress.ToString();
            foreach (BarPhysicalPlugin currentPlugin in BarPhysicalPluginPrcsMdl.GetBarPhyPluginInfoByBarId(pBar.Bar_barId))
            {
                if (gipNumber == (currentPlugin.GipNumber).ToString() && gipAddress == (currentPlugin.GipAddress).ToString())
                {
                    result = currentPlugin;
                }
            }
            return result;
        }
        //public static Stage? getStageState()
        //{
        //    return aBarObj.Bar_stageState;
        //}
        //public static void setStageState(Stage pState)
        //{
        //    aBarObj.Bar_stageState = pState;
        //}

        //public static void setdevice(Device physicalDevice)
        //{
        //    Bar_physicalDevice = physicalDevice;
        //}

        //internal static List<Bar> returnReleasedBars(Device d)
        //{
        //    List<Bar> returnList = new List<Bar>();
        //    //List<Bar> allBarList = Bar.returnAllObjects();
        //    //foreach (Bar currentBar in allBarList)
        //    //{
        //    //    if ((currentBar.getStageState() == Stage.RELEASED 
        //    //        || currentBar.getStageState() == Stage.RELEASED_NOPOLL) 
        //    //        && currentBar.getDevice().getId() == d.getId())
        //    //    {
        //    //        returnList.Add(currentBar);
        //    //    }
        //    //}
        //    return returnList;
        //}

        //private static Device getDevice()
        //{
        //    return Bar_physicalDevice;
        //}

        public static void initializePlugins(Bar pBar)
        {
            //Session session = HibernateUtil.getSessionFactory().openSession();
            //session.lock (this, LockMode.NONE);
            //Hibernate.initialize(this.getPlugins());
            //if (this.getPlugins() == null)
            //{
            //    this.setPlugins(new ArrayList<BarPhysicalPlugin>());
            //}
            //session.close();
        }

        //public static bool isWaitingForResetEvent(Bar pBar)
        //{
        //    bool test = false;
        //    if (pBar.Bar_resetState == ResetProcessingState.WAITING_FOR_RESET_EVENT)
        //    {
        //        test = true;
        //    }
        //    return test;
        //}

        //public static bool isProcessingReset(Bar pBar)
        //{
        //    bool test = false;
        //    if (pBar.Bar_resetState == ResetProcessingState.PROCESSING_RESET)
        //    {
        //        test = true;
        //    }
        //    return test;
        //}

        //public static void startReset(Bar pBar)
        //{
        //    //LOGGER.debug("bar " + barId + " start reset");
        //    //setResetState(ResetProcessingState.PROCESSING_RESET);
        //    pBar.Bar_resetState = ResetProcessingState.PROCESSING_RESET;
        //    pBar.Bar_lastResetTime = DateTime.Now;
        //    update(pBar);
        //}

        //public static bool isReleased(Bar pBar)
        //{
        //    if (pBar.Bar_stageState == Stage.RELEASED ||
        //        pBar.Bar_stageState == Stage.RELEASED_NOPOLL)
        //    {
        //        return true;
        //    }
        //    else
        //    {
        //        return false;
        //    }
        //}

        //public static string getStageStateString()
        //{
        //    return aBarObj.Bar_stageState.ToString();
        //}
        //public static Bar getLogicalBar()
        //{
        //    return new();
        //}
        //public static void barCommsFailed(string pBarId)
        //{
        //    Bar currentBar = queryByBarId(pBarId);
        //    commsFailed(currentBar);

        //}
        //public static void addProblem(string pProblemString)
        //{
        //    //if (aBarObj.Bar_problems == null)
        //    //     aBarObj.Bar_problems = new HashSet<string>();
        //    //aBarObj.Bar_problems = pProblemString;
        //}

        private static void commsFailed(Bar pBar)
        {
            if (pBar != null && (getProblems(pBar).FindIndex(w => w.BarPrblm_Reason == Problem.COMM_FAILED) != 0))
            {
                // Alarm.reportBarCommFailure(barId);
                addProblem(Problem.COMM_FAILED, pBar); //reported as comms failed, add problem for logicalbarProblems table
                                                       //update(pBar);
                try
                {
                    long timeInMilli = pBar.Bar_myEventBaseTimeMillis;
                    if (timeInMilli != null && timeInMilli > 0)
                    {
                    }
                    else
                    {
                        // LOGGER.error(Constants.Bar_ID + this.BarId + "CommsDownEvent Comm Failed Creation Date Error");
                    }
                }
                catch (Exception)
                {
                    //LOGGER.error(Constants.Bar_ID + this.BarId + " Comms Down Creation Date Error");

                }
                try
                {
                }
                catch (Exception)
                {
                    //  LOGGER.error(Constants.Bar_ID + this.BarId + " CommsDownEvent creationDate Exception: Invalid date format... Saving new date()");
                }
            }
            //update(pBar, "[LogicalBar : commsFailed]"); //update logical bar
        }



        public static void initializeRoomLocations(Bar pBar)
        {
            //Session session = HibernateUtil.getSessionFactory().openSession();
            //session.update(this);
            //Hibernate.initialize(this.getRoomLocations());
            //if (this.getRoomLocations() == null)
            //{
            //    this.setRoomLocations(new ArrayList<RoomBarInventoryLocation>());
            //}
            //Hibernate.initialize(this.getRoomBarInventoryList());
            //session.close();
        }
        public static void setMisconfigured(Bar pBar)
        {
            //		RoomToCheck.generateRoomToCheck(parentRoom.getRoomNumber(), "Misconfigured");
            // if (aBarObj.Bar_problems != null)
            //getProblems(pBar).Add(new BarProblems { BarPrblm_BarId = pBar.Barid, BarPrblm_Bar_Barid = pBar.Bar_barId, BarPrblm_Reason = Problem.MISCONFIGURED });
            // else
            //    aBarObj.Bar_problems = new HashSet<string> { Problem.MISCONFIGURED.ToString() };
            addProblem(Problem.MISCONFIGURED, pBar);
        }

        public static void removeProblem(Bar pBar, Problem pProblem)
        {
            aBarOps = new BarOps(Helper.getConfig());
            try
            {
                aBarOps.Del_BarProblems(new BarProblems { BarPrblm_Bar_Barid = pBar.Bar_barId, BarPrblm_Reason = pProblem });
                if (getProblems(pBar) != null)
                {
                    int index_barproblem = getProblems(pBar).FindIndex(w => w.BarPrblm_Reason == pProblem);
                    if (index_barproblem != -1) //GP
                    {
                        getProblems(pBar).RemoveAt(index_barproblem);
                    }
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - removeProblem", "");
                Constants.CmdLogger.Error("Internal Server Error - removeProblem");
            }
        }

        //public static void removeProblem(string pProblem)
        //{
        //    if (aBarObj.Bar_problems != null)
        //        aBarObj.Bar_problems = null;
        //}

        //public static bool isTimeBaseInitialized()
        //{
        //    bool result = false;
        //    try
        //    {
        //        if (aBarObj.Bar_myEventBaseTimeTicks != -1)
        //        {
        //            result = true;
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        result = false;
        //    }
        //    return result;
        //}

        public static void barSetTimeBase(string pBarId, int pBaseTicks, long pBaseMillis)
        {
            aBarOps = new BarOps(Helper.getConfig());
            List<Bar> barList = aBarOps.GetBarDtlsByBarId(new Bar { Bar_barId = pBarId });
            if (barList.First().ErrorDesc != null && !barList.First().ErrorDesc.Contains("-1"))
            {
                foreach (Bar currentBar in barList)
                {
                    setTimeBase(currentBar, (int)pBaseTicks, (int)pBaseMillis);
                }
            }
            barList = null;
        }

        public static void timeSynchFailed(Bar pBar)
        {
            addProblem(Problem.TIME_SYNCH_FAILED, pBar);
            Alarm.reportBarTimeSync(pBar.Bar_barId);
        }

        public static void timeSynchRecovered(Bar pBar)
        {
            removeProblem(pBar, Problem.TIME_SYNCH_FAILED);
            Alarm.reportBarEventTimeRecovery(pBar.Bar_barId);
            //update(pBar, "[LogicalBar : timeSynchRecovered]");//update logical bar
        }
        public static EventTimeCalculator getEventTimeCalculator(Bar pBar)
        {
            return myEventTimeCalculator == null ? new EventTimeCalculator(pBar) : myEventTimeCalculator;
        }

        public static void guestLocationInUseAtCheckInRecovered(Bar pBar)
        {
            removeProblem(pBar, Problem.GUEST_LOCATION_IN_USE_AT_CHECKIN);
            //Alarm.reportGuestLocationInUseAtCheckinRecovery(pBar.Bar_barId); 
            Alarm.myBarsGuestLocationInUseAtCheckinSet.Add(pBar.Bar_barId);

        }

        public static void guestLocationInUseAtCheckOutRecovered(Bar pBar)
        {
            removeProblem(pBar, Problem.GUEST_LOCATION_IN_USE_AT_CHECKOUT);

            Alarm.myBarsGuestLocationInUseAtCheckoutSet.Add(pBar.Bar_barId);

        }

        /**
         * Modify the state of the location at shelf:x:y and generate a sale or void or other event as necessary.
         * @param pShelfName		Shelf of bar.
         * @param pX				X location on shelf of bar.
         * @param pY				Y location on shelf of bar.
         * @param pTimestamp		Timestamp of sensor modified.
         * @param pState			State of sensor location.
         */
        public static void processRoomBarInventoryLocationChange(string pShelfName, int pX, int pY, long pTimestamp, LocationState pState, Bar pLogicalBar, HotelModel aHotel)
        {
            Constants.SALELogger.Info(": process RoomBarInventoryLocation Change " + pLogicalBar.Bar_barId.ToString());
            //BarLocation location = new BarLocation
            //{
            //    BarModel_Name = pLogicalBar.BarModel_Name,
            //    BarLoc_ShelfName = pShelfName,
            //    BarLoc_PositionX = pX,
            //    BarLoc_PositionY = pY
            //};
            //Bar_SyncBarIds = new Dictionary<string, int>();
            ////Bar_SyncBarIds.Add("2004", 2004);
            //Bar_SyncBarIds.Add("2005", 2005);
            //int barIdSync = Bar_SyncBarIds[pLogicalBar.Bar_barId.ToString()]; //check if the concurrent map already has this bar id
            //if (barIdSync == null)
            //{
            //    barIdSync = pLogicalBar.Barid;
            //    Bar_SyncBarIds.Add(pLogicalBar.Barid.ToString(), barIdSync); // if not, add it to the concurrent map
            //}
            try
            {
                lock (pLogicalBar)
                { //synchronize on the bar id to prevent database errors for multiple messages processed for the same bar id
                    //BarLocationMdlPrc pLocation = new BarLocationMdlPrc(location);
                    bool foundLocation = false;
                    RmBarInvntryLocation RmBarInvLc = new();
                    RoomBarInventoryLocation theLocation = null;

                    RoomBarInventoryLocation newLocation = new RoomBarInventoryLocation
                    {
                        RmBrInvLc_BarID = pLogicalBar.Barid,
                        RmBrInvLc_BarLocInfo = new BarLocation
                        {
                            BarLoc_ShelfName = pShelfName,
                            BarLoc_PositionX = pX,
                            BarLoc_PositionY = pY
                        }
                    };
                    theLocation = RmBarInvLc.getSingleRoomInventoryLocationByBarLoc(newLocation);
                    if (theLocation == null)
                    {
                        Constants.CmdLogger.Debug(": No Inventory Details Found For Bar: " + pLogicalBar.Bar_barId.ToString());
                        return;
                    }

                    //List<RoomBarInventoryLocation> lstRmInvLct = RmBarInvLc.getAllRoomInventoryLocationByBarId(pLogicalBar.Bar_barId);

                    //if (lstRmInvLct.Count > 0 && lstRmInvLct.First().ErrorDesc.Contains("-1"))
                    //{
                    //    Constants.CmdLogger.Debug(": No Inventory Details Found For Bar: " + pLogicalBar.Bar_barId.ToString());
                    //    return;
                    //}
                    //for (int i = 0; i < lstRmInvLct.Count && !foundLocation; i++)
                    //{
                    //    RoomBarInventoryLocation currentInventoryLocation = lstRmInvLct[i];
                    //    //currentInventoryLocation.getMenuLocation().initializeLocation();
                    //    BarLocation currentBarLocation = currentInventoryLocation.RmBrInvLc_BarLocInfo;
                    //    if (pLocation.Equals(currentBarLocation))
                    //    {
                    //        Constants.SALELogger.Info(": Bar Location is matching with  RoomBarInventoryLocation " + pLogicalBar.Bar_barId.ToString());
                    //        theLocation = currentInventoryLocation;
                    //        foundLocation = true;
                    //        break;
                    //    }
                    //}

                    // Ignore null location as well as extended product locations
                    if (theLocation == null || theLocation.RmBrInvLc_RmLocSte == null || theLocation.RmBrInvLc_RmLocSte == LocationState.EXTENDED_PRODUCT)
                    {
                        Constants.SALELogger.Info(": Ignoring LocationChange Event due to NULL LOCATION or EXTENDED_PRODUCT Location" + pLogicalBar.Bar_barId.ToString());
                        return;
                    }

                    if (CommQueueManager.getMyGlobalOpts().getIsEnabledGuestLocations())
                    {
                        Constants.SALELogger.Info(": Processing Guest Location" + pLogicalBar.Bar_barId.ToString());
                        pState = processRoomBarInventoryGuestLocation(pState, theLocation);
                    }

                    LocationState oldState = (LocationState)theLocation.RmBrInvLc_RmLocSte;

                    if (oldState == LocationState.SOLD)
                    {
                        Constants.SALELogger.Info(": Sensor state is already SOLD for bar " + pLogicalBar.Bar_barId.ToString());
                    }

                    if (theLocation.RmBrInvLc_InspctMde != 1 && !pLogicalBar.Bar_myIsInHhuRefillMode) //Inspect Off => 1
                    { //If the location is in inspect mode and the bar isnt currently being refilled
                      //Occlusions only happen during a refill
                        if (pState == LocationState.OCCLUDED || pState == LocationState.REPLACED)
                        {
                            theLocation.RmBrInvLc_RmLocSte = (LocationState.READY); //setting to occluded means that something is ready on the sensor
                        }
                        else if (pState == LocationState.SOLD)
                        {
                            theLocation.RmBrInvLc_RmLocSte = (pState); //We will ignore an inspect mode sale - 1/28/2020 Discussion with Chris N,
                        }
                    }
                    else
                    {
                        theLocation.RmBrInvLc_RmLocSte = (pState);//every other case should be respected
                    }


                    if (((oldState == LocationState.READY) || (oldState == LocationState.REPLACED)) && (pState == LocationState.SOLD))
                    {
                        // Product was taken and NOT put back
                        bool validRefillTime = false;
                        Room_new room = pLogicalBar.Bar_parentRoom;
                        if (pLogicalBar.Bar_lastRefilled != null)
                        {
                            validRefillTime = true;
                        }
                        // add check in a bit: Only execute sale if there is a refill time greater than zero.
                        Product product = theLocation.RmBrInvLc_ProdInfo;
                        if ((product != null) && validRefillTime)
                        {
                            /*INSPECT MODE CHECK - UPDATE 02/18/2020 "Inspect" means that any sale generated by shelf events on the "inspected" product sensor is meant to be ignored by the server. This is activated by the manager/superuser on products.
                             * Clear Inspect will allow all sensors for a bar to be listened to once more.
                             * @See Logicalbar:RoombarInventoryLocation :: setInspectModeOn() - dev cya
                             * */
                            if (theLocation.RmBrInvLc_InspctMde == 1)
                            { //if the sensor is NOT in inspect mode, generate the sale
                              //(below) volume: 1 product sold. BAR is the source of the sale (aka user).
                                if (pLogicalBar.Bar_refillReason.Equals(Reason.REQUIRED))
                                {
                                    Constants.SALELogger.Info(": [LogicalBar : processRoomBarInventoryLocationChange] - Initial refill required. Sale for Bar: " + pLogicalBar.Bar_barId.ToString() + " shelfName = " + pShelfName + " X = " + pX + " Y = " + pY + " Ignored. eventtype is : Sale Event ");
                                }
                                else
                                {
                                    long saleId = SalePrcsMdl.generateSale(room, product, 1, "BAR", pLogicalBar, 0, theLocation.RmBrInvLc_BarLocInfo, helper_repository.datetimedefault()); //todo modify for Total Check vs Ind. Sale

                                    Constants.CmdLogger.Debug(":[Before SaveUpdatedLocationState] 7 Old Sensor state: " + theLocation.RmBrInvLc_RmLocSte);
                                    theLocation.RmBrInvLc_RmLocSte = LocationState.SOLD;

                                    Constants.CmdLogger.Debug(":[After SaveUpdatedLocationState] 7 New Sensor state: " + theLocation.RmBrInvLc_RmLocSte);
                                    RmBarInvLc.SaveUpdatedLocationState(theLocation, LocationState.SOLD, pLogicalBar.Bar_barId);

                                    //OcclusionCheckData saleLocation = new OcclusionCheckData(this.getBarId(), pShelfName, pX, pY, saleId);
                                    //saleLocation.save();

                                    Constants.SALELogger.Info(": LogicalBar Bar Reported Sale - Processing processRoomBarInventoryLocationChange for shelfName = " + pShelfName + " X = " + pX + " Y = " + pY + " for Bar: " + pLogicalBar.Bar_barId.ToString() + " for Product: " + product.Prd_Name + " oldState: " + oldState + " newState: " + pState);
                                }
                            }
                            else
                            {
                                Constants.SALELogger.Info(": LogicalBar Bar Reported Sale IGNORED DUE TO INSPECT MODE for shelfName = " + pShelfName + " X = " + pX + " Y = " + pY + " for Bar: " + pLogicalBar.Bar_barId.ToString() + " for Product: " + product.Prd_Name + " oldState: " + oldState + " newState: " + pState);
                            }
                        }
                    }
                    if ((oldState == LocationState.SOLD) && ((pState == LocationState.REPLACED) || (pState == LocationState.OCCLUDED)))
                    {
                        // Product was put back after vend time
                        bool validRefillTime = false;

                        Room_new room = getParentRoom(pLogicalBar);
                        if (pLogicalBar.Bar_lastRefilled != null)
                        {
                            validRefillTime = true;
                        }

                        Constants.CmdLogger.Debug(":[Before SaveUpdatedLocationState] 9 Old Sensor state: " + theLocation.RmBrInvLc_RmLocSte);
                        theLocation.RmBrInvLc_RmLocSte = pState;

                        Constants.CmdLogger.Debug(":[After SaveUpdatedLocationState] 9 New Sensor state: " + theLocation.RmBrInvLc_RmLocSte);
                        RmBarInvLc.SaveUpdatedLocationState(theLocation, pState, pLogicalBar.Bar_barId);

                        // add check in a bit: Only execute sale if there is a refill time greater than zero.
                        Product product = theLocation.RmBrInvLc_ProdInfo;
                        if ((product != null) && validRefillTime)
                        {
                            InventoryStockManager.processProductReturned(product, 1, pLogicalBar);
                            Constants.SALELogger.Info(": LogicalBar - Processing processRoomBarInventoryLocationChange for shelfName = " + pShelfName + " X = " + pX + " Y = " + pY + " for Bar: " + pLogicalBar.Bar_barId.ToString() + " for Product: " + product.Prd_Name + " oldState: " + oldState + " newState: " + pState);
                        }
                    }
                    if ((oldState == LocationState.READY) && ((pState == LocationState.REPLACED) || (pState == LocationState.OCCLUDED)))
                    {

                        Constants.CmdLogger.Debug(":[Before SaveUpdatedLocationState] 11 Old Sensor state: " + theLocation.RmBrInvLc_RmLocSte);
                        if (theLocation.RmBrInvLc_InspctMde != 1 && !pLogicalBar.Bar_myIsInHhuRefillMode)// Inspect Mode Off => 1
                        {
                            pState = (LocationState.READY);
                            theLocation.RmBrInvLc_RmLocSte = pState; // additional guard to prevent an inspected sensor from being set to Replaced or Occluded
                        }
                        else
                        {
                            theLocation.RmBrInvLc_RmLocSte = (pState); // Product was put back before vend time : REPLACEMENT
                        }

                        Constants.CmdLogger.Debug(":[After SaveUpdatedLocationState] 11 New Sensor state: " + theLocation.RmBrInvLc_RmLocSte);
                        RmBarInvLc.SaveUpdatedLocationState(theLocation, pState, pLogicalBar.Bar_barId);

                        Product product = theLocation.RmBrInvLc_ProdInfo;

                        if (product != null)
                        {
                            Constants.SALELogger.Info(": LogicalBar - Processing processRoomBarInventoryLocationChange for shelfName = " + pShelfName + " X = " + pX + " Y = " + pY + " for Bar: " + pLogicalBar.Bar_barId.ToString() + " for Product: " + product.Prd_Name + " oldState: " + oldState + " newState: " + pState);
                        }
                    }
                    //update(pLogicalBar, "[LogicalBar : processRoomBarInventoryLocationChange");
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - processRoomBarInventoryLocationChange", "");
                Constants.SALELogger.Error("Internal Server Error - processRoomBarInventoryLocationChange");
            }

        }

        public static LocationState processRoomBarInventoryGuestLocation(LocationState pState, RoomBarInventoryLocation theLocation)
        {
            // Decide the state based on RBIL state (differentiate between GL and Returned
            if (theLocation.RmBrInvLc_RmLocSte == LocationState.GUEST_LOCATION || theLocation.RmBrInvLc_RmLocSte == LocationState.GUEST_LOCATION_IN_USE)
            {
                if (pState == LocationState.EMPTY)
                {
                    pState = LocationState.GUEST_LOCATION;
                }
                else
                {
                    pState = LocationState.GUEST_LOCATION_IN_USE;
                }
            }
            else
            { //fall through case for all normal sensor states.
                if (pState == LocationState.OCCLUDED)
                {
                    return LocationState.OCCLUDED;
                }
            }
            return pState;
        }

        /** WARNING: This method also deviates from the pattern by  using an update just as
         * securityLockSale() does, for the same reasons set out there.
         */
        public static void tooManySales(Bar pBar)
        {
            if (getProblems(pBar).FindIndex(f => f.BarPrblm_Reason != Problem.TOO_MANY_SALES) > 0)
            {
                addProblem(Problem.TOO_MANY_SALES, pBar);
                Alarm.reportTooManySales(pBar.Bar_barId);
                //update(pBar, "LogicalBar : tooManySales");
            }
        }

        public static List<BarProblems> getProblems(Bar pBar)
        {
            if (pBar.Bar_problems == null)
            {
                pBar.Bar_problems = new List<BarProblems>();
            }
            return pBar.Bar_problems;
        }

        /**
         * Used to find out what kind of BarEvent is being discarded for logging/debugging purposes.
         * Can simply be used to find out what kind of event is in text format.
         * @param pEvent	Bar Event
         * @return			String description for logging the passed down event.
         */
        private static string returnEventTypeDescription(barcommadapter.barevents.BarEvent pEvent)
        {
            string returnText = "";
            if (pEvent is barcommadapter.barevents.AdHocSaleEvent)
            {
                returnText = " AdHocSaleEvent ";
            }
            else if (pEvent is barcommadapter.barevents.BarNotUsedEvent)
            {
                returnText = " BarNotUsedEvent ";
            }
            else if (pEvent is barcommadapter.barevents.BluetoothFaultEvent)
            {
                returnText = " BluetoothFaultEvent ";
            }
            else if (pEvent is barcommadapter.barevents.ConfigEvent)
            {
                returnText = " ConfigEvent ";
            }
            else if (pEvent is barcommadapter.barevents.DndEvent)
            {
                returnText = " DndEvent ";
            }
            else if (pEvent is barcommadapter.barevents.DoorEvent)
            {
                returnText = " DoorEvent ";
            }
            else if (pEvent is barcommadapter.barevents.LocationReportEvent)
            {
                returnText = " LocationReportEvent ";
            }
            else if (pEvent is barcommadapter.barevents.MenuChangeEvent)
            {
                returnText = " MenuChangeEvent ";
            }
            else if (pEvent is barcommadapter.barevents.MisconfiguredEvent)
            {
                returnText = " MisconfiguredEvent ";
            }
            else if (pEvent is barcommadapter.barevents.PowerEvent)
            {
                returnText = " PowerEvent ";
            }
            else if (pEvent is barcommadapter.barevents.ProductRefillEvent)
            {
                returnText = " ProductRefillEvent ";
            }
            else if (pEvent is barcommadapter.barevents.ProductUpdateEvent)
            {
                returnText = " ProductUpdateEvent ";
            }
            else if (pEvent is barcommadapter.barevents.RefillEndEvent)
            {
                returnText = " RefillEndEvent ";
            }
            else if (pEvent is barcommadapter.barevents.RefillStartEvent)
            {
                returnText = " RefillStartEvent ";
            }
            else if (pEvent is barcommadapter.barevents.RefillEvent)
            {
                barcommadapter.barevents.RefillEvent rEvent = (barcommadapter.barevents.RefillEvent)pEvent;
                if (rEvent.isRefillStartEvent())
                {
                    returnText = " RefillStartEvent ";
                }
                else if (rEvent.isRefillEndEvent())
                {
                    returnText = " RefillEndEvent ";
                }
            }
            else if (pEvent is barcommadapter.barevents.ResetEvent)
            {
                returnText = " ResetEvent ";
            }
            else if (pEvent is barcommadapter.barevents.SafeEvent)
            {
                returnText = " SafeEvent ";
            }
            else if (pEvent is barcommadapter.barevents.SaleCorrectionEvent)
            {
                returnText = " SaleCorrectionEvent ";
            }
            else if (pEvent is barcommadapter.barevents.ShelfEvent)
            {
                returnText = " ShelfEvent ";
            }
            return returnText;
        }

        /** WARNING: This method also deviates from the pattern by  using an update just as
         * securityLockSale() does, for the same reasons set out there.
         */
        public static void vacantSaleRecovered(Bar pBar)
        {
            Constants.CmdLogger.Debug(" [vacantSaleRecovered] :Recover the vacant sale from Alarm and bar problem");
            removeProblem(pBar, Problem.VACANT_SALE);
            Alarm.reportBarVacantSaleRecovery(pBar.Bar_barId);
            //update(pBar, "LogicalBar : vacantSaleRecovered"); //GP
        }

        public static void securityLockSaleRecovered(Bar pBar)
        {
            Constants.CmdLogger.Debug(" [vacantSaleRecovered] :Recover the security lock sale from Alarm and bar problem");
            removeProblem(pBar, Problem.SECURITY_LOCK_SALE);
            Alarm.reportBarSecurityLockedSaleRecovery(pBar.Bar_barId);
            //update(pBar, "[LogicalBar : securityLockSaleRecovered]");
        }

        /// <summary>
        /// Inline mysql statement to be called during bar info update from register cmd handle message
        /// SMR - 04-22-2024 - Implemented 3 tries if deadlock occurs
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static bool updateDuringRegstr(Bar pBar)
        {
            bool updtFlg = true;
            int maxTries = 3;
            int retryCount = 0;

            while (retryCount < maxTries)
            {
                try
                {
                    string connectionString = Helper.getConfig().ConnectionStrings.DBConnection.ToString();
                    string query = "UPDATE Bar SET Bar_ipAddress=@IpAddres,Bar_lastResetTime=@ResetTime WHERE Bar_barId =@BarID";

                    using (MySqlConnection mySqlConnection = new MySqlConnection(connectionString))
                    {
                        mySqlConnection.Open();

                        using MySqlCommand mySqlCommand = new MySqlCommand(query, mySqlConnection);
                        mySqlCommand.CommandText = query;
                        mySqlCommand.Parameters.AddWithValue("@IpAddres", pBar.Bar_ipAddress);
                        mySqlCommand.Parameters.AddWithValue("@ResetTime", pBar.Bar_lastResetTime);
                        mySqlCommand.Parameters.AddWithValue("@BarID", pBar.Bar_barId);
                        mySqlCommand.ExecuteNonQuery();
                        Constants.CmdLogger.Debug(": [updateDuringRegstr : LogicalBar] " + "[RegisterBarWebMesg : handleMessage] updated successfully for bar: " + pBar.Bar_barId);
                    }
                    commsRecovered(pBar);
                    break;
                }
                catch (Exception ex)
                {
                    S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                    DataSet dstDB = new();
                    if (ex is MySqlException)
                    {
                        MySqlException excsqlDB = (MySqlException)ex;
                        if (excsqlDB.Number == 1213)
                        {
                            dstDB = ErrorPublish.ErrorPublish(excsqlDB, "", "Retry Internal Server Error - updateDuringRegstr" +  retryCount.ToString(), false);
                            updtFlg = false;
                            retryCount++;
                        }
                        else
                        {
                            dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - updateDuringRegstr", ex.GetType().FullName);
                            updtFlg = false;
                            break;
                        }
                    }
                    else
                    {
                        dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - updateDuringRegstr", ex.GetType().FullName);
                        updtFlg = false;
                        break;
                    }                    
                }
            }
            return updtFlg;
        }

        /// <summary>
        /// Inline mysql statement to be called during bar info insert from register cmd handle message
        /// </summary>
        /// <param name="pBar"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static bool insertDuringRegstr(Bar pBar)
        {
            bool insrtFlg = true;
            int maxTries = 3;
            int retryCount = 0;

            while (retryCount < maxTries)
            {
                try
                {
                    string connectionString = Helper.getConfig().ConnectionStrings.DBConnection.ToString();
                    string datetime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    int bar_Status = 9;
                    int stageState = 1;

                    using (MySqlConnection mySqlConnection = new MySqlConnection(connectionString))
                    {
                        StringBuilder stringBuilder = new StringBuilder(" INSERT INTO Bar(Bar_barId, Bar_ipAddress, Bar_lastResetTime, Bar_status, Bar_stageState, Bar_CurrentTimeStamp) VALUES(@BarID, @BarIPAddrs, @BarLstRest, @BarSts, @BarStgSt, @BarCrntTm );");

                        mySqlConnection.Open();
                        using MySqlCommand mySqlCommand = new MySqlCommand(stringBuilder.ToString(), mySqlConnection);
                        mySqlCommand.CommandText = stringBuilder.ToString();
                        mySqlCommand.Parameters.AddWithValue("@BarID", pBar.Bar_barId);
                        mySqlCommand.Parameters.AddWithValue("@BarIPAddrs", pBar.Bar_ipAddress);
                        mySqlCommand.Parameters.AddWithValue("@BarLstRest", datetime);
                        mySqlCommand.Parameters.AddWithValue("@BarSts", bar_Status);
                        mySqlCommand.Parameters.AddWithValue("@BarStgSt", stageState);
                        mySqlCommand.Parameters.AddWithValue("@BarCrntTm", datetime);
                        mySqlCommand.ExecuteNonQuery();
                        Constants.CmdLogger.Debug(": [insertDuringRegstr : LogicalBar] " + "[RegisterBarWebMesg : handleMessage] Inserted successfully for bar: " + pBar.Bar_barId);
                    }
                    break;
                }
                catch (Exception ex)
                {
                    S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                    DataSet dstDB = new();
                    if (ex is MySqlException)
                    {
                        MySqlException excsqlDB = (MySqlException)ex;
                        if (excsqlDB.Number == 1213)
                        {
                            dstDB = ErrorPublish.ErrorPublish(excsqlDB, "", "Retry Internal Server Error - insertDuringRegstr" + retryCount.ToString(), false);
                            insrtFlg = false;
                            retryCount++;
                        }
                        else
                        {
                            dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - insertDuringRegstr", ex.GetType().FullName);
                            insrtFlg = false;
                            break;
                        }
                    }
                    else
                    {
                        dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - insertDuringRegstr", ex.GetType().FullName);
                        insrtFlg = false;
                        break;
                    }
                }
            }
            return insrtFlg;
        }

        /// <summary>
        /// SMR - 04-22-2024 - Specified method to get Bar info during registration
        /// </summary>
        /// <param name="pBarId"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public static Bar getBarInfoDuringReg(string pBarId)
        {
            Bar rBar = new();
            aBarOps = new(Helper.getConfig());
            try
            {
                rBar = aBarOps.GetBardetailsDuringReg(pBarId);
            }
            catch(Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - getBarInfoDuringReg", "LogicalBar - getBarInfoDuringReg");
            }
            return rBar;
        }
    }
}
