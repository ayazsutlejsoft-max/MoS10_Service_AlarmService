using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.flexibar.mesgs;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using System.Net;

namespace FlexiBarStub4.ProcessPackets
{
    public class ProcessPluginAddressReplyPacket
    {
        public BarWebMesg handleMessage(List<int> gipAddresses, string barId, string stringIpAddress)
        {

            //ourLogger.debug("INR-DEBUG: GetPluginAddressCmdMesg handle message barId=" + barId);
            try
            {

                GetPluginAddressesCmdWebMesg aMesg = null;
                IPEndPoint ipAddress = null;
                try
                {
                    ipAddress = new IPEndPoint(IPAddress.Parse(stringIpAddress), 0);
                }
                catch (Exception e)
                {
                    // TODO Auto-generated catch block
                    //e.printStackTrace();
                }
                aMesg = new GetPluginAddressesCmdWebMesg(barId, ipAddress, gipAddresses);

                List<List<PluginStatus>> gipStatuses = new List<List<PluginStatus>>();
                string barToQuery = null;
                IPEndPoint barIpAddress = null;
                Bar barObject = null;


                //if ((!barsToQueryPluginStatus.contains(barId))
                //    && (!barsInProcessQueryPluginStatus.keySet().contains(barId)))
                //{
                //    barsToQueryPluginStatus.add(barId);
                //    for (int index = 0; index < gipAddresses.size(); index++)
                //    {
                //        ArrayList<PluginStatus> statusList = new ArrayList<PluginStatus>();
                //        for (int statusIndex = 0; statusIndex < gipAddresses.get(index); statusIndex++)
                //        {

                //            statusList.add(new PluginStatus(statusIndex, false));
                //        }
                //        gipStatuses.add(statusList);
                //    }
                //    barsToQueryPluginMap.put(barId, gipStatuses);
                //    barsToQueryPluginIpAddress.put(barId, ipAddress);
                //    barToQuery = barsToQueryPluginStatus.pop();
                //    barObject = (Bar)Bar.queryByBarId(barToQuery).get(0);

                //    barIpAddress = barsToQueryPluginIpAddress.get(barToQuery);
                //    barsToQueryPluginIpAddress.remove(barToQuery);
                //    barsInProcessQueryPluginStatus.put(barToQuery, new Date());
                //}
                //else
                //{
                for (int index = 0; index < gipAddresses.Count; index++)
                {
                    List<PluginStatus> statusList = new List<PluginStatus>();
                    for (int statusIndex = 0; statusIndex < gipAddresses[index]; statusIndex++)
                    {

                        statusList.Add(new PluginStatus(statusIndex, false));
                    }
                    gipStatuses.Add(statusList);
                }

                barToQuery = barId;
                barObject = LogicalBar.queryByBarId(barToQuery);
                if (barObject != null && !String.IsNullOrEmpty(barObject.Bar_barId))
                {
                    barIpAddress = new IPEndPoint(IPAddress.Parse(barObject.Bar_ipAddress), 0);
                }
                // }

                ////////////////////////////////
                //this code now generates all of the plugin status messages at once instead of going through them serially.
                int totalGips = gipStatuses.Count;
                int addressesOnThisGip = 0;

                for (int gipNumber = 1; gipNumber <= totalGips; gipNumber++)
                {

                    addressesOnThisGip = gipStatuses[gipNumber - 1].Count;

                    int gipAddress = 0;

                    for (int currentgipAddress = 1; currentgipAddress <= addressesOnThisGip; currentgipAddress++)
                    {
                        GetPluginStatusWebMesg newStatusMesg = null;
                        newStatusMesg = new GetPluginStatusWebMesg(barToQuery, barIpAddress,
                                gipNumber,
                                currentgipAddress,
                                        null);
                        Console.WriteLine("GetStatus");
                        SmallCmd<SmallReply> smCmd = new SendToPhysicalCmd(Convert.ToInt32(barToQuery), gipNumber, currentgipAddress, new GetStatusCmd());
                        IPCommCmd ipCmd = new IPCommCmd(Convert.ToInt32(barToQuery).ToString(), smCmd);
                        FlexiBarStub4.Helper.Helper.getCommandObject(ipCmd.encode(), "GetStatus", barToQuery, barIpAddress, 1);
                        string strHex = Helper.Helper.GetStringHexFormatFrmIPCmdObj(ipCmd);
                        BarCommandInProcess_SS cmdstb = new BarCommandInProcess_SS
                        {
                            BCS_Requstor = "BS",
                            BCS_CmdType = "GetStatus",
                            BCS_SeqN = ipCmd.getSeqN(),
                            BCS_CmdObj = FlexiBarStub4.Helper.Helper.getCommandObject(ipCmd, strHex),
                            BCS_CmdStr = strHex,
                            BCS_CrntStmp = DateTime.Now,
                            BCS_BarID = Convert.ToInt32(barId),
                            BCS_CmdSts = (byte)2, //WIP
                            BCS_Session = "",
                            BCS_IPAddrs = ipAddress.Address.ToString(),
                            BCS_RoomId = "0",
                            BCS_OrgCmdObj = ipCmd,
                            BCS_commandRetry = 1
                        };
                        Mesg.setQueue(cmdstb);
                        Thread.Sleep(1000);
                        //newStatusMesg.setCommandStatus(this.getCommandStatus());
                        //CommQueueManager.getInstance().getQueue(barObject).getDevice().getCommChannel().webPut(newStatusMesg);
                        //ourLogger.debug("INR-DEBUG: Adding GetPluginStatusMsg to outbound queue for barId="                                + barToQuery + " GIP = " + gipNumber + " and Address = " + currentgipAddress);

                        //  Need to slow down the rate at which status message are sent to the bar (esp for multiThreded solution) on per bar basis
                        Thread.Sleep(Hotel.getHotel().getGetPluginAddressesSleep());
                    } // for
                }

            }
            catch (Exception ie)
            {
                //ourLogger.error("InterruptedException while processing GetPluginAddressesCmdWebMesg " + ie);
            }


            LogicalBar.barCommsRecovered(barId);

            BarNullResponseToWebMessageQuery nullMsg = new BarNullResponseToWebMessageQuery();

            return nullMsg;
        }
    }
}
