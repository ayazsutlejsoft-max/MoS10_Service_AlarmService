using ConfigurationBsnsOps;
using FlexiBarStub4.DataOperations;
using Mos10_AlarmService.utility;
using NTPS5.BsnsOps.Model;


namespace FlexiBarStub4.utility
{
    /// <summary>
    /// Holds higher priority in the service 
    /// This singleton class instantiate as soon as the service is started.
    /// This initiates all the background tasks and look up methods before listener task starts.
    /// </summary>
    public sealed class CommQueueManager
    {
        private static CommQueueManager instance = null;
        private static Alarm alarm = null;
        private static Hotel myGlobalOpts = null;
        private static readonly object padlock = new object();
        public static List<AlarmOptions> alarmOptions = null;
        private static Addresses addresses = null;
        private static ApplicationDefaults appDflts = null;      
        public static CommQueueManager GetInstance()
        {
            lock (padlock)
            {
                if (instance == null)
                {
                    instance = new CommQueueManager();
                }
                return instance;
            }
        }

        // KRTK - 08/09/2025 - Added to create new instance of CommQueueManager during update
        public static void NewInstance()
        {
            if(instance != null)
            {
                Alarm.NewInstance();
                instance = new CommQueueManager();
            }
        }

        /// <summary>
        /// Default Constructor: Initates 
        /// 1. Initates all look up methods whose values are used across the service.
        /// 2. Starts long running threads to capture incoming traffic and send response/UI commands back to bar
        /// 3. Creates the IncomingQueue collectors 
        /// 4. Triggers Alarm instance to run in background
        /// 5. Runs BarCommandQueueLogger and KeepAlive Tasks
        /// </summary>
        public CommQueueManager()
        {
            getBarConfig();
            updateHotelInfo();
            Thread.Sleep(1000);
            alarm = Alarm.GetInstance();
            Constants.TGRLogger.Debug("[CommQueueManager] - Alarm instance acquired");

            Thread.Sleep(1000);
            BarLockTrigger.BarLockTriggerSystem();
            Constants.TGRLogger.Debug("[CommQueueManager] - BarLockTriggerSystem called");

            Thread.Sleep(1000);            
            MySQLBackUp mysql = new();

            Constants.TGRLogger.Debug("[CommQueueManager] - MySQLBackUp instance created");
            SaleMsgnrToPms.taskAddSaleToCollectionAsync();

            Constants.TGRLogger.Debug("[CommQueueManager] - taskAddSaleToCollectionAsync triggered");

            //Kokila -  10/14/2025 -Scheduled log folder zipping task
            LogZipTaskScheduler.logFolderZipScheduler(); 
            
        }

        //Get the lookup values from DB
        public static Hotel getMyGlobalOpts()
        {
            if (myGlobalOpts == null)
                myGlobalOpts = new Hotel();
            return myGlobalOpts;
        }

        //Initiates the Alarm class
        public static List<AlarmOptions> getMyAlarmOpts()
        {
            ConfigurationOps configurationOps = new(CommQueueManager.getBarConfig());
            // KRTK - 03/26/2024 - commented if condition as we should be fetching updated alarm options always
            //if (alarmOptions == null)
            alarmOptions = configurationOps.GetAlarmOptionsDtls();
            return alarmOptions;
        }

        //Update the Look up collections
        public static void updateHotelInfo()
        {
            myGlobalOpts = new Hotel();

            alarmOptions = getMyAlarmOpts();
            Alarm.UpdateAlarmOptions(alarmOptions);
        }

        //Get Addesses info From DB
        public static Addresses GetAddresses()
        {
            ConfigurationOps configurationOps = new(CommQueueManager.getBarConfig());
            if (addresses == null)
                addresses = configurationOps.Get_AddressesDtls();
            return addresses;
        }

        public static ApplicationDefaults getBarConfig()
        {
            if (appDflts == null)
            {
                appDflts = ReadConfigFile();
            }

            return appDflts;
        }

