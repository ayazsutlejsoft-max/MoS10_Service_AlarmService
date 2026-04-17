using ConfigurationBsnsOps;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using FlexiBarStub4.TaskScheduler;
using iText.Html2pdf;
using iText.IO.Image;
using iText.Kernel.Events;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout.Properties;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using ReportsBsnsOps;
using S5NTP.ErrorPublisher;
using S5NTP.ResourcesBsnsOps;
using System.Data;
using System.Text;
using Cell = DocumentFormat.OpenXml.Spreadsheet.Cell;
using Color = DocumentFormat.OpenXml.Spreadsheet.Color;
using Document = iText.Layout.Document;
using Draw = DocumentFormat.OpenXml.Drawing;
using DrwSprdSht = DocumentFormat.OpenXml.Drawing.Spreadsheet;
using Image = iText.Layout.Element.Image;
using Rectangle = iText.Kernel.Geom.Rectangle;
using SysDraw = System.Drawing;

namespace FlexiBarStub4.utility
{
    public class BarLockTrigger
    {
        public static bool flag = false;

        public static byte checker = 0;

        public static DateTime dt = new();

        public static List<Bar> LstBar = new();



        public static BarOps bro = new(CommQueueManager.getBarConfig());

        public static byte prev = 0;

        public static bool methodLockCheck = false;

        private static Timer globalTimer;
        private static Timer barLockTimer;
        private static Timer dailyReportTimer;
        private static Timer monthlyReportTimer;

        public static Timer timer_dailyreport;
        public static Timer timer_MySQLBackUp;
        public static Timer timer_monthlyreport;
        public static Timer timer_BarLockUnLock;
        public static Timer timer_AutomaticBarReset;

        public static DateTime? BarLockUnLock_timeofTrigger;

        private static int? BarLockUnLock_Status;

        private static EmailOptions emailOptions;

        private static ApplicationDefaults appDfts = CommQueueManager.getBarConfig();

        // KRTK - 02/16/2024 - Will be used during automated report generation to print from and to date or just date
        private static bool dateRangeFlg = false;

        // KRTK - 02/17/2024 - Added as per Backup options CR
        public static BackupOptions backupOptions;
        public static async Task BarLockTriggerSystem()
        {
            string[] reporttime = appConfigParams.DAILYREPORTTIME.Split(",");
            int hours = int.Parse(reporttime[0]);
            int minutes = int.Parse(reporttime[1]);
            int seconds = int.Parse(reporttime[2]);

            DailyReportTrigger(hours, minutes, DailyReportGenCall, false);
            Constants.TGRLogger.Debug("[BarLockTriggerSystem] - DailyReportTrigger called");
            MonthlyReportTrigger();
            Constants.TGRLogger.Debug("[BarLockTriggerSystem] - MonthlyReportTrigger called");
            Auto_Reprts_Method();
            Constants.TGRLogger.Debug("[BarLockTriggerSystem] - Auto_Reprts_Method called");
            MySQLBackUpTrigger();
            Constants.TGRLogger.Debug("[BarLockTriggerSystem] - MySQLBackUpTrigger called");
        }

        /// <summary>
        /// GP - Gets Next Day with hours, minutes, seconds.
        /// </summary>
        /// <param name="hours"></param>
        /// <param name="minutes"></param>
        /// <param name="seconds"></param>
        /// <returns></returns>
        public static DateTime GetNextDay(int hours, int minutes, int seconds)
        {
            DateTime dateTime_now = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds);

            DateTime datetime_tom;

            if (dateTime_now.Month >= 12 && dateTime_now.Day >= DateTime.DaysInMonth(dateTime_now.Year, dateTime_now.Month))
            {
                datetime_tom = new DateTime(dateTime_now.Year + 1, 1, 1, dateTime_now.Hour, dateTime_now.Minute, dateTime_now.Second);

            }
            else if (dateTime_now.Day >= DateTime.DaysInMonth(dateTime_now.Year, dateTime_now.Month))
            {
                datetime_tom = new DateTime(dateTime_now.Year, dateTime_now.Month + 1, 1, dateTime_now.Hour, dateTime_now.Minute, dateTime_now.Second);

            }
            else
            {
                datetime_tom = new DateTime(dateTime_now.Year, dateTime_now.Month, dateTime_now.Day + 1, dateTime_now.Hour, dateTime_now.Minute, dateTime_now.Second);

            }



            return datetime_tom;
        }

        #region DailyReportTask
        /// <summary>
        /// GP - 27/6/2023 - Timer to trigger Daily report
        /// </summary>
        public static void DailyReportTrigger_org()
        {
            try
            {
                Constants.TGRLogger.Debug("[ DailyReportTrigger ] - DailyReportTrigger method initiated -- ");
                //string[] reporttime = CommQueueManager.getMyGlobalOpts().getHotel().GlbOpn_AutmtedMntnceRprtRnTme_str.Split(":");
                string[] reporttime = appConfigParams.DAILYREPORTTIME.Split(",");
                //int hours = int.Parse(reporttime[0]);
                //int minutes = int.Parse(reporttime[1]);
                //int seconds = int.Parse(reporttime[2]);

                //SMR - 08/09/2024 - 
                //Run the daily report every midnight by (23:59:59)
                //irrespective of the time set in global option
                int hours = int.Parse(reporttime[0]);
                int minutes = int.Parse(reporttime[1]);
                int seconds = int.Parse(reporttime[2]);

                TimeSpan interval_Trigger;
                TimeSpan interval_duetime;

                //if (CommQueueManager.getMyGlobalOpts().getEnableAutomatedMaintenanceReport())
                //{
                Constants.TGRLogger.Debug("[ DailyReportTrigger ] - Global Option 'GlbOpn_EnbleAutmtedMntnceReprts' is enabled ");
                interval_duetime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds) - DateTime.Now;
                TimeSpan Error_interval = TimeSpan.FromMinutes(-30);

                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - timer to start by {hours}:{minutes}:{seconds} ");

                if (interval_duetime < TimeSpan.Zero)
                {
                    if (interval_duetime < Error_interval)
                    {
                        //interval_duetime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, hours, minutes, seconds) - DateTime.Now;//TimeSpan.FromDays(1) + interval;
                        interval_duetime = GetNextDay(hours, minutes, seconds) - DateTime.Now;//TimeSpan.FromDays(1) + interval;
                    }
                    else
                    {
                        interval_duetime = TimeSpan.Zero;
                    }
                }
                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - timer interval due time is {interval_duetime}");

                //interval_Trigger = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, hours, minutes, seconds) - new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds);
                interval_Trigger = GetNextDay(hours, minutes, seconds) - new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds);

                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - timer trigger time is {interval_Trigger}");
                //}
                //else
                //{
                //    interval_duetime = Timeout.InfiniteTimeSpan;
                //    interval_Trigger = Timeout.InfiniteTimeSpan;

                //}


