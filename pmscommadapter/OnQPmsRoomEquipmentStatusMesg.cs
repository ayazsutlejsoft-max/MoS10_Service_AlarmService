// Version update - Build 1.23 ONQ
using FlexiBarStub4.flexibar.pmscommadapter;
using Microsoft.VisualStudio.Services.CircuitBreaker;
using FlexiBarStub4.utility;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public class OnQPmsRoomEquipmentStatusMesg: PmsMesg
    {

        protected internal const int MESG_SIZE = 90;

        protected internal string? myRoomID;

        protected internal string? myGuestId;

        protected internal string? myRoomStatus;

        protected internal string? myMinibarRights;

        protected internal string? myClassOfService;

        protected internal string? myClearText;

        protected internal string? myMessageLightStatus;

        protected internal string? myTvRights;

        protected internal string? myVoiceMail;

        public OnQPmsRoomEquipmentStatusMesg(string roomID, string guestID, string minibarRights, string tvRights, string workstationID,string classofService,string clearText,string messagelightStatus,string voiceMail,string roomStatus)
        {
            myRoomID = roomID;
            myGuestId = guestID;
            myMinibarRights = minibarRights;
            myTvRights = tvRights;
            myClassOfService = classofService;
            myClearText = clearText;
            myMessageLightStatus = messagelightStatus;
            myVoiceMail = voiceMail;
            myRoomStatus = roomStatus;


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

        public virtual string? RoomStatus
        {
            get
            {
                return myRoomStatus;

            }
            set
            {
                myRoomStatus = value;
            }
        }



        public virtual string? MinibarRights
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

        

        public virtual string? TvRights
        {
            get { return myTvRights; }
            set
            {
                myTvRights = value;
            }
        }



        public virtual string? ClassOfService
        {
            get { return myClassOfService; }
            set
            {
                myClassOfService = value;
            }
        }

        public virtual string? ClearText
        {
            get { return myClearText; }
            set
            {
                myClearText = value;
            }
        }

        public virtual string? MessageLightStatus
        {
            get { return myMessageLightStatus; }
            set
            {
                myMessageLightStatus = value;
            }
        }

        public virtual string? VoiceMail
        {
            get { return myVoiceMail; }
            set
            {
                myVoiceMail = value;
            }
        }

        public override string ToString()
        {
            return "OnQPmsRoomEquipmentStatusMesg:" + " roomID=" + myRoomID + " guestId=" + myGuestId + " minibarRights=" + myMinibarRights + " tvRights=" + myTvRights + " classOfService=" + myClassOfService + " clearText=" + myClearText + " messageLightStatus=" + myMessageLightStatus + " myVoiceMail=" + myVoiceMail + " roomStatus=" + myRoomStatus;
        }

        public OnQPmsRoomEquipmentStatusMesg()
        {

        }

        public static OnQPmsRoomEquipmentStatusMesg decode(sbyte[] data, int offset, int size)
        {

            OnQPmsRoomEquipmentStatusMesg? ret = null;

            if (size == 90 || offset >= 0 || data.Length >= offset + size)
            {
                if (data[offset] == 82 && data[offset+1] == 69)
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
                                    ret.RoomID = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "G#":
                                    ret.GuestID = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "ML":
                                    ret.MessageLightStatus = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "CS":
                                    ret.ClassOfService = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "VM":
                                    ret.VoiceMail = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "RS":
                                    ret.RoomStatus = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "MR":
                                    ret.MinibarRights = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "TV":
                                    ret.TvRights = Formats.removeFlagOnq(strvalue);
                                    break;
                                case "CT":
                                    ret.ClearText = Formats.removeFlagOnq(strvalue);
                                    break;
                                    //ret.RoomID = str2.Contains("RN").ToString();
                                    //ret.GuestID = str2.Contains("G#").ToString();
                                    //ret.MessageLightStatus = str2.Contains("ML").ToString();
                                    //ret.ClassOfService = str2.Contains("CS").ToString();
                                    //ret.VoiceMail = str2.Contains("VM").ToString();
                                    //ret.RoomStatus = str2.Contains("RS").ToString();
                                    //ret.MinibarRights = str2.Contains("MR").ToString();
                                    //ret.TvRights = str2.Contains("TV").ToString();

                            }
                        }
                    }

                }

            }
            return ret;
        }

        public override int encode(sbyte[] buffer)
        {
            int offset = 0;

            return offset;
        }
    }
}
