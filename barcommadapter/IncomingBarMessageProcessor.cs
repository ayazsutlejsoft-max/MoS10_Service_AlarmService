using FlexiBarStub4.barcommadapter.barevents;
using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.utility;
using Microsoft.VisualStudio.Services.CircuitBreaker;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.ErrorPublisher;
using System.Collections.Concurrent;
using System.Data;
using System.Runtime.CompilerServices;

namespace FlexiBarStub4.barcommadapter
{

    /// RD - 26/07/2022 -   
    /// <summary>	
    /// </summary>
    public class IncomingBarMessageProcessor : BaseThread //: Thread //Thread
    {

        protected internal BlockingCollection<BarWebMesg> myIncomingMessageQueue; //Queue to hold messages from the bars

        internal BarCommQueue_SS myBarQueue; //Reference to the BarCommQueue

        private bool running; //Running flag

        /// <summary>
        /// Constructor </summary>
        /// <param name="myBarQueue"> Shared BarCommQueue </param>
        public IncomingBarMessageProcessor()
        {
            myIncomingMessageQueue = new BlockingCollection<BarWebMesg>();
            // run();
            // startProcess();
            running = false;
        }

        /**
     * Constructor
     * @param myBarQueue Shared BarCommQueue
     */
        public IncomingBarMessageProcessor(BarCommQueue_SS myBarQueue, int index)
        {

            myIncomingMessageQueue = new BlockingCollection<BarWebMesg>();
            this.myBarQueue = myBarQueue;
            running = false;
            index = index;
        }

        /// <summary>
        /// Constructor </summary>
        /// <param name="myBarQueue"> Shared BarCommQueue </param>
        public IncomingBarMessageProcessor(BarCommQueue_SS myBarQueue)
        {
            myIncomingMessageQueue = new BlockingCollection<BarWebMesg>();
            this.myBarQueue = myBarQueue;
            running = false;
        }


        /// <summary>
        /// Start up processing received messages
        /// </summary>
        public override async void run()
        {
            running = true;

            while (running)
            {
                await Task.Run(() =>
                {
                    try
                    {
                       processReceivedMessage();
                    }
                    catch (Exception interruptedException)
                    {
                        //console.WriteLine(interruptedException.ToString());
                        //console.Write(interruptedException.StackTrace);
                    }
                }).ConfigureAwait(false); 

            }
            shutDown();
        }

        /// <summary>
        /// Stop running the current bucket
        /// </summary>
        public virtual void shutDown()
        {
            running = false;
        }

        /// <summary>
        /// Puts a message into this bucket's message queue </summary>
        /// <param name="msg"> Message from the bar </param>
        [MethodImpl(MethodImplOptions.Synchronized)]
        public virtual void put(BarWebMesg msg)
        {
            //lock (myIncomingMessageQueue)
            //{
            myIncomingMessageQueue.Add(msg);
            //}
            //processReceivedMessage();
        }

        /// <summary>
        /// Handles  determining message type and invoking handle message for each type </summary>
        /// <returns> true or false if the message was processed successfully </returns>
        /// <exception cref="InterruptedException"> </exception>

