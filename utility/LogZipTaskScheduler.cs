using FlexiBarStub4.utility;
using System.IO.Compression;

namespace Mos10_AlarmService.utility
 {      
        /// Kokila -  10/14/2025        
        /// <summary>    
        //Schedules a daily task to zip log files
        /// </summary>

    public class LogZipTaskScheduler
    {
        // Timer to trigger log archive
        private static Timer midnightTimer = null;
        public static  void logFolderZipScheduler()
        {
            try
            {
                Constants.TGRLogger.Info($"[CommQueueManager] - LogZipTaskScheduler started at {DateTime.Now}");

                string[] reporttime = appConfigParams.DAILYREPORTTIME.Split(",");

                int hours = int.Parse(reporttime[0]);
                int minutes = int.Parse(reporttime[1]);
                int seconds = int.Parse(reporttime[2]);

                // Create TimeSpan
                TimeSpan scheduledTime = new TimeSpan(hours, minutes, seconds);
                DateTime scheduledDateTime = DateTime.Today.Add(scheduledTime);
                Constants.TGRLogger.Info($"[CommQueueManager] -Intended log zip time  {scheduledDateTime:dd-MM-yyyy HH:mm:ss}");



                //Add 10-minute delay after scheduled time
               TimeSpan delayedTime = scheduledTime.Add(TimeSpan.FromMinutes(10));

                DateTime now = DateTime.Now;
                DateTime targetRunTime = now.Date.Add(delayedTime);

                if (now >= targetRunTime)
                {
                    targetRunTime = targetRunTime.AddDays(1);
                    Constants.TGRLogger.Info($"[CommQueueManager] - Scheduled time already passed. Rescheduling for next day.");
                }

                Constants.TGRLogger.Debug($"[CommQueueManager] - Log archiver scheduled for: {targetRunTime:dd-MM-yyyy HH:mm:ss}");

                TimeSpan timeUntilTarget = targetRunTime - now;

                // Setup the Archiver task
                var zipper = new LogZipTaskScheduler();
                midnightTimer = new Timer(x => zipper.LogsZipByDateModified(), null, timeUntilTarget, TimeSpan.FromDays(1));
            }

            catch (Exception ex)
            {
                Constants.TGRLogger.Error($"[CommQueueManager] - Failed to schedule log archiver: {ex.Message}", ex);
            }
        }

        public void LogsZipByDateModified()
        {

            DateTime targetDate = DateTime.Today.AddDays(-1);

            try
            {
                if (!Directory.Exists(appConfigParams.SRCERRFLDR))
                {
                    Constants.TGRLogger.Debug($"[CommQueueManager] - Source directory not found: {appConfigParams.SRCERRFLDR}");
                    return;
                }
              
                Constants.TGRLogger.Debug($"[CommQueueManager] - Collecting files modified on: {targetDate:MM-dd-yyyy}");

                string tempFolder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
                Directory.CreateDirectory(tempFolder);

                List<string> filesToArchive = new();

                // Collect all files modified on target date from source directory
                CollectedFilesModifiedOn(targetDate, appConfigParams.SRCERRFLDR, filesToArchive);

                if (filesToArchive.Count == 0)
                {
                    Constants.TGRLogger.Debug($"[CommQueueManager] - No log files found to archive for the {targetDate:MM-dd-yyyy}  based on modified time.");
                    Directory.Delete(tempFolder, true);
                    return;
                }

                foreach (var file in filesToArchive)
                {
                    string relativePath = Path.GetRelativePath(appConfigParams.SRCERRFLDR, file);
                    string destPath = Path.Combine(tempFolder, relativePath);

                    // Ensure destination directory exists
                    string destDirectory = Path.GetDirectoryName(destPath);
                    if (!Directory.Exists(destDirectory))
                    {
                        Directory.CreateDirectory(destDirectory);
                    }

                    int attempt = 0;
                    int maxRetries = 3;
                    int delayMs = 3000;
                    bool success = false;

                    while (attempt < maxRetries && !success)
                    {
                        attempt++;

                        if (IsFileOpen(file))
                        {
                            Constants.TGRLogger.Debug($"[CommQueueManager] - File is locked. Retry {attempt}/{maxRetries}: {file}");
                            Thread.Sleep(delayMs);
                            continue;
                        }

                        try
                        {
                            using (FileStream sourceStream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.None))
                            using (FileStream destinationStream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                            {
                                sourceStream.CopyTo(destinationStream);
                            }

                            success = true;
                            Constants.TGRLogger.Debug($"[CommQueueManager] - Successfully copied file: {file}");
                        }
                        catch (Exception ex)
                        {
                            Constants.TGRLogger.Debug($"[CommQueueManager] - Copy failed for file: {file}. Attempt {attempt}/{maxRetries}. Error: {ex.Message}");

                            if (attempt < maxRetries)
                            {
                                Thread.Sleep(delayMs);
                            }
                            else
                            {
                                Constants.TGRLogger.Debug($"[CommQueueManager] - Skipped file after {maxRetries} attempts: {file}");
                            }
                        }
                    }
                
                }


                // Create zip archive
                string zipName = $"Elog_backup_{targetDate:MM-dd-yyyy}.zip";
                string zipPath = Path.Combine(appConfigParams.DSTNBCKFLDR, zipName);
                int count = 1;

                while (File.Exists(zipPath))
                {
                    zipPath = Path.Combine(appConfigParams.DSTNBCKFLDR, $"Elog_backup_{targetDate:MM-dd-yyyy}({count}).zip");
                    count++;
                }

                ZipFile.CreateFromDirectory(tempFolder, zipPath);
                Constants.TGRLogger.Debug($"[CommQueueManager] - Archived {filesToArchive.Count} files to {zipPath}");

                // Clean up temp directory
                Directory.Delete(tempFolder, true);

                // Delete original files
                foreach (var file in filesToArchive)
                {
                    try
                    {
                        File.Delete(file);
                    }
                    catch (Exception ex)
                    {
                        Constants.TGRLogger.Debug($"[CommQueueManager] - Failed to delete {file}: {ex.Message}");
                    }
                }

                // Delete empty directories
                var archivedDirectories = filesToArchive
                    .Select(f => Path.GetDirectoryName(f))
                    .Distinct()
                    .OrderByDescending(d => d.Length)
                    .ToList();

                foreach (var dir in archivedDirectories)
                {
                    try
                    {
                        // Kokila - 12/03/2025 - To Skip deletion of the main folder
                        if (Path.GetFullPath(dir).Equals(Path.GetFullPath(appConfigParams.SRCERRFLDR),StringComparison.OrdinalIgnoreCase))
                        {
                            Constants.TGRLogger.Debug($"[CommQueueManager] - Skipping main folder deletion: {dir}");
                            continue;
                        }
                        if (Directory.Exists(dir) && !Directory.EnumerateFileSystemEntries(dir).Any())
                        {
                            Directory.Delete(dir);
                            Constants.TGRLogger.Debug($"[CommQueueManager] - Deleted empty archived directory: {dir} ");
                           
                        }
                    }
                    catch (Exception ex)
                    {
                        Constants.TGRLogger.Debug($"[CommQueueManager] - Failed to delete archived directory {dir}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Constants.TGRLogger.Debug($"[CommQueueManager] - Error in LogsZipByDateModified: {ex.Message}");
            }

            Constants.TGRLogger.Debug($"[CommQueueManager] - LogZipTaskScheduler completed at {DateTime.Now}");
        }

        private void CollectedFilesModifiedOn(DateTime targetDate, string sourceFolder, List<string> filesToArchive)
        {
            var allFiles = Directory.GetFiles(sourceFolder, "*", SearchOption.AllDirectories);
            foreach (var file in allFiles)
            {
                DateTime modifiedDate = File.GetLastWriteTime(file);
                //if (modifiedDate.Date == targetDate) 
                if (modifiedDate.Date <= targetDate)    // Kokila - 12/03/2025 - Zip all files modified on or before targetdate
                {
                    string fileName = Path.GetFileName(file);
                    if (fileName.StartsWith("~$")) // Skip temp Office files
                        continue;
                    filesToArchive.Add(file);
                }
            }
        
        }
        private bool IsFileOpen(string filePath)
        {
            try
            {
                using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                {
                    return false;
                }
            }
            catch (IOException)
            {
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                return true;
            }
        }

       
    }
}
