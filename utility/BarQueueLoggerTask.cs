using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.TaskScheduler;
using Microsoft.Extensions.Primitives;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using ReportsBsnsOps;
using S5NTP.ErrorPublisher;
using System.Data;
using System.Globalization;
using System.Net;
using System.Text;

namespace FlexiBarStub4.utility
{
    /// <summary>
    /// Class to initate the task to log the queue info in log file every 1 min
    /// </summary>
    public static class BarQueueLoggetTask
    {
        const long barCommQueueIntervalMS = 60000;  //how long in ms to wait between logging queue size and memory
        public static async Task taskBarQueueLoggetTaskAsync()
        {
            MyScheduler.IntervalInMinutes(DateTime.Now.Hour, DateTime.Now.Minute + 1, 1,
            () =>
            {
                TriggerCommLoggerMsg();
            });
        }

        private static async void TriggerCommLoggerMsg()
        {
            try
            {
                await commLogger().ConfigureAwait(false);
                try
                {
                    await Task.Delay(Convert.ToInt32(CommQueueManager.getMyGlobalOpts().getKeepAliveThreadSleep())).ConfigureAwait(false); 
                }
                catch (Exception e)
                {
                    Constants.CmdLogger.Error(e.Message);
                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - TriggerCommLoggerMsg", ex.GetType().FullName);
                Constants.ConfigLogger.Error(": [TriggerCommLoggerMsg : KeepAliveTask] " + ex.Message);
            }
        }


        /// <summary>
        /// Write to log file -> All queue info, Incomming traffic count
        /// </summary>
        /// <returns></returns>
        private static async Task commLogger()
        {
            int incmngCntr = 0;
            int outGngCntr = 0;
            try
            {
                StringBuilder queueLogger = new StringBuilder();
                int totalQueueSize = 0;
                queueLogger.Append("Queue sizes: outgoingMessages= ").Append(BarCommQueue_SS.myOutgoingMessageQueue.Count);
                //queueLogger.Append(" , outstandingCommands= ").Append(Mesg.myOutstandingBarCommandTable.Count);
                queueLogger.Append(" , IncomingRawPacket Count= ").Append(Device.myInitialIncomingQueue.Count);
                queueLogger.Append("\r\nIncoming Queues--------- \r\n");
                foreach (IncomingBarMessageProcessor queue in BarCommQueue_SS.processorList)
                {
                    queueLogger.Append(" IncomingQueue ").Append(BarCommQueue_SS.processorList.IndexOf(queue)).Append(" size: [").Append(queue.myIncomingMessageQueue.Count).Append("] ");
                    totalQueueSize += queue.myIncomingMessageQueue.Count;
                    if (incmngCntr % 2 == 0)
                    {
                        queueLogger.Append("\r\n");
                    }
                    incmngCntr++;
                }
                queueLogger.Append("\r\nOutgoing Queues--------- \r\n");
                foreach (OutgoingBarMessageProcessor queue in BarCommQueue_SS.OutgoingprocessorList)
                {
                    queueLogger.Append(" OutgoingQueue ").Append(BarCommQueue_SS.OutgoingprocessorList.IndexOf(queue)).Append(" size: [").Append(queue.myOutgoingMessageQueue.Count).Append("] ");
                    totalQueueSize += queue.myOutgoingMessageQueue.Count;
                    if (outGngCntr % 2 == 0)
                    {
                        queueLogger.Append("\r\n");
                    }
                    outGngCntr++;
                }
                queueLogger.Append("\r\nIncomingShelfEventQueue= ").Append(CommQueueManager.getMySaleCommQueue().mySaleIncomingMessageQueue.Count);
                queueLogger.Append("\r\nTotal Queue Size = ").Append(totalQueueSize);
                Constants.QueueLogger.Debug(queueLogger.ToString());
                //barCommQueueSizes.setIncommingQueueSize(String.ValueOf(totalQueueSize));

                if (Device.myInitialIncomingQueue.Count > 150000000)
                    Device.myInitialIncomingQueue = new();

                await Task.Delay((int)barCommQueueIntervalMS).ConfigureAwait(false);

            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - barCommQueueLogger", ex.GetType().FullName);
                Constants.CmdLogger.Error(ex.Message);
            }
        }
    }
}
