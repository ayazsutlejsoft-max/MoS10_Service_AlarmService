using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.barcommadapter.pluginstatus;
using FlexiBarStub4.barcommadapter.webmessage;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.flexibar.mesgs;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using System.Net;

namespace FlexiBarStub4.ProcessPackets
{
    public class ProcessPluginStatusReplyPacket
    {
        public BarWebMesg handleMessage(GetPluginStatusWebMesg statusMesg)
        {
            if (statusMesg == null)
            {
                //LOGGER.debug("statusMesg is null");
            }
            else
            {
                //LOGGER.debug("printing statusMesg");
                //LOGGER.debug("statusMesg = " + statusMesg.ToString());
            }
            List<BarWebMesg> results = new List<BarWebMesg>();
            //LOGGER.debug("GetPluginStatusWebMesg branch 2");
            Status pluginStatus = null;
            pluginStatus = statusMesg.PluginStatus; ;
            string additionalStatusMsg = "";
            BluetoothCommStatus blueStatus = null;
            CoaxCommStatus coaxStatus = null;
            ConfigStatus configStatus = null;
            DataStoreStatus dataStatus = null;
            DirectCommStatus directStatus = null;
            DoorStatus doorStatus = null;
            GlobalStatus globalStatus = null;
            IrShelfStatus irStatus = null;
            PLCommStatus plStatus = null;
            PowerStatus powerStatus = null;
            RefillStatus refillStatus = null;
            SafeStatus safeStatus = null;
            barcommadapter.pluginstatus.TwistedPairCommStatus tpStatus = null;
            WiPortCommStatus wiStatus = null;
            XPortCommStatus xStatus = null;

            if (pluginStatus is barcommadapter.pluginstatus.TwistedPairCommStatus)
            {
                tpStatus = (barcommadapter.pluginstatus.TwistedPairCommStatus)pluginStatus;
                additionalStatusMsg = " Twisted Pair plugin detected: " + tpStatus.ToString();
                //LOGGER.debug("Twisted Pair Comm: " + additionalStatusMsg);

            }
            if (pluginStatus is BluetoothCommStatus)
            {
                blueStatus = (BluetoothCommStatus)pluginStatus;
                additionalStatusMsg = " Bluetooth plugin detected: " + blueStatus.ToString();
                // LOGGER.debug("Bluetooth Comm: " + additionalStatusMsg);
            }
            if (pluginStatus is CoaxCommStatus)
            {
                coaxStatus = (CoaxCommStatus)pluginStatus;
                additionalStatusMsg = " Coax Comm plugin detected: " + coaxStatus.ToString();
                //LOGGER.debug("Coax Comm: " + additionalStatusMsg);
            }

            if (pluginStatus is DirectCommStatus)
            {
                directStatus = (DirectCommStatus)pluginStatus;
                additionalStatusMsg = " Direct plugin detected: " + directStatus.ToString();
                // LOGGER.debug("Direct Comm: " + additionalStatusMsg);
            }
            if (pluginStatus is DataStoreStatus)
            {
                dataStatus = (DataStoreStatus)pluginStatus;
                additionalStatusMsg = " Datastore plugin detected: " + dataStatus.ToString();
                //LOGGER.debug("Data store: " + additionalStatusMsg);
            }
            if (pluginStatus is DoorStatus)
            {
                doorStatus = (DoorStatus)pluginStatus;
                additionalStatusMsg = " Door plugin detected: " + doorStatus.ToString();
                //LOGGER.debug("Door store: " + additionalStatusMsg);
            }
            if (pluginStatus is ConfigStatus)
            {
                configStatus = (ConfigStatus)pluginStatus;
                additionalStatusMsg = " Config plugin detected: " + configStatus.ToString();
                //LOGGER.debug("Config: " + additionalStatusMsg);
            }
            if (pluginStatus is GlobalStatus)
            {
                globalStatus = (GlobalStatus)pluginStatus;
                additionalStatusMsg = " Global plugin detected: " + globalStatus.ToString();
                //LOGGER.debug("Global: " + additionalStatusMsg);
            }

            if (pluginStatus is IrShelfStatus)
            {
                irStatus = (IrShelfStatus)pluginStatus;
                additionalStatusMsg = " IrShelf plugin detected: " + irStatus.ToString();
                //LOGGER.debug("IrShelf Comm: " + additionalStatusMsg);
            }

            if (pluginStatus is PLCommStatus)
            {
                plStatus = (PLCommStatus)pluginStatus;
                additionalStatusMsg = " PLCommStatus plugin detected: " + plStatus.ToString();
                //LOGGER.debug("PLCommStatus Comm: " + additionalStatusMsg);
            }

            if (pluginStatus is PowerStatus)
            {
                powerStatus = (PowerStatus)pluginStatus;
                additionalStatusMsg = " Power plugin detected: " + powerStatus.ToString();
                //LOGGER.debug("Power: " + additionalStatusMsg);
            }

            if (pluginStatus is RefillStatus)
            {
                refillStatus = (RefillStatus)pluginStatus;
                additionalStatusMsg = " Refill plugin detected: " + refillStatus.ToString();
                //LOGGER.debug("Refill: " + additionalStatusMsg);
            }

            if (pluginStatus is SafeStatus)
            {
                safeStatus = (SafeStatus)pluginStatus;
                additionalStatusMsg = " Safe plugin detected: " + safeStatus.ToString();
                //LOGGER.debug("Safe: " + additionalStatusMsg);
            }

            if (pluginStatus is WiPortCommStatus)
            {
                wiStatus = (WiPortCommStatus)pluginStatus;
                additionalStatusMsg = " Wifi plugin detected: " + wiStatus.ToString();
                //LOGGER.debug("Wifi: " + additionalStatusMsg);

            }

            if (pluginStatus is XPortCommStatus)
            {
                xStatus = (XPortCommStatus)pluginStatus;
                additionalStatusMsg = " Xport plugin detected: " + xStatus.ToString();
                //LOGGER.debug("Xport: " + additionalStatusMsg);

            }

            int gipNumber, gipAddress = 0;
            gipNumber = statusMesg.GipNumber;
            gipAddress = statusMesg.GipAddress;
            string barId = string.Empty;
            barId = statusMesg.BarID;
            IPEndPoint ipAddress = null;
            ipAddress = statusMesg.IpAddress;

            if (gipNumber != 0)
            {
                statusMesg.GipNumber = (gipNumber);
            }

            if (gipAddress != 0)
            {
                statusMesg.GipAddress = (gipAddress);
            }

            Bar currentBar;
            currentBar = LogicalBar.queryByBarId(barId);
            if (currentBar != null && !String.IsNullOrEmpty(currentBar.Bar_barId))
            {
                BarPhysicalPlugin physicalPlugin = null;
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
                    bool isCompatible = true;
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
                        //Bluetooth Plugin
                        if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginBluetooth> && blueStatus != null)
                        {
                            List<BarPhyPluginBluetooth> bluePlugin = (List<BarPhyPluginBluetooth>)physicalPlugin.BarPhy_ChildObj;

                            bluePlugin.First().BarPhyBle_Mode = BluetoothCommStatus.getModeName(blueStatus.Mode);
                            bluePlugin.First().BarPhyBle_BleAddr = (blueStatus.BDAddress);
                            bluePlugin.First().BarPhyBlr_KcSerialVer = (blueStatus.KCSerialVer);

                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = bluePlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save Bluetooth plugin info in DB - SMR - 05/01/2022
                        }

                        //BarPhysicalPluginCoaxComm
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginCoax> && coaxStatus != null)
                        {
                            int messageCount = coaxStatus.MessageCount;
                            int crcErrorCount = coaxStatus.CrcErrorCount;
                            int gipTimeoutCount = coaxStatus.GipTimeoutCount;
                            int signalStrength = coaxStatus.SignalStrength;

                            List<BarPhyPluginCoax> coaxPlugin = (List<BarPhyPluginCoax>)physicalPlugin.BarPhy_ChildObj;

                            coaxPlugin.First().BarPhyCx_MsgCount = (messageCount);
                            coaxPlugin.First().BarPhyCx_CRCCount = (crcErrorCount);
                            coaxPlugin.First().BarPhyCx_GipTimeoutCount = (gipTimeoutCount);
                            coaxPlugin.First().BarPhyCx_SignalStrngth = (signalStrength);

                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = coaxPlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save CoaxComm plugin info in DB - SMR - 05/01/2022
                        }