                if (timer_dailyreport == null)
                {
                    timer_dailyreport = new Timer(x =>
                    {
                        Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - timer initiated at {DateTime.Now.ToString("dd:MM:yyyy HH:mm:ss")}");
                        var dailyReportCheck = new DailyReportCheck();


                        for (int count = 1; count < 4; count++)
                        {
                            bool resultflag = dailyReportCheck.CheckStatus();
                            if (resultflag)
                            {
                                //Thread.Sleep(1000);
                                Constants.TGRLogger.Debug("[ DailyReportTrigger : CheckStatus ] - Daily report check is done");

                                TimeSpan interval_duetime_Check = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds) - DateTime.Now;
                                if (interval_duetime_Check < TimeSpan.FromSeconds(1))
                                {
                                    //TimeSpan interval_Duetime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, hours, minutes, seconds) - DateTime.Now;//TimeSpan.FromDays(1) + interval;
                                    TimeSpan interval_Duetime = GetNextDay(hours, minutes, seconds) - DateTime.Now;//TimeSpan.FromDays(1) + interval;
                                                                                                                   //TimeSpan interval_Trigger = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, hours, minutes, seconds) - new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds);
                                    TimeSpan interval_Trigger = GetNextDay(hours, minutes, seconds) - new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds);
                                    timer_dailyreport.Change(interval_Duetime, interval_Trigger);

                                    Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - timer values are changed. Interaval time: {interval_Duetime} and Timer Trigger time: {interval_Trigger}");
                                }
                                break;
                            }
                            else
                            {
                                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - Daily report data is not generated in this attempt no  {count}; going for another attempt");
                            }
                        }

                    }, null, interval_duetime, interval_Trigger);
                }
                else
                {
                    Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - timer value is not null so changing the Interaval time: {interval_duetime} and Timer Trigger time: {interval_Trigger}");
                    timer_dailyreport.Change(interval_duetime, interval_Trigger);
                }
            }
            catch (Exception ex)
            {
                //S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                //DataSet dstDB = new();
                //dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": Internal Server Error - DailyReportTrigger");

            }

        }

        /// <summary>
        /// SMR - 01/24/2025 - 
        /// Initiates the daily report generation process and logs the event.
        /// Reads the configured daily report execution time(DAILYREPORTTIME) from appConfigParams and parses it into hours, minutes, and seconds.
        /// Creates an instance of the DailyReportCheck class and calls its CheckStatus method to validate whether the report can be generated.
        /// Schedules the next execution by invoking the DailyReportTrigger method.
        /// </summary>
        /// <param name="state"></param>
        static void DailyReportGenCall(object state)
        {
            try
            {
                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - DailyReportTrigger method initiated --  {DateTime.Now} ");

                string[] reporttime = appConfigParams.DAILYREPORTTIME.Split(",");

                int hours = int.Parse(reporttime[0]);
                int minutes = int.Parse(reporttime[1]);
                int seconds = int.Parse(reporttime[2]);

                var dailyReportCheck = new DailyReportCheck();
                bool resultflag = dailyReportCheck.CheckStatus();
                if(!resultflag)
                {
                    S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                    DataSet dstDB = new();
                    // KRTK - 09/15/2025 - Changed DateTime format as it was including wrong time
                    string errorMesg = $"Daily Report data is not generated for {DateTime.Today.ToString("MMM dd, yyyy")} after multiple tries. " +
                        $"\r\n Method Name : DailyReportGenCall" +
                        $"\r\n Class Name : BarLockTrigger";
                    Constants.TGRLogger.Error(errorMesg);
                    dstDB = ErrorPublish.ErrorPublish(new NullReferenceException(), errorMesg, "");
                }

                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - resultflag is " + resultflag);

                // Reschedule for the next day
                // KRTK - 09/15/2025 - Passing resultFlag, as if it is not passed that will fail to generate daily report eventually
                DailyReportTrigger(hours, minutes, DailyReportGenCall, resultflag);
                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - Rescheduled for next day");
            }
            catch(Exception ex)
            {
                utility.Constants.TGRLogger.Error(": Internal Server Error - ScheduleDailyTask");
            }
        }

        public static void DailyReportTrigger(int hour, int minute, TimerCallback task, bool ranForTheDay)
        {
            try
            {
                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - Callback assignment started -  {DateTime.Now} ");
                DateTime now = DateTime.Now;
                TimeSpan scheduleRun = new TimeSpan(hour, minute, 0);
                TimeSpan AllowedWindow = TimeSpan.FromMinutes(appConfigParams.DailyRptErrorRange); // 30-minute execution window

                DateTime todayScheduledTime = DateTime.Today.Add(scheduleRun);
                TimeSpan timeDifference = now - todayScheduledTime;

                DateTime nextRun = new DateTime(now.Year, now.Month, now.Day, hour, minute, 0);
                TimeSpan timeToGo = new TimeSpan();

                // Check if the method is within the execution window
                if (timeDifference >= TimeSpan.Zero && timeDifference <= AllowedWindow)
                {
                    if(!ranForTheDay)
                        nextRun = now.AddMinutes(1);
                }
                
                if (now > nextRun)
                {
                    nextRun = nextRun.AddDays(1);
                }

                timeToGo = nextRun - now;

                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - timeToGo -  {timeToGo} ");

                // Dispose the previous timer if it exists
                timer_dailyreport?.Dispose();

                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - Timer Disposed -  {DateTime.Now} ");
                // Create a new timer to execute the task
                timer_dailyreport = new Timer(task, null, timeToGo, Timeout.InfiniteTimeSpan); // Infinite prevents periodic execution
                Constants.TGRLogger.Debug($"[ DailyReportTrigger ] - Timer Created -  {DateTime.Now} ");
            }
            catch (Exception ex)
            {
                utility.Constants.CmdLogger.Error(": Internal Server Error - ScheduleDailyTask");
            }

        }
        #endregion

        public static void MySQLBackUpTrigger()
        {
            try
            {
                //string[] reporttime = CommQueueManager.getMyGlobalOpts().getHotel().GlbOpn_AutmtedMntnceRprtRnTme_str.Split(":");
                //string[] reporttime = System.Configuration.ConfigurationManager.AppSettings["DAILYREPORTTIME"].Split(",");
                //int hours = int.Parse(reporttime[0]);
                //int minutes = int.Parse(reporttime[1]);
                //int seconds = int.Parse(reporttime[2]);

                //SMR - 08/09/2024 - 
                //Run the daily report every midnight by (23:59:59)
                //irrespective of the time set in global option
                //int hours = int.Parse(reporttime[0]);
                //int minutes = int.Parse(reporttime[1]);
                //int seconds = int.Parse(reporttime[2]);

                ConfigurationOps configurationOps = new(CommQueueManager.getBarConfig());
                backupOptions = configurationOps.Get_BackupOptns();
                List<int> temp = new();

                // KRTK - 02/17/2024 - Added as per Backup options CR
                if (!backupOptions.ErrorDesc.Contains("-1"))
                {
                    temp = backupOptions.BckupOptns_Time.ToString("HH mm ss").Split().ToList().Select(w => int.Parse(w)).ToList();
                }
                else
                {
                    // KRTK - 09/18/2024 - This is a fall back just in case we fail to fetch the data from db 
                    temp = new() { 0, 5, 0 };
                }

                int hours = temp[0];
                int minutes = temp[1];
                int seconds = temp[2];

                TimeSpan interval_duetime = Timeout.InfiniteTimeSpan;
                TimeSpan interval_Trigger = Timeout.InfiniteTimeSpan;

                interval_duetime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds) - DateTime.Now;
                TimeSpan Error_interval = TimeSpan.FromMinutes(-30);
                if (interval_duetime < TimeSpan.Zero)
                {
                    if (interval_duetime < Error_interval)
                    {
                        //interval_duetime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, hours, minutes, seconds) - DateTime.Now;//TimeSpan.FromDays(1) + interval;
                        interval_duetime = GetNextDay(hours, minutes, seconds) - DateTime.Now;//TimeSpan.FromDays(1) + interval;
                    }
                    else
                    {
                        interval_duetime = TimeSpan.Zero;
                    }
                }

                //interval_Trigger = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, hours, minutes, seconds) - new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds);
                interval_Trigger = GetNextDay(hours, minutes, seconds) - new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds);



                if (timer_MySQLBackUp == null)
                {
                    timer_MySQLBackUp = new Timer(x =>
                    {
                        MySQLBackUp.MySQLBackUpTrigger();
                        //Thread.Sleep(1000);
                        Constants.TGRLogger.Debug("[ CheckStatus ] - database back up is done");


                        TimeSpan interval_duetime_Check = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds) - DateTime.Now;
                        if (interval_duetime_Check < TimeSpan.FromSeconds(1))
                        {
                            //TimeSpan interval_Duetime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, hours, minutes, seconds) - DateTime.Now;//TimeSpan.FromDays(1) + interval;
                            TimeSpan interval_Duetime = GetNextDay(hours, minutes, seconds) - DateTime.Now;//TimeSpan.FromDays(1) + interval;
                                                                                                           //TimeSpan interval_Trigger = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day + 1, hours, minutes, seconds) - new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds);
                            TimeSpan interval_Trigger = GetNextDay(hours, minutes, seconds) - new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hours, minutes, seconds);
                            timer_MySQLBackUp.Change(interval_Duetime, interval_Trigger);
                        }
                    }, null, interval_duetime, interval_Trigger);
                }
                else
                {
                    timer_MySQLBackUp.Change(interval_duetime, interval_Trigger);
                }
            }
            catch (Exception ex)
            {
                //S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                //DataSet dstDB = new();
                //dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": Internal Server Error - MySQLBackUpTrigger");

            }

        }

        /// <summary>
        /// GP - 27/6/2023 - Gets Present month date with Report Date day, hour, minute, second.
        /// </summary>
        /// <param name="Day"></param>
        /// <param name="hour"></param>
        /// <param name="minute"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static DateTime GetPresentMonth(int Day, int hour, int minute, int second)
        {
            DateTime dateTime_Presentmonth;

            if (DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month) <= Day)
            {
                dateTime_Presentmonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month), hour, minute, second);
            }
            else
            {
                dateTime_Presentmonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, Day, hour, minute, second);
            }


            return dateTime_Presentmonth;
        }
        /// <summary>
        /// GP - 27/6/2023 - Gets Next month date with Report Date day, hour, minute, second.
        /// </summary>
        /// <param name="Day"></param>
        /// <param name="hour"></param>
        /// <param name="minute"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static DateTime GetNextMonth(int Day, int hour, int minute, int second)
        {
            DateTime dateTime_nextmonth;

            int dateTime_nextYear;
            int dateTime_NextMonth;

            if (DateTime.Now.Month >= 12)
            {
                //dateTime_nextmonth = new DateTime(dateTime.Year + 1, 1, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
                dateTime_NextMonth = 1;
                dateTime_nextYear = DateTime.Now.Year + 1;
            }
            else
            {
                //dateTime_nextmonth = new DateTime(dateTime.Year, dateTime.Month + 1, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
                dateTime_NextMonth = DateTime.Now.Month + 1;
                dateTime_nextYear = DateTime.Now.Year;

            }



            if (DateTime.DaysInMonth(dateTime_nextYear, dateTime_NextMonth) <= Day)
            {
                dateTime_nextmonth = new DateTime(dateTime_nextYear, dateTime_NextMonth, DateTime.DaysInMonth(dateTime_nextYear, dateTime_NextMonth), hour, minute, second);
            }
            else
            {
                dateTime_nextmonth = new DateTime(dateTime_nextYear, dateTime_NextMonth, Day, hour, minute, second);
            }


            return dateTime_nextmonth;
        }

        /// <summary>
        /// GP - 27/6/2023 Timer to trigger every month - monthly report
        /// </summary>
        //public static void MonthlyReportTrigger_Old()
        //{
        //    try
        //    {
        //        DateTime dt = DateTime.ParseExact(CommQueueManager.getMyGlobalOpts().getHotel().GlbOpn_SndMnthLyRprts_str, "MM/dd/yyyy HH:mm:ss", null);
        //        //DateTime.TryParseExact(CommQueueManager.getMyGlobalOpts().getHotel().GlbOpn_SndMnthLyRprts_str, "MM/dd/yyyy HH:mm:ss", CultureInfo.CurrentCulture, DateTimeStyles.AssumeUniversal, out dt);


        //        //TimeSpan interval_duetime = dt - DateTime.Now;
        //        TimeSpan interval_duetime = GetPresentMonth(dt.Day, dt.Hour, dt.Minute, dt.Second) - DateTime.Now;
        //        TimeSpan Error_interval = TimeSpan.FromMinutes(-30);

        //        if (interval_duetime < TimeSpan.Zero)
        //        {
        //            if (interval_duetime < Error_interval)
        //            {
        //                //interval_duetime = new DateTime(dt.Year, dt.Month + 1, dt.Day, dt.Hour, dt.Minute, dt.Second) - DateTime.Now;
        //                interval_duetime = GetNextMonth(dt.Day, dt.Hour, dt.Minute, dt.Second) - DateTime.Now;
        //            }
        //            else
        //            {
        //                interval_duetime = TimeSpan.Zero;
        //            }
        //        }

        //        if (timer_monthlyreport == null)
        //        {
        //            timer_monthlyreport = new Timer(x =>
        //            {

        //                var monthlyReportCheck = new MonthlyReportCheck();
        //                monthlyReportCheck.CheckStatus();
        //                //Constants.TGRLogger.Debug("[ CheckStatus ] - Monthly report sent");
        //                DateTime dt;
        //                DateTime.TryParseExact(CommQueueManager.getMyGlobalOpts().getHotel().GlbOpn_SndMnthLyRprts_str, "M/dd/yyyy HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);

        //                //TimeSpan interval_duetime = new DateTime(dt.Year, dt.Month + 1, dt.Day, dt.Hour, dt.Minute, dt.Second) - DateTime.Now;
        //                TimeSpan interval_duetime = GetNextMonth(dt.Day, dt.Hour, dt.Minute, dt.Second) - DateTime.Now;
        //                timer_monthlyreport.Change(interval_duetime, TimeSpan.FromSeconds(30));

        //            }, null, interval_duetime, TimeSpan.FromSeconds(30));//TimeSpan.FromMinutes(1));
        //        }
        //        else
        //        {
        //            timer_monthlyreport.Change(interval_duetime, TimeSpan.FromSeconds(30));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
        //        //DataSet dstDB = new();
        //        //dstDB = ErrorPublish.ErrorPublish(ex);
        //        utility.Constants.CmdLogger.Error(": Internal Server Error - MonthlyReportTrigger");
        //    }
        //}

        /// <summary>
        /// SMR - 08/01/2024 - Run the method every 30 mins for monthly report
        /// </summary>
        public static void MonthlyReportTrigger()
        {
            try
            {
                DateTime dt = DateTime.ParseExact(CommQueueManager.getMyGlobalOpts().getHotel().GlbOpn_SndMnthLyRprts_str, "MM/dd/yyyy HH:mm:ss", null);
                MyScheduler.IntervalInMinutes(DateTime.Now.Hour, DateTime.Now.Minute + 1, 30,
                () =>
                {
                    Constants.CmdLogger.Error($"[MonthlyReportTrigger] Triggered at {DateTime.Now.ToString("dd:MM:yyyy HH:mm:ss")}");
                    var monthlyReportCheck = new MonthlyReportCheck();
                    monthlyReportCheck.CheckStatus();
                    Constants.CmdLogger.Error($"[MonthlyReportTrigger] Process Completed at {DateTime.Now.ToString("dd:MM:yyyy HH:mm:ss")}");
                });
            }
            catch (Exception ex)
            {
                //S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                //DataSet dstDB = new();
                //dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": Internal Server Error - MonthlyReportTrigger");
            }
        }

        /// <summary>
        /// GP - 27/6/2023 - Updates when ever there is change in DB.
        /// </summary>
        public static void DailyMonthlyReportAfterUpdate()
        {
            string[] reporttime = appConfigParams.DAILYREPORTTIME.Split(",");
            int hours = int.Parse(reporttime[0]);
            int minutes = int.Parse(reporttime[1]);
            int seconds = int.Parse(reporttime[2]);

            Constants.TGRLogger.Debug($"[ DailyMonthlyReportAfterUpdate ] - Updating daily report time");

            // KRTK - 08/09/2025 - Disposes existing timers
            SchedulerService.Instance.DisposeTimers();
            //DailyReportTrigger(hours, minutes, DailyReportGenCall, false);

            //MonthlyReportTrigger();

            //Auto_Reprts_Method();
            //// KRTK - 09/18/2024 - added to update backup options after update from UI
            //MySQLBackUpTrigger();

            // KRTK - 08/09/2025 - Creates new CommQueueManager instance which creates new timer instances
            CommQueueManager.NewInstance();

        }


        /// <summary>
        /// GP - 27/6/2023 - Automatically resets misconfigured bars every 20 sec.
        /// </summary>
        //public static void AutomaticBarReset()
        //{
        //    try
        //    {
        //        TimeSpan interval_duetime;
        //        TimeSpan interval_intervaltime;
        //        if (CommQueueManager.getMyGlobalOpts().getHotel().GlbOpn_AutmBrRst == 1)
        //        {
        //            interval_duetime = TimeSpan.Zero;
        //            interval_intervaltime = TimeSpan.FromSeconds(120);
        //        }
        //        else
        //        {
        //            interval_duetime = Timeout.InfiniteTimeSpan;
        //            interval_intervaltime = Timeout.InfiniteTimeSpan;
        //        }

        //        if (timer_AutomaticBarReset == null)
        //        {
        //            timer_AutomaticBarReset = new Timer(x =>
        //            {
        //                BarLockTrigger barLockTrigger = new();
        //                barLockTrigger.MisConfigBar();
        //            }, null, interval_duetime, interval_intervaltime);
        //        }
        //        else
        //        {
        //            timer_AutomaticBarReset.Change(interval_duetime, interval_intervaltime);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        //S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
        //        //DataSet dstDB = new();
        //        //dstDB = ErrorPublish.ErrorPublish(ex);
        //        utility.Constants.CmdLogger.Error(": Internal Server Error - AutomaticBarReset");

        //    }

        //}


        //GP
        public static List<BarProblemsAutoReset> barPrbAutoResets_DelayedBars = new();


        #region Send_Automatic_Report 
        // Send Automatic Report 

        public static Timer timer_Auto_Reprts;

        public static DateTime getAutomaticReprt_time(Auto_Rprts auto_Rprts)
        {
            DateTime auto_Rprt_time;
            if (auto_Rprts.auto_Frequency == Frequency.Daily)
            {
                auto_Rprt_time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                if (auto_Rprt_time >= new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0))
                {
                    return auto_Rprt_time;
                }
                else
                {
                    return GetNextDay(auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                }
            }
            else
            {
                auto_Rprt_time = GetPresentMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                if (auto_Rprt_time >= new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0))
                {
                    return auto_Rprt_time;
                }
                else
                {
                    return GetNextMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                }
            }
        }


        public static DateTime getAutomaticReprt_nextDay_time(Auto_Rprts auto_Rprts)
        {
            DateTime auto_Rprt_time;
            if (auto_Rprts.auto_Frequency == Frequency.Daily)
            {
                auto_Rprt_time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                if (auto_Rprt_time > new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0))
                {
                    return auto_Rprt_time;
                }
                else
                {
                    return GetNextDay(auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                }
            }
            else
            {
                auto_Rprt_time = GetPresentMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                if (auto_Rprt_time > new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0))
                {
                    return auto_Rprt_time;
                }
                else
                {
                    return GetNextMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                }
            }
        }

        public static void Auto_Reprts_Method()
        {
            try
            {
                ReportsOps rpo = new(CommQueueManager.getBarConfig());
                Auto_Rprts auto_Rprts = new() { auto_rprtsID = 0 };
                TimeSpan interval_Trigger = Timeout.InfiniteTimeSpan;
                TimeSpan interval_duetime;
                List<Auto_Rprts> Lst_auto_Rprts_new = rpo.Get_Auto_Rprts(auto_Rprts);


                if (CommQueueManager.getMyGlobalOpts().getHotel().GlbOpn_EnbleAutmtedMntnceReprts == 1 && Lst_auto_Rprts_new.Count > 0)
                {
                    List<Auto_Rprts> Lst_auto_Rprts_Sort = Lst_auto_Rprts_new.OrderBy(x => getAutomaticReprt_time(x)).ToList();
                    Auto_Rprts nxt_auto_Rprt = Lst_auto_Rprts_Sort[0];
                    interval_duetime = getAutomaticReprt_time(nxt_auto_Rprt) - DateTime.Now;
                    if (interval_duetime < TimeSpan.Zero)
                    {
                        interval_duetime = TimeSpan.Zero;
                    }
                }
                else
                {
                    interval_duetime = Timeout.InfiniteTimeSpan;
                    interval_Trigger = Timeout.InfiniteTimeSpan;

                }

                if (timer_Auto_Reprts == null)
                {
                    timer_Auto_Reprts = new Timer(x =>
                    {
                        try
                        {
                            TimeSpan interval_duetime = TimeSpan.Zero;
                            ReportsOps rpo = new(CommQueueManager.getBarConfig());
                            Auto_Rprts auto_Rprts = new() { auto_rprtsID = 0 };
                            List<Auto_Rprts> Lst_auto_Rprts_new = rpo.Get_Auto_Rprts(auto_Rprts);
                            List<Auto_Rprts> Lst_auto_Rprts_current = Lst_auto_Rprts_new.Where(x => getAutomaticReprt_time(x) == new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0)).ToList();

                            ConfigurationOps configurationOps = new(CommQueueManager.getBarConfig());
                            EmailOptions eml = new();
                            GlobalOption gbl = configurationOps.GetGlobalOptionsDtls().First();
                            emailOptions = configurationOps.Get_EmailOptionsDtls();
                            CommChannel commChannel = new(CommQueueManager.getBarConfig(), emailOptions);
                            string dtFormat = gbl.GlbOpn_RptDtFormat;
                            if (dtFormat == "")
                                dtFormat = "MM/dd/yyyy HH:mm:ss";
                            foreach (Auto_Rprts auto_Rprts1 in Lst_auto_Rprts_current)
                            {
                                //string filename_pdf = Create_Sale_PDF();
                                //string filename_excel = Create_Sale_Excel();

                                //SMR - 05/22/2024 - creating task for each auto reports - this is introduced as it is taking more time to create file if records are more next reports are not generating
                                Task.Factory.StartNew(async () =>
                                {
                                    await Task.Factory.StartNew(async () =>
                                    {
                                        auto_Rprts1.SessionId = dtFormat;
                                        List<string> Lst_str = Get_Auto_Report_pdf_excel(auto_Rprts1);
                                        dateRangeFlg = false;
                                        commChannel.SendMail_AutoReprt(auto_Rprts1, Lst_str[0], Lst_str[1]);
                                    }, CancellationToken.None, TaskCreationOptions.DenyChildAttach, System.Threading.Tasks.TaskScheduler.Default).ConfigureAwait(false);
                                }, CancellationToken.None, TaskCreationOptions.DenyChildAttach, System.Threading.Tasks.TaskScheduler.Default).ConfigureAwait(false);
                                Thread.Sleep(1000);
                            }

                            List<Auto_Rprts> Lst_auto_Rprts_nxt = Lst_auto_Rprts_new.OrderBy(y => getAutomaticReprt_nextDay_time(y)).ToList();

                            if (Lst_auto_Rprts_nxt.Count > 0)
                            {
                                Auto_Rprts nxt_auto_Rprt = Lst_auto_Rprts_nxt[0];
                                interval_duetime = getAutomaticReprt_nextDay_time(nxt_auto_Rprt) - DateTime.Now;
                                if (interval_duetime < TimeSpan.Zero)
                                {
                                    interval_duetime = TimeSpan.Zero;

                                }
                            }
                            /*else if(Lst_auto_Rprts_current.Count>0)
                            {
                                Auto_Rprts cur_auto_Rprt = Lst_auto_Rprts_current[0];
                                if (cur_auto_Rprt.auto_Frequency == Frequency.Daily)
                                {
                                    //interval_duetime = GetNextDay(cur_auto_Rprt.auto_rprts_DT.Hour, cur_auto_Rprt.auto_rprts_DT.Minute, 0) - DateTime.Now;
                                    interval_duetime = getAutomaticReprt_nextDay_time(cur_auto_Rprt) - DateTime.Now;

                                }
                                else
                                {
                                    //interval_duetime = GetNextMonth(cur_auto_Rprt.auto_rprts_DT.Day,cur_auto_Rprt.auto_rprts_DT.Hour, cur_auto_Rprt.auto_rprts_DT.Minute, 0) - DateTime.Now;
                                    interval_duetime = getAutomaticReprt_nextDay_time(cur_auto_Rprt) - DateTime.Now;
                                }
                            }*/

                            timer_Auto_Reprts.Change(interval_duetime, Timeout.InfiniteTimeSpan);
                        }
                        catch (Exception ex)
                        {
                            S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                            DataSet dstDB = new();
                            dstDB = ErrorPublish.ErrorPublish(ex);
                            utility.Constants.CmdLogger.Error(": Internal Server Error - Auto_Reprts_Method");
                            dateRangeFlg = false;
                        }



                    }, null, interval_duetime, interval_Trigger);
                }
            }
            catch (Exception ex)
            {
                //S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                //DataSet dstDB = new();
                //dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": Internal Server Error - timer_Auto_Reprts");

            }

        }

        #endregion

        public static DateTime GetPrevMonth(int Day, int hour, int minute, int second)
        {
            DateTime dateTime_prevmonth;

            int dateTime_prevYear;
            int dateTime_prevMonth;

            if (DateTime.Now.Month == 1)
            {
                //dateTime_nextmonth = new DateTime(dateTime.Year + 1, 1, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
                dateTime_prevMonth = 12;
                dateTime_prevYear = DateTime.Now.Year - 1;
            }
            else
            {
                //dateTime_nextmonth = new DateTime(dateTime.Year, dateTime.Month + 1, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
                dateTime_prevMonth = DateTime.Now.Month - 1;
                dateTime_prevYear = DateTime.Now.Year;

            }



            if (DateTime.DaysInMonth(dateTime_prevYear, dateTime_prevMonth) <= Day)
            {
                dateTime_prevmonth = new DateTime(dateTime_prevYear, dateTime_prevMonth, DateTime.DaysInMonth(dateTime_prevYear, dateTime_prevMonth), hour, minute, second);
            }
            else
            {
                dateTime_prevmonth = new DateTime(dateTime_prevYear, dateTime_prevMonth, Day, hour, minute, second);
            }


            return dateTime_prevmonth;
        }


        #region auto_report_pdf_excel

        public static List<string> Get_Auto_Report_pdf_excel(Auto_Rprts auto_Rprts)
        {
            List<string> Lst_file = new() { "", "" };

            if (auto_Rprts.auto_Frequency == Frequency.Monthly)
                dateRangeFlg = true;

            DateTime auto_Rprt_time;
            DateTime startTime = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            if (auto_Rprts.Rprts_Name == "Sales")
            {
                SalesRprt salesRprt;
                ReportsOps rpops = new(CommQueueManager.getBarConfig());
                if (auto_Rprts.auto_Frequency == Frequency.Daily)
                {
                    auto_Rprt_time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    salesRprt = new() { StartDate = startTime /*auto_Rprt_time - TimeSpan.FromSeconds(86399)*/, EndDate = auto_Rprt_time };
                }
                else
                {
                    //DateTime auto_Rprt_time_end = new DateTime(DateTime.Now.Year, DateTime.Now.Month, auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    //DateTime auto_Rprt_time_start = GetPrevMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 1);
                    // KRTK - 04/18/2024 - Made changes to get previous months report
                    DateTime auto_Rprt_time_start = GetPrevMonth(1, 0, 0, 0);
                    DateTime auto_Rprt_time_end = GetPrevMonth(31, 23, 59, 59);
                    salesRprt = new() { StartDate = auto_Rprt_time_start, EndDate = auto_Rprt_time_end };
                }
                List<Sale> LstSales = rpops.GetAllSaleDataReport(salesRprt);

                salesRprt.SessionId = auto_Rprts.SessionId;
                if (auto_Rprts.auto_File_Type == File_Type.PDF)
                {
                    Lst_file[0] = Create_Sale_PDF(LstSales, salesRprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.EXCEL)
                {
                    Lst_file[1] = Create_Sale_Excel(LstSales, salesRprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.PDFEXCEL)
                {
                    Lst_file[0] = Create_Sale_PDF(LstSales, salesRprt);
                    Lst_file[1] = Create_Sale_Excel(LstSales, salesRprt);
                }
            }

            if (auto_Rprts.Rprts_Name == "Attendant Activity")
            {
                AttendantActReportFlt Rprt;
                ReportsOps rpops = new(CommQueueManager.getBarConfig());
                if (auto_Rprts.auto_Frequency == Frequency.Daily)
                {
                    auto_Rprt_time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    Rprt = new() { StartDate = startTime /*auto_Rprt_time - TimeSpan.FromSeconds(86399)*/, EndDate = auto_Rprt_time };
                }
                else
                {
                    //DateTime auto_Rprt_time_end = new DateTime(DateTime.Now.Year, DateTime.Now.Month, auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    //DateTime auto_Rprt_time_start = GetPrevMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 1);
                    // KRTK - 04/18/2024 - Made changes to get previous months report
                    DateTime auto_Rprt_time_start = GetPrevMonth(1, 0, 0, 0);
                    DateTime auto_Rprt_time_end = GetPrevMonth(31, 23, 59, 59);
                    Rprt = new() { StartDate = auto_Rprt_time_start, EndDate = auto_Rprt_time_end };
                }
                List<AttendantActReport> LstRec = rpops.GtAttdntActRprt(Rprt);

                Rprt.SessionId = auto_Rprts.SessionId;
                if (auto_Rprts.auto_File_Type == File_Type.PDF)
                {
                    Lst_file[0] = Create_AttAct_PDF(LstRec, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.EXCEL)
                {
                    Lst_file[1] = Create_AttAct_Excel(LstRec, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.PDFEXCEL)
                {
                    Lst_file[0] = Create_AttAct_PDF(LstRec, Rprt);
                    Lst_file[1] = Create_AttAct_Excel(LstRec, Rprt);
                }
            }
            if (auto_Rprts.Rprts_Name == "Events")
            {
                EventsRprtFlt Rprt;
                ReportsOps rpops = new(CommQueueManager.getBarConfig());
                if (auto_Rprts.auto_Frequency == Frequency.Daily)
                {
                    auto_Rprt_time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    Rprt = new() { StartDate = startTime /*auto_Rprt_time - TimeSpan.FromSeconds(86399)*/, EndDate = auto_Rprt_time };
                }
                else
                {
                    //DateTime auto_Rprt_time_end = new DateTime(DateTime.Now.Year, DateTime.Now.Month, auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    //DateTime auto_Rprt_time_start = GetPrevMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 1);
                    // KRTK - 04/18/2024 - Made changes to get previous months report
                    DateTime auto_Rprt_time_start = GetPrevMonth(1, 0, 0, 0);
                    DateTime auto_Rprt_time_end = GetPrevMonth(31, 23, 59, 59);
                    Rprt = new() { StartDate = auto_Rprt_time_start, EndDate = auto_Rprt_time_end };
                }
                List<EventsReport> LstRec = rpops.GtEventsRprt(Rprt);

                Rprt.SessionId = auto_Rprts.SessionId;
                if (auto_Rprts.auto_File_Type == File_Type.PDF)
                {
                    Lst_file[0] = Create_Evnts_PDF(LstRec, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.EXCEL)
                {
                    Lst_file[1] = Create_Evnts_Excel(LstRec, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.PDFEXCEL)
                {
                    Lst_file[0] = Create_Evnts_PDF(LstRec, Rprt);
                    Lst_file[1] = Create_Evnts_Excel(LstRec, Rprt);
                }
            }
            if (auto_Rprts.Rprts_Name == "Refill Activity")
            {
                RefillActReportFlt Rprt;
                ReportsOps rpops = new(CommQueueManager.getBarConfig());
                if (auto_Rprts.auto_Frequency == Frequency.Daily)
                {
                    auto_Rprt_time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    Rprt = new() { StartDate = startTime /*auto_Rprt_time - TimeSpan.FromSeconds(86399)*/, EndDate = auto_Rprt_time };
                }
                else
                {
                    //DateTime auto_Rprt_time_end = new DateTime(DateTime.Now.Year, DateTime.Now.Month, auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    //DateTime auto_Rprt_time_start = GetPrevMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 1);
                    // KRTK - 04/18/2024 - Made changes to get previous months report
                    DateTime auto_Rprt_time_start = GetPrevMonth(1, 0, 0, 0);
                    DateTime auto_Rprt_time_end = GetPrevMonth(31, 23, 59, 59);
                    Rprt = new() { StartDate = auto_Rprt_time_start, EndDate = auto_Rprt_time_end };
                }
                List<RefillActReport> LstRec = rpops.GtRefillActRprt(Rprt);

                Rprt.SessionId = auto_Rprts.SessionId;
                if (auto_Rprts.auto_File_Type == File_Type.PDF)
                {
                    Lst_file[0] = Create_RflAct_PDF(LstRec, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.EXCEL)
                {
                    Lst_file[1] = Create_RflAct_Excel(LstRec, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.PDFEXCEL)
                {
                    Lst_file[0] = Create_RflAct_PDF(LstRec, Rprt);
                    Lst_file[1] = Create_RflAct_Excel(LstRec, Rprt);
                }
            }
            if (auto_Rprts.Rprts_Name == "Room Refill Detail")
            {
                RmReflDtlsReportFlt Rprt;
                ReportsOps rpops = new(CommQueueManager.getBarConfig());
                if (auto_Rprts.auto_Frequency == Frequency.Daily)
                {
                    auto_Rprt_time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    Rprt = new() { StartDate = (startTime /*auto_Rprt_time - TimeSpan.FromSeconds(86399)*/).ToString(), EndDate = auto_Rprt_time.ToString() };
                }
                else
                {
                    //DateTime auto_Rprt_time_end = new DateTime(DateTime.Now.Year, DateTime.Now.Month, auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    //DateTime auto_Rprt_time_start = GetPrevMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 1);
                    // KRTK - 04/18/2024 - Made changes to get previous months report
                    DateTime auto_Rprt_time_start = GetPrevMonth(1, 0, 0, 0);
                    DateTime auto_Rprt_time_end = GetPrevMonth(31, 23, 59, 59);
                    Rprt = new() { StartDate = auto_Rprt_time_start.ToString(), EndDate = auto_Rprt_time_end.ToString() };
                }
                List<RmReflDtlsReport> LstRec = rpops.GtRmRflDtlsRprt(Rprt);

                Rprt.SessionId = auto_Rprts.SessionId;
                if (auto_Rprts.auto_File_Type == File_Type.PDF)
                {
                    Lst_file[0] = Create_RmRflDtls_PDF(LstRec, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.EXCEL)
                {
                    Lst_file[1] = Create_RmRflDtls_Excel(LstRec, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.PDFEXCEL)
                {
                    Lst_file[0] = Create_RmRflDtls_PDF(LstRec, Rprt);
                    Lst_file[1] = Create_RmRflDtls_Excel(LstRec, Rprt);
                }
            }
            if (auto_Rprts.Rprts_Name == "Sales by Product")
            {
                SalesByPrdRprtFlt Rprt;
                ReportsOps rpops = new(CommQueueManager.getBarConfig());
                if (auto_Rprts.auto_Frequency == Frequency.Daily)
                {
                    auto_Rprt_time = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    Rprt = new() { StartDate = startTime /*auto_Rprt_time - TimeSpan.FromSeconds(86399)*/, EndDate = auto_Rprt_time };
                }
                else
                {
                    //DateTime auto_Rprt_time_end = new DateTime(DateTime.Now.Year, DateTime.Now.Month, auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    //DateTime auto_Rprt_time_start = GetPrevMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 1);
                    // KRTK - 04/18/2024 - Made changes to get previous months report
                    DateTime auto_Rprt_time_start = GetPrevMonth(1, 0, 0, 0);
                    DateTime auto_Rprt_time_end = GetPrevMonth(31, 23, 59, 59);
                    Rprt = new() { StartDate = auto_Rprt_time_start, EndDate = auto_Rprt_time_end };
                }
                List<SalesByPrdRprt> LstRec = rpops.GtSalesByProductRprt(Rprt);

                Rprt.SessionId = auto_Rprts.SessionId;
                if (auto_Rprts.auto_File_Type == File_Type.PDF)
                {
                    Lst_file[0] = Create_SlsByPrd_PDF(LstRec, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.EXCEL)
                {
                    Lst_file[1] = Create_SlsByPrd_Excel(LstRec, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.PDFEXCEL)
                {
                    Lst_file[0] = Create_SlsByPrd_PDF(LstRec, Rprt);
                    Lst_file[1] = Create_SlsByPrd_Excel(LstRec, Rprt);
                }
            }
            if (auto_Rprts.Rprts_Name == "Sales Analysis")
            {
                RefillActReportFlt Rprt;
                ReportsOps rpops = new(CommQueueManager.getBarConfig());
                // KRTK - 03/29/2024 - [MS-344] - Made changes as per use case
                startTime = startTime.AddDays(-1);

                if (auto_Rprts.auto_Frequency == Frequency.Daily)
                {
                    auto_Rprt_time = new DateTime(startTime.Year, startTime.Month, startTime.Day, 23, 59, 59);
                    Rprt = new() { StartDate = startTime /*auto_Rprt_time - TimeSpan.FromSeconds(86399)*/, EndDate = auto_Rprt_time };
                }
                else
                {
                    //DateTime auto_Rprt_time_end = new DateTime(DateTime.Now.Year, DateTime.Now.Month, auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 0);
                    //DateTime auto_Rprt_time_start = GetPrevMonth(auto_Rprts.auto_rprts_DT.Day, auto_Rprts.auto_rprts_DT.Hour, auto_Rprts.auto_rprts_DT.Minute, 1);
                    // KRTK - 04/18/2024 - Made changes to get previous months report
                    DateTime auto_Rprt_time_start = GetPrevMonth(1, 0, 0, 0);
                    DateTime auto_Rprt_time_end = GetPrevMonth(31, 23, 59, 59);
                    Rprt = new() { StartDate = auto_Rprt_time_start, EndDate = auto_Rprt_time_end };
                }
                SalesAnalysisRprt sar = rpops.GtSalesAnalysisRprt(Rprt);

                Rprt.SessionId = auto_Rprts.SessionId;
                if (auto_Rprts.auto_File_Type == File_Type.PDF)
                {
                    Lst_file[0] = Create_SlsAnlyss_PDF(sar, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.EXCEL)
                {
                    Lst_file[1] = Create_SlsAnlyss_Excel(sar, Rprt);
                }
                else if (auto_Rprts.auto_File_Type == File_Type.PDFEXCEL)
                {
                    Lst_file[0] = Create_SlsAnlyss_PDF(sar, Rprt);
                    Lst_file[1] = Create_SlsAnlyss_Excel(sar, Rprt);
                }
            }
            return Lst_file;
        }

        #endregion



        #region Sales_PDF_Creation 

        public static string Sale_Report_Html_PDF(List<Sale> LstRprt, SalesRprt Rprt)
        {
            string html = "";
            string dynamicObj = "";
            StringBuilder dataBuilder = new StringBuilder();

            int total = 0;
            if (!LstRprt[0].ErrorDesc.Contains("-1"))
                total = LstRprt.Count - 1;

            decimal Sale_HtlCst = LstRprt.Last().Sale_HtlCst;
            decimal Sale_CstmrSlsPrc = LstRprt.Last().Sale_CstmrSlsPrc;
            decimal Sale_TaxField = LstRprt.Last().Sale_TaxField;
            decimal Sale_SrcvChrg = LstRprt.Last().SlsCtgryTx_SrcvChrgPrcng;
            decimal SlsCtgryTx_SrcvChrgTax = LstRprt.Last().SlsCtgryTx_SrcvChrgTax;
            decimal Sale_LineTotal = LstRprt.Last().Sale_LineTotal;

            html = File.ReadAllText($"{appDfts.AutoReportTemplatesPath}\\\\SalesReport.html");

            html = html
                .Replace("{HOTEL_NAME}", CommQueueManager.GetAddresses().ADR_HtlName)
                .Replace("{NO_OF_RECORDS}", total.ToString())
                .Replace("{CURRENCY}", CommQueueManager.getMyGlobalOpts().getSystemCurrencyType());

            dynamicObj = GenDynamicObject(ref html).dynmcObj;
            GenFormattedDate(ref html, Rprt.StartDate, Rprt.EndDate, Rprt.SessionId);

            if (!LstRprt[0].ErrorDesc.Contains("-1"))
            {
                string temp = "";
                for (int i = 0; i < LstRprt.Count - 1; i++)
                {
                    string txtcolor = "black";
                    if (LstRprt[i].Sale_CstmrSlsPrc < 0)
                    {
                        txtcolor = "red";
                    }

                    temp = dynamicObj;
                    temp = temp
                        .Replace("{ROW_COLOR}", txtcolor)
                        .Replace("{CHECK}", LstRprt[i].Sale_McsCheck.ToString())
                        .Replace("{ROOM_NUMBER}", LstRprt[i].Room_Number)
                        .Replace("{BAR_ID}", LstRprt[i].Bar_BarId.ToString())
                        .Replace("{SALE_TIME}", Convert.ToDateTime(LstRprt[i].Sale_SaleTimeStamp).ToString(Rprt.SessionId))
                        .Replace("{PRODUCT_NAME}", LstRprt[i].Product_Name)
                        .Replace("{SALE_TYPE}", LstRprt[i].Sale_SaleType)
                        .Replace("{SALE_STATUS}", LstRprt[i].Sale_Status)
                        .Replace("{COST_TO_HOTEL}", String.Format("{0:0.00}", LstRprt[i].Sale_HtlCst))
                        .Replace("{SALE_PRICE}", String.Format("{0:0.00}", LstRprt[i].Sale_CstmrSlsPrc))
                        .Replace("{TAX_FIELD}", String.Format("{0:0.00}", LstRprt[i].Sale_TaxField))
                        .Replace("{SRVC_CHRG}", String.Format("{0:0.00}", LstRprt[i].SlsCtgryTx_SrcvChrgPrcng))
                        .Replace("{SRVC_CHRG_TX}", String.Format("{0:0.00}", LstRprt[i].SlsCtgryTx_SrcvChrgTax))
                        .Replace("{LINE_TOTAL}", String.Format("{0:0.00}", LstRprt[i].Sale_LineTotal))
                        .Replace("{SOURCE}", LstRprt[i].Sale_User);
                    dataBuilder.Append(temp);
                }
            }

            html = html
                .Replace("{TOTAL_COST}", String.Format("{0:0.00}", Sale_HtlCst))
                .Replace("{SALE_PRICE}", String.Format("{0:0.00}", Sale_CstmrSlsPrc))
                .Replace("{TAX_FIELD}", String.Format("{0:0.00}", Sale_TaxField))
                .Replace("{SRVC_CHRG}", String.Format("{0:0.00}", Sale_SrcvChrg))
                .Replace("{SRVC_CHRG_TX}", String.Format("{0:0.00}", SlsCtgryTx_SrcvChrgTax))
                .Replace("{LINE_TOTAL}", String.Format("{0:0.00}", Sale_LineTotal));

            html = html.Replace("{TABLE_DATA}", dataBuilder.ToString());

            //DateTime dt = DateTime.Now;
            //string filePath = $"{appDfts.AUTOREPORTPATH}\\Sales\\Sales_{dt.ToString("dd_MM_yy_HHmmss")}.html";

            //using (FileStream fs = File.Create(filePath))
            //{
            //    // File is created and opened, do any necessary operations here
            //}

            //File.WriteAllText(filePath, html);

            return html;
        }


        public static string Create_Sale_PDF(List<Sale> LstRprt, SalesRprt salesRprt)
        {
            #region PDF

            string filename = "";
            try
            {
                filename = create_file_path("Sales");
                //System.IO.FileStream fs = new FileStream("C:\\Users\\DELL\\Desktop\\Automatic Reports\\" + $"{filename}.pdf", FileMode.Create);
                System.IO.FileStream fs = new FileStream(appDfts.AUTOREPORTPATH + $"{filename}.pdf", FileMode.Create);
                fs.Close();
                PdfWriter writer = new PdfWriter(appDfts.AUTOREPORTPATH + $"{filename}.pdf");
                PdfDocument pdf = new PdfDocument(writer);
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new PageEventHandler(salesRprt.EndDate.ToString(salesRprt.SessionId.Split()[0])));
                pdf.SetDefaultPageSize(PageSize.A4.Rotate());
                Document document = new Document(pdf);
                Image img = new Image(ImageDataFactory
                    .Create(appDfts.minibarlogo))
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                    .SetHeight(80);
                document.Add(img);


                ConverterProperties properties = new ConverterProperties();
                HtmlConverter.ConvertToPdf(Sale_Report_Html_PDF(LstRprt, salesRprt), pdf, properties);
                //document.Close();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_Sale_PDF");
            }

            #endregion
            return filename + ".pdf";
        }

        public static string create_file_path(string foldername)
        {
            int i = 0;
            string file_name = "";
            if (!Directory.Exists($"{appDfts.AUTOREPORTPATH}\\{foldername}"))
            {
                Directory.CreateDirectory($"{appDfts.AUTOREPORTPATH}\\{foldername}");
            }
            if (Directory.Exists($"{appDfts.AUTOREPORTPATH}\\{foldername}"))
            {

                while (true)
                {
                    if (i == 0)
                    {
                        file_name = Convert.ToDateTime(DateTime.Now).ToString("dd_MM_yyyy_HH_mm_ss");
                    }
                    else
                    {
                        file_name = Convert.ToDateTime(DateTime.Now).ToString("dd_MM_yyyy_HH_mm_ss") + "_i";
                    }
                    if (!File.Exists($"{appDfts.AUTOREPORTPATH}\\{foldername}\\{foldername}_{file_name}.pdf"))
                    {
                        break;
                    }
                    i += 1;

                }
            }
            return $"\\{foldername}\\{foldername}_{file_name}";
        }


        #endregion


        #region Sales_Excel_Creation
        public static string Create_Sale_Excel(List<Sale> LstSales, SalesRprt salesRprt)
        {
            string filename = "";
            try
            {
                filename = create_file_path_Excel("Sales");
                CreateExcelDoc(filename, LstSales, salesRprt);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_Sale_Excel");
            }

            return filename + ".xlsx";
        }

        public static void CreateExcelDoc(string fileName, List<Sale> LstSales, SalesRprt salesRprt)
        {

            using (SpreadsheetDocument document = SpreadsheetDocument.Create(appDfts.AUTOREPORTPATH + $"{fileName}.xlsx", SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet();

                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

                Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Sales" };

                sheets.Append(sheet);


                Columns columns = new Columns(
                        new Column
                        {
                            Min = 1,
                            Max = 3,
                            Width = 15,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 4,
                            Max = 5,
                            Width = 20,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 6,
                            Max = 14,
                            Width = 15,
                            CustomWidth = true
                        }
                        );

                worksheetPart.Worksheet.AppendChild(columns);



                workbookPart.Workbook.Save();

                WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylePart.Stylesheet = GenerateStylesheet();
                stylePart.Stylesheet.Save();



                SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                Row row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);

                row = new Row();
                row.AppendChild(ConstructCellAtCell("Minibar Operating System 10", "F5", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{CommQueueManager.GetAddresses().ADR_HtlName}", "F6", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("Sales Report", "F7", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{(LstSales[0].ErrorDesc.Contains("-1") ? 0 : LstSales.Count - 1)} Records", "F8", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"Currency: {CommQueueManager.getMyGlobalOpts().getSystemCurrencyType()}", "F9", CellValues.String, 1));
                sheetData.AppendChild(row);

                string dynamicDate = "";
                if (dateRangeFlg)
                {
                    dynamicDate = $"{Convert.ToDateTime(salesRprt.StartDate).ToString(salesRprt.SessionId)} to {Convert.ToDateTime(salesRprt.EndDate).ToString(salesRprt.SessionId)}";
                }
                else
                    dynamicDate = $"{Convert.ToDateTime(salesRprt.EndDate).ToString(salesRprt.SessionId)}";

                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{dynamicDate}", "F10", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("", "F11", CellValues.String, 0));
                sheetData.AppendChild(row);


                row = new Row();
                row.Append(
                    ConstructCell("Check", CellValues.String, 2),
                    ConstructCell("Room Number", CellValues.String, 2),
                    ConstructCell("Bar Id", CellValues.String, 2),
                    ConstructCell("Sale Time", CellValues.String, 2),
                    ConstructCell("Product Name", CellValues.String, 2),
                    ConstructCell("Sale Type", CellValues.String, 2),
                    ConstructCell("Sales Status", CellValues.String, 2),
                    ConstructCell("Cost To Hotel", CellValues.String, 2),
                    ConstructCell("Sale Price", CellValues.String, 2),
                    ConstructCell("Tax Field", CellValues.String, 2),
                    ConstructCell("Service Charge", CellValues.String, 2),
                    ConstructCell("Service Charge Taxes", CellValues.String, 2),
                    ConstructCell("Line Total", CellValues.String, 2),
                    ConstructCell("Source", CellValues.String, 2));


                sheetData.AppendChild(row);

                var worksheet = worksheetPart.Worksheet;
                var sheetViews = worksheet.GetFirstChild<SheetViews>();
                if (sheetViews == null)
                {
                    sheetViews = new SheetViews();
                    worksheet.InsertAfter(sheetViews, worksheet.SheetFormatProperties);
                }
                sheetViews.AppendChild(new SheetView()
                {
                    WorkbookViewId = (UInt32Value)0U,
                    Pane = new Pane() { VerticalSplit = 12D, TopLeftCell = "A13", ActivePane = PaneValues.BottomLeft, State = PaneStateValues.Frozen },
                });

                if (!LstSales[0].ErrorDesc.Contains("-1"))
                {
                    for (int i = 0; i < LstSales.Count - 1; i++)
                    {
                        row = new Row();

                        if (LstSales[i].Sale_OcclusionByte == 1)
                        {
                            row.Append
                                (
                                    ConstructCell(LstSales[i].Sale_McsCheck.ToString(), CellValues.Number, 5),
                                    ConstructCell(LstSales[i].Room_Number, isDigitsOnly(LstSales[i].Room_Number), 5),
                                    ConstructCell(LstSales[i].Bar_BarId.ToString(), CellValues.Number, 5),
                                    ConstructCell(Convert.ToDateTime(LstSales[i].Sale_SaleTimeStamp).ToString(salesRprt.SessionId), CellValues.String, 5),
                                    ConstructCell(LstSales[i].Product_Name, CellValues.String, 6),
                                    ConstructCell(LstSales[i].Sale_SaleType, CellValues.String, 6),
                                    ConstructCell(LstSales[i].Sale_Status, CellValues.String, 6),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].Sale_HtlCst), CellValues.Number, 10),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].Sale_CstmrSlsPrc), CellValues.Number, 10),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].Sale_TaxField), CellValues.Number, 10),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].SlsCtgryTx_SrcvChrgPrcng), CellValues.Number, 10),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].SlsCtgryTx_SrcvChrgTax), CellValues.Number, 10),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].Sale_LineTotal), CellValues.Number, 10),
                                    ConstructCell(LstSales[i].Sale_User, CellValues.String, 6)
                                );
                        }
                        else
                        {
                            row.Append
                                (
                                    ConstructCell(LstSales[i].Sale_McsCheck.ToString(), CellValues.Number, 3),
                                    ConstructCell(LstSales[i].Room_Number, isDigitsOnly(LstSales[i].Room_Number), 3),
                                    ConstructCell(LstSales[i].Bar_BarId.ToString(), CellValues.Number, 3),
                                    ConstructCell(Convert.ToDateTime(LstSales[i].Sale_SaleTimeStamp).ToString(salesRprt.SessionId), CellValues.String, 3),
                                    ConstructCell(LstSales[i].Product_Name, CellValues.String, 4),
                                    ConstructCell(LstSales[i].Sale_SaleType, CellValues.String, 4),
                                    ConstructCell(LstSales[i].Sale_Status, CellValues.String, 4),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].Sale_HtlCst), CellValues.Number, 9),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].Sale_CstmrSlsPrc), CellValues.Number, 9),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].Sale_TaxField), CellValues.Number, 9),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].SlsCtgryTx_SrcvChrgPrcng), CellValues.Number, 9),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].SlsCtgryTx_SrcvChrgTax), CellValues.Number, 9),
                                    ConstructCell(String.Format("{0:0.00}", LstSales[i].Sale_LineTotal), CellValues.Number, 9),
                                    ConstructCell(LstSales[i].Sale_User, CellValues.String, 4)
                                );
                        }

                        sheetData.AppendChild(row);
                    }
                    row = new Row();
                    row.Append
                        (
                            ConstructCell("", CellValues.String, 7),
                            ConstructCell("", CellValues.String, 7),
                            ConstructCell("", CellValues.String, 7),
                            ConstructCell("", CellValues.String, 7),
                            ConstructCell("", CellValues.String, 7),
                            ConstructCell("", CellValues.String, 7),
                            ConstructCell("Total :", CellValues.String, 7),
                            ConstructCell(String.Format("{0:0.00}", LstSales[LstSales.Count - 1].Sale_HtlCst), CellValues.Number, 11),
                            ConstructCell(String.Format("{0:0.00}", LstSales[LstSales.Count - 1].Sale_CstmrSlsPrc), CellValues.Number, 11),
                            ConstructCell(String.Format("{0:0.00}", LstSales[LstSales.Count - 1].Sale_TaxField), CellValues.Number, 11),
                            ConstructCell(String.Format("{0:0.00}", LstSales[LstSales.Count - 1].SlsCtgryTx_SrcvChrgPrcng), CellValues.Number, 11),
                            ConstructCell(String.Format("{0:0.00}", LstSales[LstSales.Count - 1].SlsCtgryTx_SrcvChrgTax), CellValues.Number, 11),
                            ConstructCell(String.Format("{0:0.00}", LstSales[LstSales.Count - 1].Sale_LineTotal), CellValues.Number, 11),
                            ConstructCell("", CellValues.String, 7)
                        );
                    sheetData.AppendChild(row);
                }


                MergeCells mergeCells = new MergeCells();


                mergeCells.Append(new MergeCell() { Reference = new StringValue("F1:I4") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("F5:I5") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("F6:I6") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("F7:I7") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("F8:I8") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("F9:I9") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("F10:I10") });

                AddImage(worksheetPart, LoadImage(appDfts.minibarlogo), "Minibar Logo", 150, 80, 7, 1, 495300, 0, 8, 4, 778925, 190500);
                worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());




                worksheetPart.Worksheet.Save();
            }
        }


        private static DocumentFormat.OpenXml.Spreadsheet.Cell ConstructCellAtCell(string value, string cellloc, CellValues dataType, uint styleIndex = 0)
        {
            return new Cell()
            {
                CellReference = cellloc,
                CellValue = new CellValue(value),
                DataType = new EnumValue<CellValues>(dataType),
                StyleIndex = styleIndex
            };
        }

        private static DocumentFormat.OpenXml.Spreadsheet.Cell ConstructCell(string value, CellValues dataType, uint styleIndex = 0)
        {
            return new Cell()
            {
                CellValue = new CellValue(value),
                DataType = new EnumValue<CellValues>(dataType),
                StyleIndex = styleIndex
            };
        }

        private static Stylesheet GenerateStylesheet()
        {
            Stylesheet styleSheet = null;

            Fonts fonts = new Fonts(
                new Font(
                    new FontSize() { Val = 12 },
                    new FontName() { Val = "Arial" },
                    new Bold()

                ),
                new Font(
                    new FontSize() { Val = 11 },
                    new Color() { Rgb = "FFFFFF" },
                    new FontName() { Val = "Arial" },
                    new Bold()

                ),
                new Font(
                    new FontSize() { Val = 11 },
                    new FontName() { Val = "Arial" }

                ),
                new Font(
                    new FontSize() { Val = 11 },
                    new Color() { Rgb = "FF0000" },
                    new FontName() { Val = "Arial" }

                ),
                new Font(
                    new FontSize() { Val = 11 },
                    new FontName() { Val = "Arial" },
                    new Bold()

                ));

            Fills fills = new Fills(
                    new Fill(new PatternFill() { PatternType = PatternValues.None }),
                    new Fill(new PatternFill() { PatternType = PatternValues.None }),
                    new Fill(new PatternFill(new ForegroundColor() { Rgb = new HexBinaryValue() { Value = "FF005395" } }) { PatternType = PatternValues.Solid }) // Fill with background (hex color code)

                );

            Borders borders = new Borders(new Border());

            CellFormats cellFormats = new CellFormats(
                    new CellFormat(),
                    new CellFormat { FontId = 0, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, WrapText = true } }, // Index 1 - Hotel Info
                    new CellFormat { FontId = 1, FillId = 2, BorderId = 0, ApplyBorder = true, ApplyFill = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Center, WrapText = true } }, // Index 2 -  Header
                    new CellFormat { FontId = 2, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, WrapText = true } }, // Index 3 -  Body right aligned
                    new CellFormat { FontId = 2, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Left, WrapText = true } }, // Index 4 -  Body left aligned
                    new CellFormat { FontId = 3, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, WrapText = true } }, // Index 5 -  Body right aligned - red
                    new CellFormat { FontId = 3, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Left, WrapText = true } }, // Index 6 -  Body left aligned - red
                    new CellFormat { FontId = 4, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, WrapText = true } }, // Index 7 -  Body bold font right aligned
                    new CellFormat { FontId = 4, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Left, WrapText = true } }, // Index 8 -  Body bold font left aligned
                    new CellFormat { FontId = 2, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, WrapText = true }, NumberFormatId = 2, ApplyNumberFormat = true }, // Index 9 -  Decimal format 2 digit
                    new CellFormat { FontId = 3, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, WrapText = true }, NumberFormatId = 2, ApplyNumberFormat = true },  // Index 10 -  Decimal format 2 digit - red
                    new CellFormat { FontId = 4, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, WrapText = true }, NumberFormatId = 2, ApplyNumberFormat = true }, // Index 11 -  Decimal format 2 digit bold
                    new CellFormat { FontId = 2, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, WrapText = true }, NumberFormatId = 10, ApplyNumberFormat = true }, // Index 12 -  Decimal format 2 digit %
                    new CellFormat { FontId = 3, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, WrapText = true }, NumberFormatId = 10, ApplyNumberFormat = true },  // Index 13 -  Decimal format 2 digit - red %
                    new CellFormat { FontId = 4, FillId = 0, BorderId = 0, ApplyBorder = true, Alignment = new Alignment() { Horizontal = HorizontalAlignmentValues.Right, WrapText = true }, NumberFormatId = 10, ApplyNumberFormat = true } // Index 14 -  Decimal format 2 digit bold %
                );

            styleSheet = new Stylesheet(fonts, fills, borders, cellFormats);

            return styleSheet;
        }


        public static string create_file_path_Excel(string foldername)
        {
            int i = 0;
            string file_name = "";
            if (!Directory.Exists($"{appDfts.AUTOREPORTPATH}\\{foldername}"))
            {
                Directory.CreateDirectory($"{appDfts.AUTOREPORTPATH}\\{foldername}");
            }
            if (Directory.Exists($"{appDfts.AUTOREPORTPATH}\\{foldername}"))
            {

                while (true)
                {
                    if (i == 0)
                    {
                        file_name = Convert.ToDateTime(DateTime.Now).ToString("dd_MM_yyyy_HH_mm_ss");
                    }
                    else
                    {
                        file_name = Convert.ToDateTime(DateTime.Now).ToString("dd_MM_yyyy_HH_mm_ss") + "_i";
                    }
                    if (!File.Exists($"{appDfts.AUTOREPORTPATH}\\{foldername}\\{foldername}_{file_name}.xlsx"))
                    {
                        break;
                    }
                    i += 1;

                }
            }
            return $"\\{foldername}\\{foldername}_{file_name}";
        }
        #endregion

        public static string AttAct_Report_Html_PDF(List<AttendantActReport> LstRprt, AttendantActReportFlt Rprt)
        {
            string html = "";
            string dynamicObj = "";
            StringBuilder dataBuilder = new();

            int total = 0;
            if (!LstRprt[0].ErrorDesc.Contains("-1"))
                total = LstRprt.Count;

            html = File.ReadAllText($"{appDfts.AutoReportTemplatesPath}\\\\AttendantActivityReport.html");

            html = html
                .Replace("{HOTEL_NAME}", CommQueueManager.GetAddresses().ADR_HtlName)
                .Replace("{NO_OF_RECORDS}", total.ToString());

            dynamicObj = GenDynamicObject(ref html).dynmcObj;
            GenFormattedDate(ref html, Rprt.StartDate, Rprt.EndDate, Rprt.SessionId);

            if (!LstRprt[0].ErrorDesc.Contains("-1"))
            {
                string temp = "";
                for (int i = 0; i < LstRprt.Count; i++)
                {
                    temp = dynamicObj;
                    temp = temp
                        .Replace("{ATTENDANT}", LstRprt[i].AAR_UserName)
                        .Replace("{ROOM_NUMBER}", LstRprt[i].AAR_RmNum)
                        .Replace("{BAR_ID}", LstRprt[i].AAR_BarId)
                        .Replace("{REFILL_STATUS}", LstRprt[i].AAR_RflSts)
                        .Replace("{REFILL_REASON}", LstRprt[i].AAR_RflReason)
                        .Replace("{DATE_AND_TIME}", Convert.ToDateTime(LstRprt[i].AAR_RflDate).ToString(Rprt.SessionId));
                    dataBuilder.Append(temp);
                }
            }

            html = html.Replace("{TABLE_DATA}", dataBuilder.ToString());

            //DateTime dt = DateTime.Now;
            //string filePath = $"{appDfts.AUTOREPORTPATH}\\AttendantActivity\\AttendantActivity_{dt.ToString("dd_MM_yy_HHmmss")}.html";

            //using (FileStream fs = File.Create(filePath))
            //{
            //    // File is created and opened, do any necessary operations here
            //}

            //File.WriteAllText(filePath, html);

            return html;
        }
        public static string Create_AttAct_PDF(List<AttendantActReport> LstRprt, AttendantActReportFlt Rprt)
        {
            #region PDF

            string filename = "";
            try
            {
                filename = create_file_path("AttendantActivity");
                //System.IO.FileStream fs = new FileStream("C:\\Users\\DELL\\Desktop\\Automatic Reports\\" + $"{filename}.pdf", FileMode.Create);
                System.IO.FileStream fs = new FileStream(appDfts.AUTOREPORTPATH + $"{filename}.pdf", FileMode.Create);
                fs.Close();
                PdfWriter writer = new PdfWriter(appDfts.AUTOREPORTPATH + $"{filename}.pdf");
                PdfDocument pdf = new PdfDocument(writer);
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new PageEventHandler(Rprt.EndDate.ToString(Rprt.SessionId.Split()[0])));
                pdf.SetDefaultPageSize(PageSize.A4.Rotate());
                Document document = new Document(pdf);
                Image img = new Image(ImageDataFactory
                .Create(appDfts.minibarlogo))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                .SetHeight(80);
                document.Add(img);

                ConverterProperties properties = new ConverterProperties();
                HtmlConverter.ConvertToPdf(AttAct_Report_Html_PDF(LstRprt, Rprt), pdf, properties);
                //document.Close();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_AttAct_PDF");
            }

            #endregion
            return filename + ".pdf";
        }

        public static void CreateExcelDoc(string fileName, List<AttendantActReport> LstRprt, AttendantActReportFlt Rprt)
        {

            using (SpreadsheetDocument document = SpreadsheetDocument.Create(appDfts.AUTOREPORTPATH + $"{fileName}.xlsx", SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet();

                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

                Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Attendant Activity" };

                sheets.Append(sheet);


                Columns columns = new Columns(
                        new Column
                        {
                            Min = 1,
                            Max = 3,
                            Width = 20,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 4,
                            Max = 6,
                            Width = 25,
                            CustomWidth = true
                        }
                        );

                worksheetPart.Worksheet.AppendChild(columns);



                workbookPart.Workbook.Save();

                WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylePart.Stylesheet = GenerateStylesheet();
                stylePart.Stylesheet.Save();

                SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                Row row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("Minibar Operating System 10", "A5", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{CommQueueManager.GetAddresses().ADR_HtlName}", "A6", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("Attendant Activity Report", "A7", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{(LstRprt[0].ErrorDesc.Contains("-1") ? 0 : LstRprt.Count)} Records", "A8", CellValues.String, 1));
                sheetData.AppendChild(row);

                string dynamicDate = "";
                if (dateRangeFlg)
                {
                    dynamicDate = $"{Convert.ToDateTime(Rprt.StartDate).ToString(Rprt.SessionId)} to {Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";
                }
                else
                    dynamicDate = $"{Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";

                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{dynamicDate}", "A9", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("", "A10", CellValues.String, 0));
                sheetData.AppendChild(row);


                row = new Row();
                row.Append(
                    ConstructCell("Attendant", CellValues.String, 2),
                    ConstructCell("Room Number", CellValues.String, 2),
                    ConstructCell("Bar ID", CellValues.String, 2),
                    ConstructCell("Refill Status", CellValues.String, 2),
                    ConstructCell("Refill Reason", CellValues.String, 2),
                    ConstructCell("Date and Time", CellValues.String, 2));
                sheetData.AppendChild(row);

                var worksheet = worksheetPart.Worksheet;
                var sheetViews = worksheet.GetFirstChild<SheetViews>();
                if (sheetViews == null)
                {
                    sheetViews = new SheetViews();
                    worksheet.InsertAfter(sheetViews, worksheet.SheetFormatProperties);
                }
                sheetViews.AppendChild(new SheetView()
                {
                    WorkbookViewId = (UInt32Value)0U,
                    Pane = new Pane() { VerticalSplit = 11D, TopLeftCell = "A12", ActivePane = PaneValues.BottomLeft, State = PaneStateValues.Frozen },
                });

                if (!LstRprt[0].ErrorDesc.Contains("-1"))
                {
                    for (int i = 0; i < LstRprt.Count; i++)
                    {
                        row = new Row();
                        row.Append(
                            ConstructCell(LstRprt[i].AAR_UserName, CellValues.String, 4),
                            ConstructCell(LstRprt[i].AAR_RmNum, isDigitsOnly(LstRprt[i].AAR_RmNum), 3),
                            ConstructCell(LstRprt[i].AAR_BarId, isDigitsOnly(LstRprt[i].AAR_BarId), 3),
                            ConstructCell(LstRprt[i].AAR_RflSts, CellValues.String, 4),
                            ConstructCell(LstRprt[i].AAR_RflReason, CellValues.String, 4),
                            ConstructCell(LstRprt[i].AAR_RflDate == DateTime.MinValue ? "" : Convert.ToDateTime(LstRprt[i].AAR_RflDate).ToString(Rprt.SessionId), CellValues.String, 3));

                        sheetData.AppendChild(row);
                    }
                }


                MergeCells mergeCells = new MergeCells();


                mergeCells.Append(new MergeCell() { Reference = new StringValue("A1:F4") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A5:F5") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A6:F6") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A7:F7") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A8:F8") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A9:F9") });

                AddImage(worksheetPart, LoadImage(appDfts.minibarlogo), "Minibar Logo", 150, 80, 3, 1, 1569675, 0, 4, 4, 1424675, 152400);
                worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());



                worksheetPart.Worksheet.Save();
            }
        }
        public static string Create_AttAct_Excel(List<AttendantActReport> LstRprt, AttendantActReportFlt Rprt)
        {
            string filename = "";
            try
            {
                filename = create_file_path_Excel("AttendantActivity");
                CreateExcelDoc(filename, LstRprt, Rprt);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_AttAct_Excel");
            }

            return filename + ".xlsx";
        }

        public static string Events_Report_Html_PDF(List<EventsReport> LstRprt, EventsRprtFlt Rprt)
        {
            string html = "";
            string dynamicObj = "";
            StringBuilder dataBuilder = new();

            int total = 0;
            if (!LstRprt[0].ErrorDesc.Contains("-1"))
                total = LstRprt.Count;

            html = File.ReadAllText($"{appDfts.AutoReportTemplatesPath}\\\\EventsReport.html");

            html = html
                .Replace("{HOTEL_NAME}", CommQueueManager.GetAddresses().ADR_HtlName)
                .Replace("{NO_OF_RECORDS}", total.ToString());

            dynamicObj = GenDynamicObject(ref html).dynmcObj;
            GenFormattedDate(ref html, Rprt.StartDate, Rprt.EndDate, Rprt.SessionId);

            if (!LstRprt[0].ErrorDesc.Contains("-1"))
            {
                string temp = "";
                for (int i = 0; i < LstRprt.Count; i++)
                {
                    temp = dynamicObj;
                    temp = temp
                        .Replace("{USER}", LstRprt[i].Evnt_UserName)
                        .Replace("{ROOM_NUMBER}", LstRprt[i].Evnt_RoomNumber)
                        .Replace("{EVENT_TYPE}", LstRprt[i].Evnt_Type)
                        .Replace("{DESCRIPTION}", LstRprt[i].Evnt_Desc)
                        //.Replace("{CREATION_DATE}", Convert.ToDateTime(LstRprt[i].Evnt_CrtDtTime).ToString(Rprt.SessionId));
                        .Replace("{REPORTED_DATE}", Convert.ToDateTime(LstRprt[i].Evnt_RptTime).ToString(Rprt.SessionId));
                    dataBuilder.Append(temp);
                }
            }

            html = html.Replace("{TABLE_DATA}", dataBuilder.ToString());

            //DateTime dt = DateTime.Now;
            //string filePath = $"{appDfts.AUTOREPORTPATH}\\Events\\Events_{dt.ToString("dd_MM_yy_HHmmss")}.html";

            //using (FileStream fs = File.Create(filePath))
            //{
            //   // File is created and opened, do any necessary operations here
            //}

            //File.WriteAllText(filePath, html);

            return html;
        }
        public static string Create_Evnts_PDF(List<EventsReport> LstRprt, EventsRprtFlt Rprt)
        {
            #region PDF

            string filename = "";
            try
            {
                filename = create_file_path("Events");
                //System.IO.FileStream fs = new FileStream("C:\\Users\\DELL\\Desktop\\Automatic Reports\\" + $"{filename}.pdf", FileMode.Create);
                System.IO.FileStream fs = new FileStream(appDfts.AUTOREPORTPATH + $"{filename}.pdf", FileMode.Create);
                fs.Close();
                PdfWriter writer = new PdfWriter(appDfts.AUTOREPORTPATH + $"{filename}.pdf");
                PdfDocument pdf = new PdfDocument(writer);
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new PageEventHandler(Rprt.EndDate.ToString(Rprt.SessionId.Split()[0])));
                pdf.SetDefaultPageSize(PageSize.A4.Rotate());
                Document document = new Document(pdf);
                Image img = new Image(ImageDataFactory
                .Create(appDfts.minibarlogo))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                .SetHeight(80);
                document.Add(img);

                ConverterProperties properties = new ConverterProperties();
                HtmlConverter.ConvertToPdf(Events_Report_Html_PDF(LstRprt, Rprt), pdf, properties);
                //document.Close();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_Evnts_PDF");
            }

            #endregion
            return filename + ".pdf";
        }

        public static void CreateExcelDoc(string fileName, List<EventsReport> LstRprt, EventsRprtFlt Rprt)
        {

            using (SpreadsheetDocument document = SpreadsheetDocument.Create(appDfts.AUTOREPORTPATH + $"{fileName}.xlsx", SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet();

                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

                Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Events" };

                sheets.Append(sheet);


                Columns columns = new Columns(
                        new Column
                        {
                            Min = 1,
                            Max = 1,
                            Width = 13,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 2,
                            Max = 2,
                            Width = 20,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 3,
                            Max = 3,
                            Width = 30,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 4,
                            Max = 4,
                            Width = 60,
                            CustomWidth = true
                        }
                        ,
                        new Column
                        {
                            Min = 5,
                            Max = 5,
                            Width = 20,
                            CustomWidth = true
                        }
                        );

                worksheetPart.Worksheet.AppendChild(columns);

                workbookPart.Workbook.Save();

                WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylePart.Stylesheet = GenerateStylesheet();
                stylePart.Stylesheet.Save();

                SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                Row row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("Minibar Operating System 10", "A5", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{CommQueueManager.GetAddresses().ADR_HtlName}", "A6", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("Events Report", "A7", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{(LstRprt[0].ErrorDesc.Contains("-1") ? 0 : LstRprt.Count)} Records", "A8", CellValues.String, 1));
                sheetData.AppendChild(row);

                string dynamicDate = "";
                if (dateRangeFlg)
                {
                    dynamicDate = $"{Convert.ToDateTime(Rprt.StartDate).ToString(Rprt.SessionId)} to {Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";
                }
                else
                    dynamicDate = $"{Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";

                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{dynamicDate}", "A9", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("", "A10", CellValues.String, 0));
                sheetData.AppendChild(row);


                row = new Row();
                row.Append(
                    ConstructCell("Room Number", CellValues.String, 2),
                    ConstructCell("User", CellValues.String, 2),
                    ConstructCell("Event Type", CellValues.String, 2),
                    ConstructCell("Description", CellValues.String, 2),
                    ConstructCell("Event Date Time", CellValues.String, 2));
                sheetData.AppendChild(row);

                var worksheet = worksheetPart.Worksheet;
                var sheetViews = worksheet.GetFirstChild<SheetViews>();
                if (sheetViews == null)
                {
                    sheetViews = new SheetViews();
                    worksheet.InsertAfter(sheetViews, worksheet.SheetFormatProperties);
                }
                sheetViews.AppendChild(new SheetView()
                {
                    WorkbookViewId = (UInt32Value)0U,
                    Pane = new Pane() { VerticalSplit = 11D, TopLeftCell = "A12", ActivePane = PaneValues.BottomLeft, State = PaneStateValues.Frozen },
                });

                if (!LstRprt[0].ErrorDesc.Contains("-1"))
                {
                    for (int i = 0; i < LstRprt.Count; i++)
                    {
                        row = new Row();
                        row.Append(
                            ConstructCell(LstRprt[i].Evnt_RoomNumber, isDigitsOnly(LstRprt[i].Evnt_RoomNumber), 3),
                            ConstructCell(LstRprt[i].Evnt_UserName, CellValues.String, 4),
                            ConstructCell(LstRprt[i].Evnt_Type, CellValues.String, 4),
                            ConstructCell(LstRprt[i].Evnt_Desc, CellValues.String, 4),
                            ConstructCell(LstRprt[i].Evnt_RptTime.ToString(Rprt.SessionId), CellValues.String, 3));

                        sheetData.AppendChild(row);
                    }
                }


                MergeCells mergeCells = new MergeCells();


                mergeCells.Append(new MergeCell() { Reference = new StringValue("A1:E4") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A5:E5") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A6:E6") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A7:E7") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A8:E8") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A9:E9") });

                worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

                AddImage(worksheetPart, LoadImage(appDfts.minibarlogo), "Minibar Logo", 150, 80, 3, 1, 2514600, 0, 4, 4, 1512350, 161925);


                worksheetPart.Worksheet.Save();
            }
        }
        public static string Create_Evnts_Excel(List<EventsReport> LstRprt, EventsRprtFlt Rprt)
        {
            string filename = "";
            try
            {
                filename = create_file_path_Excel("Events");
                CreateExcelDoc(filename, LstRprt, Rprt);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_Evnts_Excel");
            }

            return filename + ".xlsx";
        }

        public static string RflAct_Report_Html_PDF(List<RefillActReport> LstRprt, RefillActReportFlt Rprt)
        {
            string html = "";
            string dynamicObj = "";
            StringBuilder dataBuilder = new();

            int total = 0;
            if (!LstRprt[0].ErrorDesc.Contains("-1"))
                total = LstRprt.Count - 1;

            html = File.ReadAllText($"{appDfts.AutoReportTemplatesPath}\\\\RefillActivityReport.html");

            html = html
                .Replace("{HOTEL_NAME}", CommQueueManager.GetAddresses().ADR_HtlName)
                .Replace("{NO_OF_RECORDS}", total.ToString())
                .Replace("{CURRENCY}", CommQueueManager.getMyGlobalOpts().getSystemCurrencyType());

            dynamicObj = GenDynamicObject(ref html).dynmcObj;
            GenFormattedDate(ref html, Rprt.StartDate, Rprt.EndDate, Rprt.SessionId);

            if (!LstRprt[0].ErrorDesc.Contains("-1"))
            {
                string temp = "";
                for (int i = 0; i < LstRprt.Count - 1; i++)
                {
                    temp = dynamicObj;
                    temp = temp
                        .Replace("{USER}", LstRprt[i].RAR_UserName)
                        .Replace("{START_DATE}", Convert.ToDateTime(LstRprt[i].RAR_StrtDt).ToString(Rprt.SessionId))
                        .Replace("{END_DATE}", LstRprt[i].RAR_EndDt == helper_repository.datetimedefault() ? "" : Convert.ToDateTime(LstRprt[i].RAR_EndDt).ToString(Rprt.SessionId))
                        .Replace("{PREPARED}", LstRprt[i].RAR_Prpared.ToString())
                        .Replace("{VISITED}", LstRprt[i].RAR_Visited.ToString())
                        .Replace("{REFILLED}", LstRprt[i].RAR_Refilled.ToString())
                        .Replace("{DND}", LstRprt[i].RAR_Dnd.ToString())
                        .Replace("{NOT_VSTD_RFLD}", LstRprt[i].RAR_NtRflled.ToString())
                        .Replace("{RFL_DAY}", LstRprt[i].RAR_RflPrDy.ToString())
                        .Replace("{RFL_EFF}", String.Format("{0:0.00}", LstRprt[i].RAR_RflEffcny) + "%")
                        .Replace("{RFL_TIME}", LstRprt[i].RAR_RflTime)
                        .Replace("{SRVC_CHRG}", String.Format("{0:0.00}", LstRprt[i].RAR_SrvcChrg));
                    dataBuilder.Append(temp);
                }
            }

            html = html
                .Replace("{TTL_PRPD}", LstRprt[LstRprt.Count - 1].RAR_Prpared.ToString())
                .Replace("{TTL_VSTD}", LstRprt[LstRprt.Count - 1].RAR_Visited.ToString())
                .Replace("{TTL_RFLD}", LstRprt[LstRprt.Count - 1].RAR_Refilled.ToString())
                .Replace("{TTL_DND}", LstRprt[LstRprt.Count - 1].RAR_Dnd.ToString())
                .Replace("{TTL_NTVSTD}", LstRprt[LstRprt.Count - 1].RAR_NtRflled.ToString())
                .Replace("{TTL_SRVC_CHRG}", String.Format("{0:0.00}", LstRprt[LstRprt.Count - 1].RAR_SrvcChrg));

            html = html.Replace("{TABLE_DATA}", dataBuilder.ToString());

            //DateTime dt = DateTime.Now;
            //string filePath = $"{appDfts.AUTOREPORTPATH}\\RefillActivity\\RefillActivity_{dt.ToString("dd_MM_yy_HHmmss")}.html";

            //using (FileStream fs = File.Create(filePath))
            //{
            //    // File is created and opened, do any necessary operations here
            //}

            //File.WriteAllText(filePath, html);

            return html;
        }
        public static string Create_RflAct_PDF(List<RefillActReport> LstRprt, RefillActReportFlt Rprt)
        {
            #region PDF

            string filename = "";
            try
            {
                filename = create_file_path("RefillActivity");
                //System.IO.FileStream fs = new FileStream("C:\\Users\\DELL\\Desktop\\Automatic Reports\\" + $"{filename}.pdf", FileMode.Create);
                System.IO.FileStream fs = new FileStream(appDfts.AUTOREPORTPATH + $"{filename}.pdf", FileMode.Create);
                fs.Close();
                PdfWriter writer = new PdfWriter(appDfts.AUTOREPORTPATH + $"{filename}.pdf");
                PdfDocument pdf = new PdfDocument(writer);
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new PageEventHandler(Rprt.EndDate.ToString(Rprt.SessionId.Split()[0])));
                pdf.SetDefaultPageSize(PageSize.A4.Rotate());
                Document document = new Document(pdf);
                Image img = new Image(ImageDataFactory
                .Create(appDfts.minibarlogo))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                .SetHeight(80);
                document.Add(img);

                ConverterProperties properties = new ConverterProperties();
                HtmlConverter.ConvertToPdf(RflAct_Report_Html_PDF(LstRprt, Rprt), pdf, properties);
                //document.Close();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_RflAct_PDF");
            }

            #endregion
            return filename + ".pdf";
        }
        public static void CreateExcelDoc(string fileName, List<RefillActReport> LstRprt, RefillActReportFlt Rprt)
        {

            using (SpreadsheetDocument document = SpreadsheetDocument.Create(appDfts.AUTOREPORTPATH + $"{fileName}.xlsx", SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet();

                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

                Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Refill Activity" };

                sheets.Append(sheet);


                Columns columns = new Columns(
                        new Column
                        {
                            Min = 1,
                            Max = 3,
                            Width = 18,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 4,
                            Max = 12,
                            Width = 15,
                            CustomWidth = true
                        }
                        );

                worksheetPart.Worksheet.AppendChild(columns);



                workbookPart.Workbook.Save();

                WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylePart.Stylesheet = GenerateStylesheet();
                stylePart.Stylesheet.Save();



                SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                Row row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);

                row = new Row();
                row.AppendChild(ConstructCellAtCell("Minibar Operating System 10", "E5", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{CommQueueManager.GetAddresses().ADR_HtlName}", "E6", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("Refill Activity Report", "E7", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{(LstRprt[0].ErrorDesc.Contains("-1") ? 0 : LstRprt.Count - 1)} Records", "E8", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"Currency: {CommQueueManager.getMyGlobalOpts().getSystemCurrencyType()}", "E9", CellValues.String, 1));
                sheetData.AppendChild(row);

                string dynamicDate = "";
                if (dateRangeFlg)
                {
                    dynamicDate = $"{Convert.ToDateTime(Rprt.StartDate).ToString(Rprt.SessionId)} to {Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";
                }
                else
                    dynamicDate = $"{Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";

                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{dynamicDate}", "E10", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("", "E11", CellValues.String, 0));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCell("User", CellValues.String, 2),
                    ConstructCell("Start Date", CellValues.String, 2),
                    ConstructCell("End Date", CellValues.String, 2),
                    ConstructCell("Prepared", CellValues.String, 2),
                    ConstructCell("Visited", CellValues.String, 2),
                    ConstructCell("Refilled", CellValues.String, 2),
                    ConstructCell("DND", CellValues.String, 2),
                    ConstructCell("Not Visite/Not Refilled", CellValues.String, 2),
                    ConstructCell("Refill/Day", CellValues.String, 2),
                    ConstructCell("Refill Eff.", CellValues.String, 2),
                    ConstructCell("Refill Time", CellValues.String, 2),
                    ConstructCell("Service Charge", CellValues.String, 2));
                sheetData.AppendChild(row);

                var worksheet = worksheetPart.Worksheet;
                var sheetViews = worksheet.GetFirstChild<SheetViews>();
                if (sheetViews == null)
                {
                    sheetViews = new SheetViews();
                    worksheet.InsertAfter(sheetViews, worksheet.SheetFormatProperties);
                }
                sheetViews.AppendChild(new SheetView()
                {
                    WorkbookViewId = (UInt32Value)0U,
                    Pane = new Pane() { VerticalSplit = 12D, TopLeftCell = "A13", ActivePane = PaneValues.BottomLeft, State = PaneStateValues.Frozen },
                });

                if (!LstRprt[0].ErrorDesc.Contains("-1"))
                {
                    for (int i = 0; i < LstRprt.Count - 1; i++)
                    {
                        row = new Row();
                        row.Append(
                            ConstructCell(LstRprt[i].RAR_UserName, CellValues.String, 4),
                            ConstructCell(LstRprt[i].RAR_StrtDt.ToString(Rprt.SessionId), CellValues.String, 3),
                            ConstructCell(LstRprt[i].RAR_EndDt == helper_repository.datetimedefault() ? "" : LstRprt[i].RAR_EndDt.ToString(Rprt.SessionId), CellValues.String, 3),
                            ConstructCell(LstRprt[i].RAR_Prpared.ToString(), CellValues.Number, 3),
                            ConstructCell(LstRprt[i].RAR_Visited.ToString(), CellValues.Number, 3),
                            ConstructCell(LstRprt[i].RAR_Refilled.ToString(), CellValues.Number, 3),
                            ConstructCell(LstRprt[i].RAR_Dnd.ToString(), CellValues.Number, 3),
                            ConstructCell(LstRprt[i].RAR_NtRflled.ToString(), CellValues.Number, 3),
                            ConstructCell(LstRprt[i].RAR_RflPrDy.ToString(), CellValues.Number, 3),
                            ConstructCell((LstRprt[i].RAR_RflEffcny / 100.00M).ToString(), CellValues.Number, 12),
                            ConstructCell(LstRprt[i].RAR_RflTime, CellValues.String, 3),
                            ConstructCell(LstRprt[i].RAR_SrvcChrg.ToString(), CellValues.Number, 9));

                        sheetData.AppendChild(row);
                    }
                    row = new Row();
                    row.Append(
                        ConstructCell("", CellValues.String, 7),
                        ConstructCell("", CellValues.String, 7),
                        ConstructCell("Total:", CellValues.String, 7),
                        ConstructCell(LstRprt[LstRprt.Count - 1].RAR_Prpared.ToString(), CellValues.Number, 7),
                        ConstructCell(LstRprt[LstRprt.Count - 1].RAR_Visited.ToString(), CellValues.Number, 7),
                        ConstructCell(LstRprt[LstRprt.Count - 1].RAR_Refilled.ToString(), CellValues.Number, 7),
                        ConstructCell(LstRprt[LstRprt.Count - 1].RAR_Dnd.ToString(), CellValues.Number, 7),
                        ConstructCell(LstRprt[LstRprt.Count - 1].RAR_NtRflled.ToString(), CellValues.Number, 7),
                        ConstructCell("", CellValues.String, 7),
                        ConstructCell("", CellValues.String, 7),
                        ConstructCell("", CellValues.String, 7),
                        ConstructCell(LstRprt[LstRprt.Count - 1].RAR_SrvcChrg.ToString(), CellValues.Number, 11));

                    sheetData.AppendChild(row);
                }


                MergeCells mergeCells = new MergeCells();


                mergeCells.Append(new MergeCell() { Reference = new StringValue("E1:H4") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("E5:H5") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("E6:H6") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("E7:H7") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("E8:H8") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("E9:H9") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("E10:H10") });

                AddImage(worksheetPart, LoadImage(appDfts.minibarlogo), "Minibar Logo", 150, 80, 6, 1, 485775, 0, 7, 4, 769400, 180975);
                worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

                worksheetPart.Worksheet.Save();
            }
        }
        public static string Create_RflAct_Excel(List<RefillActReport> LstRprt, RefillActReportFlt Rprt)
        {
            string filename = "";
            try
            {
                filename = create_file_path_Excel("RefillActivity");
                CreateExcelDoc(filename, LstRprt, Rprt);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_RflAct_Excel");
            }

            return filename + ".xlsx";
        }

        public static string RmRflDtls_Report_Html_PDF(List<RmReflDtlsReport> LstRprt, RmReflDtlsReportFlt Rprt)
        {
            string html = "";
            string dynamicObj_head = "";
            string dynamicObj_body = "";
            StringBuilder dataBuilder = new();

            int total = 0;
            if (!LstRprt[0].ErrorDesc.Contains("-1"))
                total = LstRprt.Count;

            html = File.ReadAllText($"{appDfts.AutoReportTemplatesPath}\\\\RoomRefillDetailsReport.html");

            html = html.Replace("{HOTEL_NAME}", CommQueueManager.GetAddresses().ADR_HtlName);
            html = html.Replace("{NO_OF_BARS}", total.ToString());

            dynamicObj_head = GenDynamicObject(ref html, "<dynamic-head>", "</dynamic-head>").dynmcObj;
            dynamicObj_body = GenDynamicObject(ref html, "<dynamic-body>", "</dynamic-body>").dynmcObj;
            GenFormattedDate(ref html, Convert.ToDateTime(Rprt.StartDate), Convert.ToDateTime(Rprt.EndDate), Rprt.SessionId);

            string temp_head = "";
            for (int i = 0; i < LstRprt.Count; i++)
            {
                StringBuilder temp = new();
                temp_head = dynamicObj_head;
                temp_head = temp_head
                            .Replace("{NO_OF_RECORDS}", LstRprt[i].RRD_PrdInfo != null ? LstRprt[i].RRD_PrdInfo.Count.ToString() : "0")
                            .Replace("{ROOM_NUMBER}", LstRprt[i].RRD_RmNum != null ? LstRprt[i].RRD_RmNum : "")
                            .Replace("{BAR_ID}", LstRprt[i].RRD_BarId != null ? LstRprt[i].RRD_BarId : "")
                            .Replace("{MENU_NAME}", LstRprt[i].RRD_BarMenuName != null ? LstRprt[i].RRD_BarMenuName : "")
                            .Replace("{ATTENDANT}", LstRprt[i].RRD_UserName != null ? LstRprt[i].RRD_UserName : "");

                string temp_body = "";
                if (LstRprt[i].RRD_PrdInfo != null)
                {
                    for (int j = 0; j < LstRprt[i].RRD_PrdInfo.Count; j++)
                    {
                        temp_body = dynamicObj_body;
                        temp_body = temp_body
                            .Replace("{PRODUCT_NAME}", LstRprt[i].RRD_PrdInfo[j].PES_PrdName)
                            .Replace("{QTY}", LstRprt[i].RRD_PrdInfo[j].PES_Qty.ToString());
                        temp.Append(temp_body);
                    }
                }
                temp_head = temp_head.Replace("{TEMP_BODY}", temp.ToString());
                dataBuilder.Append(temp_head);
            }

            html = html.Replace("{TABLE_DATA}", dataBuilder.ToString());

            //DateTime dt = DateTime.Now;
            //string filePath = $"{appDfts.AUTOREPORTPATH}\\RoomRefillDetails\\RoomRefillDetails_{dt.ToString("dd_MM_yy_HHmmss")}.html";

            //using (FileStream fs = File.Create(filePath))
            //{
            //    // File is created and opened, do any necessary operations here
            //}

            //File.WriteAllText(filePath, html);

            return html;
        }
        public static string Create_RmRflDtls_PDF(List<RmReflDtlsReport> LstRprt, RmReflDtlsReportFlt Rprt)
        {
            #region PDF

            string filename = "";
            try
            {
                filename = create_file_path("RoomRefillDetails");
                //System.IO.FileStream fs = new FileStream("C:\\Users\\DELL\\Desktop\\Automatic Reports\\" + $"{filename}.pdf", FileMode.Create);
                System.IO.FileStream fs = new FileStream(appDfts.AUTOREPORTPATH + $"{filename}.pdf", FileMode.Create);
                fs.Close();
                PdfWriter writer = new PdfWriter(appDfts.AUTOREPORTPATH + $"{filename}.pdf");
                PdfDocument pdf = new PdfDocument(writer);
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new PageEventHandler(Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId.Split()[0])));
                pdf.SetDefaultPageSize(PageSize.A4.Rotate());
                Document document = new Document(pdf);
                Image img = new Image(ImageDataFactory
                .Create(appDfts.minibarlogo))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                .SetHeight(80);
                document.Add(img);

                ConverterProperties properties = new ConverterProperties();
                HtmlConverter.ConvertToPdf(RmRflDtls_Report_Html_PDF(LstRprt, Rprt), pdf, properties);
                //document.Close();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_RmRflDtls_PDF");
            }

            #endregion
            return filename + ".pdf";
        }
        public static void CreateExcelDoc(string fileName, List<RmReflDtlsReport> LstRprt, RmReflDtlsReportFlt Rprt)
        {

            using (SpreadsheetDocument document = SpreadsheetDocument.Create(appDfts.AUTOREPORTPATH + $"{fileName}.xlsx", SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet();

                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

                Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Room Refill Detaills" };

                sheets.Append(sheet);


                Columns columns = new Columns(
                        new Column
                        {
                            Min = 1,
                            Max = 1,
                            Width = 20,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 2,
                            Max = 3,
                            Width = 15,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 4,
                            Max = 4,
                            Width = 25,
                            CustomWidth = true
                        }
                        );

                worksheetPart.Worksheet.AppendChild(columns);



                workbookPart.Workbook.Save();

                WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylePart.Stylesheet = GenerateStylesheet();
                stylePart.Stylesheet.Save();



                SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                Row row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);

                row = new Row();
                row.AppendChild(ConstructCellAtCell("Minibar Operating System 10", "A5", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{CommQueueManager.GetAddresses().ADR_HtlName}", "A6", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("Room Refill Detaills Report", "A7", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"No of Bars: {(LstRprt[0].ErrorDesc.Contains("-1") ? 0 : LstRprt.Count)}", "A8", CellValues.String, 1));
                sheetData.AppendChild(row);

                string dynamicDate = "";
                if (dateRangeFlg)
                {
                    dynamicDate = $"{Convert.ToDateTime(Rprt.StartDate).ToString(Rprt.SessionId)} to {Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";
                }
                else
                    dynamicDate = $"{Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";

                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{dynamicDate}", "A9", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("", "A10", CellValues.String, 0));
                sheetData.AppendChild(row);

                MergeCells mergeCells = new MergeCells();


                mergeCells.Append(new MergeCell() { Reference = new StringValue("A1:D4") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A5:D5") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A6:D6") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A7:D7") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A8:D8") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A9:D9") });

                int lastIndex = 10;
                for (int i = 0; i < LstRprt.Count; i++)
                {
                    int rec = LstRprt[i].RRD_PrdInfo != null ? LstRprt[i].RRD_PrdInfo.Count : 0;
                    row = new Row();
                    row.AppendChild(ConstructCell($"No. Of Records: {rec}", CellValues.String, 8));
                    sheetData.AppendChild(row);
                    lastIndex++;
                    row = new Row();
                    row.Append(
                            ConstructCell("Room Number", CellValues.String, 8),
                            ConstructCell(LstRprt[i].RRD_RmNum, isDigitsOnly(LstRprt[i].RRD_RmNum), 3),
                            ConstructCell("Menu Name", CellValues.String, 8),
                            ConstructCell(LstRprt[i].RRD_BarMenuName, CellValues.String, 4));
                    sheetData.AppendChild(row);
                    lastIndex++;

                    row = new Row();
                    row.Append(
                            ConstructCell("Bar ID", CellValues.String, 8),
                            ConstructCell(LstRprt[i].RRD_BarId, isDigitsOnly(LstRprt[i].RRD_BarId), 3),
                            ConstructCell("Attendant Name", CellValues.String, 8),
                            ConstructCell(LstRprt[i].RRD_UserName, CellValues.String, 4));
                    sheetData.AppendChild(row);
                    lastIndex++;

                    row = new Row();
                    row.Append(
                            ConstructCell("Product Name", CellValues.String, 2),
                            ConstructCell("", CellValues.String, 2),
                            ConstructCell("Quantity", CellValues.String, 2),
                            ConstructCell("", CellValues.String, 2));
                    sheetData.AppendChild(row);
                    lastIndex++;
                    mergeCells.Append(new MergeCell() { Reference = new StringValue($"A{lastIndex}:B{lastIndex}") });
                    mergeCells.Append(new MergeCell() { Reference = new StringValue($"C{lastIndex}:D{lastIndex}") });
                    if (!LstRprt[i].ErrorDesc.Contains("-1"))
                    {
                        if (LstRprt[i].RRD_PrdInfo != null)
                        {
                            for (int j = 0; j < LstRprt[i].RRD_PrdInfo.Count; j++)
                            {
                                row = new Row();
                                row.Append(
                                        ConstructCell(LstRprt[i].RRD_PrdInfo[j].PES_PrdName, CellValues.String, 4),
                                        ConstructCell("", CellValues.String, 4),
                                        ConstructCell(LstRprt[i].RRD_PrdInfo[j].PES_Qty.ToString(), CellValues.Number, 3),
                                        ConstructCell("", CellValues.String, 4));
                                sheetData.AppendChild(row);
                                lastIndex++;
                                mergeCells.Append(new MergeCell() { Reference = new StringValue($"A{lastIndex}:B{lastIndex}") });
                                mergeCells.Append(new MergeCell() { Reference = new StringValue($"C{lastIndex}:D{lastIndex}") });
                            }
                            row = new Row();
                            sheetData.AppendChild(row);
                            lastIndex++;
                        }
                    }
                }

                AddImage(worksheetPart, LoadImage(appDfts.minibarlogo), "Minibar Logo", 150, 80, 2, 1, 704850, 28575, 3, 4, 988475, 180975);
                worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

                worksheetPart.Worksheet.Save();
            }
        }
        public static string Create_RmRflDtls_Excel(List<RmReflDtlsReport> LstRprt, RmReflDtlsReportFlt Rprt)
        {
            string filename = "";
            try
            {
                filename = create_file_path_Excel("RoomRefillDetails");
                CreateExcelDoc(filename, LstRprt, Rprt);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_RmRflDtls_Excel");
            }

            return filename + ".xlsx";
        }

        public static string SlsByPrd_Report_Html_PDF(List<SalesByPrdRprt> LstRprt, SalesByPrdRprtFlt Rprt)
        {
            string html = "";
            string dynamicObj = "";
            StringBuilder dataBuilder = new();

            int total = 0;
            if (!LstRprt[0].ErrorDesc.Contains("-1"))
                total = LstRprt.Count - 1;

            html = File.ReadAllText($"{appDfts.AutoReportTemplatesPath}\\\\SalesByProductReport.html");

            html = html
                .Replace("{HOTEL_NAME}", CommQueueManager.GetAddresses().ADR_HtlName)
                .Replace("{NO_OF_RECORDS}", total.ToString())
                .Replace("{CURRENCY}", CommQueueManager.getMyGlobalOpts().getSystemCurrencyType());

            dynamicObj = GenDynamicObject(ref html).dynmcObj;
            GenFormattedDate(ref html, Rprt.StartDate, Rprt.EndDate, Rprt.SessionId);

            if (!LstRprt[0].ErrorDesc.Contains("-1"))
            {
                string temp = "";
                for (int i = 0; i < LstRprt.Count - 1; i++)
                {
                    temp = dynamicObj;
                    temp = temp
                        .Replace("{PRODUCT}", LstRprt[i].Prd_Name)
                        .Replace("{QTY_SLD}", LstRprt[i].SBP_QtySold.ToString())
                        .Replace("{REVENUE}", String.Format("{0:0.00}", LstRprt[i].SBP_Revenue))
                        .Replace("{SRVC_CHRG}", String.Format("{0:0.00}", LstRprt[i].SBP_SrvcChrg))
                        .Replace("{GRS_PRD_SLS}", String.Format("{0:0.00}", LstRprt[i].SBP_GrsPrdSls))
                        .Replace("{TTL_UNT_CST}", String.Format("{0:0.00}", LstRprt[i].SBP_TtlUntCst))
                        .Replace("{GRS_PRFT}", String.Format("{0:0.00}", LstRprt[i].SBP_GrsPrft))
                        .Replace("{PRCNTG_SLS_TTL}", String.Format("{0:0.00}", LstRprt[i].SBP_PrcntgSlsTtl))
                        .Replace("{GRS_MRGN_PRCNT}", String.Format("{0:0.00}", LstRprt[i].SBP_GrsMrginPrcntg));
                    dataBuilder.Append(temp);
                }
            }

            html = html
                .Replace("{TTL_QTY_SLD}", LstRprt[LstRprt.Count - 1].SBP_QtySold.ToString())
                .Replace("{TTL_REVENUE}", String.Format("{0:0.00}", LstRprt[LstRprt.Count - 1].SBP_Revenue))
                .Replace("{TTL_SRVC_CHRG}", String.Format("{0:0.00}", LstRprt[LstRprt.Count - 1].SBP_SrvcChrg))
                .Replace("{TTL_GPS}", String.Format("{0:0.00}", LstRprt[LstRprt.Count - 1].SBP_GrsPrdSls))
                .Replace("{TTL_UNT_CST}", String.Format("{0:0.00}", LstRprt[LstRprt.Count - 1].SBP_TtlUntCst))
                .Replace("{TTL_GRS_PRFT}", String.Format("{0:0.00}", LstRprt[LstRprt.Count - 1].SBP_GrsPrft))
                .Replace("{TTL_PST}", String.Format("{0:0.00}", LstRprt[LstRprt.Count - 1].SBP_PrcntgSlsTtl))
                .Replace("{TTL_GMP}", String.Format("{0:0.00}", LstRprt[LstRprt.Count - 1].SBP_GrsMrginPrcntg));

            html = html.Replace("{TABLE_DATA}", dataBuilder.ToString());

            //DateTime dt = DateTime.Now;
            //string filePath = $"{appDfts.AUTOREPORTPATH}\\SalesByProduct\\\\SalesByProduct_{dt.ToString("dd_MM_yy_HHmmss")}.html";

            //using (FileStream fs = File.Create(filePath))
            //{
            //    // File is created and opened, do any necessary operations here
            //}

            //File.WriteAllText(filePath, html);

            return html;
        }
        public static string Create_SlsByPrd_PDF(List<SalesByPrdRprt> LstRprt, SalesByPrdRprtFlt Rprt)
        {
            #region PDF

            string filename = "";
            try
            {
                filename = create_file_path("SalesByProduct");
                //System.IO.FileStream fs = new FileStream("C:\\Users\\DELL\\Desktop\\Automatic Reports\\" + $"{filename}.pdf", FileMode.Create);
                System.IO.FileStream fs = new FileStream(appDfts.AUTOREPORTPATH + $"{filename}.pdf", FileMode.Create);
                fs.Close();
                PdfWriter writer = new PdfWriter(appDfts.AUTOREPORTPATH + $"{filename}.pdf");
                PdfDocument pdf = new PdfDocument(writer);
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new PageEventHandler(Rprt.EndDate.ToString(Rprt.SessionId.Split()[0])));
                pdf.SetDefaultPageSize(PageSize.A4.Rotate());
                Document document = new Document(pdf);
                Image img = new Image(ImageDataFactory
                .Create(appDfts.minibarlogo))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                .SetHeight(80);
                document.Add(img);

                ConverterProperties properties = new ConverterProperties();
                HtmlConverter.ConvertToPdf(SlsByPrd_Report_Html_PDF(LstRprt, Rprt), pdf, properties);
                //document.Close();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_SlsByPrd_PDF");
            }

            #endregion
            return filename + ".pdf";
        }
        public static void CreateExcelDoc(string fileName, List<SalesByPrdRprt> LstRprt, SalesByPrdRprtFlt Rprt)
        {

            using (SpreadsheetDocument document = SpreadsheetDocument.Create(appDfts.AUTOREPORTPATH + $"{fileName}.xlsx", SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet();

                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

                Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Sales by Product" };

                sheets.Append(sheet);


                Columns columns = new Columns(
                        new Column
                        {
                            Min = 1,
                            Max = 1,
                            Width = 32,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 2,
                            Max = 3,
                            Width = 12,
                            CustomWidth = true
                        }
                        ,
                        new Column
                        {
                            Min = 4,
                            Max = 9,
                            Width = 15,
                            CustomWidth = true
                        }
                        );

                worksheetPart.Worksheet.AppendChild(columns);

                workbookPart.Workbook.Save();

                WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylePart.Stylesheet = GenerateStylesheet();
                stylePart.Stylesheet.Save();

                SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                Row row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);

                row = new Row();
                row.AppendChild(ConstructCellAtCell("Minibar Operating System 10", "C5", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{CommQueueManager.GetAddresses().ADR_HtlName}", "C6", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("Sales by Product Report", "C7", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{(LstRprt[0].ErrorDesc.Contains("-1") ? 0 : LstRprt.Count - 1)} Records", "C8", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"Currency: {CommQueueManager.getMyGlobalOpts().getSystemCurrencyType()}", "C9", CellValues.String, 1));
                sheetData.AppendChild(row);

                string dynamicDate = "";
                if (dateRangeFlg)
                {
                    dynamicDate = $"{Convert.ToDateTime(Rprt.StartDate).ToString(Rprt.SessionId)} to {Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";
                }
                else
                    dynamicDate = $"{Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";

                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{dynamicDate}", "C10", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("", "C11", CellValues.String, 0));
                sheetData.AppendChild(row);

                MergeCells mergeCells = new MergeCells();


                mergeCells.Append(new MergeCell() { Reference = new StringValue("C1:G4") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("C5:G5") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("C6:G6") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("C7:G7") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("C8:G8") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("C9:G9") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("C10:G10") });

                row = new Row();
                row.Append(
                    ConstructCell("Product", CellValues.String, 2),
                    ConstructCell("Quantity Sold", CellValues.String, 2),
                    ConstructCell("Revenue", CellValues.String, 2),
                    ConstructCell("Service Charge", CellValues.String, 2),
                    ConstructCell("Gross Product Sales", CellValues.String, 2),
                    ConstructCell("Total Unit Cost", CellValues.String, 2),
                    ConstructCell("Gross Profit", CellValues.String, 2),
                    ConstructCell("Percentage of Sales Total", CellValues.String, 2),
                    ConstructCell("Gross Margin Percent", CellValues.String, 2));
                sheetData.AppendChild(row);

                var worksheet = worksheetPart.Worksheet;
                var sheetViews = worksheet.GetFirstChild<SheetViews>();
                if (sheetViews == null)
                {
                    sheetViews = new SheetViews();
                    worksheet.InsertAfter(sheetViews, worksheet.SheetFormatProperties);
                }
                sheetViews.AppendChild(new SheetView()
                {
                    WorkbookViewId = (UInt32Value)0U,
                    Pane = new Pane() { VerticalSplit = 12D, TopLeftCell = "A13", ActivePane = PaneValues.BottomLeft, State = PaneStateValues.Frozen },
                });

                if (!LstRprt[0].ErrorDesc.Contains("-1"))
                {
                    for (int i = 0; i < LstRprt.Count - 1; i++)
                    {
                        row = new Row();
                        row.Append(
                            ConstructCell(LstRprt[i].Prd_Name, CellValues.String, 4),
                            ConstructCell(LstRprt[i].SBP_QtySold.ToString(), CellValues.Number, 3),
                            ConstructCell(LstRprt[i].SBP_Revenue.ToString(), CellValues.Number, 9),
                            ConstructCell(LstRprt[i].SBP_SrvcChrg.ToString(), CellValues.Number, 9),
                            ConstructCell(LstRprt[i].SBP_GrsPrdSls.ToString(), CellValues.Number, 9),
                            ConstructCell(LstRprt[i].SBP_TtlUntCst.ToString(), CellValues.Number, 9),
                            ConstructCell(LstRprt[i].SBP_GrsPrft.ToString(), CellValues.Number, 9),
                            ConstructCell(LstRprt[i].SBP_PrcntgSlsTtl.ToString(), CellValues.Number, 9),
                            ConstructCell(LstRprt[i].SBP_GrsMrginPrcntg.ToString(), CellValues.Number, 9));

                        sheetData.AppendChild(row);
                    }
                    row = new Row();
                    row.Append(
                        ConstructCell("Total:", CellValues.String, 7),
                        ConstructCell(LstRprt[LstRprt.Count - 1].SBP_QtySold.ToString(), CellValues.Number, 7),
                        ConstructCell(LstRprt[LstRprt.Count - 1].SBP_Revenue.ToString(), CellValues.Number, 11),
                        ConstructCell(LstRprt[LstRprt.Count - 1].SBP_SrvcChrg.ToString(), CellValues.Number, 11),
                        ConstructCell(LstRprt[LstRprt.Count - 1].SBP_GrsPrdSls.ToString(), CellValues.Number, 11),
                        ConstructCell(LstRprt[LstRprt.Count - 1].SBP_TtlUntCst.ToString(), CellValues.Number, 11),
                        ConstructCell(LstRprt[LstRprt.Count - 1].SBP_GrsPrft.ToString(), CellValues.Number, 11),
                        ConstructCell(LstRprt[LstRprt.Count - 1].SBP_PrcntgSlsTtl.ToString(), CellValues.Number, 11),
                        ConstructCell(LstRprt[LstRprt.Count - 1].SBP_GrsMrginPrcntg.ToString(), CellValues.Number, 11));

                    sheetData.AppendChild(row);
                }

                AddImage(worksheetPart, LoadImage(appDfts.minibarlogo), "Minibar Logo", 150, 80, 4, 1, 1266825, 0, 6, 4, 274445, 188705);
                worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());




                worksheetPart.Worksheet.Save();
            }
        }
        public static string Create_SlsByPrd_Excel(List<SalesByPrdRprt> LstRprt, SalesByPrdRprtFlt Rprt)
        {
            string filename = "";
            try
            {
                filename = create_file_path_Excel("SalesByProduct");
                CreateExcelDoc(filename, LstRprt, Rprt);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_SlsByPrd_Excel");
            }

            return filename + ".xlsx";
        }

        // KRTK - 01/22/2024 - Below method generates PDF for Sales Analysis report
        public static string Create_SlsAnlyss_PDF(SalesAnalysisRprt sar, RefillActReportFlt Rprt)
        {
            #region PDF

            string filename = "";
            try
            {
                filename = create_file_path("SalesAnalysis");
                //System.IO.FileStream fs = new FileStream("C:\\Users\\DELL\\Desktop\\Automatic Reports\\" + $"{filename}.pdf", FileMode.Create);
                System.IO.FileStream fs = new FileStream(appDfts.AUTOREPORTPATH + $"{filename}.pdf", FileMode.Create);
                fs.Close();
                PdfWriter writer = new PdfWriter(appDfts.AUTOREPORTPATH + $"{filename}.pdf");
                PdfDocument pdf = new PdfDocument(writer);
                pdf.AddEventHandler(PdfDocumentEvent.END_PAGE, new PageEventHandler(Rprt.EndDate.ToString(Rprt.SessionId.Split()[0])));
                pdf.SetDefaultPageSize(PageSize.A4.Rotate());
                Document document = new Document(pdf);
                Image img = new Image(ImageDataFactory
                .Create(appDfts.minibarlogo))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                .SetHeight(80);
                document.Add(img);

                ConverterProperties properties = new ConverterProperties();
                HtmlConverter.ConvertToPdf(SlsAnlyss_Report_Html_PDF(sar, Rprt), pdf, properties);
                //document.Close();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_SlsAnlyss_PDF");
            }

            #endregion
            return filename + ".pdf";
        }

        // KRTK - 01/23/2024 - Below method creates path to save Excel file and calls method to generate Excel file for Sales Analysis report
        public static string Create_SlsAnlyss_Excel(SalesAnalysisRprt sar, RefillActReportFlt Rprt)
        {
            string filename = "";
            try
            {
                filename = create_file_path_Excel("SalesAnalysis");
                CreateExcelDoc(filename, sar, Rprt);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex);
                utility.Constants.CmdLogger.Error(": -1|Internal Server Error - Create_SlsAnlyss_Excel");
            }

            return filename + ".xlsx";
        }

        // KRTK - 01/22/2024 - Below method generates HTML body for Sales Analysis report
        // KRTK - 09/02/2024 - Made changes as per CR - Added earliest and latest MCS check to header
        public static string SlsAnlyss_Report_Html_PDF(SalesAnalysisRprt sar, RefillActReportFlt Rprt)
        {
            string html = "";
            string dynamicObj = "";
            StringBuilder dataBuilder = new();

            int total = 0;
            if (sar.SA_SlsCtrgy != null && sar.SA_SlsCtrgy.Count > 0)
                total = sar.SA_SlsCtrgy.Count - 1;

            html = File.ReadAllText($"{appDfts.AutoReportTemplatesPath}\\\\SalesAnalysisReport.html");

            html = html
                .Replace("{HOTEL_NAME}", CommQueueManager.GetAddresses().ADR_HtlName)
                .Replace("{NO_OF_RECORDS}", total.ToString())
                .Replace("{CURRENCY}", CommQueueManager.getMyGlobalOpts().getSystemCurrencyType())
                .Replace("{EARLIEST}", sar.SA_ErlstMcsChk.ToString())
                .Replace("{LATEST}", sar.SA_LtstMcsChk.ToString());

            dynamicObj = GenDynamicObject(ref html).dynmcObj;
            GenFormattedDate(ref html, Rprt.StartDate, Rprt.EndDate, Rprt.SessionId);

            html = html
                .Replace("{ARTCLS_SLD}", sar.SA_ArtclsSld.ToString())
                .Replace("{USD_BR_NGHTS}", sar.SA_Usdbrnts.ToString())
                .Replace("{OCCPD_BR_NGHTS}", sar.SA_Occbarnts.ToString())
                .Replace("{SCRTY_LCKD_BR_NGHTS}", sar.SA_Seclckbbrnts.ToString())
                .Replace("{UNLCKD_BR_NGHTS}", sar.SA_Unlckbrnts.ToString())
                .Replace("{AVG_NO_OF_ACTV_BRS}", sar.SA_Avgnoactbars.ToString())
                .Replace("{AVLBL_BR_NGHTS}", sar.SA_Avlbarnts.ToString())
                .Replace("{ARCLS_PR_CHK}", String.Format("{0:0.00}", sar.SA_ArtclsperChk))
                .Replace("{PRC_PR_ARTCL}", String.Format("{0:0.00}", sar.SA_PriceperArtcl))
                .Replace("{AVG_CHK}", String.Format("{0:0.00}", sar.SA_AvgChck))
                .Replace("{UTLZTN}", String.Format("{0:0.00}", sar.SA_UtlzPer))
                .Replace("{SLS_PR_OCCPD_BR}", String.Format("{0:0.00}", sar.SA_SlsPerocdBr))
                .Replace("{OCCPNCY}", String.Format("{0:0.00}", sar.SA_OccpPer))
                .Replace("{SLS_PR_INSTLLD_BR}", String.Format("{0:0.00}", sar.SA_SlsPerInstBr))
                .Replace("{SLS_PR_UNLCKD_BR}", String.Format("{0:0.00}", sar.SA_SlsPerUnlckdBr))
                .Replace("{AVG_NO_OF_ATTNDNTS}", String.Format("{0:0.00}", sar.SA_AvgnoAttds))
                .Replace("{TTL_HRS_WRKD}", String.Format("{0:0.00}", sar.SA_TtlHrsWrk))
                .Replace("{TTL_BRS_RFLLD}", sar.SA_Refilled.ToString())

                .Replace("{ALL_SLS_INCL_TX}", String.Format("{0:0.00}", sar.SA_AllSlsInclTx))
                .Replace("{ALL_SLS_TX}", String.Format("{0:0.00}", sar.SA_AllSlsTx))
                .Replace("{ALL_SLS_EXCL_TX}", String.Format("{0:0.00}", sar.SA_AllSlsExclTx))

                .Replace("{OCC_SLS_INCL_TX}", String.Format("{0:0.00}", (-1 * sar.SA_Occ_Incl_Tx)))
                .Replace("{OCC_SLS_TX}", String.Format("{0:0.00}", (-1 * sar.SA_Occ_Tx)))
                .Replace("{OCC_SLS_EXCL_TX}", String.Format("{0:0.00}", (-1 * sar.SA_Occ_Excl_Tx)))

                .Replace("{GRSS_SLS_INCL_TX}", String.Format("{0:0.00}", sar.SA_GrsSlsInclTx))
                .Replace("{GRSS_SLS_TX}", String.Format("{0:0.00}", sar.SA_GrsSlsTx))
                .Replace("{GRSS_SLS_EXCL_TX}", String.Format("{0:0.00}", sar.SA_GrsSlsExclTx))

                .Replace("{PRD_SLS_RVN_INCL_TX}", String.Format("{0:0.00}", sar.SA_Prod_Sls_Incl_Tx))
                .Replace("{PRD_SLS_RVN_TX}", String.Format("{0:0.00}", sar.SA_Prod_Sls_Tx))
                .Replace("{PRD_SLS_RVN_EXCL_TX}", String.Format("{0:0.00}", sar.SA_Prod_Sls_Excl_Tx))

                .Replace("{SRVC_CHRG_RVN_INCL_TX}", String.Format("{0:0.00}", sar.SA_Srvc_Chrg_Incl_Tx))
                .Replace("{SRVC_CHRG_RVN_TX}", String.Format("{0:0.00}", sar.SA_Srvc_Chrg_Tx))
                .Replace("{SRVC_CHRG_RVN_EXCL_TX}", String.Format("{0:0.00}", sar.SA_Srvc_Chrg_Excl_Tx))

                .Replace("{GRSS_SLS_RVN_INCL_TX}", String.Format("{0:0.00}", sar.SA_GrsSlsRvnInclTx))
                .Replace("{GRSS_SLS_RVN_TX}", String.Format("{0:0.00}", sar.SA_GrsSlsRvnTx))
                .Replace("{GRSS_SLS_RVN_EXCL_TX}", String.Format("{0:0.00}", sar.SA_GrsSlsRvnExclTx))

                .Replace("{NT_SLS_EXCL_TX}", String.Format("{0:0.00}", sar.SA_GrsSlsRvnExclTx));

            if (sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1"))
            {
                string temp = "";
                for (int i = 0; i < sar.SA_SlsCtrgy.Count - 1; i++)
                {
                    temp = dynamicObj;
                    temp = temp
                        .Replace("{CTGRY}", sar.SA_SlsCtrgy[i].SCA_Ctgry)
                        .Replace("{PRD_SLS}", String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_PrdSls))
                        .Replace("{SRVC_CHRG}", String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_SrvChrg))
                        .Replace("{SRVC_CHRG_TX}", String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_SrvChrgTx))
                        .Replace("{PRD_SLS_TX}", String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_PrdSlsTx))
                        .Replace("{GRSS_SLS}", String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_GrssSls))
                        .Replace("{TTL_SLS_PRCNT}", String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_TtlSlsPrcnt))
                        .Replace("{CST}", String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_Cst))
                        .Replace("{CST_PRCNT}", String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_CstPrcnt))
                        .Replace("{QTY_SLD}", sar.SA_SlsCtrgy[i].SCA_QtySld.ToString())
                        .Replace("{QTY_SLD_PRCNT}", String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_QtySldPrcnt));
                    dataBuilder.Append(temp);
                }
            }

            html = html
                .Replace("{TTL_PRD_SLS}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? "0.00" : String.Format("{0:0.00}", sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_PrdSls))
                .Replace("{TTL_SRVC_CHRG}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? "0.00" : String.Format("{0:0.00}", sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_SrvChrg))
                .Replace("{TTL_SRVC_CHRG_TX}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? "0.00" : String.Format("{0:0.00}", sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_SrvChrgTx))
                .Replace("{TTL_PRD_SLS_TX}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? "0.00" : String.Format("{0:0.00}", sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_PrdSlsTx))
                .Replace("{TTL_GRSS_SLS}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? "0.00" : String.Format("{0:0.00}", sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_GrssSls))
                .Replace("{TTL_TTL_SLS_PRCNT}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? "0.00" : String.Format("{0:0.00}", sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_TtlSlsPrcnt))
                .Replace("{TTL_CST}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? "0.00" : String.Format("{0:0.00}", sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_Cst))
                .Replace("{TTL_CST_PRCNT}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? "0.00" : String.Format("{0:0.00}", sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_CstPrcnt))
                .Replace("{TTL_QTY_SLD}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? "0" : sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_QtySld.ToString())
                .Replace("{TTL_QTY_SLD_PRCNT}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? "0.00" : String.Format("{0:0.00}", sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_QtySldPrcnt));

            html = html.Replace("{TABLE_DATA}", dataBuilder.ToString());

            //DateTime dt = DateTime.Now;
            //string filePath = $"{appDfts.AUTOREPORTPATH}\\SalesAnalysis\\\\SalesAnalysis_{dt.ToString("dd_MM_yy_HHmmss")}.html";

            //using (FileStream fs = File.Create(filePath))
            //{
            //    // File is created and opened, do any necessary operations here
            //}

            //File.WriteAllText(filePath, html);

            return html;
        }

        // KRTK - 01/23/2024 - Below method generates Excel sheet for Sales Analysis report
        // KRTK - 09/03/2024 - Made changes as per CR - Added earliest and latest MCS check to header
        public static void CreateExcelDoc(string fileName, SalesAnalysisRprt sar, RefillActReportFlt Rprt)
        {

            using (SpreadsheetDocument document = SpreadsheetDocument.Create(appDfts.AUTOREPORTPATH + $"{fileName}.xlsx", SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet();

                Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());

                Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Sales Analysis" };

                sheets.Append(sheet);


                Columns columns = new Columns(
                        new Column
                        {
                            Min = 1,
                            Max = 1,
                            Width = 27,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 2,
                            Max = 2,
                            Width = 19,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 3,
                            Max = 3,
                            Width = 20,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 4,
                            Max = 4,
                            Width = 18,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 5,
                            Max = 5,
                            Width = 21,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 6,
                            Max = 6,
                            Width = 18,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 7,
                            Max = 7,
                            Width = 17,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 8,
                            Max = 8,
                            Width = 13,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 9,
                            Max = 10,
                            Width = 14,
                            CustomWidth = true
                        },
                        new Column
                        {
                            Min = 11,
                            Max = 11,
                            Width = 19,
                            CustomWidth = true
                        }
                        );

                worksheetPart.Worksheet.AppendChild(columns);



                workbookPart.Workbook.Save();

                WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
                stylePart.Stylesheet = GenerateStylesheet();
                stylePart.Stylesheet.Save();



                SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                Row row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);
                row = new Row();
                sheetData.AppendChild(row);

                row = new Row();
                row.AppendChild(ConstructCellAtCell("Minibar Operating System 10", "A5", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{CommQueueManager.GetAddresses().ADR_HtlName}", "A6", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("Sales Analysis Report", "A7", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{(!(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? 0 : sar.SA_SlsCtrgy.Count - 1)} Records", "A8", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"Currency: {CommQueueManager.getMyGlobalOpts().getSystemCurrencyType()}", "A9", CellValues.String, 1));
                sheetData.AppendChild(row);

                string dynamicDate = "";
                if (dateRangeFlg)
                {
                    dynamicDate = $"{Convert.ToDateTime(Rprt.StartDate).ToString(Rprt.SessionId)} to {Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";
                }
                else
                    dynamicDate = $"{Convert.ToDateTime(Rprt.EndDate).ToString(Rprt.SessionId)}";

                row = new Row();
                row.AppendChild(ConstructCellAtCell($"{dynamicDate}", "A10", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell($"Sale #: {sar.SA_ErlstMcsChk}-{sar.SA_LtstMcsChk}", "A11", CellValues.String, 1));
                sheetData.AppendChild(row);
                row = new Row();
                row.AppendChild(ConstructCellAtCell("", "A12", CellValues.String, 0));
                sheetData.AppendChild(row);

                MergeCells mergeCells = new MergeCells();

                mergeCells.Append(new MergeCell() { Reference = new StringValue("A1:K4") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A5:K5") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A6:K6") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A7:K7") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A8:K8") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A9:K9") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A10:K10") });
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A11:K11") });

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Articles Sold", "A13", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_ArtclsSld.ToString(), "B13", CellValues.Number, 3),
                    ConstructCellAtCell($"Articles Per Check", "C13", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_ArtclsperChk.ToString(), "D13", CellValues.Number, 9),
                    ConstructCellAtCell($"Average # Of Attendants", "E13", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_AvgnoAttds.ToString(), "F13", CellValues.Number, 9));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Used Bar Nights", "A14", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_Usdbrnts.ToString(), "B14", CellValues.Number, 3),
                    ConstructCellAtCell($"Price Per Article", "C14", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_PriceperArtcl.ToString(), "D14", CellValues.Number, 9),
                    ConstructCellAtCell($"Total Hours Worked", "E14", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_TtlHrsWrk.ToString(), "F14", CellValues.Number, 9));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Occupied Bar Nights", "A15", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_Occbarnts.ToString(), "B15", CellValues.Number, 3),
                    ConstructCellAtCell($"Average Check", "C15", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_AvgChck.ToString(), "D15", CellValues.Number, 9),
                    ConstructCellAtCell($"Total Bars Refilled", "E15", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_Refilled.ToString(), "F15", CellValues.Number, 3));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Security Locked Bar Nights", "A16", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_Seclckbbrnts.ToString(), "B16", CellValues.Number, 3),
                    ConstructCellAtCell($"Utilization %", "C16", CellValues.String, 8),
                    ConstructCellAtCell((sar.SA_UtlzPer / 100.00M).ToString(), "D16", CellValues.Number, 12));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Unlocked Bar Nights", "A17", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_Unlckbrnts.ToString(), "B17", CellValues.Number, 3),
                    ConstructCellAtCell($"Sales Per Occupied Bar", "C17", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_SlsPerocdBr.ToString(), "D17", CellValues.Number, 9));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Average Number Of Active Bars", "A18", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_Avgnoactbars.ToString(), "B18", CellValues.Number, 3),
                    ConstructCellAtCell($"Occupancy %", "C18", CellValues.String, 8),
                    ConstructCellAtCell((sar.SA_OccpPer / 100.00M).ToString(), "D18", CellValues.Number, 12));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Available Bar Nights", "A19", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_Avlbarnts.ToString(), "B19", CellValues.Number, 3),
                    ConstructCellAtCell($"Sales Per Installed Bar", "C19", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_SlsPerInstBr.ToString(), "D19", CellValues.Number, 9));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Sales Per Unlocked Bar", "C20", CellValues.String, 8),
                    ConstructCellAtCell(sar.SA_SlsPerUnlckdBr.ToString(), "D20", CellValues.Number, 9));
                sheetData.AppendChild(row);

                row = new Row();
                sheetData.AppendChild(row);
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A21:K21") });

                row = new Row();
                row.Append(
                    ConstructCellAtCell("", "C22", CellValues.String, 2),
                    ConstructCellAtCell("Incl Tax", "D22", CellValues.String, 2),
                    ConstructCellAtCell("Tax", "E22", CellValues.String, 2),
                    ConstructCellAtCell("Excl Tax", "F22", CellValues.String, 2));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"All Sales", "C23", CellValues.String, 4),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_AllSlsInclTx), "D23", CellValues.Number, 9),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_AllSlsTx), "E23", CellValues.Number, 9),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_AllSlsExclTx), "F23", CellValues.Number, 9));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Occlusion", "C24", CellValues.String, 6),
                    ConstructCellAtCell(String.Format("{0:0.00}", -1 * sar.SA_Occ_Incl_Tx), "D24", CellValues.Number, 10),
                    ConstructCellAtCell(String.Format("{0:0.00}", -1 * sar.SA_Occ_Tx), "E24", CellValues.Number, 10),
                    ConstructCellAtCell(String.Format("{0:0.00}", -1 * sar.SA_Occ_Excl_Tx), "F24", CellValues.Number, 10));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Gross Sales", "C25", CellValues.String, 8),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_GrsSlsInclTx), "D25", CellValues.Number, 11),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_GrsSlsTx), "E25", CellValues.Number, 11),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_GrsSlsExclTx), "F25", CellValues.Number, 11));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Product Sales Revenue", "C26", CellValues.String, 4),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_Prod_Sls_Incl_Tx), "D26", CellValues.Number, 9),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_Prod_Sls_Tx), "E26", CellValues.Number, 9),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_Prod_Sls_Excl_Tx), "F26", CellValues.Number, 9));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Service Charge Revenue", "C27", CellValues.String, 4),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_Srvc_Chrg_Incl_Tx), "D27", CellValues.Number, 9),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_Srvc_Chrg_Tx), "E27", CellValues.Number, 9),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_Srvc_Chrg_Excl_Tx), "F27", CellValues.Number, 9));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Gross Sales Revenue", "C28", CellValues.String, 8),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_GrsSlsRvnInclTx), "D28", CellValues.Number, 11),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_GrsSlsRvnTx), "E28", CellValues.Number, 11),
                    ConstructCellAtCell(String.Format("{0:0.00}", sar.SA_GrsSlsRvnExclTx), "F28", CellValues.Number, 11));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Allowances", "C29", CellValues.String, 4),
                    ConstructCellAtCell("", "D29", CellValues.String, 3),
                    ConstructCellAtCell("", "E29", CellValues.String, 3),
                    ConstructCellAtCell(String.Format("{0:0.00}", 0), "F29", CellValues.Number, 9));
                sheetData.AppendChild(row);

                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Complimentaries", "C30", CellValues.String, 4),
                    ConstructCellAtCell("", "D30", CellValues.String, 3),
                    ConstructCellAtCell("", "E30", CellValues.String, 3),
                    ConstructCellAtCell(String.Format("{0:0.00}", 0), "F30", CellValues.Number, 9));
                sheetData.AppendChild(row);

                string formula = $"F28-SUM(F29:F30)";
                row = new Row();
                row.Append(
                    ConstructCellAtCell($"Net Sales Revenue", "C31", CellValues.String, 8),
                    ConstructCellAtCell("", "D31", CellValues.String, 7),
                    ConstructCellAtCell("", "E31", CellValues.String, 7),
                    ConstructCellWithFormula(formula, "F31", 11));
                sheetData.AppendChild(row);

                row = new Row();
                sheetData.AppendChild(row);
                mergeCells.Append(new MergeCell() { Reference = new StringValue("A32:K32") });

                row = new Row();
                row.Append(
                    ConstructCell("Category", CellValues.String, 2),
                    ConstructCell("Product Sales", CellValues.String, 2),
                    ConstructCell("Service Charge", CellValues.String, 2),
                    ConstructCell("Service Charge Tax", CellValues.String, 2),
                    ConstructCell("Product Sales Tax", CellValues.String, 2),
                    ConstructCell("Gross Sales", CellValues.String, 2),
                    ConstructCell("Total Sales Percent", CellValues.String, 2),
                    ConstructCell("Cost", CellValues.String, 2),
                    ConstructCell("Cost Percent", CellValues.String, 2),
                    ConstructCell("Quantity Sold", CellValues.String, 2),
                    ConstructCell("Quantity Sold Percent", CellValues.String, 2));
                sheetData.AppendChild(row);

                //var worksheet = worksheetPart.Worksheet;
                //var sheetViews = worksheet.GetFirstChild<SheetViews>();
                //if (sheetViews == null)
                //{
                //    sheetViews = new SheetViews();
                //    worksheet.InsertAfter(sheetViews, worksheet.SheetFormatProperties);
                //}
                //sheetViews.AppendChild(new SheetView()
                //{
                //    WorkbookViewId = (UInt32Value)0U,
                //    Pane = new Pane() { VerticalSplit = 26D, TopLeftCell = "A28", ActivePane = PaneValues.BottomLeft, State = PaneStateValues.Frozen },
                //});

                if (sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1"))
                {
                    for (int i = 0; i < sar.SA_SlsCtrgy.Count - 1; i++)
                    {
                        row = new Row();
                        row.Append(
                            ConstructCell(sar.SA_SlsCtrgy[i].SCA_Ctgry, CellValues.String, 4),
                            ConstructCell(String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_PrdSls), CellValues.Number, 9),
                            ConstructCell(String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_SrvChrg), CellValues.Number, 9),
                            ConstructCell(String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_SrvChrgTx), CellValues.Number, 9),
                            ConstructCell(String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_PrdSlsTx), CellValues.Number, 9),
                            ConstructCell(sar.SA_SlsCtrgy[i].SCA_GrssSls.ToString(), CellValues.Number, 9),
                            ConstructCell((sar.SA_SlsCtrgy[i].SCA_TtlSlsPrcnt / 100.00M).ToString(), CellValues.Number, 12),
                            ConstructCell(String.Format("{0:0.00}", sar.SA_SlsCtrgy[i].SCA_Cst), CellValues.Number, 9),
                            ConstructCell((sar.SA_SlsCtrgy[i].SCA_CstPrcnt / 100.00M).ToString(), CellValues.Number, 12),
                            ConstructCell(sar.SA_SlsCtrgy[i].SCA_QtySld.ToString(), CellValues.Number, 3),
                            ConstructCell((sar.SA_SlsCtrgy[i].SCA_QtySldPrcnt / 100.00M).ToString(), CellValues.Number, 12));

                        sheetData.AppendChild(row);
                    }
                    row = new Row();
                    row.Append(
                        ConstructCell("Total:", CellValues.String, 7),
                        ConstructCell(String.Format("{0:0.00}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? 0 : sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_PrdSls), CellValues.Number, 11),
                        ConstructCell(String.Format("{0:0.00}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? 0 : sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_SrvChrg), CellValues.Number, 11),
                        ConstructCell(String.Format("{0:0.00}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? 0 : sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_SrvChrgTx), CellValues.Number, 11),
                        ConstructCell(String.Format("{0:0.00}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? 0 : sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_PrdSlsTx), CellValues.Number, 11),
                        ConstructCell(String.Format("{0:0.00}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? 0 : sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_GrssSls), CellValues.Number, 11),
                        ConstructCell((sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_TtlSlsPrcnt / 100.00M).ToString(), CellValues.Number, 14),
                        ConstructCell(String.Format("{0:0.00}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? 0 : sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_Cst), CellValues.Number, 11),
                        ConstructCell((sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_CstPrcnt / 100.00M).ToString(), CellValues.Number, 14),
                        ConstructCell(String.Format("{0:0.00}", !(sar.SA_SlsCtrgy != null && !sar.SA_SlsCtrgy.First().ErrorDesc.Contains("-1")) ? 0 : sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_QtySld), CellValues.Number, 7),
                        ConstructCell((sar.SA_SlsCtrgy[sar.SA_SlsCtrgy.Count - 1].SCA_QtySldPrcnt / 100.00M).ToString(), CellValues.Number, 14));

                    sheetData.AppendChild(row);
                }

                AddImage(worksheetPart, LoadImage(appDfts.minibarlogo), "Minibar Logo", 150, 80, 5, 1, 571500, 0, 6, 4, 340775, 180975);
                worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());




                worksheetPart.Worksheet.Save();
            }
        }
        public static void AddImage(WorksheetPart worksheetPart, SysDraw.Bitmap image, string imgDesc, int imageWidth, int imageHeight, int scolNumber, int srowNumber, int sXoff, int sYoff, int ecolNumber, int erowNumber, int eXoff, int eYoff)
        {
            var drawingsPart = worksheetPart.DrawingsPart;
            if (drawingsPart == null)
                drawingsPart = worksheetPart.AddNewPart<DrawingsPart>();

            if (!worksheetPart.Worksheet.ChildElements.OfType<Drawing>().Any())
            {
                worksheetPart.Worksheet.Append(new Drawing { Id = worksheetPart.GetIdOfPart(drawingsPart) });
            }

            if (drawingsPart.WorksheetDrawing == null)
            {
                drawingsPart.WorksheetDrawing = new DrwSprdSht.WorksheetDrawing();
            }

            var worksheetDrawing = drawingsPart.WorksheetDrawing;

            var imagePart = drawingsPart.AddImagePart(ImagePartType.Png);
            using (var stream = new MemoryStream())
            {
                image.Save(stream, SysDraw.Imaging.ImageFormat.Png);
                stream.Position = 0;
                imagePart.FeedData(stream);
            }

            var extentsCx = imageWidth * (long)(914400 / image.HorizontalResolution);
            var extentsCy = imageHeight * (long)(914400 / image.VerticalResolution);

            var nvps = worksheetDrawing.Descendants<DrwSprdSht.NonVisualDrawingProperties>();
            var nvpId = nvps.Count() > 0
                ? (UInt32Value)worksheetDrawing.Descendants<DrwSprdSht.NonVisualDrawingProperties>().Max(p => p.Id.Value) + 1
                : 1U;

            var picture = new DrwSprdSht.Picture(
                new DrwSprdSht.NonVisualPictureProperties(
                    new DrwSprdSht.NonVisualDrawingProperties { Id = nvpId, Name = "Picture " + nvpId, Description = imgDesc },
                    new DrwSprdSht.NonVisualPictureDrawingProperties(new Draw.PictureLocks { NoChangeAspect = true })
                ),
                new DrwSprdSht.BlipFill(
                    new Draw.Blip { Embed = drawingsPart.GetIdOfPart(imagePart), CompressionState = Draw.BlipCompressionValues.Print },
                    new Draw.Stretch(new Draw.FillRectangle())
                ),
                new DrwSprdSht.ShapeProperties(
                    new Draw.Transform2D(
                        new Draw.Offset { X = 0, Y = 0 },
                        new Draw.Extents { Cx = extentsCx, Cy = extentsCy }
                    ),
                    new Draw.PresetGeometry { Preset = Draw.ShapeTypeValues.Rectangle }
                )
            );

            var twoCellAnchor = new DrwSprdSht.TwoCellAnchor(
                new DrwSprdSht.FromMarker
                {
                    ColumnId = new DrwSprdSht.ColumnId((scolNumber - 1).ToString()),
                    RowId = new DrwSprdSht.RowId((srowNumber - 1).ToString()),
                    ColumnOffset = new DrwSprdSht.ColumnOffset(sXoff.ToString()),
                    RowOffset = new DrwSprdSht.RowOffset(sYoff.ToString())
                },
                new DrwSprdSht.ToMarker
                {
                    ColumnId = new DrwSprdSht.ColumnId((ecolNumber - 1).ToString()),
                    RowId = new DrwSprdSht.RowId((erowNumber - 1).ToString()),
                    ColumnOffset = new DrwSprdSht.ColumnOffset(eXoff.ToString()),
                    RowOffset = new DrwSprdSht.RowOffset(eYoff.ToString())
                },
                picture,
                new DrwSprdSht.ClientData()
            );

            worksheetDrawing.Append(twoCellAnchor);
        }

        private static SysDraw.Bitmap LoadImage(string path)
        {
            string imagePath = path;

            using (SysDraw.Bitmap bitmap = new SysDraw.Bitmap(imagePath))
            {
                return new SysDraw.Bitmap(bitmap);
            }
        }

        // KRTK - 03/06/2024 - Added to determine cell value datatype
        private static CellValues isDigitsOnly(string str)
        {
            try
            {
                int number = Convert.ToInt32(str);
                return CellValues.Number;
            }
            catch (Exception)
            {
                return CellValues.String;
            }
        }

        // KRTK - 03/06/2024 - Added to append formulas to excel
        private static DocumentFormat.OpenXml.Spreadsheet.Cell ConstructCellWithFormula(string formula, string cellReference, uint styleIndex = 0)
        {
            var cell = new Cell
            {
                CellReference = cellReference,
                StyleIndex = styleIndex,
                DataType = CellValues.Number
            };

            // Create a new formula cell with the specified formula
            var formulaCell = new CellFormula { Text = formula };

            // Add the formula cell to the cell
            cell.Append(formulaCell);

            return cell;
        }

        // KRTK - 03/06/2024 - Added to generate and remove dynamic objects in html
        private static (string dynmcObj, int start, int end) GenDynamicObject(ref string htmlTemplate, string startTag = "<dynamic>", string endTag = "</dynamic>")
        {
            int startLength = startTag.Length;
            int start = htmlTemplate.IndexOf(startTag);
            int end = htmlTemplate.IndexOf(endTag);

            string result = (start > -1 && end > -1 && end > start) ? htmlTemplate.Substring(start + startLength, end - start - startLength) : string.Empty;
            htmlTemplate = htmlTemplate.Remove(start, end - start + startLength + 1);
            return (result, start, end);
        }

        // KRTK - 03/06/2024 - Added to generate date in html
        private static void GenFormattedDate(ref string html, DateTime startTime, DateTime endTime, string dateFormat, string startTag = "<dynamic-date>", string endTag = "</dynamic-date>")
        {

            (string dynamicObj_date, int start, int end) = GenDynamicObject(ref html, startTag, endTag);
            if (dateRangeFlg)
            {
                if (start > -1 && end > -1 && end > start)
                {
                    dynamicObj_date = dynamicObj_date.Replace("{FROM_DATE}", Convert.ToDateTime(startTime).ToString(dateFormat));
                    dynamicObj_date = dynamicObj_date.Replace("{TO_DATE}", Convert.ToDateTime(endTime).ToString(dateFormat));
                    html = html.Replace("{DATE}", dynamicObj_date);
                }
            }
            else
                html = html.Replace("{DATE}", Convert.ToDateTime(endTime).ToString(dateFormat));
        }

        // KRTK - 03/12/2024 - Added to generate Partially bold text - didn't work, so commented it
        //private static DocumentFormat.OpenXml.Spreadsheet.Cell ConstructRTAtCell(string value, string cellloc, CellValues dataType, uint styleIndex = 0)
        //{
        //    var cell = new Cell()
        //    {
        //        CellReference = cellloc,
        //        DataType = new EnumValue<CellValues>(dataType),
        //        StyleIndex = styleIndex
        //    };

        //    if (value.Contains(":"))
        //    {
        //        // If the value contains ":", create a rich text cell
        //        var richText = new RichText();
        //        var text = new Text(value.Split(':')[0] + ':');
        //        var runProperties = new RunProperties(new Bold());
        //        var run = new Run(runProperties, text);

        //        var text2 = new Text(value.Split(':')[1]);
        //        var run2 = new Run(text2);

        //        richText.Append(run, run2);

        //        cell.CellValue = new CellValue(value);
        //        cell.Append(richText);
        //    }
        //    else
        //    {
        //        // If the value does not contain ":", create a regular cell
        //        cell.CellValue = new CellValue(value);
        //    }

        //    return cell;
        //}

    }

    public class PageEventHandler : IEventHandler
    {
        private string date = string.Empty;
        public PageEventHandler(string date)
        {
            this.date = date;
        }
        public void HandleEvent(Event @event)
        {
            PdfDocumentEvent docEvent = (PdfDocumentEvent)@event;
            PdfDocument pdfDoc = docEvent.GetDocument();
            PdfPage page = docEvent.GetPage();

            int pageNumber = pdfDoc.GetPageNumber(page);

            PdfCanvas canvas = new PdfCanvas(page);
            Rectangle pageSize = page.GetPageSize();

            canvas.BeginText()
                .SetFontAndSize(PdfFontFactory.CreateFont(), 10)
                .MoveText(pageSize.GetWidth() / 2 - 16, 20)
                .ShowText("Page " + pageNumber)
                .EndText();

            canvas.BeginText()
                .SetFontAndSize(PdfFontFactory.CreateFont(), 10)
                .MoveText(pageSize.GetWidth() - 180, 20)
                .ShowText("Report generated date: " + this.date)
                .EndText();

            canvas.Release();
        }
    }

}
