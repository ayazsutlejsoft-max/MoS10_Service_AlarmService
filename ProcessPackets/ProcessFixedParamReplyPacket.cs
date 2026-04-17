using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.barcommadapter.pluginparams;
using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.DataOperations;
using NTPS5.BsnsOps.Model.Events;
using System.Net;

namespace FlexiBarStub4.ProcessPackets
{
    public class ProcessFixedParamReplyPacket
    {
        public BarWebMesg handleMessage(GetFixedParamsWebMesg pMesg)
        {
            if (pMesg != null)
            {
                int gipNumber, gipAddress = 0;
                gipNumber = pMesg.GipNumber;
                gipAddress = pMesg.GipAddress;
                //LOGGER.debug("GetFixedParamsWebMesg branch 2");
                FixedParams pluginParams = null;
                pluginParams = pMesg.FixedParams;
                string additionalPMsg = "";
                DataStoreFixedParams dataFixedParams = null;
                DoorFixedParams doorFixedParams = null;
                IrShelfFixedParams irParams = null;
                bool isCompatible = true;

                if (pluginParams is DataStoreFixedParams)
                {
                    dataFixedParams = (DataStoreFixedParams)pluginParams;
                    additionalPMsg = " Datastore plugin Fixed Params detected: " + dataFixedParams.ToString();
                    //LOGGER.debug("Data store: " + additionalPMsg);
                }

                if (pluginParams is DoorFixedParams)
                {
                    doorFixedParams = (DoorFixedParams)pluginParams;
                    additionalPMsg = " Door plugin Fixed Params detected: " + doorFixedParams.ToString();
                    //LOGGER.debug("Door: " + additionalPMsg);
                }

                if (pluginParams is IrShelfFixedParams)
                {
                    irParams = (IrShelfFixedParams)pluginParams;
                    additionalPMsg = " IrShelf plugin Fixed Params detected: " + irParams.ToString();
                    //LOGGER.debug("IrShelf: " + additionalPMsg);
                }

                string barId = null;
                barId = pMesg.BarID;
                IPEndPoint ipAddress;
                ipAddress = pMesg.IpAddress;
                if (gipNumber != 0)
                {
                    pMesg.GipNumber = (gipNumber);
                }

                if (pMesg != null)
                {
                    pMesg.GipAddress = (gipAddress);
                }

                Bar currentBar = LogicalBar.queryByBarId(barId);
                BarModelLogicalPlugin logicalPlugin = null;
                if (currentBar != null && !String.IsNullOrEmpty(currentBar.Bar_barId))
                {
                    List<BarPhysicalPlugin> LstphysicalPlugin = BarPhysicalPluginPrcsMdl.GetBarPhyPluginInfoByBarId(currentBar.Bar_barId);
                    BarMdlLogcalPlugin lPluginMdlObj = new();
                    if (!String.IsNullOrEmpty(currentBar.BarModel_Name))
                    {
                        List<BarModelLogicalPlugin> lPlugin = lPluginMdlObj.GetIrShlfPluginInfo(currentBar.Bar_barId);
                        if (lPlugin.Count == 0)
                        {
                            return new BarNullResponseToWebMessageQuery();
                        }

                        List<BarModelLogicalPlugin> lst1 = lPlugin.Where(w => w.BarLogPlgn_GipN == gipNumber && w.BarLogPlgn_GipAddr == gipAddress).ToList();
                        BarModelLogicalPlugin irShlfObj = lst1[0];
                        logicalPlugin = irShlfObj;
                        BarPhysicalPlugin physicalPlugin = null;
                        //currentBar.initializePlugins();
                        foreach (BarPhysicalPlugin currentPlugin in LstphysicalPlugin)
                        {
                            //LOGGER.trace("examining plugin. plugin gipnumber = " + currentPlugin.getGipNumber() +                                      " number = " + gipNumber + " plugin address = " + currentPlugin.getGipAddress() +                                      " address = " + gipAddress);
                            if (currentPlugin.GipNumber.Equals(gipNumber.ToString()) &&
                                currentPlugin.GipAddress.Equals(gipAddress.ToString()))
                            {
                                physicalPlugin = currentPlugin;
                                //LOGGER.debug("found plugin");
                            }
                        }
                        if (physicalPlugin != null && physicalPlugin.BarPhy_ChildObj != null)
                        {
                            //BarPhyPluginDatastore
                            if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginDatastore> &&
                    dataFixedParams != null)
                            {
                                int maxEventSpace = dataFixedParams.MaxEventSpace;
                                //The values are part of fixed params but don't appear to be used by the data store -- equivalent
                                //values are already handled by the normal status. 

                                List<BarPhyPluginDatastore> dataPlugin = (List<BarPhyPluginDatastore>)physicalPlugin.BarPhy_ChildObj;
                                physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                                dataPlugin.First().BarPhyDs_MxEvntSpce = (maxEventSpace);
                                physicalPlugin.BarPhy_Name = ("Updated " + DateTime.Now);
                                //currentBar.update();
                                //isCompatible = dataPlugin.isCompatibleWith(logicalPlugin);
                                isCompatible = true;
                            }
                            //BarPhyPluginDoor
                            else if (physicalPlugin is List<BarPhyPluginDoor> &&
                    doorFixedParams != null)
                            {
                                List<BarPhyPluginDoor> doorPlugin = (List<BarPhyPluginDoor>)physicalPlugin.BarPhy_ChildObj;
                                doorPlugin.First().BarPhyDr_HasLck = doorFixedParams.hasLock() ? (byte)1 : (byte)2;
                                doorPlugin.First().BarPhyDr_HasLght = doorFixedParams.hasLights() ? (byte)1 : (byte)2;
                                doorPlugin.First().BarPhyDr_LockState = (byte)(doorFixedParams.LockType);
                                physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                                physicalPlugin.BarPhy_Name = ("Updated " + DateTime.Now);
                                // currentBar.update();
                                //isCompatible = doorPlugin.isCompatibleWith(logicalPlugin);
                                isCompatible = true;
                            }
                            //BarPhyPluginIrShelf
                            else if (physicalPlugin is List<BarPhyPluginIrShelf> &&
                    irParams != null)
                            {
                                int inactiveDefault = irParams.InactiveDflt;
                                int depth = irParams.Depth;
                                int width = irParams.Width;
                                List<BarPhyPluginIrShelf> irPlugin = (List<BarPhyPluginIrShelf>)physicalPlugin.BarPhy_ChildObj;
                                if(irPlugin.Count > 0)
                                {
                                    foreach(BarPhyPluginIrShelf ir in irPlugin)
                                    {
                                        ir.BarPhyIR_InactvDflt = (inactiveDefault);
                                        ir.BarPhyIR_Depth = (depth);
                                        ir.BarPhyIR_Width = (width);
                                        ir.BarPhyIR_ShlfSnsrLastUpdtd = DateTime.Now;
                                    }
                                }
                                physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                                //currentBar.update();

                                //isCompatible = irPlugin.isCompatibleWith(logicalPlugin);
                                //irPlugin.getParentBar().connectToLogicalBar();
                                //LogicalBar lBar = irPlugin.getParentBar().getLogicalBar();
                                //if (lBar != null)
                                //{
                                //    LOGGER.debug("sending resetShelfLocationsAfterRefill to " + irPlugin.toString());
                                //    lBar.resetShelfLocationsAfterRefill(irPlugin);
                                //    LOGGER.debug("Completed resetShelfLocationsAfterRefill");
                                //}
                                //else
                                //{
                                //    LOGGER.error("did not send resetShelfLocationsAfterRefill : lBar is null ");
                                //}
                                isCompatible = true;
                            }
                        }
                    }
                }

                //LOGGER.debug("Fixed params Compatibility check");
                //List<LogicalBar> logicalBarList = LogicalBar.queryByBarId(currentBar.getBarId());
                //LogicalBar logicalBar = null;
                //if (logicalBarList != null)
                //{
                //    if (logicalBarList.size() > 0)
                //    {
                //        logicalBar = logicalBarList.get(0);
                //        logicalBar.commsRecovered();

                //        if (physicalPlugin != null)
                //        {
                //            LOGGER.error("Physical plugin fixed params validation check for " + physicalPlugin.getClass().getName());
                //            if (!physicalPlugin.isValidPlugin())
                //            {
                //                LOGGER.error("Physical plugin " + physicalPlugin.getClass().getName() + " is not valid.");
                //                logicalBar.addProblem(Problem.LOGICAL_CONFIG_INCOMPLETE);
                //                logicalBar.update();
                //            }

                //        }
                //        if (!isCompatible)
                //        {
                //            LOGGER.debug("Fixed params Is not compatible");
                //            logicalBar.setMisconfigured();
                //            Alarm.reportBarMisconfigured(logicalBar.getBarId(), "Fixed params Is not compatible");
                //            logicalBar.update();
                //        }
                //        else
                //        {
                //            LOGGER.debug("Fixed params Is compatible");
                //            logicalBar.update();
                //        }
                //    }
                //}

                //String paramOutput = "";
                //LOGGER.debug("FixedParams Message = " + pMesg.toString());
                //if (pMesg.toString().length() > 254)
                //{
                //    paramOutput = pMesg.toString().substring(0, 250);
                //}
                //else
                //{
                //    paramOutput = pMesg.toString();
                //}
                ////		LOGGER.error ("GetPluginStatusWebMesg branch 4"); 			
                //commandStatus = device.updateAndCheckPluginStatus(barId, gipAddress, gipNumber, this.commandStatus);
                //if (!barsInProcessQueryPluginStatus.containsKey(barId))
                //{
                //    // if we see this, it's because the plugin message was sent and it took longer
                //    // than the timeout period to respond so the corresponding room was cleared from the 
                //    // status queue in order to keep from clogging up the system. We can't send any more
                //    // messages because the information is gone, so just return. 
                //    LOGGER.debug("INR-DEBUG: GetFixedParamsWebMesg branch return no bar queried; barId="
                //            + barId + " GIP = " + gipNumber + " and Address = " + gipAddress);
                //    BarNullResponseToWebMessageQuery nullMsg = new BarNullResponseToWebMessageQuery();
                //    return nullMsg;

                //} // if expired

                if (gipNumber == null || gipAddress == null)
                {
                    //LOGGER.debug("GetFixedParamsWebMesg branch return gipnumber or gip address is null");
                    return new BarNullResponseToWebMessageQuery();
                    // this should never happen, since the only way to get here is by setting these values
                    // in a session. But for the sake of completeness we will block it.  
                }
            }
            // now find the next plugin to send to, or quit if it is time to do so. 
            BarNullResponseToWebMessageQuery nullMsg = new BarNullResponseToWebMessageQuery();
            return nullMsg;
        }
    }
}