        //private static ApplicationDefaults ReadConfigFile()
        //{
        //    ApplicationDefaults appDflts = new();
        //    appDflts.ConnectionStrings = new ConfigurationModel
        //    {
        //        DBConnection = System.Configuration.ConfigurationManager.
        //                ConnectionStrings["STE.S5NTP"].ConnectionString
        //    };
        //    appDflts.TimeOut = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["TIMEOUT"]);
        //    appDflts.LogMode = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LOGMODE"]);
        //    appDflts.ERPATH = System.Configuration.ConfigurationManager.AppSettings["ERPATH"];
        //    appDflts.LOGERROR = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["LOGERROR"]);
        //    appDflts.SRVCRPLYPATH = System.Configuration.ConfigurationManager.AppSettings["SRVCRPLYPATH"];
        //    appDflts.AUTOREPORTPATH = System.Configuration.ConfigurationManager.AppSettings["AUTOREPORTPATH"];
        //    appDflts.LOGFILESIZEMB = System.Configuration.ConfigurationManager.AppSettings["LOGFILESIZEMB"];
        //    appDflts.POSTDATAPATH = System.Configuration.ConfigurationManager.AppSettings["POSTDATAPATH"];
        //    appDflts.BRMDLXMLSVPATH = System.Configuration.ConfigurationManager.AppSettings["BRMDLXMLSVPATH"];
        //    appDflts.AutoReportTemplatesPath = System.Configuration.ConfigurationManager.AppSettings["AUTOREPORTTEMPLATESPATH"];
        //    appDflts.minibarlogo = System.Configuration.ConfigurationManager.AppSettings["MINIBARLOGO"];
        //    appDflts.EMAILLOGPATH = System.Configuration.ConfigurationManager.AppSettings["EMAILLOGPATH"];
        //    appDflts.RMBRINVLOGPATH = System.Configuration.ConfigurationManager.AppSettings["RMBRINVLOGPATH"];
        //    return appDflts;
        //}

