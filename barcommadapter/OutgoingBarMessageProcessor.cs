using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.flexibar.barcommadapter.webmessage;
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.utility;
using S5NTP.ErrorPublisher;
using System.Collections.Concurrent;
using System.Data;
using System.Runtime.CompilerServices;

namespace FlexiBarStub4.barcommadapter
{

    /// RD - 26/07/2022 -   
    /// <summary>	
    /// </summary>
    public class OutgoingBarMessageProcessor : BaseThread //: Thread //Thread
    {

        protected internal BlockingCollection<BarWebMesg> myOutgoingMessageQueue; //Queue to hold messages from the bars

        internal BarCommQueue_SS myBarQueue; //Reference to the BarCommQueue

        private bool running; //Running flag

        /// <summary>
        /// Constructor </summary>
        /// <param name="myBarQueue"> Shared BarCommQueue </param>
        public OutgoingBarMessageProcessor()
        {
            myOutgoingMessageQueue = new BlockingCollection<BarWebMesg>();
            // run();
            // startProcess();
            running = false;
        }

        /**
     * Constructor
     * @param myBarQueue Shared BarCommQueue
     */
        public OutgoingBarMessageProcessor(BarCommQueue_SS myBarQueue, int index)
        {
            myOutgoingMessageQueue = new BlockingCollection<BarWebMesg>();
            this.myBarQueue = myBarQueue;
            running = false;
            index = index;
        }

        /// <summary>
        /// Constructor </summary>
        /// <param name="myBarQueue"> Shared BarCommQueue </param>
        public OutgoingBarMessageProcessor(BarCommQueue_SS myBarQueue)
        {
            myOutgoingMessageQueue = new BlockingCollection<BarWebMesg>();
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
                        processOutgoingMessages();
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
            myOutgoingMessageQueue.Add(msg);
            //}
            //processReceivedMessage();
        }

        private async void processOutgoingMessages()
        {
            int sent = 0;
            //thread will  block on this function
            //ORIGINAL LINE: final BarWebMesg msg = myOutgoingMessageQueue.take();
            BarWebMesg msg = myOutgoingMessageQueue.Take();

            if (msg == null)
            {
                return;
            }

            long startTime = DateTimeHelper.CurrentUnixTimeMillis();
            //lock (msg)
            //{
            try
            {
                if (msg is RegisterBarWebMesg)
                {
                    //the lower-level adapter is sending the response
                    //LOGGER.info("Web handling register bar message");
                }
                if (msg is EventsFromBarWebMesg)
                {
                    //LOGGER.info("Web Handling EventsFromBarMesg");
                }
                if (msg is BarNullResponseToWebMessageQuery)
                {
                    //LOGGER.trace("Web Handling BarNullResponseToWebMessageQuery");
                    return;
                }

                //if (WRITE_TO_DATABASE)
                //{
                //    //TODO add this to a write database queue and process with a separate thread
                //    try
                //    {
                //        if (!(msg is BarNullResponseToWebMessageQuery))
                //        {
                //            RawBarMessage recievedMessage = new RawBarMessage(msg.ToString());
                //            recievedMessage.MessageType = RawMessage.MessageType.INCOMING;
                //            recievedMessage.save();
                //        }
                //    }
                //    catch (Exception e)
                //    {
                //        Console.WriteLine(e.ToString());
                //        Console.Write(e.StackTrace);
                //        LOGGER.info("Receive Message exception ", e);
                //    }
                //}
                //LOGGER.debug("Outgoing message " + msg.ToString());

                if (msg is SaveSettableParamsWebMessage)
                {
                    SaveSettableParamsWebMessage saveSettabbleWebMesg = (SaveSettableParamsWebMessage)msg;
                    SendToPhysicalCmd physCmd = null;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(saveSettabbleWebMesg.BarId), PluginTypes.VIRTUAL_GIP_NUMBER, PluginTypes.CONFIG_ADDRESS, new SaveSettableParamsCmd());

                    IPCommCmd ipMsg = new IPCommCmd(saveSettabbleWebMesg.BarId, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(saveSettabbleWebMesg.BarId, ipMsg, saveSettabbleWebMesg.IpAddress, saveSettabbleWebMesg.CommandStatus, "Save Settable Params");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, saveSettabbleWebMesg.IpAddress).ConfigureAwait(false);
                }
                if (msg is SetVendTimeoutWebMesg)
                {
                    SetVendTimeoutWebMesg setVendTimeoutWebMesg = (SetVendTimeoutWebMesg)msg;
                    SendToPhysicalCmd physCmd = null;
                    int gipNumber = setVendTimeoutWebMesg.GipNumber;
                    int gipAddress = setVendTimeoutWebMesg.GipAddress;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(setVendTimeoutWebMesg.BarId), gipNumber, gipAddress, new SetVendTimeCmd(setVendTimeoutWebMesg.VendTime));

                    IPCommCmd ipMsg = new IPCommCmd(setVendTimeoutWebMesg.BarId, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(setVendTimeoutWebMesg.BarId, ipMsg, setVendTimeoutWebMesg.IpAddress, setVendTimeoutWebMesg.CommandStatus, "Set Vend Time Out");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, setVendTimeoutWebMesg.IpAddress).ConfigureAwait(false);
                }
                if (msg is SetLightLevelWebMesg)
                {
                    SetLightLevelWebMesg setLightsWebMesg = (SetLightLevelWebMesg)msg;
                    SendToPhysicalCmd physCmd = null;
                    int gipNumber = setLightsWebMesg.GipNumber;
                    int gipAddress = setLightsWebMesg.GipAddress;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(setLightsWebMesg.BarId), gipNumber, gipAddress, new SetLightLevelsCmd(setLightsWebMesg.InteriorChange, setLightsWebMesg.InteriorLightLevel, setLightsWebMesg.ExteriorChange, setLightsWebMesg.ExteriorLightLevel));

