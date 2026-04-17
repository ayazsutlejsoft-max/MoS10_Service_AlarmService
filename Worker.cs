//using Enclave.UdpPerf;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.utility;
using System.Net;
using System.Net.Sockets;

namespace Mos10_AlarmService
{
    public class Worker : BackgroundService
    {
        /// <summary>
        /// default method to grap the IP and port info to initiate the UDPclient listener
        /// invokes the default PMS constructor and timers for background processes
        /// </summary>
        /// <param name="stoppingToken"></param>
        /// <returns></returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                //bootstrap the XMLConfigurator for Log4Net
                Log4NetHelper.GetLog4NetInstnc();

                //SMR - 10/01/2024
                //Unlike Task.Delay, which is non-blocking and asynchronous, Thread.Sleep is synchronous and blocking. When you call Thread.Sleep, the current thread is effectively paused, and no other code can run on that thread until the sleep duration expires.
                //This is mainly added to start the process after a defined period.
                //This is necessary to have becuase whenever server is rebooted unexpectedly, windows service(delay start) is taking about 1.5 mins and this is the default time for all the services which is creating conflict while loading the database and look up cache.
                Thread.Sleep(Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["STARTUPTIME"]));

                CommQueueManager commQueue = CommQueueManager.GetInstance();
                Constants.TGRLogger.Debug("[ExecuteAsync] - CommQueueManager instance acquired");
            }
            catch (SocketException ex)
            {
                if (ex.SocketErrorCode == SocketError.TimedOut)
                    ExecuteAsync(stoppingToken).ConfigureAwait(false);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": " + ex.Message.ToString(), CommQueueManager.getBarConfig().ERPATH).ConfigureAwait(false);
                Constants.TGRLogger.Debug("[ExecuteAsync] - SocketException");
            }
            catch (Exception ex)
            {
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": " + ex.Message.ToString(), CommQueueManager.getBarConfig().ERPATH).ConfigureAwait(false);
                Constants.TGRLogger.Debug($"[ExecuteAsync] - {ex.Message}");
            }

        }
        
    }
}

