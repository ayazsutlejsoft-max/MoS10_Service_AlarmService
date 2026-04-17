using NTPS5.BsnsOps.Model;
using ReportsBsnsOps;
using S5NTP.ErrorPublisher;
using System.Data;

namespace FlexiBarStub4.utility
{
    /// <summary>
    /// Class to generate DailyReport and Maintainance Report every day at a defined time [Picked from Global Options] if GlbOpn_EnbleAutmtedMntnceReprts is enabled
    /// </summary>
    class DailyReportCheck
    {
        public void CheckStatus_org()
        {
            // AutoResetEvent autoEvent = (AutoResetEvent)stateInfo;
            ReportsOps rptOps = new(CommQueueManager.getBarConfig());
            try
            {
                //if (CommQueueManager.getMyGlobalOpts().getEnableAutomatedMaintenanceReport())
                //{
                string[] reporttime = appConfigParams.DAILYREPORTTIME.Split(",");
                //SMR - 08/09/2024 - 
                //Run the daily report every midnight by (00:00:03)
                //irrespective of the time set in global option
                int hours = int.Parse(reporttime[0]);
                int minutes = int.Parse(reporttime[1]);
                int seconds = int.Parse(reporttime[2]);
                TimeSpan t = new TimeSpan(hours, minutes, seconds);
                //TimeSpan.TryParseExact(CommQueueManager.getMyGlobalOpts().getHotel().GlbOpn_AutmtedMntnceRprtRnTme_str, @"hh\:mm\:ss", CultureInfo.InvariantCulture, out t);
                //TimeSpan.TryParseExact("2024-08-14 13:45:00", @"hh\:mm\:ss", CultureInfo.InvariantCulture, out t);

                TimeSpan timeUntilTarget = t - DateTime.Now.TimeOfDay;

                if (timeUntilTarget <= TimeSpan.Zero)
                {
                    // t has already passed, so check if it is within 31 mins of t
                    TimeSpan timeSinceTarget = DateTime.Now.TimeOfDay - t;
                    if (timeSinceTarget <= TimeSpan.FromMinutes(Convert.ToDouble(appConfigParams.DailyRptErrorRange)))
                    {
                        Comretvalues cmrt = rptOps.DailyMaintanceReportSave();
                        if (cmrt.Comm_ErrorDesc != null && !cmrt.Comm_ErrorDesc.Contains("-1"))
                        {
                            Constants.TGRLogger.Debug("[ DailyMaintanceReportSave ] - Daily Maintenance Report for " + DateTime.Now + " has been generated and saved to DB");
                        }
                        else
                        {
                            Constants.TGRLogger.Debug("[ DailyMaintanceReportSave ] - Daily Maintenance Report for " + DateTime.Now + " has failed");
                        }
                    }
                    else
                    {
                        Constants.TGRLogger.Debug("[ DailyMaintanceReportSave ] - the time to generate daily report i.e. " + timeSinceTarget.ToString() + " is beyound the wait period according to the value defined for DailyRptErrorRange in config file, so it is skipped the process");
                    }
                }
                else
                {
                    Constants.TGRLogger.Debug("[ DailyMaintanceReportSave ] - Daily Maintenance Report is not generated as timeUntilTarget " + timeUntilTarget.ToString() + " is greater than 0");
                }
                //}
            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - CheckStatus", this.GetType().Name);
            }
        }

        public bool CheckStatus()
        {
            bool resultFlag = false;
            // AutoResetEvent autoEvent = (AutoResetEvent)stateInfo;
            ReportsOps rptOps = new(CommQueueManager.getBarConfig());
            try
            {
                Constants.TGRLogger.Debug("[ DailyMaintanceReportSave ] - CheckStatus method is called at " + DateTime.Now );
                //if (CommQueueManager.getMyGlobalOpts().getEnableAutomatedMaintenanceReport())
                //{
                string[] reporttime = appConfigParams.DAILYREPORTTIME.Split(",");
                //SMR - 08/09/2024 - 
                //Run the daily report every midnight by (00:00:03)
                //irrespective of the time set in global option
                int hours = int.Parse(reporttime[0]);
                int minutes = int.Parse(reporttime[1]);
                int seconds = int.Parse(reporttime[2]);
                TimeSpan t = new TimeSpan(hours, minutes, seconds);
                //TimeSpan.TryParseExact(CommQueueManager.getMyGlobalOpts().getHotel().GlbOpn_AutmtedMntnceRprtRnTme_str, @"hh\:mm\:ss", CultureInfo.InvariantCulture, out t);
                //TimeSpan.TryParseExact("2024-08-14 13:45:00", @"hh\:mm\:ss", CultureInfo.InvariantCulture, out t);

                TimeSpan timeUntilTarget = t - DateTime.Now.TimeOfDay;

                if (timeUntilTarget <= TimeSpan.Zero)
                {
                    // t has already passed, so check if it is within 31 mins of t
                    TimeSpan timeSinceTarget = DateTime.Now.TimeOfDay - t;
                    if (timeSinceTarget <= TimeSpan.FromMinutes(Convert.ToDouble(appConfigParams.DailyRptErrorRange)))
                    {
                        for(int i = 0; i < 3; i++)
                        {
                            Comretvalues cmrt = rptOps.DailyMaintanceReportSave();
                            if (cmrt.Comm_ErrorDesc != null && !cmrt.Comm_ErrorDesc.Contains("-1"))
                            {
                                //resultFlag = true;
                                Constants.TGRLogger.Debug($"[ DailyMaintanceReportSave ] - Daily Maintenance Report for { DateTime.Now } has been generated and saved to DB in the attempt {i}");
                                break;
                            }
                            else
                            {
                                Constants.TGRLogger.Debug($"[ DailyMaintanceReportSave ] - Daily Maintenance Report for {DateTime.Now} has failed in the attempt {i }");
                            }
                        }
                        // KRTK - 09/15/2025 - Need to set resultFlag to true always. If not it may try to generate daily report again and again even after multiple consistent failures. 
                        resultFlag = true;
                    }
                    else
                    {
                        Constants.TGRLogger.Debug("[ DailyMaintanceReportSave ] - the time to generate daily report i.e. " + timeSinceTarget.ToString() + " is beyound the wait period according to the value defined for DailyRptErrorRange in config file, so it is skipped the process");
                    }
                }
                else
                {
                    Constants.TGRLogger.Debug("[ DailyMaintanceReportSave ] - Daily Maintenance Report is not generated as timeUntilTarget " + timeUntilTarget.ToString() + " is greater than 0");
                }
                //}
            }

            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - CheckStatus", this.GetType().Name);
                Constants.TGRLogger.Error("[ DailyMaintanceReportSave ] - Due to exception we are terminating generation of daily report");
                resultFlag = true;
            }
            return resultFlag;
        }
    }
}
