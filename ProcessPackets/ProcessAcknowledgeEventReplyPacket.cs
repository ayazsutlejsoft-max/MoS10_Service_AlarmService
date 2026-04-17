using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.DataOperations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FlexiBarStub4.ProcessPackets
{
    public class ProcessAcknowledgeEventReplyPacket
    {
        public BarWebMesg handleMessage(LinkedList<AcknowledgeEventsWebMesg> acknowledgeMessages,
            AcknowledgeEventsWebMesg pMesg)
        {
            LogicalBar.barCommsRecovered(pMesg.BarId);
            AcknowledgeEventsWebMesg mesgToRemove = null;
            if(acknowledgeMessages.Count > 0)
            {
                foreach (AcknowledgeEventsWebMesg currentMesg in acknowledgeMessages)
                {
                    if (pMesg.BarId.Equals(currentMesg.BarId))
                    {
                        if (mesgToRemove == null)
                        {
                            mesgToRemove = currentMesg;
                        }
                        else
                        {
                            if (currentMesg.AckEventId < mesgToRemove.AckEventId)
                            {
                                mesgToRemove = currentMesg;
                            }
                        }
                    }
                }
            }            

            if (mesgToRemove != null)
            {
                acknowledgeMessages.Remove(mesgToRemove);
            }
            return new BarNullResponseToWebMessageQuery();
        }
    }
}
