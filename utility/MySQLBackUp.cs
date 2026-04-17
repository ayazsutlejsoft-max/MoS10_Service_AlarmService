using FlexiBarStub4.TaskScheduler;
using MySql.Data.MySqlClient;
using NTPS5.BsnsOps.Model;
using S5NTP.ErrorPublisher;
using System.Data;
using System.Globalization;


namespace FlexiBarStub4.utility
{
    public class MySQLBackUp
    {
        static string constring = CommQueueManager.getBarConfig().ConnectionStrings.DBConnection;
        static string FullDbBackUpfile = appConfigParams.DBBACKPATH + "\\MoS10backup\\"; // Specify the backup file path
        static string ExcludedTablesSchema = appConfigParams.EXCLDDTBLSSCH ?? "";
      
        public MySQLBackUp()
        {
            //taskMySQLBackUpTrigger();

            ClearLogs();
        }

        /// <summary>
        /// Export entire DB every 30 days once
        /// </summary>
        /// <returns></returns>
        public static async Task taskMySQLBackUpTrigger()
        {
            MyScheduler.IntervalInDays(DateTime.Now.Hour, DateTime.Now.Minute + 1, 1,
            async () =>
            {
                await Task.Factory.StartNew(() =>
                {
                    DateTime currentDate = DateTime.Now;
                    if (DateTimeExtensions.IsLastDayOfMonth(currentDate))
                    {
                        using (MySqlConnection conn = new MySqlConnection(constring))
                        {
                            using (MySqlCommand cmd = new MySqlCommand())
                            {
                                using (MySqlBackup mb = new MySqlBackup(cmd))
                                {
                                    cmd.Connection = conn;
                                    conn.Open();

                                    mb.ExportInfo.AddDropDatabase = true;
                                    mb.ExportInfo.AddCreateDatabase = true;
                                    mb.ExportInfo.AddDropTable = true;

                                    mb.ExportInfo.ExcludeTables = new List<string> { "barcommandstub", "shelfeventstub", "pmslog", "events", "hhuevents", "hhulogger", "barcincoutpms", "register_message", "online_metric" }; //Kokila -  12/09/2025 -Added "register_message" and "online_metric" tables to the ExcludeTables list
                                    // Export to the specified file
                                    mb.ExportToFile(FullDbBackUpfile + DateTime.Now.ToString("MM-dd-yyyy HH-mm-ss") + ".sql");
                                    conn.Close();
                                }
                            }
                        }
                    }
                }, CancellationToken.None, TaskCreationOptions.DenyChildAttach, System.Threading.Tasks.TaskScheduler.Default).ConfigureAwait(false);
            });
        }

        public static async void MySQLBackUpTrigger()
        {
            await Task.Factory.StartNew(() =>
            {
                DateTime currentDate = DateTime.Now;
                using (MySqlConnection conn = new MySqlConnection(constring))
                {
                    using (MySqlCommand cmd = new MySqlCommand())
                    {
                        using (MySqlBackup mb = new MySqlBackup(cmd))
                        {
                            // KRTK - 09/17/2024 - changed file name format as per CR
                            string filename = FullDbBackUpfile + "MOS10_" + DateTime.Now.ToString("MM-dd-yyyy") + ".sql";
                            cmd.Connection = conn;
                            conn.Open();

                            // KRTK - 09/18/2024 - Added delimiter setting to avoid any errors
                            mb.ExportInfo.ScriptsDelimiter = "//";
                            mb.ExportInfo.AddDropDatabase = true;
                            mb.ExportInfo.AddCreateDatabase = true;
                            mb.ExportInfo.AddDropTable = true;
                            mb.ExportInfo.ExcludeTables = new List<string> { "barcommandstub", "shelfeventstub", "pmslog", "events", "hhuevents", "hhulogger", "barcincoutpms", "register_message", "online_metric" }; //Kokila -  12/09/2025 -Added "register_message" and "online_metric" tables to the ExcludeTables list

                            // KRTK - 07/21/2025 - Added below parameters to make sure everything is exported
                            mb.ExportInfo.ExportProcedures = true;
                            mb.ExportInfo.ExportFunctions = true;
                            mb.ExportInfo.ExportTriggers = true;
                            mb.ExportInfo.ExportViews = true;
                            // KRTK - 08/12/2025 - Added to export events
                            mb.ExportInfo.ExportEvents = true;

                            // Export to the specified file
                            mb.ExportToFile(filename);

                            string tblstrc = File.ReadAllText(ExcludedTablesSchema);

                            File.AppendAllText(filename, tblstrc);

                            conn.Close();

                            // KRTK - 09/16/2024 - Added to delete older backups
                            DeleteOldBackups();
                        }
                    }
                }
            }, CancellationToken.None, TaskCreationOptions.DenyChildAttach, System.Threading.Tasks.TaskScheduler.Default).ConfigureAwait(false);
        }

