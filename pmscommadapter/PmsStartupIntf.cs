// Version update - Build 1.24
using System.IO.Ports;
using System.Timers;
using BarCommandAPI;
using ConfigurationBsnsOps;
using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.flexibar.pmscommadapter;
using FlexiBarStub4.utility;
using Microsoft.VisualStudio.Services.Commerce;
using MySqlX.XDevAPI.Relational;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.ResourcesBsnsOps;
using S5NTP.RoomsBsnsOps;
using static FlexiBarStub4.flexibar.pmscommadapter.PmsConfig;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public class PmsStartupIntf
    {
        ConfigurationOps cfgOps = new(Helper.getConfig());
        public static ConfigDevices cfgPmsDev = new();
        public static bool blnDtSwp = false;
        internal bool connectionFlag = false;
        SerialPort srprt;
        private static PmsCommQueue pmscomque;
        int intack = 1;
        bool blneotrchd = true;
        protected internal PmsAdapter mySerialLink;
        protected static string prevState = "";

        /// <summary>
        /// This will start the MOS10Lstnr
        /// </summary>
        public void startMOS10Intf()
        {
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " Entry startMOS10Intf", Helper.TracePath);
            // KRTK - 11/07/2023 - delay
            Thread.Sleep(800);//why?
            cfgPmsDev = cfgOps.Get_PmsDeviceDtls();
            SerialPort srptrcnf = new();
            ApplicationDefaults _appDflts = null;
            PmsConfig pmsncfg = new PmsConfig();
            _appDflts = Helper.getConfig();
            RoomPMS objrmpms = new(_appDflts);
            RoomsOps rmpmssv = new(_appDflts);
            McsPmsSaleMesg mcspmsslmsg = new McsPmsSaleMesg();
            pmsncfg = SetProtocolType(pmsncfg);
            // KRTK - 09/06/2023
            // Below condition makes sure nothing gets started if cfgPmsDev object failed to get data from DB
            if (!(cfgPmsDev.ErrorDesc.Contains("-1")))
            {
                if (cfgPmsDev.Dev_Type == 1)
                {

                    IPPortConfig ipcg = new IPPortConfig();
                    pmsncfg.PortConfig = ipcg;
                    pmscomque = new PmsCommQueue();
                    pmscomque.setConfig(pmsncfg);
                    pmscomque.start(null);
                    //mySerialLink.sendMessage(mcspmsslmsg);
                    //ClsTemp clstm = new ClsTemp();
                    //Existing working code RD 1/5/2023
                    //mySerialLink = new TcpIpAdapter();

                    //mos10lstnr = new Mos10Lstnr();
                    //mos10lstnr.ProtoMode = strmodetyp;

                }
                else if (cfgPmsDev.Dev_Type == 2)
                {
                    SerialPortConfig spcnfg = new SerialPortConfig();
                    spcnfg.BaudRate = cfgPmsDev.Dev_DataRate;
                    spcnfg.Name = cfgPmsDev.Dev_Name;
                    spcnfg.DataBits = cfgPmsDev.Dev_DataBits;
                    spcnfg.StopBits = cfgPmsDev.Dev_StpBits;
                    //spcnfg.Handshake = (int)Handshake.None;
                    spcnfg.Parity = (int)(Parity)Enum.Parse(typeof(Parity), cfgPmsDev.Dev_Parity);
                    pmsncfg.PortConfig = spcnfg;
                    pmscomque = new PmsCommQueue();
                    pmscomque.setConfig(pmsncfg);
                    pmscomque.start(null);

                    //Existing working code RD 1/5/2023
                    //srptrcnf.BaudRate = 9600;
                    //srptrcnf.PortName = "COM13";
                    //srptrcnf.DataBits = 8;
                    //srptrcnf.StopBits = StopBits.One;
                    //srptrcnf.Handshake = Handshake.None;
                    //srptrcnf.Parity = Parity.None;
                    //mos10lstnrsrl = new Mos10LstnrSerial();
                    //mos10lstnrsrl.ProtoMode = strmodetyp;
                    //mySerialLink = new SerialPmsAdapterMos10(mos10lstnrsrl.GtSrlport);

                }
                saleProcess();
            }
        }

        private void saleProcess()
        {
            Task.Factory.StartNew(() =>
            {
                while (true)
                {
                    ProductSaleCheck();
                    Thread.Sleep(100);
                }
            },TaskCreationOptions.LongRunning);


        }
        private PmsConfig SetProtocolType(PmsConfig pmsncfg)
        {
            if (cfgPmsDev.Dev_Protocol == "MCS")
            {
                pmsncfg.setProtocol(Protocol.MCS);
            }
            else if (cfgPmsDev.Dev_Protocol == "HDX")
            {
                pmsncfg.setProtocol(Protocol.HDX);
            }
            else if (cfgPmsDev.Dev_Protocol == "FDX")
            {
                pmsncfg.setProtocol(Protocol.FDX);
            }
            else if (cfgPmsDev.Dev_Protocol == "ONQ")
            {
                pmsncfg.setProtocol(Protocol.ONQ);
            }
            return pmsncfg;
        }

        /// <summary>
        /// This picks up sales from DB and sends it to PMS
        /// </summary>
        public static void ProductSaleCheck()
        {
            //SaleMsgnrToPms.SaleMsgnrToPmsTask();
            List<string> Pms_Status = new List<string>() { "UPDATING", "INITIALIZING", "SHUTDOWN", "OFFLINE" };
            if ( Pms_Status.Contains(PmsCommQueue.InnerStateName) || PmsCommQueue.LinkDown)
            {
                prevState = PmsCommQueue.InnerStateName;
                return;
            }

            // KRTK - 12/06/2023
            // Added to create a cool down period between dataswap to sales transition
            if(prevState == "UPDATING" && PmsCommQueue.InnerStateName == "RUNNING" && (cfgPmsDev.Dev_Protocol == "HDX" || cfgPmsDev.Dev_Protocol == "FDX"))
            {
                prevState = "";
                Thread.Sleep(15000);
            }

            McsPmsSaleMesg mcspmsslmsg = new();
            //mySerialLink = new TcpIpAdapter();
            try
            {
                if (Device.saleCollectionFrPms.Count > 0 && PmsCommQueue.InnerStateName == "RUNNING")
                {
                    foreach (KeyValuePair<int, Sale> kvp in Device.saleCollectionFrPms)
                    {
                        if(kvp.Value.Sale_Status == Constants.STATUS_PMS_TRANSIT)
                        {
                            continue;
                        }
                        lock (kvp.Value)
                        {
                            kvp.Value.Sale_PmsStatus = 2;
                            kvp.Value.Sale_Status = Constants.STATUS_PMS_TRANSIT;
                            //Helper.WriteToFile(DateTime.Now.ToLocalTime() + " Sale process : " + kvp.Value.SaleId, System.Configuration.ConfigurationManager.AppSettings["PMSLog"].ToString());
                            if (cfgPmsDev.Dev_Protocol == "MCS")
                            {
                                //mcspmsslmsg = new McsPmsSaleMesg(true, false, kvp.Value.Room_Number.ToString(), "1234", kvp.Value.Sale_SaleTimeStamp, kvp.Value.Sale_SaleTimeStamp, kvp.Value.Sale_PrdId, kvp.Value.Product_Name, Decimal.ToDouble(kvp.Value.Sale_CstmrSlsPrc), decimal.ToDouble(kvp.Value.Sale_LineTotal), kvp.Value.Sale_McsCheck, kvp.Value.Sale_Prd_ItemNo, -1, decimal.ToDouble(kvp.Value.SlsCtgryTx_SrcvChrgTax), decimal.ToDouble(kvp.Value.SlsCtgryTx_SrcvChrgTax));                            
                                mcspmsslmsg = new McsPmsSaleMesg(false, false, kvp.Value.Room_Number.ToString(), kvp.Value.Sale_RmAccNum, kvp.Value.Sale_SaleTimeStamp, kvp.Value.Sale_SaleTimeStamp, kvp.Value.Sale_Prd_ProductId, kvp.Value.Product_Name, Decimal.ToDouble(kvp.Value.Sale_CstmrSlsPrc), decimal.ToDouble(kvp.Value.Sale_LineTotal), kvp.Value.SaleId, kvp.Value.Sale_Prd_ItemNo, -1, decimal.ToDouble(kvp.Value.SlsCtgryTx_SrcvChrgTax), decimal.ToDouble(kvp.Value.SlsCtgryTx_SrvcChrg));
                                pmscomque.webPut(mcspmsslmsg);

                                //mcspmsslmsg.encode(ourData);
                                //mcspmsslmsg=McsPmsSaleMesg.decode(ourData, 0, ourData.Length);
                                //mySerialLink.sendMessage(mcspmsslmsg);
                            }
                            else if (cfgPmsDev.Dev_Protocol == "ONQ")
                            {
                                // For the follwing fields we don't have data, so we are sending hard-coded data
                                // Dialed Digits (DD)
                                // Duration (DU)
                                // Minibar Article (MA)
                                // Number of articles (M#)
                                // Posting Type (PT)
                                // Sales Outlet (SO)
                                // Clear Text (CT)
                                // Discount (D1-D9, Da-Dc) - we don't have the formula for it
                                // User ID (ID)
                                // Posting Sequence Number (P#)
                                // Posting Call (PC)
                                // Payment Method (PM)
                                // Subtotal
                                // Serving Time (ST)
                                // Table Number (T#)
                                // Tip (TP)
                                // Workstation ID (WS)

                                mcspmsslmsg = new McsPmsSaleMesg(false, false, kvp.Value.Room_Number.ToString(), kvp.Value.Sale_RmAccNum, kvp.Value.Sale_SaleTimeStamp, kvp.Value.Sale_SaleTimeStamp, kvp.Value.Sale_Prd_ProductId, kvp.Value.Product_Name, Decimal.ToDouble(kvp.Value.Sale_CstmrSlsPrc), decimal.ToDouble(kvp.Value.Sale_LineTotal), kvp.Value.SaleId, kvp.Value.Sale_Prd_ItemNo, -1, decimal.ToDouble(kvp.Value.SlsCtgryTx_SrcvChrgTax), decimal.ToDouble(kvp.Value.SlsCtgryTx_SrvcChrg));


                                pmscomque.webPut(mcspmsslmsg);
                                //Thread.Sleep(1000);
                            }


                            else
                            {
                                //mcspmsslmsg.ItemNumber = kvp.Value.Sale_Prd_ItemNo;
                                mcspmsslmsg = new McsPmsSaleMesg(false, false, kvp.Value.Room_Number.ToString(), kvp.Value.Sale_RmAccNum, kvp.Value.Sale_SaleTimeStamp, kvp.Value.Sale_SaleTimeStamp, kvp.Value.Sale_Prd_ItemNo, kvp.Value.Product_Name, Decimal.ToDouble(kvp.Value.Sale_CstmrSlsPrc), decimal.ToDouble(kvp.Value.Sale_LineTotal), kvp.Value.SaleId, kvp.Value.Sale_Prd_ItemNo, -1, decimal.ToDouble(kvp.Value.SlsCtgryTx_SrcvChrgTax), decimal.ToDouble(kvp.Value.SlsCtgryTx_SrvcChrg));
                                mcspmsslmsg.SaleNumber = kvp.Value.SaleId;
                                mcspmsslmsg.SaleTime = kvp.Value.Sale_SaleTimeStamp;
                                mcspmsslmsg.ProductSalePrice = decimal.ToDouble(kvp.Value.Sale_LineTotal);
                                mcspmsslmsg.Description = kvp.Value.Product_Name;
                                mcspmsslmsg.RoomID = kvp.Value.Room_Number.ToString();

                                //cmrt = saleOps.SaveSaleDetails(slsingobj);

                                pmscomque.webPut(mcspmsslmsg);

                                //Thread.Sleep(300);
                                //mySerialLink.sendMessage(pmsslsmsg);
                                //pmsslsmsg.encode(ourData);
                                //pmsslsmsg = PmsSaleMesg.decode(ourData, 1, ourData.Length);
                            }
                            //Thread.Yield();
                            //Thread.Sleep(2000); // temporary to ensure our pms gets the data 
                        }

                        //prodsaleTimer.Enabled = false;
                        //prodsaleTimer.Enabled = true;
                    }
                }


            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.Write(ex.StackTrace);
                Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": " + "ProductSaleCheck " + ex.Message, helper_repository.TracePath);
                //prodsaleTimer.Enabled = true;
            }

        }

        private static void hdxRestart()
        {
            sbyte[] buffer = new sbyte[6];
        }

        private static void mcsRestart()
        {
            sbyte[] buffer = new sbyte[6];
            McsPmsRestartMesg mcspmsrstmsg = new McsPmsRestartMesg();
            mcspmsrstmsg.encode(buffer);
            //pmscomque.webPut(mcspmsrstmsg);
            PmsCommQueue.processRestart();
            //Thread.Sleep(12000);
            //prodsaleTimer.Enabled = true;
            blnDtSwp = true;
        }

        private static void onqRestart()
        {
            sbyte[] buffer = new sbyte[256];
            DateTime dt = DateTime.Now;
            OnQPmsDataSwapRequest dataSwapRequest = new OnQPmsDataSwapRequest(dt.Date.ToString("yyMMdd"), dt.TimeOfDay.ToString("hhmmss"));
            dataSwapRequest.encode(buffer);
            pmscomque.webPut(dataSwapRequest);
            //Thread.Sleep(12000);
            //prodsaleTimer.Enabled = true;
            blnDtSwp = true;
        }

        public static void pmsRestart()
        {
            if(cfgPmsDev.Dev_Protocol == Protocol.MCS.ToString())
            {
                mcsRestart();
            }
            if(cfgPmsDev.Dev_Protocol == Protocol.HDX.ToString() || cfgPmsDev.Dev_Protocol == Protocol.FDX.ToString())
            {
                hdxRestart();
            }
            if(cfgPmsDev.Dev_Protocol == Protocol.ONQ.ToString())
            {
                onqRestart();
            }
        }
    }
}