        //ORIGINAL LINE: protected boolean processReceivedMessage() throws InterruptedException
        private bool processReceivedMessage()
        {
            //thread will  block on this function
            BarWebMesg receivedMsg = myIncomingMessageQueue.Take();
            Constants.CmdLogger.Debug("processReceivedMessage --- Packet Received ");

            if (receivedMsg == null)
            {
                return false;
            }

            BarWebMesg result = null;
            EventOps evntOps = new(Helper.getConfig());
            try
            {
                if (receivedMsg is AcknowledgeEventsWebMesg)
                {

                    AcknowledgeEventsWebMesg message = ((AcknowledgeEventsWebMesg)receivedMsg);
                    //ProcessAcknowledgeEventReplyPacket prcPckt = new();
                    //result = prcPckt.handleMessage(myDevice.getAcknowledgeMessages(), (AcknowledgeEventsWebMesg)receivedMsg);
                    result = message.handleMessage(/*myDevice.getAcknowledgeMessages(),*/ (AcknowledgeEventsWebMesg)receivedMsg);
                }

                else if (receivedMsg is ColdResetWebMesg)
                {
                    ColdResetWebMesg message = ((ColdResetWebMesg)receivedMsg);
                    result = message.handleMessage((ColdResetWebMesg)receivedMsg);
                    Bar pbar = LogicalBar.queryByBarId(message.myBarId);
                    Events saleEvent = new Events
                    {
                        Event_Type = "Cold Reset",
                        Event_RoomID = pbar.Bar_parentRoom != null ? pbar.Bar_parentRoom.RoomId : 0,
                        Event_RoomNumber = message.myBarId,
                        Event_UserName = "BAR",
                        Event_DoorCode = "NONE",
                        Event_SafeCode = "NONE",
                        Event_Desc = "Cold Reset Initiated by Bar " + message.BarId + " at Address " + message.IpAddress,
                        Event_CreateTime = DateTime.Now
                    };
                    evntOps.Events_Save(saleEvent);
                }

                else if (receivedMsg is ClearResetFlagWebMesg)
                {
                    ClearResetFlagWebMesg message = ((ClearResetFlagWebMesg)receivedMsg);
                    //ProcessClearResetFlagReplyPacket prcPckt = new();
                    //result = prcPckt.handleMessage((ClearResetFlagWebMesg)receivedMsg);
                    result = message.handleMessage((ClearResetFlagWebMesg)receivedMsg);
                    //Events event = new Events("Clear Reset", message.getBarId(),"BAR", "NONE", "NONE", "Clear Reset Initiated by Bar " + message.getBarId()+" at Address " + message.getIpAddress());
                    // event.save();

                    Events saleEvent = new Events
                    {
                        Event_Type = "Clear Reset",
                        Event_RoomID = 0,
                        Event_RoomNumber = "",
                        Event_UserName = "BAR",
                        Event_DoorCode = "NONE",
                        Event_SafeCode = "NONE",
                        Event_Desc = "Clear Reset Initiated by Bar " + message.BarId + " at Address " + message.IpAddress,
                        Event_CreateTime = DateTime.Now
                    };
                    evntOps.Events_Save(saleEvent);

                    BarCommandInProcess_SS cmdSts = Device.barsToReflectCmdSts[message.BarId];
                    cmdSts.BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);
                    Device.barsToReflectCmdSts[message.BarId] = cmdSts;
                }

                else if (receivedMsg is CommFailWebMesg)
                {
                    CommFailWebMesg message = ((CommFailWebMesg)receivedMsg);
                    //result = message.handleMessage(myDevice.getBarsToQueryPluginMap(), myDevice.getBarsInProcessQueryPluginStatus(), myDevice.getBarsToReleaseAfterTest(), myDevice.getBarsToReleaseNoPollAfterTest(),(CommFailWebMesg) receivedMsg, myDevice);
                }


                else if (receivedMsg is GetBarTimeWebMesg)
                {
                    GetBarTimeWebMesg message = ((GetBarTimeWebMesg)receivedMsg);
                    result = message.handleMessage((GetBarTimeWebMesg)receivedMsg);

                    //BarCommandInProcess_SS cmdSts = Device.barsToReflectCmdSts[message.BarId];
                    //cmdSts.BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);
                    //Device.barsToReflectCmdSts[message.BarId] = cmdSts;
                }


                else if (receivedMsg is EventsFromBarWebMesg)
                {
                    EventsFromBarWebMesg message = ((EventsFromBarWebMesg)receivedMsg);
                    Constants.CmdLogger.Debug("EventsFromBarWebMesg received for bar : " + message.getBarId());
                    result = message.handleMessage(message.getBarId(), message.getBarTime(), false, message.isMisconfigured(), message.getEvents());
                    //ProcessEventFromBarPacket prcPck = new();
                    //prcPck.ProcessEventMsg(message.getBarId(), message.getBarTime(), false, message.isMisconfigured(), message.getEvents());
                }


                else if (receivedMsg is RegisterBarWebMesg)
                {
                    RegisterBarWebMesg message = ((RegisterBarWebMesg)receivedMsg);
                    result = message.handleMessage(Convert.ToInt32(message.IpSequenceNumber), message.BarID, message.IpAddress, message.myCommandSequenceNumber);
                    //ProcessRegisteBarCmdPacket regPckPrc = new();
                    //regPckPrc.handleMessage(Convert.ToInt32(message.IpSequenceNumber), message.BarID, message.IpAddress, message.myCommandSequenceNumber);
                }


                else if (receivedMsg is HelloWebMesg)
                {
                    HelloWebMesg message = ((HelloWebMesg)receivedMsg);
                    result = message.handleMessage(message.BarID);
                }


                else if (receivedMsg is GetEventsWebMesg)
                {
                    GetEventsWebMesg message = ((GetEventsWebMesg)receivedMsg);
                    //result = message.handleMessage(myDevice.getSuspendedBarsToReleaseAfterReset(), myDevice.getSuspendedBarsToReleaseNoPollAfterReset(),
                    //        myDevice.getClearResetMessages(), myDevice.getBarTimeMessages(), myDevice.getBarsToGetEvent(), (GetEventsWebMesg)receivedMsg);
                }


                else if (receivedMsg is GetModelNameWebMesg)
                {
                    GetModelNameWebMesg message = (GetModelNameWebMesg)receivedMsg;
                    result = message.handleMessage(message.BarID, message.ModelName);
                    //ProcessGetModelNameReplyPacket prcPck = new();
                    //result = prcPck.handleMessage(message.BarID, message.ModelName);
                }


                else if (receivedMsg is GetPluginAddressesCmdWebMesg)
                {
                    GetPluginAddressesCmdWebMesg message = (GetPluginAddressesCmdWebMesg)receivedMsg;
                    result = message.handleMessage(message.GipAddresses, message.BarID, message.IpAddress.Address.ToString());
                    //ProcessPluginAddressReplyPacket prcPckt = new();
                    //result = prcPckt.handleMessage(message.GipAddresses, message.BarID, message.IpAddress.Address.ToString());
                }


                else if (receivedMsg is GetPluginStatusWebMesg)
                {
                    GetPluginStatusWebMesg message = (GetPluginStatusWebMesg)receivedMsg;
                    result = message.handleMessage((GetPluginStatusWebMesg)receivedMsg);
                    //ProcessPluginStatusReplyPacket prcPckt = new();
                    //result = prcPckt.handleMessage((GetPluginStatusWebMesg)receivedMsg);
                }


                else if (receivedMsg is GetFixedParamsWebMesg)
                {
                    GetFixedParamsWebMesg message = (GetFixedParamsWebMesg)receivedMsg;
                    result = message.handleMessage((GetFixedParamsWebMesg)receivedMsg);
                    //ProcessFixedParamReplyPacket prcPckt = new();
                    //result = prcPckt.handleMessage((GetFixedParamsWebMesg)receivedMsg);
                }

                else if (receivedMsg is SetVendTimeoutWebMesg)
                {
                    SetVendTimeoutWebMesg message = (SetVendTimeoutWebMesg)receivedMsg;
                    Constants.ConfigLogger.Debug("processReceivedMessage : VendTime Reply is received for " + message.BarId);
                    result = message.handleMessage();
                }

                else if (receivedMsg is SetLightLevelWebMesg)
                {
                    SetLightLevelWebMesg message = (SetLightLevelWebMesg)receivedMsg;
                    Constants.ConfigLogger.Debug("processReceivedMessage : LightLevel Reply is received for " + message.BarId);
                    result = message.handleMessage();
                }

                else if (receivedMsg is SaveSettableParamsWebMessage)
                {
                    SaveSettableParamsWebMessage message = (SaveSettableParamsWebMessage)receivedMsg;
                    Constants.ConfigLogger.Debug("processReceivedMessage : SaveSettableParams Reply is received for " + message.BarId);
                    result = message.handleMessage();
                }

                else if (receivedMsg is SetLockIntentionWebMesg)
                {
                    SetLockIntentionWebMesg message = (SetLockIntentionWebMesg)receivedMsg;
                    BarCommandInProcess_SS cmdSts = Device.barsToReflectCmdSts[message.BarId];
                    cmdSts.BCS_CmdStsVal.setStatus(StatusValue.SUCCESSFUL);
                    Device.barsToReflectCmdSts[message.BarId] = cmdSts;
                }

                else if (receivedMsg is VirtualRefillingWebMesg)
                {
                    VirtualRefillingWebMesg message = (VirtualRefillingWebMesg)receivedMsg;
                    result = message.handleMessage((VirtualRefillingWebMesg)receivedMsg);
                }


                if (result != null && !(result is BarNullResponseToWebMessageQuery))
                {
                    CommQueueManager.getMyBarCommQueue().webPut(result);
                }

                string logMsg = "Completed processReceivedMessage() ";
                if (result != null && !(result is BarNullResponseToWebMessageQuery))
                {
                    logMsg = logMsg + receivedMsg.ToString() + "; produces result " + result.ToString();
                }
                Constants.CmdLogger.Info(logMsg);
                //LOGGER.info(logMsg);
                logMsg = null;
                result = null;
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - ProcessReceivedMessage()", ex.GetType().FullName);
                Constants.CmdLogger.Error(ex.Message);
            }



            return true;
        }

        /// <summary>
        /// Accessor to get the running state </summary>
        /// <returns> true if the thread is running false if not  </returns>
        public virtual bool isRunning()
        {
            return running;
        }


    }

}