        // KRTK - 09/16/2024 - Deletes backups older than N days
        public static void DeleteOldBackups()
        {
            List<string> files = Directory.GetFiles(FullDbBackUpfile, "MOS10_*.sql")
                                         .Select(Path.GetFileNameWithoutExtension)
                                         .ToList();

            // KRTK - 09/18/2024 - This is a fall back just in case we failed to fetch data from db
            int NoOfDays = BarLockTrigger.backupOptions.BckupOptns_Days > 0 ? BarLockTrigger.backupOptions.BckupOptns_Days : 7;
            foreach (string file in files)
            {
                DateTime dt = DateTime.MinValue;
                DateTime.TryParseExact(file.Replace("MOS10_", ""), "MM-dd-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
                if (dt != DateTime.MinValue && dt <= DateTime.Now.AddDays(-(NoOfDays)))
                    File.Delete(FullDbBackUpfile + file + ".sql");
            }
        }

        // KRTK - 09/16/2024 - Restores the backup from a selected date
        public static Comretvalues RestoreDB(string date)
        {
            DateTime dt = DateTime.MinValue;
            DateTime.TryParseExact(date, "MMM dd, yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt);
            string path = FullDbBackUpfile + "MOS10_" + dt.ToString("MM-dd-yyyy") + ".sql";
            Comretvalues cmrt = new();
            try
            {
                if (File.Exists(path))
                {
                    MySqlCommand cmd = new MySqlCommand();
                    List<string> temp = constring.Split(';').ToList();

                    // KRTK - 08/12/2025 - Added to avoid pointing to database we are going to drop to avoid running into any unexpected issues.
                    string new_constring = string.Join(';', temp.Where(w=>!w.StartsWith("Initial Catalog")));
                    MySqlConnection conn = new MySqlConnection(new_constring);
                    conn.Open();
                    cmd.Connection = conn;

                    using (MySqlBackup mb = new MySqlBackup(cmd))
                    {
                        // KRTK - 08/12/2025 - Added to try catch to log the internal exceptions
                        try
                        {
                            mb.ImportFromFile(path);
                            cmrt.Comm_ErrorDesc = "0|Success";
                        }
                        catch(Exception ex)
                        {
                            S5NTPErrorPublisher ErrorPublish = new(CommQueueManager.getBarConfig());
                            DataSet dstDB = new();
                            dstDB = ErrorPublish.ErrorPublish(ex, "-1|Internal Server Error - RestoreDB", "");
                            cmrt.Comm_ErrorDesc = "-1|Internal Server Error - RestoreDB";
                        }
                    }
                }
                else
                    cmrt.Comm_ErrorDesc = "-1|Invalid file";
            }
            catch (Exception ex)
            {
                Constants.AlarmLogger.Error(ex);
                cmrt.Comm_ErrorDesc = $"-1|{ex.Message}";
            }
            return cmrt;
        }

        // KRTK - 09/16/2024 - Gets backup files in the specified path
        public static List<string> GetBackupFiles()
        {
            List<string> dates = new();
            try
            {
                List<string> files = new();
                files = Directory.GetFiles(FullDbBackUpfile, "MOS10_*.sql")
                                             .Select(Path.GetFileNameWithoutExtension)
                                             .ToList();
                for (int i = 0; i < files.Count; i++)
                {
                    DateTime dt = DateTime.MinValue;
                    if (DateTime.TryParseExact(files[i].Replace("MOS10_", ""), "MM-dd-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                    {
                        dates.Add(dt.ToString("MMM dd, yyyy"));
                    }
                }
            }
            catch (Exception ex)
            {
                Constants.AlarmLogger.Error(ex);
            }
            return dates;
        }

        // KRTK - 09/16/2024 - Gets backup file of a specific date
        public static void DeleteBackup(string date)
        {
            try
            {
                DateTime dt = DateTime.MinValue;
                if (DateTime.TryParseExact(date, "MMM dd, yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                {
                    string path = FullDbBackUpfile + "MOS10_" + dt.ToString("MM-dd-yyyy") + ".sql";
                    File.Delete(path);
                }
            }
            catch (Exception ex)
            {
                Constants.AlarmLogger.Error(ex);
            }
        }

        /// <summary>
        ///  SMR -- 10/18/2024
        ///  Description: this is an asynchronous task that clears log files from a specified directory. 
        ///               It deletes log files that are older than two months, but only if it is the first day of the month. 
        ///               The method is scheduled to run at a specified interval.
        ///               This method is a utility for managing log files by automatically deleting old log entries on the first day of each month. 
        ///               It ensures that the log directory does not accumulate excessive files, which can help maintain system performance and organization. 
        ///               The method is designed to run asynchronously and handles errors gracefully, logging any issues encountered during execution.
        ///  Exceptions: Any exceptions thrown during file deletion are logged using the Constants.AlarmLogger.
        ///  -------------------------
        ///  Steps for Implementation:
        ///  -------------------------
        ///  1. Get the Directory Path: The method retrieves the directory path from the ErrorPath property of the appConfigParams object.
        ///  2. Schedule the Task: The method uses MyScheduler.IntervalInDays to schedule the log clearing task to run daily at a specified time 
        ///                        (one minute after the current hour and minute). This means the task will check for log files every day.
        ///  3. Check the Date: Inside the scheduled task, the method checks if the current date is the first day of the month using DateTimeExtensions.IsFirstDayOfMonth.
        ///  4. Retrieve Log Files: If it is the first day of the month, the method retrieves all .txt files in the specified directory.
        ///  5. Delete Old Log Files: The method iterates through the list of log files and checks their last write time.
        ///                           If a file is older than two months (compared to the current date), it attempts to delete the file.
        ///                           If the deletion fails, it logs the error using Constants.AlarmLogger.
        ///  6. Error Handling: Any exceptions thrown during the file deletion process are caught and logged.
        /// </summary>
        private static async Task ClearLogs()
        {
            string folderPath = Path.GetDirectoryName(appConfigParams.ErrorPath);
            MyScheduler.IntervalInDays(DateTime.Now.Hour, DateTime.Now.Minute + 1, 1,
            async () =>
            {
                await Task.Factory.StartNew(() =>
                {
                    DateTime currentDate = DateTime.Now;
                    if (DateTimeExtensions.IsFirstDayOfMonth(DateTime.Now))
                    {
                        // Get all .txt files in the folder
                        var files = Directory.GetFiles(folderPath);

                        // Track if any file is deleted
                        bool filesDeleted = false;
                        foreach (var file in files)
                        {
                            // Get the last write time of the file
                            DateTime fileDate = File.GetLastWriteTime(file);

                            // Check if the file is older than 2 months
                            if (fileDate < currentDate.AddMonths(-2))
                            {
                                try
                                {
                                    // Delete the file
                                    File.Delete(file);
                                    filesDeleted = true; // Mark as deleted
                                }
                                catch (Exception ex)
                                {
                                    Constants.AlarmLogger.Error($"Error deleting file {file}: {ex.Message}");
                                }
                            }
                        }
                    }
                }, CancellationToken.None, TaskCreationOptions.DenyChildAttach, System.Threading.Tasks.TaskScheduler.Default).ConfigureAwait(false);
            });
        }


        public class DateTimeExtensions
        {
            public static bool IsLastDayOfMonth(DateTime dateTime)
            {
                // Get the first day of the next month
                DateTime firstDayOfNextMonth = new DateTime(dateTime.Year, dateTime.Month, 1).AddMonths(1);

                // Subtract one day to get the last day of the current month
                DateTime lastDayOfMonth = firstDayOfNextMonth.AddDays(-1);

                // Check if the given date is the last day of the month
                return dateTime.Day == lastDayOfMonth.Day;
            }

            public static bool IsFirstDayOfMonth(DateTime dateTime)
            {
                // Check if the given date is the last day of the month
                return dateTime.Day == 1;
            }
        }

    }
}
