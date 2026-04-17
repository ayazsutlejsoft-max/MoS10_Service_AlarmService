using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.DataOperations;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;

namespace FlexiBarStub4.ProcessPackets
{
    public class ProcessClearResetFlagReplyPacket
    {
        public BarNullResponseToWebMessageQuery handleMessage(ClearResetFlagWebMesg pMesg)
        {
            LogicalBar.barCommsRecovered(pMesg.BarId);
            //FlexibarCommServlet.initializeBar(pMesg.getBarId(), this.getCommandStatus());
            Bar myBar = LogicalBar.queryByBarId(pMesg.BarId);
            LogicalBar.finishReset(myBar);
            LogicalBar.getEventTimeCalculator().reset();
            //myLogicalBar.setLastProcessedEventId(0);
            LogicalBar.update(myBar);

            // Update room status and lock based on current occupancy
            Room myRoom = myBar.Bar_parentRoom;
            //if (myRoom.isOccupied())
            //{
            //    myRoom.processCheckIn("BASESTATION-RESET", myRoom);
            //}
            //else
            //{
            //    myRoom.processCheckOut("BASESTATION-RESET", myRoom);
            //}

            if ((myBar.Bar_stageState == Stage.RELEASED) || (myBar.Bar_stageState == Stage.RELEASED_NOPOLL))
            {
                //CommQueueManager.getInstance().getQueue(myBar).getDevice().getBarsToReleaseAfterTest().put(myBar.Bar_barId, myBar.Bar_barId);
            }
            BarNullResponseToWebMessageQuery nullMsg = new BarNullResponseToWebMessageQuery();
            return nullMsg;
        }
    }
}
