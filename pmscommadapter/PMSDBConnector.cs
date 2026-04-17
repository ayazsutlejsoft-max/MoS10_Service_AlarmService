// Version update - Build 1.24
using FlexiBarStub4.flexibar.pmscommadapter;
using FlexiBarStub4.utility;
using Newtonsoft.Json;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using S5NTP.RoomsBsnsOps;
using System.Globalization;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public enum PMSCmdTyp
    {
        ENQ = 1,
        Checkin = 2,
        Checkout = 3,
        EOT = 4,
        ACK = 5


    }
    public class PMSDBConnector
    {
        /* Try catch block to be written */
        public ApplicationDefaults _appDflts=null;
        
        public PMSDBConnector ()
        {

            _appDflts= Helper.getConfig();
        }
        public void PMSLogSave(PMSLog objpmslg)
        {
            RoomPMS objrmpms = new(_appDflts);
            objrmpms.SavePMSLog(objpmslg);

        }
        public void PMSLogSave(PMSLog objpmslg, string strdatmsgprfx)
        {
            RoomPMS objrmpms = new(_appDflts);
            objpmslg.PMSLOG_Bytes = strdatmsgprfx + objpmslg.PMSLOG_Bytes;
            objrmpms.SavePMSLog(objpmslg);

        }
        public void PMSLogSave(string strdatabytes, string strdatmsgprfx)
        {
            PMSLog objpmslg = new();
            RoomPMS objrmpms = new(_appDflts);
            objpmslg.PMSLOG_Bytes =  strdatmsgprfx + strdatabytes;
            objpmslg.PMSLOG_Data = "";
            objpmslg.PMSLOG_CmdTyp = 1;
            objpmslg.PMSLOG_SentBy = 2;
            objrmpms.SavePMSLog(objpmslg);

        }
        public void ChkinSave(McsPmsCheckInMesg mcspmschkn)
        {
            Comretvalues cmret = new Comretvalues();
            RoomsOps rmpmssv = new RoomsOps(_appDflts);
            Room_new RmObj = new();
            RoomPmsInfo rmpmsinf = new RoomPmsInfo();

            RmObj.RoomNumber = mcspmschkn.RoomID.Trim();
            rmpmsinf.RmPms_CheckIn =  DateTime.ParseExact(mcspmschkn.CheckInTimeStamp, "dMyyyyHHmm", CultureInfo.InvariantCulture);         
            rmpmsinf.RmPms_CheckOut = DateTime.ParseExact(mcspmschkn.ExpectedDeparture, "dMyyyy", CultureInfo.InvariantCulture);
            rmpmsinf.RmPms_NoOfGuest = int.Parse(mcspmschkn.NumberOfGuests);
            rmpmsinf.RmPms_PmsId = 0;
            rmpmsinf.RmPms_GuestNm = mcspmschkn.GuestName;
            rmpmsinf.RmPms_AccNo = mcspmschkn.AccountNumber;
            rmpmsinf.RmPms_Sts = 1;
            RmObj.PmsInfo = rmpmsinf;
            cmret = rmpmssv.SaveRoomPmsInfo_new(RmObj);
            String[] strlist = SplitString(cmret.Comm_ErrorDesc, 3);
            string strroomdid = strlist[2];
            BarCmdApicall(strlist[2], "1");

            
        }
        public void ChkoutSave(McsPmsCheckOutMesg mcspmschout)
        {
            Comretvalues cmret = new Comretvalues();
            RoomsOps rmpmssv = new RoomsOps(_appDflts);
            Room_new RmObj = new();
            RoomPmsInfo rmpmsinf = new RoomPmsInfo();

            RmObj.RoomNumber = mcspmschout.RoomID;
            rmpmsinf.RmPms_CheckOut = DateTime.ParseExact(mcspmschout.CheckOutTimeStamp, "dMyyyyHHmm", CultureInfo.InvariantCulture); 
            rmpmsinf.RmPms_PmsId = 0;
            rmpmsinf.RmPms_GuestNm = mcspmschout.GuestName;
            rmpmsinf.RmPms_AccNo = mcspmschout.AccountNumber;
            rmpmsinf.RmPms_Sts = 2;
            RmObj.PmsInfo = rmpmsinf;
            cmret = rmpmssv.SaveRoomPmsInfo_new(RmObj);
            String[] strlist = SplitString(cmret.Comm_ErrorDesc, 3);
            string strroomdid = strlist[2];
            BarCmdApicall(strlist[2], "2");
        }

        public void ChkinSave(PmsUpdateOrChangeMesg pmsupdtchng)
        {
            Comretvalues cmret = new Comretvalues();
            RoomsOps rmpmssv = new RoomsOps(_appDflts);
            Room_new RmObj = new();
            RoomPmsInfo rmpmsinf = new RoomPmsInfo();
            RoomPMS rmpms ;
            string[] strlist= new string[0];
            string[] stroomno = pmsupdtchng.RoomID.ToArray();
            char[] strop = pmsupdtchng.Op.ToArray();

            for (int i= 0; i < stroomno.Count(); i++)
            {
                if (stroomno[i] == null || stroomno[i] == "")
                    break;
                RmObj.RoomNumber = stroomno[i];
                if (strop[i].ToString() == "I")
                    rmpmsinf.RmPms_Sts = 1;
                else if(strop[i].ToString() == "O")
                    rmpmsinf.RmPms_Sts = 2;

                rmpmsinf.RmPms_CheckIn = DateTime.Parse("0001-01-01 00:00:00");
                rmpmsinf.RmPms_CheckOut =DateTime.Parse("0001-01-01 00:00:00");
                rmpmsinf.RmPms_NoOfGuest = 0;
                rmpmsinf.RmPms_PmsId = 0;
                rmpmsinf.RmPms_GuestNm = "";
                rmpmsinf.RmPms_AccNo = "";
                RmObj.PmsInfo = rmpmsinf;
                if (strop[i].ToString() == "I" || strop[i].ToString() == "O")
                {
                    cmret = rmpmssv.SaveRoomPmsInfo_new(RmObj);
                    strlist = SplitString(cmret.Comm_ErrorDesc, 3);
                }


                if (strop[i].ToString() == "L" || strop[i].ToString() == "U")
                {
                    rmpms = new RoomPMS(_appDflts);
                    rmpmsinf = rmpms.GetRoomIDByRoomNo(stroomno[i]);
                    /* if rmpmsinf.RoomId == 0 -- log this */
                }


                if (strop[i].ToString() == "I")
                    BarCmdApicall(strlist[2], "1");
                else if (strop[i].ToString() == "O")
                    BarCmdApicall(strlist[2], "2");
                else if (strop[i].ToString() == "L")
                    BarCmdApicall(rmpmsinf.RoomId.ToString(), "2", true);
                else if (strop[i].ToString() == "U")
                    BarCmdApicall(rmpmsinf.RoomId.ToString(), "1", true);
            }

        }
        public void ChkinSave(PmsGuestProfileMesg pmsprofmsg)
        {
            Comretvalues cmret = new Comretvalues();
            RoomsOps rmpmssv = new RoomsOps(_appDflts);
            Room_new RmObj = new Room_new();
            RoomPmsInfo rmpmsinf = new RoomPmsInfo();
            string[] strlist;


                RmObj.RoomNumber = pmsprofmsg.RoomID;
                rmpmsinf.RmPms_NoOfGuest = pmsprofmsg.NumberOfGuests;                
                rmpmsinf.RmPms_AccNo = pmsprofmsg.ProfileNumber.ToString();
                rmpmsinf.RmPms_GuestProf = 1;            
                RmObj.PmsInfo = rmpmsinf;

                cmret = rmpmssv.SaveRoomPmsInfo_new(RmObj);
                strlist = SplitString(cmret.Comm_ErrorDesc, 3);
                //BarCmdApicall(strlist[2], "1");


        }
        //Need to move this helperepository -
        private String[] SplitString(string strtobesplit,int count)
        {
            String[] strlist = strtobesplit.Split('|', count,
              StringSplitOptions.RemoveEmptyEntries);

            return strlist;
        }

        private void BarCmdApicall (string strroomdid,string stsbcmdtyp)
        {
            FlexiBarStub4.barcommadapter.UDPFormatter udpFrmtr = new();
            S5NTP.BarCommandBsnsOps.BarCommandOps bmdops = new(_appDflts);
            BarCmdWrpr brcmdObj = new BarCmdWrpr();
            brcmdObj.BCW_RmIds = strroomdid;
            if (stsbcmdtyp == "1")
            {
                brcmdObj.BCW_CmdTyp = "SecurityUnlock"; // if stsbcmdtyp == 1 SecurityUnlock
                brcmdObj.BCS_SubCmdType = "CheckIn";
            }
            else
            {
                brcmdObj.BCW_CmdTyp = "SecurityLock";
                brcmdObj.BCS_SubCmdType = "CheckOut";
            }           
            
            brcmdObj.Token = "jp50t2h51";
            brcmdObj.SessionId = "O4LoA+wSfXIfrRExCPA+yA==";
            brcmdObj.UserID = 123;
            brcmdObj.BCS_CmdSrc = "PMS";

            //bmdops.SendBarCommands(brcmdObj);
            udpFrmtr.SendBarCommands(brcmdObj);
            string strbrcmdwrpr = JsonConvert.SerializeObject(brcmdObj);
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": Mos10PMSIntf - BarCmdApicall " + strbrcmdwrpr, System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());

        }
        private void BarCmdApicall(string strroomdid, string stsbcmdtyp, bool blnlckuclk)
        {
            FlexiBarStub4.barcommadapter.UDPFormatter udpFrmtr = new();
            S5NTP.BarCommandBsnsOps.BarCommandOps bmdops = new(_appDflts);
            BarCmdWrpr brcmdObj = new BarCmdWrpr();
            brcmdObj.BCW_RmIds = strroomdid;
            if (stsbcmdtyp == "1")
            {
                brcmdObj.BCW_CmdTyp = "SecurityUnlock"; // if stsbcmdtyp == 1 SecurityUnlock
                brcmdObj.BCS_SubCmdType = "";
            }
            else
            {
                brcmdObj.BCW_CmdTyp = "SecurityLock";
                brcmdObj.BCS_SubCmdType = "";
            }

            brcmdObj.Token = "jp50t2h51";
            brcmdObj.SessionId = "O4LoA+wSfXIfrRExCPA+yA==";
            brcmdObj.UserID = 123;
            brcmdObj.BCS_CmdSrc = "PMS";

            //bmdops.SendBarCommands(brcmdObj);
            udpFrmtr.SendBarCommands(brcmdObj);
            string strbrcmdwrpr = JsonConvert.SerializeObject(brcmdObj);
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + ": Mos10PMSIntf - BarCmdApicall " + strbrcmdwrpr, System.Configuration.ConfigurationManager.AppSettings["TracePath"].ToString());

        }
        public static List<Sale> GetSalesData()
        {
            SaleOps saleOps = new(Helper.getConfig());
            Sale prodsl = new();
            List<Sale> LstSl = new List<Sale>();
            prodsl.SaleId = 0;
            LstSl = saleOps.GetSaleData(prodsl);
            return LstSl;
        }

        public  Comretvalues Updtonsndgsldt(Sale prodsl)
        {
            SaleOps saleOps = new(Helper.getConfig());
            Comretvalues cmrt = new();
            cmrt = saleOps.SaveSaleDetails(prodsl);
            return cmrt;
        }

        public void ChkinSave(OnQPmsCheckInMesg onqchkinmsg)
        {
            Comretvalues cmret = new Comretvalues();
            RoomsOps rmpmssv = new RoomsOps(_appDflts);
            Room_new RmObj = new();
            RoomPmsInfo rmpmsinf = new RoomPmsInfo();

            RmObj.RoomNumber = onqchkinmsg.RoomID.Trim();
            rmpmsinf.RmPms_CheckIn = Convert.ToDateTime(onqchkinmsg.CheckInTimeStamp);
            rmpmsinf.RmPms_CheckOut = DateTime.ParseExact(onqchkinmsg.ExpectedDeparture, "yyMMdd", CultureInfo.InvariantCulture);
            rmpmsinf.RmPms_NoOfGuest = 1;
            rmpmsinf.RmPms_PmsId = 0;
            rmpmsinf.RmPms_GuestNm = onqchkinmsg.GuestFirstName;
            rmpmsinf.RmPms_AccNo = onqchkinmsg.GuestID;
            rmpmsinf.RmPms_Sts = 1;
            RmObj.PmsInfo = rmpmsinf;
            cmret = rmpmssv.SaveRoomPmsInfo_new(RmObj);
            String[] strlist = SplitString(cmret.Comm_ErrorDesc, 3);
            string strroomdid = strlist[2];
            BarCmdApicall(strlist[2], "1");


        }
        public void ChkoutSave(OnQPmsCheckOutMesg onqchkoutmsg)
        {
            Comretvalues cmret = new Comretvalues();
            RoomsOps rmpmssv = new RoomsOps(_appDflts);
            Room_new RmObj = new();
            RoomPmsInfo rmpmsinf = new RoomPmsInfo();

            RmObj.RoomNumber = onqchkoutmsg.RoomID;
            rmpmsinf.RmPms_CheckOut = Convert.ToDateTime(onqchkoutmsg.CheckOutTimeStamp);
            rmpmsinf.RmPms_PmsId = 0;
            rmpmsinf.RmPms_GuestNm = "";
            rmpmsinf.RmPms_AccNo = onqchkoutmsg.GuestID;
            rmpmsinf.RmPms_Sts = 2;
            RmObj.PmsInfo = rmpmsinf;
            cmret = rmpmssv.SaveRoomPmsInfo_new(RmObj);
            String[] strlist = SplitString(cmret.Comm_ErrorDesc, 3);
            string strroomdid = strlist[2];
            BarCmdApicall(strlist[2], "2");
        }

        public void RoomMoveSave(OnQPmsRoomMoveMesg onqpmsrmmove)
        {
            Comretvalues cmret = new Comretvalues();
            RoomsOps rmpmssv = new RoomsOps(_appDflts);
            Room_new RmObj = new Room_new();
            Room_new RmObjCheckIn = new Room_new();
            RmObjCheckIn.PmsInfo = new RoomPmsInfo();
            RmObjCheckIn = rmpmssv.GetIndividualRoomDtlsByRoomNo(onqpmsrmmove.OldRoomNumber);
            RoomPmsInfo rmpmsinf = new RoomPmsInfo();

            RmObj.RoomNumber = onqpmsrmmove.OldRoomNumber;
            rmpmsinf.RmPms_CheckOut = Convert.ToDateTime(onqpmsrmmove.RoomMoveDate);
            rmpmsinf.RmPms_PmsId = 0;
            rmpmsinf.RmPms_GuestNm = "";
            rmpmsinf.RmPms_AccNo = onqpmsrmmove.GuestID;
            rmpmsinf.RmPms_Sts = 2;
            RmObj.PmsInfo = rmpmsinf;
            cmret = rmpmssv.SaveRoomPmsInfo_new(RmObj);
            String[] strlist = SplitString(cmret.Comm_ErrorDesc, 3);
            string strroomdid = strlist[2];
            BarCmdApicall(strlist[2], "2");


            RmObj = new Room_new();
            rmpmsinf = new RoomPmsInfo();

            RmObj.RoomNumber = onqpmsrmmove.RoomID.Trim();
            rmpmsinf.RmPms_CheckIn = Convert.ToDateTime(onqpmsrmmove.RoomMoveDate);
            rmpmsinf.RmPms_CheckOut = RmObjCheckIn.PmsInfo.RmPms_CheckOut;
            rmpmsinf.RmPms_NoOfGuest = 1;
            rmpmsinf.RmPms_PmsId = 0;
            rmpmsinf.RmPms_GuestNm = RmObjCheckIn.PmsInfo.RmPms_GuestNm;
            rmpmsinf.RmPms_AccNo = RmObjCheckIn.PmsInfo.RmPms_AccNo;
            rmpmsinf.RmPms_Sts = 1;
            RmObj.PmsInfo = rmpmsinf;
            cmret = rmpmssv.SaveRoomPmsInfo_new(RmObj);
            strlist = SplitString(cmret.Comm_ErrorDesc, 3);
            strroomdid = strlist[2];
            BarCmdApicall(strlist[2], "1");
        }
    }
}
