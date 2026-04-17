using FlexiBarStub4.barcommadapter.barevents;
using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.flexibar.common;
using FlexiBarStub4.utility;
using NTPS5.BsnsOps.Model.Events;
using System.Net;

namespace FlexiBarStub4.ProcessPackets
{
    public class ProcessEventFromBarPacket
    {
        public void ProcessEventMsg(string pBarid, int pBarTime, bool pIsDirectConfig, bool pIsMisConfiged, List<BarEvent> pEventLst)
        {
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
            LogicalBar.setCurrentTime(eventTickTime, clockTimeInMilliseconds);
            List<BarEvent> eventList = pEventLst;
            bool firstResetEvent = false;
            if (eventList.Count > 0)
            {
                BarEvent firstEvent = eventList[0];
                if (firstEvent is ResetEvent)
                {
                    firstResetEvent = true;
                }
            }
            if (firstResetEvent && (!LogicalBar.isWaitingForResetEvent()) && (!LogicalBar.isProcessingReset()))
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
                LogicalBar.startReset();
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
                status.status = CommandStatus.StatusValue.INITIAL;
                //resetMesg.setCommandStatus(status);
                //resetMesg.setCommandStatus(this.getCommandStatus());
                //CommQueueManager.getInstance().getQueue(physicalBar).getDevice().getCommChannel().webPut(resetMesg);
            }
            else if (LogicalBar.isReleased())
            {
                FlexiBarStub4.Helper.Helper.WriteToFile(DateTime.Now.ToLocalTime() + ": Bar is in released mode " + pBarid.ToString(), Helper.Helper.TracePath);
                LogicalBar.handleEvents(pEventLst);
            }
            else
            {
                //LOGGER.debug("Could not handle events from bar " + aLogicalBar.getBarId() + "; bar is not released. ");
            }
        }
    }
}
