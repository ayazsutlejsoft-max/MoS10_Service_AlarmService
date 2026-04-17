// Version update - Build 1.23 ONQ
using FlexiBarStub4.flexibar.pmscommadapter;
using NTPS5.BsnsOps.Model;
using S5NTP.ResourcesBsnsOps;
using System.Globalization;
using FlexiBarStub4.utility;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public class OnQPmsCheckInMesg : PmsMesg
    {
        protected internal const int MESG_SIZE = 159;

        protected internal string myRoomID;

        protected internal string myGuestId;

        protected internal string myGuestFirstName;

        protected internal string myCheckInTimeStamp;

        protected internal string myExpectedDeparture;

        protected internal string myGuestGroupNumber;

        protected internal string myGuestLanguage;

        protected internal string myGuestArrivalDate;

        protected internal string myUserDefinableFields;

        protected internal string myShareFlags;

        protected internal string myGuestTitle;

        protected internal string myGuestVIPStatus;

        protected internal string myMinibarRights;

        protected internal string myNoPostStatus;

        protected internal string mySwapFlag;

        protected internal string myTime;

        protected internal string myTvRights;

        protected internal string myWorkstationID;

        //protected internal string myOldRoomNumber;

        //protected internal string myClassOfService;

        //protected internal string myClearText;

        //protected internal string myMessageLightStatus;

        //protected internal string myVoiceMail;

        public OnQPmsCheckInMesg(string roomID, string guestID, string guestfirstName, string checkInTimeStamp, string expectedDeparture, string guestgroupNumber, string guestLanguage, string guestarrivalDate, string userdefinableFields, string shareFlags, string guestTitle, string guestvipStatus, string minibarRights, string nopostStatus, string swapFlag, string time, string tvRights, string workstationID/*,string oldroomNumber,string classofService,string clearText,string messagelightStatus,string voiceMail*/)
        {
            myRoomID = roomID;
            myGuestId = guestID;
            myGuestFirstName = guestfirstName;
            myCheckInTimeStamp = checkInTimeStamp;
            myExpectedDeparture = expectedDeparture;
            myGuestGroupNumber = guestgroupNumber;
            myGuestLanguage = guestLanguage;
            myGuestArrivalDate = guestarrivalDate;
            myUserDefinableFields = userdefinableFields;
            myShareFlags = shareFlags;
            myGuestTitle = guestTitle;
            myGuestVIPStatus = guestvipStatus;
            myMinibarRights = minibarRights;
            myNoPostStatus = nopostStatus;
            mySwapFlag = swapFlag;
            myTime = time;
            myTvRights = tvRights;
            myWorkstationID = workstationID;
            //myOldRoomNumber        = oldroomNumber;
            //myClassOfService       = classofService;
            //myClearText            = clearText;
            //myMessageLightStatus   = messagelightStatus;
            //myVoiceMail            = voiceMail;


        }

        public virtual string RoomID
        {
            get
            {
                return myRoomID;
            }
            set
            {
                myRoomID = value;
            }
        }

        public virtual string GuestID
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

        public virtual string GuestFirstName
        {
            get { return myGuestFirstName; }
            set { myGuestFirstName = value; }
        }

        public virtual string CheckInTimeStamp
        {
            get { return myCheckInTimeStamp; }
            set { myCheckInTimeStamp = value; }
        }

        public virtual string ExpectedDeparture
        {
            get { return myExpectedDeparture; }
            set
            {
                myExpectedDeparture = value;
            }
        }

        public virtual string GuestGroupNumber
        {
            get { return myGuestGroupNumber; }
            set
            {
                myGuestGroupNumber = value;
            }
        }

        public virtual string GuestLanguage
        {
            get { return myGuestLanguage; }
            set
            {
                myGuestLanguage = value;
            }
        }

        public virtual string GuestArrivalDate
        {
            get { return myGuestArrivalDate; }
            set
            {
                myGuestArrivalDate = value;
            }
        }

        public virtual string UserDefinableFields
        {
            get { return myUserDefinableFields; }
            set
            {
                myUserDefinableFields = value;
            }
        }

        public virtual string ShareFlags
        {
            get { return myShareFlags; }
            set
            {
                myShareFlags = value;
            }
        }

        public virtual string GuestTitle
        {
            get
            {
                return myGuestTitle;
            }
            set
            {
                myGuestTitle = value;
            }
        }

        public virtual string GuestVipStatus
        {
            get
            {
                return myGuestVIPStatus;
            }
            set
            {
                myGuestVIPStatus = value;
            }
        }

        public virtual string MinibarRights
        {
            get
            {
                return myMinibarRights;
            }
            set
            {
                myMinibarRights = value;
            }

        }

        public virtual string NoPostStatus
        {
            get
            {
                return myNoPostStatus;
            }
            set
            {
                myNoPostStatus = value;
            }
        }

        public virtual string SwapFlag
        {
            get
            {
                return mySwapFlag;
            }
            set { mySwapFlag = value; }
        }

        public virtual string Time
        {
            get { return myTime; }
            set
            {
                myTime = value;
            }
        }

        public virtual string TvRights
        {
            get { return myTvRights; }
            set
            {
                myTvRights = value;
            }
        }

        public virtual string WorkStationID
        {
            get { return myWorkstationID; }
            set
            {
                myWorkstationID = value;
            }
        }

        //public virtual string OldRoomNumber
        //{
        //    get { return myOldRoomNumber; }
        //    set
        //    {
        //        myOldRoomNumber = value;
        //    }
        //}

        //public virtual string ClassOfService
        //{
        //    get { return myClassOfService; }
        //    set
        //    {
        //        myClassOfService = value;
        //    }
        //}

        //public virtual string ClearText
        //{
        //    get { return myClearText; }
        //    set
        //    {
        //        myClearText = value;
        //    }
        //}

        //public virtual string MessageLightStatus
        //{
        //    get { return myMessageLightStatus; }
        //    set
        //    {
        //        myMessageLightStatus = value;
        //    }
        //}

        //public virtual string VoiceMail
        //{
        //    get { return myVoiceMail; }
        //    set
        //    {
        //        myVoiceMail = value;
        //    }
        //}

        public override string ToString()
        {
            return "OnQPmsCheckInMesg:" + " roomID=" + myRoomID + " guestId=" + myGuestId + " guestFirstName=" + myGuestFirstName + " checkIn=" + myCheckInTimeStamp + " expectedDeparture=" + myExpectedDeparture + " guestGroupNumber=" + myGuestGroupNumber
                + "guestLanguage=" + myGuestLanguage + "guestArrivalDate=" + myGuestArrivalDate +
                "userDefinableFields=" + myUserDefinableFields + "shareFlags=" + myShareFlags +
                "guestTitle=" + myGuestTitle + "guestVIPStatus=" + myGuestVIPStatus + "minibarRights=" + myMinibarRights + "noPostStatus=" + myNoPostStatus + "swapFlag=" + mySwapFlag + "time=" + myTime + "tvRights=" + myTvRights + "workStationID=" + myWorkstationID /*+ "oldRoomNumber=" + myOldRoomNumber + "classOfService=" + myClassOfService + "clearText=" + myClearText + "messageLightStatus=" + myMessageLightStatus + "myVoiceMail=" + myVoiceMail*/;
        }

        //public static PmsWebMesg handleMessage(OnQPmsCheckInMesg mcspmchkinrmsg, string mybytesstring)
        //{
        //    //recvstrmflg = "I";
        //    PMSDBConnector pmsdbcon = new();
        //    string recvchkincout = mcspmchkinrmsg.RoomID + "|" + mcspmchkinrmsg.GuestID + "|" + mcspmchkinrmsg.GuestFirstName + "|" + mcspmchkinrmsg.CheckInTimeStamp + "|" + mcspmchkinrmsg.ExpectedDeparture + "|" + mcspmchkinrmsg.GuestGroupNumber + "|" +
        //        mcspmchkinrmsg.GuestLanguage + "|" + mcspmchkinrmsg.GuestArrivalDate + "|" + mcspmchkinrmsg.UserDefinableFields + "|" + mcspmchkinrmsg.ShareFlags + "|" + mcspmchkinrmsg.GuestTitle + "|" + mcspmchkinrmsg.GuestVipStatus + "|" + mcspmchkinrmsg.MinibarRights + "|" + mcspmchkinrmsg.NoPostStatus + "|" + mcspmchkinrmsg.SwapFlag + "|" + mcspmchkinrmsg.Time + "|" + mcspmchkinrmsg.TvRights + "|" + mcspmchkinrmsg.WorkStationID + "|" + mcspmchkinrmsg.OldRoomNumber + "|" + mcspmchkinrmsg.ClassOfService + "|" + mcspmchkinrmsg.ClearText + "|" + mcspmchkinrmsg.MessageLightStatus + "|" + mcspmchkinrmsg.VoiceMail;
        //    PMSLog objpmslog = new();
        //    objpmslog.PMSLOG_Bytes = mybytesstring;
        //    objpmslog.PMSLOG_Data = recvchkincout;
        //    objpmslog.PMSLOG_CmdTyp = (int)PMSCmdTyp.Checkin;
        //    objpmslog.PMSLOG_SentBy = 2;
        //    Helper.WriteToFile(DateTime.Now.ToLocalTime() + " --- " + recvchkincout + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());
        //    //pmsdbcon.ChkinSave(mcspmchkinrmsg);
        //    //pmsdbcon.PMSLogSave(objpmslog, "PMS: ");

        //    PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();

        //    return nullMsg;
        //}

        public OnQPmsCheckInMesg()
        {

        }

        public static OnQPmsCheckInMesg decode(sbyte[] data, int offset, int size)
        {

            OnQPmsCheckInMesg? ret = null;

            if (size == 159 || offset >= 0 || data.Length >= offset + size)
            {
                if (data[offset] == 71 && data[offset + 1] == 73)
                {

                    ret = new();

                    //sbyte[] buffer = new sbyte[256];
                    //buffer[offset]=

                    // string str = data[offset].ToString();
                    //string strbytevalue = System.Text.Encoding.UTF8.GetString((byte[])(Array)data);
                    string strbytevalue = StringHelper.NewString(data, offset, size).TrimStart(new Char[] { '0' });
                    string[] bufferarray = strbytevalue.Split('|');

                    //KRTK - 23/05/2023 - Below if else block is added to check if the msg is part of dataswap
                    //If it is part of dataswap, we are not saving it
                    if (bufferarray.Contains("SF"))
                    {
                        PmsCommQueue.onqDataSwap = true;
                    }
                    else
                    {
                        PmsCommQueue.onqDataSwap = false;
                    }

                    string strvaluestr = string.Empty;
                    foreach (string strvalue in bufferarray)
                    {                      //strvalue

                        if (strvalue.Trim().Length > 1)
                        {
                            strvaluestr = string.Empty;
                            strvaluestr = strvalue.Trim().Substring(0, 2);                            

                            switch (strvaluestr)
                            {
                                case "RN":
                                    ret.RoomID = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "G#":
                                    ret.GuestID = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "GN":
                                    ret.GuestFirstName = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "GL":
                                    ret.GuestLanguage = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "GV":
                                    ret.GuestVipStatus = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "GG":
                                    ret.GuestGroupNumber = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "GS":
                                    ret.ShareFlags = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "GA":
                                    ret.GuestArrivalDate = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "TI":
                                    ret.Time = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "GD":
                                    ret.ExpectedDeparture = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "SF":
                                    ret.SwapFlag = strvalue;
                                    break;





                                    //}
                                    //ret.RoomID = str2.Contains("RN").ToString();
                                    //ret.GuestID = str2.Contains("G#").ToString();
                                    //ret.GuestFirstName = str2.Contains("GN").ToString();
                                    //ret.GuestLanguage = str2.Contains("GL").ToString();
                                    //ret.GuestVipStatus = str2.Contains("GV").ToString();
                                    //ret.GuestGroupNumber = str2.Contains("GG").ToString();
                                    //ret.ShareFlags = str2.Contains("GS").ToString();
                                    ////ret.OldRoomNumber = str2.Contains("RO").ToString();
                                    //ret.SwapFlag = str2.Contains("SF").ToString();
                            }
                        }

                    }

                    DateTime dateTime;
                    DateTime.TryParseExact(ret.GuestArrivalDate+ret.Time, "yyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime);
                    ret.CheckInTimeStamp = dateTime.ToString();
                        
                }

            }
            return ret;
        }

        public override int encode(sbyte[] buffer)
        {
            int offset = 0;

            return offset;
        }

        public static PmsWebMesg handleMessage(OnQPmsCheckInMesg onqchkinmsg, string mybytesstring)
        {
            //recvstrmflg = "I";
            PMSDBConnector pmsdbcon = new();
            string recvchkincout = onqchkinmsg.RoomID + "|" + onqchkinmsg.GuestID + "|" + onqchkinmsg.GuestFirstName + "|" + onqchkinmsg.CheckInTimeStamp + "|" + onqchkinmsg.ExpectedDeparture + "|";
            PMSLog objpmslog = new();
            objpmslog.PMSLOG_Bytes = mybytesstring;
            objpmslog.PMSLOG_Data = recvchkincout;
            objpmslog.PMSLOG_CmdTyp = (int)PMSCmdTyp.Checkin;
            objpmslog.PMSLOG_SentBy = 2;
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + recvchkincout + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());
            if (!(PmsCommQueue.onqDataSwap))
            {
                pmsdbcon.ChkinSave(onqchkinmsg);
            }
            //pmsdbcon.PMSLogSave(objpmslog, "PMS: ");

            PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();

            return nullMsg;
        }

    }
}