                        //BarPhyPluginConfig
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginConfig> && configStatus != null)
                        {
                            List<BarPhyPluginConfig> configPlugin = (List<BarPhyPluginConfig>)physicalPlugin.BarPhy_ChildObj;
                            string savedConfigStatus = BarPhysicalPluginPrcsMdl.lookupMisconfigState(configStatus.SavedConfigStatus);
                            bool isMisconfigured = false; ;
                            if (configStatus.getMisconfigured() > 0)
                            {
                                isMisconfigured = true;
                            }

                            configPlugin.First().BarPhyCnfg_CnfgSts = (byte)(configStatus.SavedConfigStatus);
                            configPlugin.First().BarPhyCnfg_IsMisCnfgd = (isMisconfigured ? (byte)1 : (byte)2);
                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = configPlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;

                            //Bar bar = LogicalBar.queryByBarId(barId);
                            //if (isMisconfigured)
                            //{
                            //    LogicalBar.addProblem(Problem.MISCONFIGURED);
                            //    //Alarm.reportBarMisconfigured(barId);
                            //}
                            //else
                            //{
                            //    LogicalBar.removeProblem(Problem.MISCONFIGURED);
                            //   // Alarm.reportBarMisconfiguredRecovery(barId);
                            //}
                            //LogicalBar.update(bar);

                            //Save BarPhyPluginConfig info in DB - SMR - 05/01/2022
                        }

