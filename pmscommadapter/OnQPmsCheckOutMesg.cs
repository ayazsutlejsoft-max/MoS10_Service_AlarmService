// Version update - Build 1.23 ONQ
using FlexiBarStub4.flexibar.pmscommadapter;
using NTPS5.BsnsOps.Model;
using System.Globalization;
using FlexiBarStub4.utility;

namespace FlexiBarStub4.flexibar.pmscommadapter
{ 
    public class OnQPmsCheckOutMesg : PmsMesg
    {
        protected internal const int MESG_SIZE = 51;
        protected internal string? myRoomID;

        protected internal string? myGuestId;

        protected internal string? myCheckOutTimeStamp;

        protected internal string? myShareFlags;

        protected internal string? myTime;

        protected internal string? myWorkstationID;
        protected internal string mySwapFlag;



        public OnQPmsCheckOutMesg(string roomID, string guestID, string guestfirstName, string checkOutTimeStamp, string shareFlags,  string time, string tvRights, string workstationID)
        {
            myRoomID = roomID;
            myCheckOutTimeStamp = checkOutTimeStamp;
            myGuestId = guestID;
            myShareFlags = shareFlags;
            myTime = time;
            myWorkstationID = workstationID;


        }

        public virtual string? RoomID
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

        public virtual string? GuestID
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

        public virtual string? CheckOutTimeStamp
        {
            get { return myCheckOutTimeStamp; }
            set { myCheckOutTimeStamp = value; }
        }

        public virtual string? ShareFlags
        {
            get { return myShareFlags; }
            set
            {
                myShareFlags = value;
            }
        }

        public virtual string? Time
        {
            get { return myTime; }
            set
            {
                myTime = value;
            }
        }

        public virtual string? WorkStationID
        {
            get { return myWorkstationID; }
            set
            {
                myWorkstationID = value;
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
        public override string ToString()
        {
            return "OnQPmsCheckOutMesg:" + " roomID=" + myRoomID + " guestId=" + myGuestId + " checkOut=" + DateTime.Now.Ticks + "shareFlags=" + myShareFlags +
                 "time=" + myTime + "workStationID=" + myWorkstationID;
        }

        public OnQPmsCheckOutMesg()
        {

        }

        public static OnQPmsCheckOutMesg decode(sbyte[] data, int offset, int size)
        {

            OnQPmsCheckOutMesg? ret = null;

            if (size == 51 || offset >= 0 || data.Length >= offset + size)
            {
                if (data[offset] == 71 && data[offset + 1]==79)
                {
                    ret = new();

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

                    foreach (string strvalue in bufferarray)
                    {

                        if (strvalue.Trim().Length > 1)
                        {
                            string strvaluestr = string.Empty;
                            strvaluestr = strvalue.Trim().Substring(0, 2);

                            switch (strvaluestr)
                            {
                                case "RN":
                                    ret.RoomID = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "G#":
                                    ret.GuestID = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "GS":
                                    ret.ShareFlags = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "DA":
                                    ret.CheckOutTimeStamp = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "TI":
                                    ret.Time = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "SF":
                                    ret.SwapFlag = strvalue;
                                    break;

                            }
                        }

                        //ret.RoomID = str2.Contains("RN").ToString();
                        //ret.GuestID = str2.Contains("G#").ToString();
                        //ret.ShareFlags = str2.Contains("GS").ToString();
                    }
                    DateTime dateTime;
                    DateTime.TryParseExact(ret.CheckOutTimeStamp + ret.Time, "yyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime);
                    ret.CheckOutTimeStamp = dateTime.ToString();
                }

            }
            return ret;
        }

        public override int encode(sbyte[] buffer)
        {
            int offset = 0;

            return offset;
        }

        public static PmsWebMesg handleMessage(OnQPmsCheckOutMesg onqpmchkoutmsg, string mybytesstring)
        {
            PMSDBConnector pmsdbcon = new();
            PMSLog objpmslog = new();
            string recvchkincout = onqpmchkoutmsg.RoomID + "|" + onqpmchkoutmsg.GuestID + "|" + onqpmchkoutmsg.CheckOutTimeStamp + "|";
            objpmslog.PMSLOG_Bytes = mybytesstring;
            objpmslog.PMSLOG_Data = recvchkincout;
            objpmslog.PMSLOG_CmdTyp = (int)PMSCmdTyp.Checkin;
            objpmslog.PMSLOG_SentBy = 2;
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + recvchkincout + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());
            if (!(PmsCommQueue.onqDataSwap))
            {
                pmsdbcon.ChkoutSave(onqpmchkoutmsg);
            }

            PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();


            return nullMsg;
        }
    }
}
