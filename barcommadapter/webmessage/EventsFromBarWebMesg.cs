using FlexiBarStub4.barcommadapter.barevents;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.flexibar.common;
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.utility;
using Microsoft.VisualStudio.Services.Common;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using System.Drawing.Imaging;
using System.Net;
using System.Reflection;
using System.Reflection.Metadata;

namespace FlexiBarStub4.barcommadapter.webmessage
{
    /// <summary>
    /// RD - 20/07/2022 -
    /// </summary
    public class EventsFromBarWebMesg : TrackableBarWebMesg
    {

        
        // shared attributes 
        protected internal string myBarId { get; set; }

        // result attributes
        internal int myBarTime { get; set; }
        internal bool myIsDirectConnection { get; set; }
        internal bool myIsMisconfigured { get; set; }
        internal List<FlexiBarStub4.barcommadapter.barevents.BarEvent> myEvents { get; set; }

        protected internal EventsFromBarWebMesg()
        {
            
        }
        /// <summary>
        /// Convenience constructor that passes in all  parameters and constructs 
        /// a message in one line. 
        /// </summary>
        /// <param name="pBarId">
        ///            The identity of the bar we are querying for events. </param>
        /// <param name="pIsDirectConnection">
        ///			True if this is a direct connection , false otherwise. Almost certainly false
        ///			in the context of the web adapter. </param>
        /// <param name="pIsMisconfigured">
        ///			True if the bar is misconfigured, otherwise not. </param>
        /// <param name="pBarTime">
        ///			Integer indicating the time in milliseconds since the last reset at which this set of events
        ///			occurred. </param>
        /// <param name="pEvents">
        ///			A list of BarEvents objects returned from the bar.  </param>

        public EventsFromBarWebMesg(string pBarId, int pBarTime, bool pIsDirectConnection, bool pIsMisconfigured, List<FlexiBarStub4.barcommadapter.barevents.BarEvent> pEvents)
        {
            myBarId = pBarId;
            myBarTime = pBarTime;
            myIsDirectConnection = pIsDirectConnection;
            myIsMisconfigured = pIsMisconfigured;
            myEvents = pEvents;

        }

        public string getBarId()
        {
            return myBarId;
        }

        public void setBarId(string pBarId)
        {
            myBarId = pBarId;
        }


        public int getBarTime()
        {
            return myBarTime;
        }

        public void setBarTime(int pBarTime)
        {
            myBarTime = pBarTime;
        }

        public bool isDirectConnection()
        {
            return myIsDirectConnection;
        }

        public void setIsDirectConnection(bool pIsDirectConnection)
        {
            myIsDirectConnection = pIsDirectConnection;
        }

        public bool isMisconfigured()
        {
            return myIsMisconfigured;
        }

        public void setMisconfigured(bool pIsMisconfigured)
        {
            myIsMisconfigured = pIsMisconfigured;
        }

        public List<FlexiBarStub4.barcommadapter.barevents.BarEvent> getEvents()
        {
            return myEvents;
        }

        public void setEvents(List<FlexiBarStub4.barcommadapter.barevents.BarEvent> pEvents)
        {
            myEvents = pEvents;
        }
        public override string ToString()
        {
            string barString = "";
            string isDirectConnectionString = "";
            string isMisconfiguredString = "";
            string barTimeString = "";
            string eventString = "";

            if (!string.ReferenceEquals(myBarId, null))
            {
                barString = myBarId;
            }

            if (myIsDirectConnection != null)
            {
                isDirectConnectionString = myIsDirectConnection.ToString();
            }

            if (myIsMisconfigured != null)
            {
                isMisconfiguredString = myIsMisconfigured.ToString();
            }

            if (myBarTime != null)
            {
                barTimeString = myBarTime.ToString();
            }

            if (myEvents != null)
            {
                foreach (FlexiBarStub4.barcommadapter.barevents.BarEvent currentEvent in myEvents)
                {
                    eventString += " " + currentEvent.ToString() + " ";
                }
            }
            return "EventsFromBar:" + " barID=" + barString + " isDirectConnection = " + isDirectConnectionString + " isMisconfigured= " + isMisconfiguredString + " barTime= " + barTimeString + "events= " + eventString;
        }

