using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.TaskScheduler;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.ErrorPublisher;
using System.Data;
using System.Net;

namespace FlexiBarStub4.utility
{
    /// <summary>
    /// Class to Run the KeepAlive messaging in a timely manner.
    /// Runs a scheduler which activates every defined time period [AppConfig: KPALIVETMR]
    /// </summary>
    public static class KeepAliveTask
    {
        public static async Task taskKeepAliveAsync()
        {
            MyScheduler.IntervalInMinutes(DateTime.Now.Hour, DateTime.Now.Minute + 1, Helper.KpAlvCntr,
            () =>
            {
                TriggerKeepAliveMsg();
            });
        }

        private static async void TriggerKeepAliveMsg()
        {
            try
            {
                await keepAlive().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - TriggerKeepAliveMsg", ex.GetType().FullName);
                Constants.ConfigLogger.Error(": [TriggerKeepAliveMsg : KeepAliveTask] " + ex.Message);
            }
        }

        #region KeepAliveOps
        /// <summary>
        /// Picks all Bar info from DB and sends HelloCmd to EtherNet bars and GetStatus command to both Wifi and Ethernet
        /// Every alternative commands, the wait time is picked from global options
        /// </summary>
        /// <returns></returns>
        private static async Task keepAlive()
        {
            BarOps barOps = new(Helper.getConfig());
            BarMdlLogcalPlugin lPluginMdlObj = new();
            long currentTime = DateTimeHelper.CurrentUnixTimeMillis();
            //List<LogicalBar> allBars = LogicalBar.returnAllObjects();
            List<Bar> allBars = new();
            try
            {
                allBars = barOps.GetAllBarInfoForBarStageState(new Bar { Bar_stageState = Stage.DEFAULT });  // Device.myAllBars; //
                if (allBars.Count > 0)
                {
                    if (allBars.First().Barid > 0)
                    {
                        foreach (Bar bar in allBars)
                        {
                            await Task.Factory.StartNew(async () =>
                            {
                                if (bar.Bar_myLastExternalEventTimeStamp != 0)
                                {
                                    if (bar.Bar_stageState != Stage.SUSPENDED && !String.IsNullOrEmpty(bar.Bar_barId))
                                    { // a bar can send us a message and still be in AWAITING_ACTIVE always send a hello message
                                        if (bar.Bar_myIsEthernetCapable && !String.IsNullOrEmpty(bar.Bar_ipAddress))
                                        {
                                            Constants.KeepAliveLogger.Debug("| Max threshold reached for bar: " + bar.Bar_barId + " with address: " + bar.Bar_ipAddress + " | Last bar event timestamp:  " + bar.Bar_myLastExternalEventTimeStamp + ". Sending Hello! to bar.");
                                            IPEndPoint inetAddress = new IPEndPoint(IPAddress.Parse(bar.Bar_ipAddress), 0);
                                            //HelloWebMesg helloMsg = new HelloWebMesg(bar.Bar_barId, inetAddress);

                                            IPCommCmd ipMsg = new IPCommCmd(bar.Bar_barId, new HelloCmd());
                                            if (ipMsg != null && inetAddress != null)
                                            {
                                                BarCommQueue_SS.addOutstandingBarCommand(bar.Bar_barId, ipMsg, inetAddress, new CommandStatus { barId = bar.Bar_barId, status = StatusValue.GENERATED_MESSAGE, room = bar.Bar_barId }, "Hello Command");
                                                await CommQueueManager.getMyUpdLink().SendKeepAlive(ipMsg, inetAddress).ConfigureAwait(false);
                                            }
                                        }
                                        if (CommQueueManager.getMyGlobalOpts().getSendKeepAlivePlugins())
                                        {
                                            //  Also specifically check the status of the CommPlugin
                                            List<BarModelLogicalPlugin> lPlugin = barOps.GetAllLogicalPluginInfoFrBarId(bar.Bar_barId);
                                            int gip, address = 0;
                                            if (lPlugin.Count != 0)
                                            {
                                                foreach (BarModelLogicalPlugin currentPlugin in lPlugin)
                                                {
                                                    if (currentPlugin.BarLogPlgn_PluginType != null && (currentPlugin.BarLogPlgn_PluginType == "xportCommPlugin" || currentPlugin.BarLogPlgn_PluginType == "wiportCommPlugin"))
                                                    {
                                                        gip = currentPlugin.BarLogPlgn_GipN;
                                                        address = currentPlugin.BarLogPlgn_GipAddr;

                                                        //GetPluginStatusWebMesg newStatusMesg = null;
                                                        if (!String.IsNullOrEmpty(bar.Bar_ipAddress))
                                                        {
                                                            Constants.KeepAliveLogger.Debug("| Max threshold reached for bar: " + bar.Bar_barId + " with address: " + bar.Bar_ipAddress + " | Last bar event timestamp:  " + bar.Bar_myLastExternalEventTimeStamp + ". Sending KeepAlive ! to bar.");
                                                            //newStatusMesg = new GetPluginStatusWebMesg(bar.Bar_barId, new IPEndPoint(IPAddress.Parse(bar.Bar_ipAddress), 0), gip, address, null);
                                                            //CommQueueManager.getMyBarCommQueue().webPut(newStatusMesg); //directly put the message

                                                            SendToPhysicalCmd physCmd = null;
                                                            physCmd = new SendToPhysicalCmd(Convert.ToInt32(bar.Bar_barId), gip, address, new GetStatusCmd());
                                                            IPCommCmd ipMsg = new IPCommCmd(bar.Bar_barId, physCmd);
                                                            BarCommQueue_SS.addOutstandingBarCommand(bar.Bar_barId, ipMsg, new IPEndPoint(IPAddress.Parse(bar.Bar_ipAddress), 0), new CommandStatus { barId = bar.Bar_barId, status = StatusValue.GENERATED_MESSAGE, room = bar.Bar_barId }, "Keep Alive Status(GipN:" + gip + ",GipA:" + address + ")");
                                                            await CommQueueManager.getMyUpdLink().SendKeepAlive(ipMsg, new IPEndPoint(IPAddress.Parse(bar.Bar_ipAddress), 0)).ConfigureAwait(false);
                                                        }
                                                    }
                                                }
                                            }
                                            lPlugin = new();
                                        }
                                    }
                                }
                            }, TaskCreationOptions.DenyChildAttach).ConfigureAwait(false);

                            await Task.Delay(Convert.ToInt32(CommQueueManager.getMyGlobalOpts().getKeepAliveThreadSleep())).ConfigureAwait(false); //move sleep between hello and getPlugin status to allow time for reply
                        }
                    }
                }
            }
            catch (Exception e)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(e, "Internal Server Error - KeepAlive", e.GetType().FullName);
                Constants.CmdLogger.Error("Error found in Keep Alive: " + e.Message);
            }
        }
        #endregion
    }
}
