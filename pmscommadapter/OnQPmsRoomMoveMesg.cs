// Version update - Build 1.23 ONQ
using FlexiBarStub4.flexibar.pmscommadapter;
using NTPS5.BsnsOps.Model;
using System.Collections;
using System.Globalization;
using FlexiBarStub4.utility;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public class OnQPmsRoomMoveMesg:PmsMesg
    {
        protected internal const int MESG_SIZE = 80;

        protected internal string? myRoomID;

        protected internal string? myGuestId;

        protected internal string? myShareFlags;

        protected internal string? myRoomMoveDate;

        protected internal string? myOldRoomNumber;

        protected internal string? myTime;

        protected internal string? myWorkstationID;




        public OnQPmsRoomMoveMesg(string roomID, string guestID,  string roomMoveDate, string shareFlags,  string time, string workstationID,string oldroomNumber)
        {
            myRoomID = roomID;
            myGuestId = guestID;
            myShareFlags = shareFlags;
            myRoomMoveDate = roomMoveDate;
            myOldRoomNumber = oldroomNumber;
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

        public virtual string? RoomMoveDate
        {
            get { return myRoomMoveDate; }
            set { myRoomMoveDate = value; }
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

        public virtual string? OldRoomNumber
        {
            get { return myOldRoomNumber; }
            set
            {
                myOldRoomNumber = value;
            }
        }

        public OnQPmsRoomMoveMesg()
        {

        }

        public static OnQPmsRoomMoveMesg decode(sbyte[] data, int offset, int size)
        {

            OnQPmsRoomMoveMesg? ret = null;

            if (size == 80 || offset >= 0 || data.Length >= offset + size)
            {
                if (data[offset] == 71 && data[offset+1] == 67)
                {
                    ret = new();

                    string strbytevalue = StringHelper.NewString(data, offset, size).TrimStart(new Char[] { '0' });
                    string[] bufferarray = strbytevalue.Split('|');
                    foreach (string strvalue in bufferarray)
                    {
                        if (strvalue.Trim().Length > 1)
                        {
                            string strvaluestr = strvalue.Trim().Substring(0, 2);

                            switch (strvaluestr)
                            {
                                case "RN":
                                    ret.RoomID = Formats.removeFlagOnq(strvalue); ;
                                    break;
                                case "G#":
                                    ret.GuestID = Formats.removeFlagOnq(strvalue); ;
                                    break;
                                case "GS":
                                    ret.ShareFlags = Formats.removeFlagOnq(strvalue); ;
                                    break;
                                case "RO":
                                    ret.OldRoomNumber = Formats.removeFlagOnq(strvalue); ;
                                    break;
                                case "DA":
                                    ret.RoomMoveDate = Formats.removeFlagOnq(strvalue); ;
                                    break;
                                case "TI":
                                    ret.Time = Formats.removeFlagOnq(strvalue); ;
                                    break;
                                case "WS":
                                    ret.WorkStationID = Formats.removeFlagOnq(strvalue); ;
                                    break;
                            }
                        }

                        //ret.RoomID = str2.Contains("RN").ToString();
                        //ret.GuestID = str2.Contains("G#").ToString();
                        //ret.ShareFlags = str2.Contains("GS").ToString();
                        //ret.OldRoomNumber = str2.Contains("RO").ToString();
                    }
                    DateTime dateTime;
                    DateTime.TryParseExact(ret.RoomMoveDate + ret.Time, "yyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime);
                    ret.RoomMoveDate = dateTime.ToString();
                }

            }
            
            return ret;
        }

        public override string ToString()
        {
            return "OnQPmsRoomMoveMesg:" + " roomID=" + myRoomID + " guestId=" + myGuestId  + " roomMoveDate=" + myRoomMoveDate + " shareFlags=" + myShareFlags 
               + " time=" + myTime +  " workStationID=" + myWorkstationID + " oldRoomNumber=" + myOldRoomNumber ;
        }

        public override int encode(sbyte[] buffer)
        {
            int offset = 0;

            return offset;
        }

        public static PmsWebMesg handleMessage(OnQPmsRoomMoveMesg onqrmmovemsg, string mybytesstring)
        {
            //recvstrmflg = "I";
            PMSDBConnector pmsdbcon = new();
            string recvchkincout = onqrmmovemsg.RoomID + "|" + onqrmmovemsg.GuestID + "|" + onqrmmovemsg.OldRoomNumber + "|" + onqrmmovemsg.RoomMoveDate + "|";
            PMSLog objpmslog = new();
            objpmslog.PMSLOG_Bytes = mybytesstring;
            objpmslog.PMSLOG_Data = recvchkincout;
            objpmslog.PMSLOG_CmdTyp = (int)PMSCmdTyp.Checkin;
            objpmslog.PMSLOG_SentBy = 2;
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + recvchkincout + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());
            pmsdbcon.RoomMoveSave(onqrmmovemsg);
            //pmsdbcon.PMSLogSave(objpmslog, "PMS: ");

            PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();

            return nullMsg;
        }
    }
}