        /// <summary>
        /// SMR - 12/14/2023 - [MS - 85] - update reset state to processing state if reset event is received
        /// </summary>
        /// <param name="pBarid"></param>
        /// <param name="pBarTime"></param>
        /// <param name="pIsDirectConfig"></param>
        /// <param name="pIsMisConfiged"></param>
        /// <param name="pEventLst"></param>
        /// <returns></returns>
        public BarWebMesg handleMessage(string pBarid, int pBarTime, bool pIsDirectConfig, bool pIsMisConfiged, List<BarEvent> pEventLst)
        {
            BarNullResponseToWebMessageQuery nullMsg = new();
            bool returnflag = false;
            //SMR - 03/04/2023 -- After refill - reset event and refill events are coming together in one packet
            //Next Packet comes with remaining location_report and refill end event
            //while processing the next packet -- check in Device.LstRefillEvents -- refill start event for same bar has been added before or not
            //if present - then organise the events Like (RefillStartEvent + LocationReportEvent + RefillEndEvent) - then process it
            //if (pEventLst.First() is FlexiBarStub4.barcommadapter.barevents.LocationReportEvent || pEventLst.First() is FlexiBarStub4.barcommadapter.barevents.RefillEndEvent)
            //{
            //    Device.FirstResetEventFlg = false;
            //    if (Device.LstRefillEvents.ContainsKey(pBarid))
            //    {
            //        //if (Device.LstRefillEvents[pBarid].First() is FlexiBarStub4.barcommadapter.barevents.RefillStartEvent)
            //        //    Device.LstRefillEvents[pBarid].AddRange(pEventLst);

            //        //avoid adding duplicate location_report event for the same bar - as bar sometimes sends the info more than once
            //        foreach(BarEvent be in pEventLst)
            //        {
            //            if(be is FlexiBarStub4.barcommadapter.barevents.LocationReportEvent)
            //            {
            //                if(Device.LstRefillEvents[pBarid].Count(c => c.Equals((FlexiBarStub4.barcommadapter.barevents.LocationReportEvent)be)) == 0)                           
            //                    Device.LstRefillEvents[pBarid].Add(be);
            //            }
            //            else if(be is FlexiBarStub4.barcommadapter.barevents.RefillEndEvent)
            //            {
            //                if (Device.LstRefillEvents[pBarid].Count(c => c.Equals((FlexiBarStub4.barcommadapter.barevents.RefillEndEvent)be)) == 0)
            //                    Device.LstRefillEvents[pBarid].Add(be);
            //            }
            //        }

            //        pEventLst = Device.LstRefillEvents[pBarid];
            //    }
            //    else
            //    {
            //        Device.LstRefillEvents[pBarid] = (pEventLst);
            //        returnflag =true;
            //    }

                
            //    Constants.CmdLogger.Debug(":Refill End Event Count for Bar ID " + pBarid + " is : " + Device.LstRefillEvents[pBarid].Count);

            //    ////Print all refill events collected for a bar
            //    string refillstring = "";
            //    //Device.LstRefillEvents[pBarid].ForEach(e =>
            //    //{
            //    //    refillstring = refillstring + "\n" + e.ToString();
            //    //});
            //    //Constants.CmdLogger.Debug(":All Refill Events Collected for Bar ID " + pBarid + " are : " + refillstring );

            //    if (returnflag)
            //        return nullMsg;
            //    else
            //    {
            //        //Sweep duplicate refill event from list
            //        if(pEventLst.Count > 0)
            //        {
            //            pEventLst = pEventLst.OrderBy(e => e.getEventId()).ToList();
            //            if (pEventLst.First() is FlexiBarStub4.barcommadapter.barevents.RefillStartEvent && pEventLst.Last() is FlexiBarStub4.barcommadapter.barevents.RefillEndEvent)
            //            {
            //                List<BarEvent> reflectionEventList = new();
            //                reflectionEventList = pEventLst;
            //                foreach (BarEvent reflectionEvent in pEventLst)
            //                {
            //                    if(pEventLst.Count( c => c.getEventId() == reflectionEvent.getEventId()) > 1)
            //                        reflectionEventList.Remove(reflectionEvent);
            //                }
            //                pEventLst = reflectionEventList;
            //                pEventLst = pEventLst.OrderBy(e => e.getEventId()).ToList();
            //                refillstring = "";
            //                pEventLst.ForEach(e =>
            //                {
            //                    refillstring = refillstring + "\n" + e.ToString();
            //                });
            //                Constants.CmdLogger.Debug(": Final Refill Events Collected for Bar ID " + pBarid + " are : " + refillstring);
            //            }
            //            else
            //            {
            //                pEventLst = pEventLst.OrderBy(e => e.getEventId()).ToList();
            //                return nullMsg;
            //            }
            //        }
            //    }
            //    Thread.Sleep(Constants.oneThousand);
            //}
            ////SMR - 11/22/2023 - if refill start is the first event but refill end is not as last event  - then skip the flow and wait for next packet with refill end event
            //else if (!(pEventLst.First() is FlexiBarStub4.barcommadapter.barevents.RefillStartEvent && pEventLst.Last() is FlexiBarStub4.barcommadapter.barevents.RefillEndEvent))
            //{
            //    if (Device.refilProcessIndicator.ContainsKey(pBarid))
            //    {
            //        if (Device.refilProcessIndicator[pBarid])
            //        {
            //            Constants.CmdLogger.Debug(": Bar is in refill mode " + pBarid.ToString() + " | and all refill events are not captured yet - so holding current refill events ");
            //            return nullMsg;
            //        }
            //    }
            //}
            LogicalBar.barCommsRecovered(pBarid);
            Bar aLogicalBar = null;
            aLogicalBar = LogicalBar.queryByBarId(pBarid);
            int eventTickTime = 0;
            long clockTimeInMilliseconds = 0;
            if (pBarTime != 0)
            {
                eventTickTime = pBarTime;
            }
            // MGR : MBAR-1912.  The new WiFi boards inadvertently flipped the default eventTimeTick value from -1 to 1.
            //                   Updating the value here (should only be from WiFi bars) to -1 so expected code executes.
            if (eventTickTime == 1)
            {
                eventTickTime = -1;
            }
            clockTimeInMilliseconds = Clock.currentTimeMillis();
            LogicalBar.setCurrentTime(eventTickTime, clockTimeInMilliseconds, aLogicalBar);
            List<BarEvent> eventList = pEventLst;
            bool firstResetEvent = false;
            if (eventList.Count > 0)
            {
                BarEvent firstEvent = eventList[0];
                if (firstEvent is ResetEvent)
                {
                    firstResetEvent = true;
                }

                Constants.CmdLogger.Debug("Reset detection: first event is a reset : " + firstResetEvent + " not waiting for reset event = " + (!LogicalBar.isWaitingForResetEvent(aLogicalBar)) + "not processing reset = " + (!LogicalBar.isProcessingReset(aLogicalBar)) + " total test = " + (firstResetEvent && (!LogicalBar.isWaitingForResetEvent(aLogicalBar)) && (!LogicalBar.isProcessingReset(aLogicalBar))));

                if (firstResetEvent && (!LogicalBar.isWaitingForResetEvent(aLogicalBar)) && (!LogicalBar.isProcessingReset(aLogicalBar)))
                {
                    //myResettingBarsNoResetEvent.put(aLogicalBar.getBarId(), aLogicalBar);
                    //if (aLogicalBar.isReleasedPoll())
                    //{
                    //    mySuspendedBarsToReleaseAfterReset.put(aLogicalBar.getBarId(), aLogicalBar);
                    //}

                    //if (aLogicalBar.isReleasedNoPoll())
                    //{
                    //    mySuspendedBarsToReleaseNoPollAfterReset.put(aLogicalBar.getBarId(), aLogicalBar);
                    //}
                    // set reset_processing state and other stuff.	
                    //aLogicalBar.Bar_resetState = ResetProcessingState.PROCESSING_RESET;
                    //LogicalBar.update(aLogicalBar, "[EventsFromBarWebMesg : handleMessage");
                    Thread.Sleep(Constants.oneThousand);
                    LogicalBar.startReset(aLogicalBar);

                    //Sending an acknowledgement event to bar before clear reset - 
                    LogicalBar.acknowledgeEvent(aLogicalBar, pEventLst.Last().myEventId);

                    Constants.CmdLogger.Debug(":" + pBarid.ToString());
                    // set up the system to send a clear reset flag. 
                    //Bar physicalBar = aLogicalBar.getPhysicalBar();
                    IPEndPoint ipAddress = null;
                    try
                    {
                        ipAddress = IPEndPoint.Parse(aLogicalBar.Bar_ipAddress);
                    }
                    catch (Exception e)
                    {
                        // TODO Auto-generated catch block
                        //e.printStackTrace();
                    }
                    ClearResetFlagWebMesg resetMesg = new ClearResetFlagWebMesg(pBarid, ipAddress);
                    CommandStatus status = new CommandStatus();
                    status.room = pBarid;
                    status.status = StatusValue.INITIAL;
                    resetMesg.CommandStatus = status;
                    CommQueueManager.getMyBarCommQueue().webPut(resetMesg);

                    LogicalBar.acknowledgeEvent(aLogicalBar , pEventLst.Last().myEventId);
                }
                else if (LogicalBar.isReleased(aLogicalBar))
                {
                    Constants.CmdLogger.Debug(": Bar is in released mode " + pBarid.ToString());
                    LogicalBar.handleEvents(pEventLst, aLogicalBar);
                }
                else
                {
                    Constants.CmdLogger.Debug(": Could not handle events from bar " + pBarid.ToString() + "; bar is not released. ");
                }
            }
            return nullMsg;
        }
    }
}
