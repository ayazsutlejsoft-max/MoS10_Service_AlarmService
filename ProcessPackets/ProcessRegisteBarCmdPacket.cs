using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.DataOperations;
using NTPS5.BsnsOps.Model.Events;
using System.Net;

namespace FlexiBarStub4.ProcessPackets
{
    public class ProcessRegisteBarCmdPacket
    {
        public BarWebMesg handleMessage(int pIpSeqNum, string pBarId, IPEndPoint pIpAddress, int pMyCmdSeqNum)
        {
            long commandSequenceNumber = 0;
            if (pMyCmdSeqNum != 0)
            {
                commandSequenceNumber = pMyCmdSeqNum;
            }
            long ipSequenceNumber = 0;
            if (pIpSeqNum != 0)
            {
                ipSequenceNumber = pMyCmdSeqNum;
            }
            if (ipSequenceNumber != 0 && pBarId != null && pIpAddress != null && commandSequenceNumber != 0)
            {
                IPEndPoint ipAddress = null;
                try
                {
                    ipAddress = pIpAddress;
                }
                catch (Exception e)
                {
                    // TODO Auto-generated catch block
                    //e.printStackTrace();
                }

                RegisterBarWebMesg barMesg = new RegisterBarWebMesg(pBarId, ipAddress, pMyCmdSeqNum, pIpSeqNum);
                Bar barObj = LogicalBar.queryByBarId(pBarId);
                try
                {
                    if (barObj != null && barObj.Bar_barId != null)
                    {
                        Bar barToUpdate = barObj;
                        barToUpdate.Bar_ipAddress = pIpAddress.Address.ToString();
                        // barToUpdate.setdevice(device);
                        barToUpdate.Bar_lastResetTime = DateTime.Now;
                        LogicalBar.barCommsRecovered(pBarId);
                        barToUpdate.Bar_status = Enum.GetName(typeof(NTPS5.BsnsOps.Model.Events.BarStatus), 2);
                        LogicalBar.update(barObj);
                    }
                    else
                    {
                        Bar newBar = new Bar
                        {
                            Bar_barId = pBarId,
                            Bar_ipAddress = pIpAddress.Address.ToString(),
                            BarModel_Name = "",
                            Bar_lastResetTime = DateTime.Now,
                            Bar_status = Enum.GetName(typeof(NTPS5.BsnsOps.Model.Events.BarStatus), 9)
                        };
                        //newBar.setdevice(device);
                        LogicalBar.update(newBar);
                    }
                }
                catch (Exception lockAcquisitionException)
                {
                    //lockAcquisitionException.printStackTrace();
                }
                return barMesg;
            }
            else
            {

                BarNullResponseToWebMessageQuery nullMsg = new BarNullResponseToWebMessageQuery();

                return nullMsg;
            }
        }
    }
}