                        //BarPhyPluginDatastore
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginDatastore> && dataStatus != null)
                        {
                            List<BarPhyPluginDatastore> dataPlugin = (List<BarPhyPluginDatastore>)physicalPlugin.BarPhy_ChildObj;

                            int resetFlag = dataStatus.ResetFlag;
                            int nEvents = dataStatus.NEvents;
                            int firstEventId = dataStatus.FirstEventId;
                            int nextEventId = dataStatus.NextEventId;
                            int headOffset = dataStatus.HeadOffset;
                            int tailOffset = dataStatus.TailOffset;
                            int currentOffset = dataStatus.CurrentOffset;
                            int nRecords = dataStatus.NRecords;
                            int nextRecordOffset = dataStatus.NextRecordOffset;
                            int recordFreeSpace = dataStatus.RecordFreeSpace;
                            int dataSize = dataStatus.DataSize;
                            int maxEventId = dataStatus.MaxEventId;

                            dataPlugin.First().BarPhyDs_RstFlg = (byte)(resetFlag);
                            dataPlugin.First().BarPhyDs_nEvnts = (nEvents);
                            dataPlugin.First().BarPhyDs_FrstEvntId = (firstEventId);
                            dataPlugin.First().BarPhyDs_NxtEvntId = (nextEventId);
                            dataPlugin.First().BarPhyDs_HeadOffst = (headOffset);
                            dataPlugin.First().BarPhyDs_TailOffst = (tailOffset);
                            dataPlugin.First().BarPhyDs_CrntOffst = (currentOffset);
                            dataPlugin.First().BarPhyDs_nRcrds = (nRecords);
                            dataPlugin.First().BarPhyDs_NxtRcrdOffst = (nextRecordOffset);
                            dataPlugin.First().BarPhyDs_RcrdFreeSpce = (recordFreeSpace);
                            dataPlugin.First().BarPhyDs_DataSz = (dataSize);
                            dataPlugin.First().BarPhyDs_MxEvntId = (maxEventId);

                            //physicalPlugin.BarPhy_PluginType = PluginTypes.pluginTypeName(pluginStatus.Type);
                            //isCompatible = dataPlugin.isCompatibleWith(logicalPlugin);
                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            isCompatible = true;

                            //Save Bluetooth plugin info in DB - SMR - 05/01/2022
                        }

                        //BarPhyPluginDirectcomm
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginDirectcomm> && directStatus != null)
                        {
                            int mCount = directStatus.MessageCount;
                            int crcErrorCount = directStatus.CrcErrorCount;
                            int gipTimeoutCount = directStatus.GipTimeoutCount;

                            List<BarPhyPluginDirectcomm> directPlugin = (List<BarPhyPluginDirectcomm>)physicalPlugin.BarPhy_ChildObj;

                            directPlugin.First().BarPhyDc_MsgCount = (mCount);
                            directPlugin.First().BarPhyDc_CRCCount = (crcErrorCount);
                            directPlugin.First().BarPhyDc_GipTimeoutCount = (gipTimeoutCount);
                            // physicalPlugin.BarPhy_PluginType = (PluginTypes.pluginTypeName(pluginStatus.Type));
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            physicalPlugin.BarPhy_Name = ("Updated " + DateTime.Now);
                            //isCompatible = directPlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save BarPhyPluginDirectcomm info in DB - SMR - 05/01/2022

                        }

                        //BarPhyPluginDoor
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginDoor> && doorStatus != null)
                        {
                            List<BarPhyPluginDoor> doorPlugin = (List<BarPhyPluginDoor>)physicalPlugin.BarPhy_ChildObj;

                            string doorStateString = DoorStatus.doorStateName(doorStatus.DoorState);
                            string lockStateString = DoorStatus.lockStateName(doorStatus.ActualLockState);
                            int interiorLightLevel = doorStatus.InteriorLightLevel;
                            int exteriorLightLevel = doorStatus.ExteriorLightLevel;
                            int temperature = doorStatus.Temperature;
                            string[] intendedLockStateStrings = new string[doorStatus.IntendedLockState.Length];
                            int[] intendedLockStates = doorStatus.IntendedLockState;
                            for (int i = 0; i < intendedLockStates.Length; i++)
                            {
                                doorPlugin[i].BarPhyDr_DoorState = Convert.ToByte(doorStatus.DoorState);
                                doorPlugin[i].BarPhyDr_LockState = Convert.ToByte(doorStatus.ActualLockState);
                                doorPlugin[i].BarPhyDr_IntrLghLvl = (interiorLightLevel);
                                doorPlugin[i].BarPhyDr_ExtrLghtLvl = (exteriorLightLevel);
                                doorPlugin[i].BarPhyDr_Temp = (temperature);
                                doorPlugin[i].BarPhyDr_IntndLckState = (byte)(intendedLockStates[i]);
                                intendedLockStateStrings[i] = DoorStatus.lockStateName(intendedLockStates[i]);
                            }
                            // has lock, has lights, and lock type are fixed parameters set by a call to fixed params. 

                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = doorPlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save BarPhyPluginDoor info in DB - SMR - 05/01/2022

                            //Hotel theHotel = null;
                            //List<Hotel> hotelList = Hotel.returnAllObjects();
                            //for (Hotel currentHotel : hotelList)
                            //{  // there should be only one. 
                            //    theHotel = currentHotel;
                            //}
                            //Integer minTemperature = theHotel.getMinTemperature();
                            //Integer maxTemperature = theHotel.getMaxTemperature();
                            //currentBar.connectToLogicalBar();
                            //if (minTemperature == null || maxTemperature == null)
                            //{
                            //    //						LOGGER.error ("Temperature test aborted; minTemperature or maxTemperature is null");
                            //}
                            //else
                            //{
                            //    //						LOGGER.error ("Comparing temperature: " + temperature + " min: " + minTemperature + " max: " + maxTemperature); 
                            //    if (temperature < minTemperature || temperature > maxTemperature)
                            //    {
                            //        //							LOGGER.error("Adding temperature problem" ) ; 
                            //        currentBar.addProblem(Problem.TEMP_FAILED);
                            //        Alarm.reportBarTempFailure(currentBar.getBarId());

                            //    }
                            //    else
                            //    {
                            //        //							LOGGER.error("Removing temperature problem" ); 
                            //        currentBar.removeProblem(Problem.TEMP_FAILED);
                            //        Alarm.reportBarTempFailureRecovery(currentBar.getBarId());
                            //    }
                            //}
                        }

                        //BarPhyPluginGlobal
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginGlobal> && globalStatus != null)
                        {
                            List<BarPhyPluginGlobal> globalPlugin = (List<BarPhyPluginGlobal>)physicalPlugin.BarPhy_ChildObj;
                            // globalPlugin.setHostCommIsUp(BarPhysicalPluginGlobal.lookupHostComm(globalStatus.getHostCommIsUp()));
                            globalPlugin.First().BarPhyGbl_IsCommUp = (byte)globalStatus.HostCommIsUp;
                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = globalPlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save BarPhyPluginGlobal info in DB - SMR - 05/01/2022
                        }

                        //BarPhyPluginIrShelf
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginIrShelf> && irStatus != null)
                        {
                            List<BarPhyPluginIrShelf> irPlugin = (List<BarPhyPluginIrShelf>)physicalPlugin.BarPhy_ChildObj;

                            int depth = irStatus.Depth;
                            int width = irStatus.Width;
                            int nSensors = irStatus.NSensors;
                            string refilling = RefillStatus.getRefillStateName(irStatus.Refilling);
                            int pendingInactive = irStatus.PendingInactive;
                            IrShelfSensor[] sensors = irStatus.Sensors;

                            if (sensors.Length > 0 && irPlugin.Count == sensors.Length)
                            {
                                for (int k = 0; k < sensors.Length; k++)
                                {
                                    irPlugin[k].BarPhyIR_Depth = (depth);
                                    irPlugin[k].BarPhyIR_Width = (width);
                                    irPlugin[k].BarPhyIR_nSensors = k + 1;
                                    irPlugin[k].BarPhyIR_RefillSts = (byte)(irStatus.Refilling);
                                    irPlugin[k].BarPhyIR_PndingInactv = (pendingInactive);
                                    irPlugin[k].BarPhyIR_ShlfSnsrOccSts = (sensors[k].Occupied) ? (byte)1 : (byte)2;
                                    irPlugin[k].BarPhyIR_ShlfSnsrVndCnt = sensors[k].VendCount;
                                    irPlugin[k].BarPhyIR_ShlfSnsrState = sensors[k].State;
                                    irPlugin[k].BarPhyIR_ShlfSnsrLastUpdtd = DateTime.Now;
                                }
                            }

                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = irPlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save BarPhyPluginIrShelf info in DB - SMR - 05/01/2022
                        }

                        //BarPhyPluginPower
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginPower> && powerStatus != null)
                        {
                            bool mainsConnected = true;
                            bool batteryOk = true;
                            int batteryLevel = powerStatus.BatteryLevel;
                            if (powerStatus.MainsConnected <= 0)
                            {
                                mainsConnected = false;
                            }
                            if (powerStatus.BatteryOK <= 0)
                            {
                                batteryOk = false;
                            }

                            List<BarPhyPluginPower> powerPlugin = (List<BarPhyPluginPower>)physicalPlugin.BarPhy_ChildObj;
                            powerPlugin.First().BarPhyPwr_MainCnctd = (mainsConnected) ? (byte)1 : (byte)2;
                            powerPlugin.First().BarPhyPwr_BtryOK = (batteryOk) ? (byte)1 : (byte)2;
                            powerPlugin.First().BarPhyPwr_BtryLvl = (batteryLevel);

                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = powerPlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save BarPhyPluginPower info in DB - SMR - 05/01/2022
                        }

                        //BarPhyPluginRefill
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginRefill> && refillStatus != null)
                        {
                            List<BarPhyPluginRefill> refillPlugin = (List<BarPhyPluginRefill>)physicalPlugin.BarPhy_ChildObj;
                            // String refillState = BarPhysicalPluginRefill.lookupRefillState(refillStatus.getRefillState());
                            // String refillLockState = BarPhysicalPluginRefill.lookupRefillLockState(refillStatus.getRefillLockState());
                            bool refillLedIsOn = false;
                            if (refillStatus.RefillLedIsOn > 0)
                            {
                                refillLedIsOn = true;
                            }

                            refillPlugin.First().BarPhyRfl_RflState = (byte)(refillStatus.RefillState);
                            refillPlugin.First().BarPhyRfl_RflLckState = (byte)(refillStatus.RefillLockState);
                            refillPlugin.First().BarPhyRfl_RflLedIsOn = (refillLedIsOn) ? (byte)1 : (byte)2;

                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = refillPlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save BarPhyPluginRefill info in DB - SMR - 05/01/2022
                        }

                        //BarPhyPluginSafe
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginSafe> && safeStatus != null)
                        {
                            bool isConnected = (safeStatus.Connected > 0);
                            bool isLocked = (safeStatus.Locked > 0);

                            List<BarPhyPluginSafe> safePlugin = (List<BarPhyPluginSafe>)physicalPlugin.BarPhy_ChildObj;

                            safePlugin.First().BarPhySf_Cnctd = (isConnected) ? (byte)1 : (byte)2;
                            safePlugin.First().BarPhySf_Lckd = (isLocked) ? (byte)1 : (byte)2;

                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = safePlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save BarPhyPluginSafe info in DB - SMR - 05/01/2022
                        }

                        //BarPhyPluginWiPort
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginWiPort> && wiStatus != null)
                        {
                            string mode = WiPortCommStatus.modeName(wiStatus.Mode);
                            //Bar myLogicalBar = LogicalBar.queryByBarId(currentBar.Bar_barId);
                            //if (mode.EqualsIgnoreCase(WiPortCommStatus.modeName(WiPortCommStatus.AWAITING_ACTIVE_MODE)))
                            //{
                            //    myLogicalBar.addProblem(Problem.BAR_COMM_IN_AWAIT_ACTIVE_STATE);
                            //    Alarm.reportBarAwaitingActiveComm(barId);
                            //}
                            //else if (mode.equalsIgnoreCase(WiPortCommStatus.modeName(WiPortCommStatus.ACTIVE_MODE)))
                            //{
                            //    myLogicalBar.removeProblem(Problem.BAR_COMM_IN_AWAIT_ACTIVE_STATE);
                            //    Alarm.reportBarAwaitingActiveCommRecovery(barId);
                            //}

                            int pluginIpAddress = wiStatus.IPAddress;
                            string macAddress = wiStatus.MACAddressAsString;
                            int swVersion = wiStatus.SWVersion;
                            string fileName = wiStatus.FileName;
                            string faultReason = WiPortCommStatus.faultName(wiStatus.FaultReason);
                            bool paramsValid = (wiStatus.ParamsValid > 0);

                            List<BarPhyPluginWiPort> wiPlugin = (List<BarPhyPluginWiPort>)physicalPlugin.BarPhy_ChildObj;
                            wiPlugin.First().BarPhyWip_Mode = (mode);
                            wiPlugin.First().BarPhyWip_IpAddr = (pluginIpAddress).ToString();
                            wiPlugin.First().BarPhyWip_MacAddr = (macAddress);
                            wiPlugin.First().BarPhyWip_SwVerson = (swVersion);
                            wiPlugin.First().BarPhyWip_FileNm = (fileName);
                            wiPlugin.First().BarPhyWip_FaultRsn = (byte)(wiStatus.FaultReason);
                            wiPlugin.First().BarPhyWip_ParamsValid = (paramsValid) ? (byte)1 : (byte)2;

                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = wiPlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save BarPhyPluginWiPort info in DB - SMR - 05/01/2022
                        }

                        //BarPhyPluginXport
                        else if (physicalPlugin.BarPhy_ChildObj is List<BarPhyPluginXport> && xStatus != null)
                        {
                            string mode = XPortCommStatus.modeName(xStatus.Mode);
                            int pluginIpAddress = xStatus.IPAddress;
                            int[] macAddress = xStatus.MACAddress;
                            int swVersion = xStatus.SWVersion;
                            string fileName = xStatus.FileName;
                            string faultReason = XPortCommStatus.faultName(xStatus.FaultReason);

                            List<BarPhyPluginXport> xPlugin = (List<BarPhyPluginXport>)physicalPlugin.BarPhy_ChildObj;
                            xPlugin.First().BarPhyXp_Mode = (mode);
                            xPlugin.First().BarPhyXp_IpAddr = (pluginIpAddress).ToString();
                            xPlugin.First().BarPhyXp_MacAddr = (xStatus.MACAddressAsString);
                            xPlugin.First().BarPhyXp_SwVerson = (swVersion);
                            xPlugin.First().BarPhyXp_FileNm = (fileName);
                            xPlugin.First().BarPhyXp_FaultRsn = (byte)(xStatus.FaultReason);

                            physicalPlugin.BarPhy_Name = "Updated " + DateTime.Now;
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            //isCompatible = xPlugin.isCompatibleWith(logicalPlugin);
                            isCompatible = true;
                            //Save BarPhyPluginXport info in DB - SMR - 05/01/2022

                        }
                        else
                        {
                            physicalPlugin.BarPhy_PluginType = (PluginTypes.pluginTypeName(pluginStatus.Type));
                            physicalPlugin.BarPhy_Name = ("Updated " + DateTime.Now);
                            physicalPlugin.BarPhy_LastUpdtd = DateTime.Now;
                            int version = pluginStatus.Version;
                            physicalPlugin.BarPhy_Version = (version);

                            ////Save BarPhyPlugin info in DB - SMR - 05/01/2022
                        }
                    }

                    //               LOGGER.debug("Compatibility check");
                    //               List<LogicalBar> logicalBarList = LogicalBar.queryByBarId(currentBar.getBarId());
                    //               LogicalBar logicalBar = null;
                    //               if (logicalBarList != null)
                    //               {
                    //                   if (logicalBarList.size() > 0)
                    //                   {
                    //                       logicalBar = logicalBarList.get(0);
                    //                       logicalBar.commsRecovered();
                    //                       if (!(physicalPlugin instanceof BarPhysicalPluginDataStore) &&
                    //                           !(physicalPlugin instanceof BarPhysicalPluginDoor) &&
                    //                           !(physicalPlugin instanceof BarPhysicalPluginIrShelf)
                    //) {
                    //                           if (physicalPlugin != null)
                    //                           {
                    //                               LOGGER.debug("Physical plugin status validation check for " + physicalPlugin.getClass().getName());
                    //                               if (!physicalPlugin.isValidPlugin())
                    //                               {
                    //                                   LOGGER.error("Physical plugin status validation check failed: Plugin " + physicalPlugin.getClass().getName());
                    //                                   logicalBar.addProblem(Problem.LOGICAL_CONFIG_INCOMPLETE);
                    //                                   logicalBar.update();
                    //                               }
                    //                           }
                    //                       }
                    //                       if (!isCompatible)
                    //                       {
                    //                           LOGGER.debug("Is not compatible");
                    //                           logicalBar.setMisconfigured();
                    //                           Alarm.reportBarMisconfigured(logicalBar.getBarId());
                    //                           logicalBar.update();
                    //                       }
                    //                       else
                    //                       {
                    //                           LOGGER.debug("Is compatible");
                    //                       }
                    //                   }
                    //               }


                    //               String statusOutput = "";
                    //               LOGGER.debug("Status Message = " + statusMesg.toString());
                    //               if (statusMesg.toString().length() > 254)
                    //               {
                    //                   statusOutput = statusMesg.toString().substring(0, 250);
                    //               }
                    //               else
                    //               {
                    //                   statusOutput = statusMesg.toString();
                    //               }

                    //               if (!barsInProcessQueryPluginStatus.containsKey(barId))
                    //               {
                    //                   // if we see this, it's because the plugin message was sent and it took longer
                    //                   // than the timeout period to respond so the corresponding room was cleared from the 
                    //                   // status queue in order to keep from clogging up the system. We can't send any more
                    //                   // messages because the information is gone, so just return. 
                    //                   LOGGER.debug("INR-DEBUG: GetPluginStatusWebMesg branch return no bar queried; barId="
                    //                           + barId + " GIP = " + gipNumber + " and Address = " + gipAddress);
                    //                   BarNullResponseToWebMessageQuery nullMsg = new BarNullResponseToWebMessageQuery();

                    //                   return nullMsg;
                    //               }// if expired

                    if (dataStatus != null || doorStatus != null || irStatus != null)
                    { // if we see this, it is because a status associated 
                      // with a fixed parameter set has been seen
                      // and we need to send a fixed params message to supplement the getstatus message. 
                        Bar barToQuery = LogicalBar.queryByBarId(barId);

                        GetFixedParamsWebMesg newStatusMesg = null;
                        newStatusMesg = new GetFixedParamsWebMesg(barId, ipAddress,
                                gipNumber,
                                gipAddress,
                                        null);
                        //newStatusMesg.CommandStatus = (this.commandStatus);

                        Console.WriteLine("GetFixedParams");
                        SmallCmd<SmallReply> smCmd = new SendToPhysicalCmd(Convert.ToInt32(barToQuery), gipNumber, gipAddress, new GetFixedParamsCmd());
                        IPCommCmd ipCmd = new IPCommCmd(Convert.ToInt32(barToQuery).ToString(), smCmd);
                        FlexiBarStub4.Helper.Helper.getCommandObject(ipCmd.encode(), "GetFixedParams", barToQuery.Bar_barId, ipAddress, 1);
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

                        //CommQueueManager.getInstance().getQueue(barToQuery).getDevice().getCommChannel().webPut(newStatusMesg);
                    }
                    else
                    {
                        //commandStatus = device.updateAndCheckPluginStatus(barId, gipAddress, gipNumber, this.commandStatus);
                    }
                }
            }
            // now find the next plugin to send to, or quit if it is time to do so. 
            BarNullResponseToWebMessageQuery nullMsg = new BarNullResponseToWebMessageQuery();

            return nullMsg;
        }
    }
}