                    IPCommCmd ipMsg = new IPCommCmd(setLightsWebMesg.BarId, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(setLightsWebMesg.BarId, ipMsg, setLightsWebMesg.IpAddress, setLightsWebMesg.CommandStatus, "Set Light Level");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, setLightsWebMesg.IpAddress).ConfigureAwait(false);
                }
                if (msg is SetIrShelfSensitivityWebMesg)
                {
                    SetIrShelfSensitivityWebMesg setIrShelfMessage = (SetIrShelfSensitivityWebMesg)msg;
                    SendToPhysicalCmd physCmd = null;
                    int gipNumber = setIrShelfMessage.GipNumber;
                    int gipAddress = setIrShelfMessage.GipAddress;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(setIrShelfMessage.BarId), gipNumber, gipAddress, new SetParamsCmd(((SetIrShelfSensitivityWebMesg)msg).getNewParams().returnLegacySettableParams())); //The settable params required here is from minibar_common therefore conversion between Mos10 @ SettableParams is needed

                    IPCommCmd ipMsg = new IPCommCmd(setIrShelfMessage.BarId, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(setIrShelfMessage.BarId, ipMsg, setIrShelfMessage.IpAddress, setIrShelfMessage.CommandStatus, "Set IRShelf Sensitivity Params");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, setIrShelfMessage.IpAddress).ConfigureAwait(false);
                }
                if (msg is AcknowledgeEventsWebMesg)
                {
                    AcknowledgeEventsWebMesg ackEventWebMesg = (AcknowledgeEventsWebMesg)msg;
                    SendToPhysicalCmd physCmd = null;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(ackEventWebMesg.BarId), PluginTypes.VIRTUAL_GIP_NUMBER, PluginTypes.DATASTORE_ADDRESS, new AcknowledgeEventsCmd(ackEventWebMesg.AckEventId));

                    IPCommCmd ipMsg = new IPCommCmd(ackEventWebMesg.BarId, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(ackEventWebMesg.BarId, ipMsg, ackEventWebMesg.IpAddress, ackEventWebMesg.CommandStatus, "Acknowledgement Events");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, ackEventWebMesg.IpAddress).ConfigureAwait(false);
                }
                if (msg is ClearResetFlagWebMesg)
                {
                    try
                    {
                        ClearResetFlagWebMesg clearFlagMesg = (ClearResetFlagWebMesg)msg;
                        //removeAllOutstandingBarCommandsForBar(clearFlagMesg.BarId, clearFlagMesg.CommandStatus);
                        SendToPhysicalCmd physCmd = null;
                        physCmd = new SendToPhysicalCmd(Convert.ToInt32(clearFlagMesg.BarId), PluginTypes.VIRTUAL_GIP_NUMBER, PluginTypes.DATASTORE_ADDRESS, new ClearResetFlagCmd());

                        IPCommCmd ipMsg = new IPCommCmd(clearFlagMesg.BarId, physCmd);
                        BarCommQueue_SS.addOutstandingBarCommand(clearFlagMesg.BarId, ipMsg, clearFlagMesg.IpAddress, clearFlagMesg.CommandStatus, "clear Reset Flag");
                        CommQueueManager.getMyUpdLink().Send_New(ipMsg, clearFlagMesg.IpAddress).ConfigureAwait(false);
                    }
                    catch (Exception e)
                    {
                        // LOGGER.error("Exception while handling clear reset ", e);
                    }

                }

                if (msg is ColdResetWebMesg)
                {
                    // LOGGER.info("Web handling cold reset from servlet.");
                    ColdResetWebMesg coldMesg = (ColdResetWebMesg)msg;
                    SendToPhysicalCmd physCmd = null;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(coldMesg.BarId), PluginTypes.VIRTUAL_GIP_NUMBER, PluginTypes.GLOBAL_ADDRESS, new ColdResetCmd());
                    IPCommCmd ipMsg = new IPCommCmd(coldMesg.BarId, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(coldMesg.BarId, ipMsg, coldMesg.IpAddress, coldMesg.CommandStatus, "Cold Reset");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, coldMesg.IpAddress).ConfigureAwait(false);
                }

                if (msg is GetBarTimeWebMesg)
                {
                    GetBarTimeWebMesg timeMesg = (GetBarTimeWebMesg)msg;
                    SendToPhysicalCmd physCmd = null;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(timeMesg.BarId), PluginTypes.VIRTUAL_GIP_NUMBER, PluginTypes.DATASTORE_ADDRESS, new GetBarTimeCmd());
                    IPCommCmd ipMsg = new IPCommCmd(timeMesg.BarId, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(timeMesg.BarId, ipMsg, timeMesg.IpAddress, timeMesg.CommandStatus, "Get Bar Time");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, timeMesg.IpAddress).ConfigureAwait(false);
                }

                if (msg is HelloWebMesg)
                {
                    HelloWebMesg helloWebMesg = (HelloWebMesg)msg;
                    IPCommCmd ipMsg = new IPCommCmd(helloWebMesg.BarID, new HelloCmd());
                    if (ipMsg != null && helloWebMesg.IpAddress != null)
                    {
                        BarCommQueue_SS.addOutstandingBarCommand(helloWebMesg.BarID, ipMsg, helloWebMesg.IpAddress, helloWebMesg.CommandStatus, "Get Bar Time");
                        CommQueueManager.getMyUpdLink().Send_New(ipMsg, helloWebMesg.IpAddress).ConfigureAwait(false);
                    }
                }
                //if (msg is GetEventsWebMesg)
                //{
                //    GetEventsWebMesg eventMsg = (GetEventsWebMesg)msg;
                //    string barIdString = eventMsg.BarId;
                //    DateTime currentGetEventExpirationDate = myOutstandingGetEventsTable.get(barIdString);
                //    if (currentGetEventExpirationDate != null)
                //    {
                //        DateTime currentTime = DateTime.Now;
                //        if (currentTime > currentGetEventExpirationDate)
                //        {
                //            removeOutstandingGetEvents(barIdString);
                //        }
                //    }
                //    else
                //    {
                //        addOutstandingGetEvents(barIdString);
                //    }
                //    if (eventMsg.IpAddress.Equals(mySerialIpAddress))
                //    {
                //        int? barIdInt = null;
                //        barIdInt = Convert.ToInt32(barIdString);
                //        GetEventsCmd getEvents = new GetEventsCmd(barIdInt.Value, eventMsg.FirstEventId.intValue(), eventMsg.AckEventId.intValue());
                //        SendToBarCmd barMsg = new SendToBarCmd(myConfig.BarChannel, myConfig.CmdFreq, myConfig.ReplyFreq, getEvents);
                //        BarCommQueue_SS.addOutstandingBarCommand(eventMsg.BarId, barMsg, eventMsg.IpAddress, eventMsg.CommandStatus);
                //        mySerialBarLink.sendMessage(barMsg);
                //    }
                //    else
                //    {
                //        GetEventsCmd getEvents = new GetEventsCmd(eventMsg.FirstEventId.intValue(), eventMsg.AckEventId.intValue());
                //        IPCommCmd ipMsg = new IPCommCmd(eventMsg.BarId, getEvents);
                //        BarCommQueue_SS.addOutstandingBarCommand(eventMsg.BarId, ipMsg, eventMsg.IpAddress, eventMsg.CommandStatus);
                //        CommQueueManager.getMyUpdLink().send(ipMsg, eventMsg.IpAddress);
                //    }
                //}
                if (msg is GetModelNameWebMesg)
                {

                    GetModelNameWebMesg modelWebMesg = (GetModelNameWebMesg)msg;
                    SendToPhysicalCmd physCmd = null;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(modelWebMesg.BarID), PluginTypes.VIRTUAL_GIP_NUMBER, PluginTypes.CONFIG_ADDRESS, new GetModelNameCmd());

                    IPCommCmd ipMsg = new IPCommCmd(modelWebMesg.BarID, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(modelWebMesg.BarID, ipMsg, modelWebMesg.IpAddress, modelWebMesg.CommandStatus, "Get Model Name");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, modelWebMesg.IpAddress).ConfigureAwait(false);

                }
                if (msg is GetPluginAddressesCmdWebMesg)
                {
                    GetPluginAddressesCmdWebMesg addressMesg = (GetPluginAddressesCmdWebMesg)msg;
                    SendToPhysicalCmd physCmd = null;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(addressMesg.BarID), PluginTypes.VIRTUAL_GIP_NUMBER, PluginTypes.CONFIG_ADDRESS, new GetPluginAddressesCmd());
                    IPCommCmd ipMsg = new IPCommCmd(addressMesg.BarID, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(addressMesg.BarID, ipMsg, addressMesg.IpAddress, addressMesg.CommandStatus, "Get Plugin Address");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, addressMesg.IpAddress).ConfigureAwait(false);    
                }

                if (msg is GetPluginStatusWebMesg)
                {
                    GetPluginStatusWebMesg statusMsg = (GetPluginStatusWebMesg)msg;
                    int gipNumber = statusMsg.GipNumber;
                    int gipAddress = statusMsg.GipAddress;
                    SendToPhysicalCmd physCmd = null;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(statusMsg.BarID), gipNumber, gipAddress, new GetStatusCmd());
                    //LOGGER.debug("INR-DEBUG: processOutgoingMessage for barId=" + statusMsg.BarID + " Gip Number " + gipNumber + " Gip Address " + gipAddress);
                    IPCommCmd ipMsg = new IPCommCmd(statusMsg.BarID, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(statusMsg.BarID, ipMsg, statusMsg.IpAddress, statusMsg.CommandStatus, "Get Plugin Status(GipN:" + gipNumber + ",GipA:" + gipAddress + ")");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, statusMsg.IpAddress).ConfigureAwait(false);
                    ipMsg = null;
                    statusMsg = null;
                }
                if (msg is GetFixedParamsWebMesg)
                {
                    GetFixedParamsWebMesg statusMsg = (GetFixedParamsWebMesg)msg;
                    int gipNumber = statusMsg.GipNumber;
                    int gipAddress = statusMsg.GipAddress;
                    SendToPhysicalCmd physCmd = null;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(statusMsg.BarID), gipNumber, gipAddress, new GetFixedParamsCmd());

                    IPCommCmd ipMsg = new IPCommCmd(statusMsg.BarID, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(statusMsg.BarID, ipMsg, statusMsg.IpAddress, statusMsg.CommandStatus, "Get Fixed Param(GipN:" + gipNumber + ",GipA:" + gipAddress + ")");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, statusMsg.IpAddress).ConfigureAwait(false);

                }

                if (msg is SetLockIntentionWebMesg)
                {
                    SetLockIntentionWebMesg setLockWebMesg = (SetLockIntentionWebMesg)msg;
                    int lockIntention = 0;
                    int barAddress = 0;
                    try
                    {
                        lockIntention = setLockWebMesg.IntendedState;
                        barAddress = Convert.ToInt32(setLockWebMesg.BarId);
                    }
                    catch (System.NullReferenceException)
                    {
                    }
                    SetLockIntentionCmd lockCmd = new SetLockIntentionCmd(lockIntention);
                    SendBroadcastCmd sendCmd = new SendBroadcastCmd(barAddress, lockCmd);

                    IPCommCmd ipMsg = new IPCommCmd(setLockWebMesg.BarId, sendCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(setLockWebMesg.BarId, ipMsg, setLockWebMesg.InetAddress, setLockWebMesg.CommandStatus, "Set Lock Intention");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, setLockWebMesg.InetAddress).ConfigureAwait(false);
                }

                if (msg is VirtualRefillingWebMesg)
                {
                    VirtualRefillingWebMesg vrWebMesg = (VirtualRefillingWebMesg)msg;
                    SendToPhysicalCmd physCmd = null;
                    physCmd = new SendToPhysicalCmd(Convert.ToInt32(vrWebMesg.BarId), PluginTypes.VIRTUAL_GIP_NUMBER, PluginTypes.REFILL_ADDRESS, new VirtualRefillingCmd(vrWebMesg.Refilling, vrWebMesg.Timeout));

                    IPCommCmd ipMsg = new IPCommCmd(vrWebMesg.BarId, physCmd);
                    BarCommQueue_SS.addOutstandingBarCommand(vrWebMesg.BarId, ipMsg, vrWebMesg.IpAddress, vrWebMesg.CommandStatus, "Virtual Refilling");
                    CommQueueManager.getMyUpdLink().Send_New(ipMsg, vrWebMesg.IpAddress).ConfigureAwait(false);

                }
            }
            catch (Exception ex)
            {
                S5NTPErrorPublisher ErrorPublish = new(Helper.getConfig());
                DataSet dstDB = new();
                dstDB = ErrorPublish.ErrorPublish(ex, "Internal Server Error - processOutgoingMessages()", ex.GetType().FullName);
                Constants.CmdLogger.Error("[processOutgoingMessages ]" + ex.Message);
            }
            //}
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
