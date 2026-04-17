// Version update - Build 1.23 ONQ
using FlexiBarStub4.flexibar.pmscommadapter;
using NTPS5.BsnsOps.Model.Events;
using NTPS5.BsnsOps.Model;
using System.Text;
using FlexiBarStub4.utility;
using FlexiBarStub4.DataOperations;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public class OnQPmsPstAnsMsg : PmsMesg
    {
        public const int MESG_SIZE = 256;

        protected internal string myAnswerStatus { get; set; }
        protected internal string? myClearText { get; set; }
        protected internal string myDate { get; set; }
        protected internal string myRoomNumber { get; set; }
        protected internal string myTime { get; set; }
        protected internal string? myCheckNumber { get; set; }
        protected internal string? myGuestId { get; set; }
        protected internal string? myGuestName { get; set; }
        protected internal string? myUserId { get; set; }
        protected internal string myPostingSequenceNumber { get; set; }
        protected internal string? mySalesOutlet { get; set; }
        protected internal string? myWorkstationId { get; set; }

        OnQPmsPstAnsMsg()
        {

        }
        public OnQPmsPstAnsMsg(string answerStatus, string clearText, string date, string roomNumber, string time,string checkNumber, string guestId, string guestName, string userId, string postringSequenceNumber, string salesOutlet, string workstationId)
        {
            myAnswerStatus = answerStatus;
            myClearText = clearText;
            myDate = date;
            myRoomNumber = roomNumber;
            myTime = time;
            myCheckNumber = checkNumber;
            myGuestId = guestId;
            myGuestName = guestName;
            myUserId = userId;
            myPostingSequenceNumber = postringSequenceNumber;
            mySalesOutlet = salesOutlet;
            myWorkstationId = workstationId;
        }

        public virtual string AnswerStatus
        {
            get
            {
                return myAnswerStatus;
            }
            set
            {
                myAnswerStatus = value;
            }
        }
        public virtual string ClearText
        {
            get
            {
                return myClearText;
            }
            set
            {
                myClearText = value;
            }
        }
        public virtual string Date
        {
            get
            {
                return myDate;
            }
            set
            {
                myDate = value;
            }
        }
        public virtual string RoomNumber
        {
            get
            {
                return myRoomNumber;
            }
            set
            {
                myRoomNumber = value;
            }
        }
        public virtual string Time
        {
            get
            {
                return myTime;
            }
            set
            {
                myTime = value;
            }
        }
        public virtual string CheckNumber
        {
            get
            {
                return myCheckNumber;
            }
            set
            {
                myCheckNumber = value;
            }
        }
        public virtual string GuestId
        {
            get
            {
                return myGuestId;
            }
            set
            {
                myGuestId = value;
            }
        }
        public virtual string GuestName
        {
            get
            {
                return myGuestName;
            }
            set
            {
                myGuestName = value;
            }
        }
        public virtual string UserId
        {
            get
            {
                return myUserId;
            }
            set
            {
                myDate = myUserId;
            }
        }
        public virtual string PostingSequenceNumber
        {
            get
            {
                return myPostingSequenceNumber;
            }
            set
            {
                myPostingSequenceNumber = value;
            }
        }
        public virtual string SalesOutlet
        {
            get
            {
                return mySalesOutlet;
            }
            set
            {
                mySalesOutlet = value;
            }
        }
        public virtual string WorkstationId
        {
            get
            {
                return myWorkstationId;
            }
            set
            {
                myWorkstationId = value;
            }
        }

        public static OnQPmsPstAnsMsg decode(sbyte[] data, int offset, int size)
        {

            OnQPmsPstAnsMsg? ret = null;

            if (size == 256 || offset >= 0 || data.Length >= offset + size)
            {
                if (data[offset] == 80 && data[offset+1] == 65)
                {
                    ret = new();

                    string strbytevalue = StringHelper.NewString(data, offset, size).TrimStart(new Char[] { '0' });
                    string[] bufferarray = strbytevalue.Split('|');
                    foreach (string strvalue in bufferarray)
                    {                      //strvalue
                        string strvaluestr = strvalue.Trim().Substring(0, 2);

                        switch (strvaluestr)
                        {
                            case "AS":
                                ret.AnswerStatus = Formats.removeFlagOnq(strvalue);
                                break;
                            case "CT":
                                ret.ClearText = Formats.removeFlagOnq(strvalue);
                                break;
                            case "DA":
                                ret.Date = Formats.removeFlagOnq(strvalue);
                                break;
                            case "RN":
                                ret.RoomNumber = Formats.removeFlagOnq(strvalue);
                                break;
                            case "TI":
                                ret.Time = Formats.removeFlagOnq(strvalue);
                                break;
                            case "C#":
                                ret.CheckNumber = Formats.removeFlagOnq(strvalue);
                                break;
                            case "G#":
                                ret.GuestId = Formats.removeFlagOnq(strvalue);
                                break;
                            case "GN":
                                ret.GuestName = Formats.removeFlagOnq(strvalue);
                                break;
                            case "ID":
                                ret.UserId = Formats.removeFlagOnq(strvalue);
                                break;
                            case "P#":
                                ret.PostingSequenceNumber = Formats.removeFlagOnq(strvalue);
                                break;
                            case "SO":
                                ret.SalesOutlet = Formats.removeFlagOnq(strvalue);
                                break;
                            case "WS":
                                ret.WorkstationId = Formats.removeFlagOnq(strvalue);
                                break;
                        }

                    }
                }

            }
            return ret;
        }

        public override int encode(sbyte[] buffer)
        {

            //int offset = 0;
            //StringBuilder strbuild = new();

            //buffer[offset++] = STX;

            //setBytes(buffer, offset, strbuild.ToString());
            //offset = strbuild.ToString().Length + offset + 1;

            //buffer[offset] = ETX;

            return MESG_SIZE;
        }

        public static PmsWebMesg handleMessage(string checkId)
        {
            //RD Commented 10/022/2022
            //LOGGER.debug("[PMSDEBUG - PMSACKPOSTEDCHECK - HANDLEMESSAGE]PmsAckPostedCheck :: handleMessage - Now changing sale " + checkId + " to posted.");
            //IList<McsCheck> checkList = null;
            //checkList = McsCheck.queryById(checkId);
            //IList<Sale> saleList = null;
            //foreach (McsCheck currentCheck in checkList)
            //{
            //	currentCheck.CheckStatus = McsCheck.STATUS_POSTED;
            //	currentCheck.DateStatusChanged = DateTime.Now;
            //	currentCheck.DatePostedPms = DateTime.Now;
            //	currentCheck.update();
            //	LOGGER.debug("[PMSDEBUG - PMSACKPOSTEDCHECK - HANDLEMESSAGE] McsCheck ID: " + checkId + " is now " + currentCheck.CheckStatus + " - " + currentCheck.DatePostedPms);
            //}
            //saleList = Sale.queryByMcsCheck(checkId);
            //foreach (Sale currentSale in saleList)
            //{
            //	currentSale.Status = Sale.STATUS_POSTED;
            //	currentSale.update();
            //	LOGGER.debug("[PMSDEBUG - PMSACKPOSTEDCHECK - HANDLEMESSAGE] Sale ID: " + checkId + " is now " + currentSale.Status);
            //}
            PMSDBConnector pmsdbcon = new();
            Sale sl = new();
            Comretvalues cmrt = new();

            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + int.Parse(checkId) + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());

            sl.SaleId = int.Parse(checkId);
            sl.Sale_PmsStatus = 1;
            cmrt = pmsdbcon.Updtonsndgsldt(sl);
            Device.saleCollectionFrPms.TryRemove(sl.SaleId, out Sale value);

            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + int.Parse(checkId) + " Comm Err Desc " + cmrt.Comm_ErrorDesc + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());

            PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();
            return nullMsg;
        }
    }
}
