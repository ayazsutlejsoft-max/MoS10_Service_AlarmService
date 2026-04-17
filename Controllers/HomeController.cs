using FlexiBarStub4.DataOperations;
using FlexiBarStub4.utility;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NTPS5.BsnsOps.Model;
using S5NTP.ErrorPublisher;
using System.Data;
using System.Text.Json.Nodes;

namespace Mos10_AlarmService
{

    //[ApiController]
    //[Route("Home")]
    public class HomeController : ControllerBase
    {
        /// <summary>
        /// KRTK - 11/22/2023 - Gets Alarm Reports for Front-end
        /// </summary>
        /// <returns>List<AlarmReports></returns>
        [Route("Home/GetAlarmReports")]
        [HttpPost]
        public List<AlarmReport> GetAlarmReports()
        {
            List<AlarmReport> result = new();
            try
            {
                result = Alarm.getAlarmReport();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "-1|Internal Server Error - GetAlarmReports", this.GetType().Name);
                result = new List<AlarmReport>() { new AlarmReport() { ErrorDesc = "1|Internal Server Error - GetAlarmReports" } };
            }
            return result;
        }

        /// <summary>
        /// KRTK - 11/22/2023 - Deletes items from collections for alarms
        /// </summary>
        /// <returns>Comretvalues</returns>
        [Route("Home/DelAlarmReports")]
        [HttpPost]
        public Comretvalues DelAlarmReports([FromBody] List<AlarmReport> ar)
        {
            Comretvalues result = new();
            try
            {
                result = Alarm.delAlarmReport(ar);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "-1|Internal Server Error - DelAlarmReports", this.GetType().Name);
                result = new() { Comm_ErrorDesc = "1|Internal Server Error - DelAlarmReports" };
            }
            return result;
        }

        [Route("Home/SvQueueSize")]
        [HttpPost]
        public Comretvalues SvQueueSize([FromBody] JsonNode QueuObj)
        {
            Comretvalues result = new();
            try
            {
                //JsonNode data = JsonConvert.DeserializeObject<JsonNode>(QueuObj);
                Device.totalQueueCount = (int)QueuObj["TtlQueueCount"];
                Device.totalThreadCount = (int)QueuObj["TtlThreadCount"];
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "-1|Internal Server Error - SvQueueSize", this.GetType().Name);
                result = new() { Comm_ErrorDesc = "1|Internal Server Error - SvQueueSize" };
            }
            return result;
        }

        /// <summary>
        /// KRTK - 09/16/2024 - Gets Backup files
        /// </summary>
        /// <returns>List<string></returns>
        [Route("Home/GetBackupFiles")]
        [HttpPost]
        public List<string> GetBackupFiles()
        {
            List<string> li = new();
            try
            {
                li = MySQLBackUp.GetBackupFiles();
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "-1|Internal Server Error - GetBackupFiles", this.GetType().Name);
            }
            return li;
        }

        /// <summary>
        /// KRTK - 09/16/2024 - Restores a backup file
        /// </summary>
        /// <returns>Comretvalues</returns>
        [Route("Home/RestoreBackup")]
        [HttpPost]
        public Comretvalues RestoreBackup([FromBody] Comretvalues cmrt)
        {
            try
            {
                cmrt = MySQLBackUp.RestoreDB(cmrt.Comm_ErrorDesc);
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "-1|Internal Server Error - RestoreBackup", this.GetType().Name);
                cmrt.Comm_ErrorDesc = "-1|Internal Server Error - RestoreBackup";
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 09/16/2024 - Deletes a backup file
        /// </summary>
        /// <returns>Comretvalues</returns>
        [Route("Home/DeleteBackup")]
        [HttpPost]
        public Comretvalues DeleteBackup([FromBody] Comretvalues cmrt)
        {
            try
            {
                MySQLBackUp.DeleteBackup(cmrt.Comm_ErrorDesc);
                cmrt.Comm_ErrorDesc = "0|Success";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "-1|Internal Server Error - DeleteBackup", this.GetType().Name);
                cmrt.Comm_ErrorDesc = "-1|Internal Server Error - DeleteBackup";
            }
            return cmrt;
        }

        /// <summary>
        /// KRTK - 09/18/2024 - Updates cache objects in alarm service
        /// </summary>
        /// <returns>Comretvalues</returns>
        [Route("Home/UpdateAlarmService")]
        [HttpPost]
        public Comretvalues UpdateAlarmService()
        {
            Comretvalues result = new();
            try
            {
                Device.updateAllMyBars();
                // KRTK - 08/09/2025 - Commented as DailyMonthlyReportAfterUpdate creates new CommQueueManger instance which updates hotel info
                // CommQueueManager.updateHotelInfo();
                BarLockTrigger.DailyMonthlyReportAfterUpdate();
                result.Comm_ErrorDesc = "0|Success";
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "-1|Internal Server Error - UpdateAlarmService", this.GetType().Name);
                result.Comm_ErrorDesc = "-1|Internal Server Error - UpdateAlarmService";
            }
            return result;
        }
    }

}

