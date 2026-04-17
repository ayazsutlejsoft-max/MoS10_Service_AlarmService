using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.flexibar.mesgs;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using System.Net;

namespace FlexiBarStub4.ProcessPackets
{
    public class ProcessGetModelNameReplyPacket
    {
        public BarWebMesg handleMessage(string barId, string barModelName)
        {
            string oldModelName = "NOT DETECTED";

            Bar currentBar = LogicalBar.queryByBarId(barId);
            if (currentBar != null && String.IsNullOrEmpty(currentBar.Bar_barId))
            {
                currentBar.Bar_barReportedModel = (barModelName);
                currentBar.Bar_barReportedModelReadLock = (BarModelReadLockState.READ);
                if (currentBar.BarModel_Name.Equals("") || currentBar.BarModel_Name == null)
                {
                    currentBar.BarModel_Name = (barModelName); // case when the bar is first added / initialized
                }
                else if (!currentBar.BarModel_Name.Equals(barModelName))
                {//means that the model files has changed because of a possible model file change initiated by the user

                    currentBar.Bar_problems.Add(Problem.MISCONFIGURED.ToString());
                    LogicalBar.update(currentBar);
                    //Alarm.reportBarMisconfigured(barId, " - Expecting " + currentBar.getModel() + " model file, found " + barModelName + " instead.");
                }
                else
                {
                    currentBar.BarModel_Name = (barModelName);
                }
                LogicalBar.update(currentBar);
            }

            //if (barsToInitialize.Contains(barId))
            //{

            Bar barToQuery = null;

            barToQuery = (Bar)LogicalBar.queryByBarId(barId);

            if (barToQuery != null)
            {
                IPEndPoint ipAddress = null;
                try
                {
                    ipAddress = new IPEndPoint(IPAddress.Parse(barToQuery.Bar_ipAddress), 0);
                }
                catch (Exception e)
                {
                    // TODO Auto-generated catch block
                    // e.printStackTrace();
                }
                Console.WriteLine("GetPluginAddress");
                SmallCmd<SmallReply> physCmd = new SendToPhysicalCmd(Convert.ToInt32(barId), PluginTypes.VIRTUAL_GIP_NUMBER, PluginTypes.CONFIG_ADDRESS, new GetPluginAddressesCmd());
                IPCommCmd ipMsg = new IPCommCmd(barId, physCmd);
                string strHex = Helper.Helper.GetStringHexFormatFrmIPCmdObj(ipMsg);
                BarCommandInProcess_SS cmdstb = new BarCommandInProcess_SS
                {
                    BCS_Requstor = "BS",
                    BCS_CmdType = "Get Plugin Address",
                    BCS_SeqN = ipMsg.getSeqN(),
                    BCS_CmdObj = FlexiBarStub4.Helper.Helper.getCommandObject(ipMsg, strHex),
                    BCS_CmdStr = strHex,
                    BCS_CrntStmp = DateTime.Now,
                    BCS_BarID = Convert.ToInt32(barId),
                    BCS_CmdSts = (byte)2, //WIP
                    BCS_Session = "",
                    BCS_IPAddrs = ipAddress.Address.ToString(),
                    BCS_RoomId = "0",
                    BCS_OrgCmdObj = ipMsg,
                    BCS_commandRetry = 1
                };
                Mesg.setQueue(cmdstb);
                Thread.Sleep(1000);
                //barsToInitialize.Remove(barId);
            }
            //}

            BarNullResponseToWebMessageQuery nullMsg = new BarNullResponseToWebMessageQuery();

            return nullMsg;
        }
    }
}
