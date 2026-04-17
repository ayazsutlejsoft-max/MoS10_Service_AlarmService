// Version update - Build 1.23 ONQ
using FlexiBarStub4.flexibar.pmscommadapter;
using FlexiBarStub4.utility;
using System.Globalization;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public class OnQPmsInfoNameChangeMesg: PmsMesg
    {
        protected internal const int MESG_SIZE = 256;
        protected internal string? myRoomID;

        protected internal string? myGuestId;

        protected internal string? myGuestFirstName;

        protected internal string? myCheckInTimeStamp;

        protected internal string? myExpectedDeparture;

        protected internal string? myGuestGroupNumber;

        protected internal string? myGuestLanguage;

        protected internal string? myGuestArrivalDate;

        protected internal string? myUserDefinableFields;

        protected internal string? myShareFlags;

        protected internal string? myGuestTitle;

        protected internal string? myGuestVIPStatus;

        protected internal string? myMinibarRights;

        protected internal string? myNoPostStatus;

        protected internal string? myTime;

        protected internal string? myTvRights;

        protected internal string? myWorkstationID;

        protected internal string? myGuestName;


        public OnQPmsInfoNameChangeMesg(string roomID, string guestID, string guestfirstName, string guestName, string checkInTimeStamp, string expectedDeparture, string guestgroupNumber, string guestLanguage, string guestarrivalDate, string userdefinableFields, string shareFlags, string guestTitle, string guestvipStatus, string minibarRights, string nopostStatus, string time, string tvRights, string workstationID)
        {
            myRoomID = roomID;
            myGuestId = guestID;
            myGuestFirstName = guestfirstName;
            myGuestName = guestName;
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
            myTime = time;
            myTvRights = tvRights;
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

        public virtual string? GuestFirstName
        {
            get { return myGuestFirstName; }
            set { myGuestFirstName = value; }
        }

        public virtual string? GuestName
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

        public virtual string? CheckInTimeStamp
        {
            get { return myCheckInTimeStamp; }
            set { myCheckInTimeStamp = value; }
        }

        public virtual string? ExpectedDeparture
        {
            get { return myExpectedDeparture; }
            set
            {
                myExpectedDeparture = value;
            }
        }

        public virtual string? GuestGroupNumber
        {
            get { return myGuestGroupNumber; }
            set
            {
                myGuestGroupNumber = value;
            }
        }

        public virtual string? GuestLanguage
        {
            get { return myGuestLanguage; }
            set
            {
                myGuestLanguage = value;
            }
        }

        public virtual string? GuestArrivalDate
        {
            get { return myGuestArrivalDate; }
            set
            {
                myGuestArrivalDate = value;
            }
        }

        public virtual string? UserDefinableFields
        {
            get { return myUserDefinableFields; }
            set
            {
                myUserDefinableFields = value;
            }
        }

        public virtual string? ShareFlags
        {
            get { return myShareFlags; }
            set
            {
                myShareFlags = value;
            }
        }

        public virtual string? GuestTitle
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

        public virtual string? GuestVipStatus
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

        public virtual string? NoPostStatus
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

        public virtual string? Time
        {
            get { return myTime; }
            set
            {
                myTime = value;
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

        public virtual string? WorkStationID
        {
            get { return myWorkstationID; }
            set
            {
                myWorkstationID = value;
            }
        }

        public override string ToString()
        {
            return "OnQPmsInfoNameChangeMesg:" + " roomID=" + myRoomID + " guestId=" + myGuestId + " guestFirstName=" + myGuestFirstName + " guestName" + myGuestName + " checkIn=" + myCheckInTimeStamp + " expectedDeparture=" + myExpectedDeparture + " guestGroupNumber=" + myGuestGroupNumber
                + " guestLanguage=" + myGuestLanguage + " guestArrivalDate=" + myGuestArrivalDate +
                " userDefinableFields=" + myUserDefinableFields + " shareFlags=" + myShareFlags +
                " guestTitle=" + myGuestTitle + " guestVIPStatus=" + myGuestVIPStatus + " minibarRights=" + myMinibarRights + " noPostStatus=" + myNoPostStatus + " tvRights=" + myTvRights + " workStationID=" + myWorkstationID;
        }

        public OnQPmsInfoNameChangeMesg()
        {

        }

        public static OnQPmsInfoNameChangeMesg decode(sbyte[] data, int offset, int size)
        {

            OnQPmsInfoNameChangeMesg? ret = null;

            if (size == 256 || offset >= 0 || data.Length >= offset + size)
            {
                if (data[offset] == 71 && data[offset+1] == 67)
                {
                    ret = new();

                    string strbytevalue = StringHelper.NewString(data, offset, size).TrimStart(new Char[] { '0' });
                    if (!strbytevalue.Contains("|RO"))
                    {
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
                                    case "GS":
                                        ret.ShareFlags = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "DA":
                                        ret.CheckInTimeStamp = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "TI":
                                        ret.Time = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "GA":
                                        ret.GuestArrivalDate = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "GD":
                                        ret.ExpectedDeparture = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "GF":
                                        ret.GuestFirstName = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "GG":
                                        ret.GuestGroupNumber = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "GL":
                                        ret.GuestLanguage = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "GN":
                                        ret.GuestName = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "GT":
                                        ret.GuestTitle = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "GV":
                                        ret.GuestVipStatus = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "MR":
                                        ret.MinibarRights = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "TV":
                                        ret.TvRights = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "NP":
                                        ret.NoPostStatus = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "WS":
                                        ret.WorkStationID = Formats.removeFlagOnq(strvalue);
                                        break;
                                    case "A0":
                                    case "A1":
                                    case "A2":
                                    case "A3":
                                    case "A4":
                                    case "A5":
                                    case "A6":
                                    case "A7":
                                    case "A8":
                                    case "A9":
                                        ret.UserDefinableFields = Formats.removeFlagOnq(strvalue);
                                        break;

                                }
                            }

                            //case "SF":
                            //    ret.SwapFlag = str2;
                            //    break;
                            //ret.RoomID = str2.Contains("RN").ToString();
                            //ret.GuestID = str2.Contains("G#").ToString();
                            //ret.GuestFirstName = str2.Contains("GN").ToString();
                            //ret.GuestLanguage = str2.Contains("GL").ToString();
                            //ret.GuestVipStatus = str2.Contains("GV").ToString();
                            //ret.GuestGroupNumber = str2.Contains("GG").ToString();
                            //ret.ShareFlags = str2.Contains("GS").ToString();

                        }
                        DateTime dateTime;
                        DateTime.TryParseExact(ret.CheckInTimeStamp + ret.Time, "yyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime);
                        ret.CheckInTimeStamp = dateTime.ToString();
                    }
                    else
                    {
                        ret = null;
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