        /// <summary>  
        /// SMR - 10/14/2024
        /// Reads configuration settings from an XML-based configuration file and populates the ApplicationDefaults object with those settings.  
        /// </summary>  
        /// <returns>  
        /// An instance of ApplicationDefaults populated with configuration values retrieved from the configuration file. The values include timeout settings, log modes,   
        /// file paths, reporting paths, and other application parameters.  
        /// </returns>  
        /// <remarks>  
        /// This method utilizes a helper function <see cref="Helper.readfromXML"/> to read  
        /// configuration values from the XML file. The values are expected to be in a key-value   
        /// pair format within the XML. The method handles conversion from string types to appropriate  
        /// types (e.g., integers) and sets multiple properties of the <see cref="ApplicationDefaults"/>  
        /// and associated configuration parameter classes.  
        ///  
        /// The keys expected in the XML include but are not limited to:  
        /// - TIMEOUT  
        /// - LOGMODE  
        /// - ERPATH  
        /// - LOGERROR  
        /// - AUTOREPORTPATH  
        /// - LOGFILESIZEMB  
        /// - POSTDATAPATH  
        /// - BRMDLXMLSVPATH  
        /// - AUTOREPORTTEMPLATESPATH  
        /// - MINIBARLOGO  
        /// - EMAILLOGPATH  
        /// - RMBRINVLOGPATH  
        /// - TRACEPATH  
        /// - UDPPATH  
        /// - TINSTLDBRCNT  
        /// - THRTLECHECK  
        /// - KPALIVETMR  
        /// - PMSMESGTIMER  
        /// - SENDERTHREADCOUNT  
        /// - LISTENERTHREADCOUNT  
        /// - NETWORKTYPE  
        /// - INTIALBRCNT  
        /// - THRTLINTRVL  
        /// - MAILBAGPATH  
        /// - Delay  
        /// - IRCMNDDELAY  
        /// - CMDSNDWAITTIME  
        /// - DBSAVEINTERVAL  
        /// - BarCmdCoolDownPeriod  
        /// - GblDataRefreshRate  
        /// - DailyReportErrorRange  
        /// - MonthlyReportErrorRange  
        /// - CMNDSAVEPATH  
        /// - READIPFLAG  
        /// - LISTENERIP  
        /// - BARPORT  
        /// - WIFIKAPORT  
        /// - WIFIREGPORT  
        /// - ETHPORT  
        /// - ZBPORT  
        /// - WIFISENDPORT   
        /// - DBBACKPATH
        /// - EXCLDDTBLSSCH
        /// - STE.S5NTP  
        /// - ALARMTEMPLATE
        /// - AUTOREPORTPATH
        /// - AUTOREPORTTEMPLATESPATH
        /// - BRMDLXMLSVPATH
        /// - EMAILLOGPATH
        /// - POSTDATAPATH
        /// - RMBRINVLOGPATH
        /// - DAILYREPORTTIME
        ///  
        /// The ApplicationDefaults object returned from this method can be used to configure various components of the application at runtime based on the settings   
        /// defined in the configuration file.  
        /// </remarks>  
        private static ApplicationDefaults ReadConfigFile()
        {
            ApplicationDefaults appDflts = new();

            Dictionary<string, string> JSON = Helper.readfromXML();

            if (JSON.Count > 0)
            {
                appDflts.TimeOut = Convert.ToInt32(JSON["TIMEOUT"]);
                appDflts.LogMode = Convert.ToInt32(JSON["LOGMODE"]);
                appDflts.ERPATH = JSON["ERPATH"];
                appDflts.LOGERROR = Convert.ToInt32(JSON["LOGERROR"]);
                appDflts.AUTOREPORTPATH = JSON["AUTOREPORTPATH"];
                appDflts.LOGFILESIZEMB = JSON["LOGFILESIZEMB"];
                appDflts.POSTDATAPATH = JSON["POSTDATAPATH"];
                appDflts.BRMDLXMLSVPATH = JSON["BRMDLXMLSVPATH"];
                appDflts.AutoReportTemplatesPath = JSON["AUTOREPORTTEMPLATESPATH"];
                appDflts.minibarlogo = JSON["MINIBARLOGO"];
                appDflts.EMAILLOGPATH = JSON["EMAILLOGPATH"];
                appDflts.RMBRINVLOGPATH = JSON["RMBRINVLOGPATH"];
                appDflts.MMSSERVICE = Convert.ToInt32(JSON["MMSSERVICE"]);
                appDflts.NONTRNSCPSPS = JSON["NONTRNSCPSPS"];

                //Other parameters
                appConfigParams.TracePath = JSON["TRACEPATH"];
                appConfigParams.ErrorPath = JSON["ERPATH"];
                appConfigParams.UDPPath = JSON["UDPPATH"];
                appConfigParams.TtlInstldBrCnt = Convert.ToInt32(JSON["TINSTLDBRCNT"]);
                appConfigParams.ThrtlChkCnt = Convert.ToInt32(JSON["THRTLECHECK"]);
                appConfigParams.KpAlvCntr = Convert.ToInt32(JSON["KPALIVETMR"]);
                appConfigParams.CinOutCntr = Convert.ToInt32(JSON["PMSMESGTIMER"]);
                appConfigParams.SndrThrdCntr = Convert.ToInt32(JSON["SENDERTHREADCOUNT"]);
                appConfigParams.LstnrThrdCntr = Convert.ToInt32(JSON["LISTENERTHREADCOUNT"]);
                appConfigParams.NetworkType = JSON["NETWORKTYPE"];
                appConfigParams.intialBarCount = Convert.ToInt32(JSON["INTIALBRCNT"]);
                appConfigParams.intervalCount = Convert.ToInt32(JSON["THRTLINTRVL"]);
                appConfigParams.mailbagpath = JSON["MAILBAGPATH"];
                appConfigParams.delay = Convert.ToInt32(JSON["Delay"]);
                appConfigParams.IRCmdDelay = Convert.ToInt32(JSON["IRCMNDDELAY"]);
                appConfigParams.CmdSndWaitTime = Convert.ToInt32(JSON["CMDSNDWAITTIME"]);
                appConfigParams.dbsaveintrl = Convert.ToInt32(JSON["DBSAVEINTERVAL"]);
                appConfigParams.BrCmdCoolDwnPrd = Convert.ToInt32(JSON["BarCmdCoolDownPeriod"]);
                appConfigParams.GblDataRfrshRate = Convert.ToInt32(JSON["GblDataRefreshRate"]);
                appConfigParams.DailyRptErrorRange = Convert.ToInt32(JSON["DailyReportErrorRange"]);
                appConfigParams.MnthlyRptErrorRange = Convert.ToInt32(JSON["MonthlyReportErrorRange"]);
                appConfigParams.CmdSavePath = JSON["CMNDSAVEPATH"];
                appConfigParams.ReadIpFlag = JSON["READIPFLAG"];
                appConfigParams.ListenerIP = JSON["LISTENERIP"];
                appConfigParams.DBBACKPATH = JSON["DBBACKPATH"];
                appConfigParams.EXCLDDTBLSSCH = JSON["EXCLDDTBLSSCH"];
                appConfigParams.ALARMTEMPLATE = JSON["ALARMTEMPLATE"];
                appConfigParams.AUTOREPORTPATH = JSON["AUTOREPORTPATH"];
                appConfigParams.AUTOREPORTTEMPLATESPATH = JSON["AUTOREPORTTEMPLATESPATH"];
                appConfigParams.BRMDLXMLSVPATH = JSON["BRMDLXMLSVPATH"];
                appConfigParams.EMAILLOGPATH = JSON["EMAILLOGPATH"];
                appConfigParams.POSTDATAPATH = JSON["POSTDATAPATH"];
                appConfigParams.RMBRINVLOGPATH = JSON["RMBRINVLOGPATH"];
                appConfigParams.DAILYREPORTTIME = JSON["DAILYREPORTTIME"];
                appConfigParams.SALETASKTIMER = Convert.ToDouble(JSON["SALETASKTIMER"]);
                appConfigParams.ZBTRACEPATH = JSON["ZBTRACEPATH"];

                //Kokila -  10/14/2025 - added as per requirements
                appConfigParams.SRCERRFLDR = JSON["SRCERRFLDR"];
                appConfigParams.DSTNBCKFLDR = JSON["DSTNBCKFLDR"];

                //Port
                appConfigParams.BARPORT = Convert.ToInt32(JSON["BARPORT"]);
                appConfigParams.WIFIKAPORT = Convert.ToInt32(JSON["WIFIKAPORT"]);
                appConfigParams.WIFIREGPORT = Convert.ToInt32(JSON["WIFIREGPORT"]);
                appConfigParams.ETHPORT = Convert.ToInt32(JSON["ETHPORT"]);
                appConfigParams.ZBPort = Convert.ToInt32(JSON["ZBPORT"]);
                appConfigParams.WIFISENDPORT = JSON["WIFISENDPORT"] != null ?
                        (JSON["WIFISENDPORT"].Contains(',') ?
                            (JSON["WIFISENDPORT"].Split(',').ToArray().Select(int.Parse).ToArray())
                            : new int[] { Convert.ToInt32(JSON["WIFISENDPORT"]) })
                        : Array.Empty<int>();

                //Connection String
                appConfigParams.ConnectionString = JSON["STE.S5NTP"];

            }

            appDflts.ConnectionStrings = new ConfigurationModel
            {
                DBConnection = appConfigParams.ConnectionString
            };

            return appDflts;
        }

       

    }
}
