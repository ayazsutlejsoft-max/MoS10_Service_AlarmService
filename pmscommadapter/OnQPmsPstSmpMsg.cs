// Version update - Build 1.23 ONQ
using FlexiBarStub4.flexibar.pmscommadapter;
using FlexiBarStub4.utility;
using System.Net.Http.Formatting;
using System.Text;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public class OnQPmsPstSmpMsg : PmsMesg
    {
        public const int MESG_SIZE = 256;
        protected internal string myDate { get; set; }
        protected internal string myDialedDigits { get; set; }
        protected internal string myDuration { get; set; }
        protected internal string myMinibarArticle { get; set; }
        protected internal string myNumberOfArticles { get; set; }
        protected internal string myPostingType { get; set; }
        protected internal string myRoomNumber { get; set; }
        protected internal string mySalesOutlet { get; set; }
        protected internal string myTotalPostingAmount { get; set; }
        protected internal string myTime { get; set; }
        protected internal string? myCheckNumber { get; set; }
        protected internal string? myClearText { get; set; }
        protected internal string? myDiscount { get; set; }
        protected internal string? myUserId { get; set; }
        protected internal string myPostingSequenceNumber { get; set; }
        protected internal string myPostingCallType { get; set; }
        protected internal string? myPaymentMethod { get; set; }
        protected internal string? mySubtotal { get; set; }
        protected internal string? myServiceCharge { get; set; }
        protected internal string? myServingTime { get; set; }
        protected internal string? myTableNumber { get; set; }
        protected internal string? myTax { get; set; }
        protected internal string? myTip { get; set; }
        protected internal string? myWorkstationId { get; set; }

        public OnQPmsPstSmpMsg()
        {

        }

        public OnQPmsPstSmpMsg(string date, string dialedDigits, string duration, string minibarArticle, string numberOfArticles, string postingType, string roomNumber, string salesOutlet, string totalPostingAmount, string time, string checkNumber, string clearText, string discount, string userId, string postingSequenceNumber, string postingCallType, string paymentMethod, string subtotal, string serviceCharge, string servingTime, string tableNumber, string tax, string tip, string workstationId)
        {
            myDate = date;
            myDialedDigits = dialedDigits;
            myDuration = duration;
            myMinibarArticle = minibarArticle;
            myNumberOfArticles = numberOfArticles;
            myPostingType = postingType;
            myRoomNumber = roomNumber;
            mySalesOutlet = salesOutlet;
            myTotalPostingAmount = totalPostingAmount;
            myTime = time;
            myCheckNumber = checkNumber;
            myClearText = clearText;
            myDiscount = discount;
            myUserId = userId;
            myPostingSequenceNumber = postingSequenceNumber;
            myPostingCallType = postingCallType;
            myPaymentMethod = paymentMethod;
            mySubtotal = subtotal;
            myServiceCharge = serviceCharge;
            myServingTime = servingTime;
            myTableNumber = tableNumber;
            myTax = tax;
            myTip = tip;
            myWorkstationId = workstationId;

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

        public virtual string DialedDigits
        {
            get
            {
                return myDialedDigits;
            }
            set
            {
                myDialedDigits = value;
            }
        }

        public virtual string Duration
        {
            get
            {
                return myDuration;
            }
            set
            {
                myDuration = value;
            }
        }

        public virtual string MinibarArticle
        {
            get
            {
                return myMinibarArticle;
            }
            set
            {
                myMinibarArticle = value;
            }
        }

        public virtual string NumberOfArticles
        {
            get
            {
                return myNumberOfArticles;
            }
            set
            {
                myNumberOfArticles = value;
            }
        }

        public virtual string PostingType
        {
            get
            {
                return myPostingType;
            }
            set
            {
                myPostingType = value;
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

        public virtual string TotalPostingAmount
        {
            get
            {
                return myTotalPostingAmount;
            }
            set
            {
                myTotalPostingAmount = value;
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

        public virtual string Discount
        {
            get
            {
                return myDiscount;
            }
            set
            {
                myDiscount = value;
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
                myUserId = value;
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

        public virtual string PostingCallType
        {
            get
            {
                return myPostingCallType;
            }
            set
            {
                myPostingCallType = value;
            }
        }

        public virtual string PaymentMethod
        {
            get
            {
                return myPaymentMethod;
            }
            set
            {
                myPaymentMethod = value;
            }
        }

        public virtual string Subtotal
        {
            get
            {
                return mySubtotal;
            }
            set
            {
                mySubtotal = value;
            }
        }

        public virtual string ServiceCharge
        {
            get
            {
                return myServiceCharge;
            }
            set
            {
                myServiceCharge = value;
            }
        }

        public virtual string ServingTime
        {
            get
            {
                return myServingTime;
            }
            set
            {
                myServingTime = value;
            }
        }

        public virtual string TableNumber
        {
            get
            {
                return myTableNumber;
            }
            set
            {
                myTableNumber = value;
            }
        }

        public virtual string Tax
        {
            get
            {
                return myTax;
            }
            set
            {
                myTax = value;
            }
        }

        public virtual string Tip
        {
            get
            {
                return myTip;
            }
            set
            {
                myTip = value;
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

        public override string ToString()
        {
            return "OnQPmsPstSmpMsg:" + " date=" + myDate + " dialedDigits=" + myDialedDigits + " duration=" + myDuration + " minibarArticle=" + myMinibarArticle + " numberOfArticles=" + myNumberOfArticles + " postingType=" + myPostingType + " roomNumber=" + myRoomNumber + " salesOutlet=" + mySalesOutlet + " totalPostingAmount=" + myTotalPostingAmount + " time=" + myTime + " checkNumber=" + myCheckNumber + " clearText=" + myClearText + " discount=" + myDiscount + " userId=" + myUserId + " postingSequenceNumber=" + myPostingSequenceNumber + " postingCallType=" + myPostingCallType + " paymentMethod=" + myPaymentMethod + " subtotal=" + mySubtotal + " serviceCharge=" + myServiceCharge + " servingTime=" + myServingTime + " tableNumber=" + myTableNumber + " tax=" + myTax + " tip=" + myTip + " workstationId=" + myWorkstationId;
        }


        public static OnQPmsPstSmpMsg decode(sbyte[] data, int offset, int size)
        {

            OnQPmsPstSmpMsg? ret = null;

            if (size == 256 || offset >= 0 || data.Length >= offset + size)
            {
                if (data[offset] == 2 && data[offset + 1] == 80)
                {
                    ret = new();

                    string strbytevalue = StringHelper.NewString(data, offset, size).TrimStart(new Char[] { '0' });
                    string[] bufferarray = strbytevalue.Split('|');
                    foreach (string strvalue in bufferarray)
                    {                      //strvalue
                        string strvaluestr = strvalue.Trim().Substring(0, 2);

                        switch (strvaluestr)
                        {
                            case "DA":
                                ret.Date = Formats.removeFlagOnq(strvalue); ;
                                break;
                            case "DD":
                                ret.DialedDigits = Formats.removeFlagOnq(strvalue);
                                break;
                            case "DU":
                                ret.Duration = Formats.removeFlagOnq(strvalue);
                                break;
                            case "MA":
                                ret.MinibarArticle = Formats.removeFlagOnq(strvalue);
                                break;
                            case "M#":
                                ret.NumberOfArticles = Formats.removeFlagOnq(strvalue);
                                break;
                            case "PT":
                                ret.PostingType = Formats.removeFlagOnq(strvalue);
                                break;
                            case "RN":
                                ret.RoomNumber = Formats.removeFlagOnq(strvalue);
                                break;
                            case "SO":
                                ret.SalesOutlet = Formats.removeFlagOnq(strvalue);
                                break;
                            case "TA":
                                ret.TotalPostingAmount = Formats.removeFlagOnq(strvalue);
                                break;
                            case "TI":
                                ret.Time = Formats.removeFlagOnq(strvalue);
                                break;
                            case "C#":
                                ret.CheckNumber = Formats.removeFlagOnq(strvalue);
                                break;
                            case "CT":
                                ret.ClearText = Formats.removeFlagOnq(strvalue);
                                break;
                            case "D1":
                            case "D2":
                            case "D3":
                            case "D4":
                            case "D5":
                            case "D6":
                            case "D7":
                            case "D8":
                            case "D9":
                            case "Da":
                            case "Db":
                            case "Dc":
                                ret.Discount = Formats.removeFlagOnq(strvalue);
                                break;
                            case "ID":
                                ret.UserId = Formats.removeFlagOnq(strvalue);
                                break;
                            case "P#":
                                ret.PostingSequenceNumber = Formats.removeFlagOnq(strvalue);
                                break;
                            case "PC":
                                ret.PostingCallType = Formats.removeFlagOnq(strvalue);
                                break;
                            case "PM":
                                ret.PaymentMethod = Formats.removeFlagOnq(strvalue);
                                break;
                            case "S1":
                            case "S2":
                            case "S3":
                            case "S4":
                            case "S5":
                            case "S6":
                            case "S7":
                            case "S8":
                            case "S9":
                            case "Sa":
                            case "Sb":
                            case "Sc":
                                ret.Subtotal = Formats.removeFlagOnq(strvalue);
                                break;
                            case "SC":
                                ret.ServiceCharge = Formats.removeFlagOnq(strvalue);
                                break;
                            case "ST":
                                ret.ServingTime = Formats.removeFlagOnq(strvalue);
                                break;
                            case "T#":
                                ret.TableNumber = Formats.removeFlagOnq(strvalue);
                                break;
                            case "T1":
                            case "T2":
                            case "T3":
                            case "T4":
                            case "T5":
                            case "T6":
                            case "T7":
                            case "T8":
                            case "T9":
                            case "Ta":
                            case "Tb":
                            case "Tc":
                                ret.Tax = Formats.removeFlagOnq(strvalue);
                                break;
                            case "TP":
                                ret.Tip = Formats.removeFlagOnq(strvalue);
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

            int offset = 0;
            StringBuilder strbuild = new();

            buffer[offset++] = STX;

            strbuild.Append("PS|");
            strbuild.Append("DA" + myDate + "|");
            strbuild.Append("DD" + myDialedDigits + "|");
            strbuild.Append("DU" + myDuration + "|");
            strbuild.Append("MA" + myMinibarArticle + "|");
            strbuild.Append("M#" + myNumberOfArticles + "|");
            strbuild.Append("PT" + myPostingType + "|");
            strbuild.Append("RN" + myRoomNumber + "|");
            strbuild.Append("SO" + mySalesOutlet + "|");
            strbuild.Append("TA" + myTotalPostingAmount + "|");
            strbuild.Append("TI" + myTime + "|");
            strbuild.Append("C#" + myCheckNumber + "|");
            strbuild.Append("CT" + myClearText + "|");
            strbuild.Append("D4" + myDiscount + "|");
            strbuild.Append("ID" + myUserId + "|");
            strbuild.Append("P#" + myPostingSequenceNumber + "|");
            strbuild.Append("PM" + myPaymentMethod + "|");
            strbuild.Append("Sa" + mySubtotal + "|");
            strbuild.Append("SC" + myServiceCharge + "|");
            strbuild.Append("ST" + myServingTime + "|");
            strbuild.Append("T#" + myTableNumber + "|");
            strbuild.Append("T3" + myTax + "|");
            strbuild.Append("TP" + myTip + "|");
            strbuild.Append("WS" + myWorkstationId + "|");

            setBytes(buffer, offset, strbuild.ToString());
            offset = strbuild.ToString().Length + offset + 1;

            buffer[offset] = ETX;

            return MESG_SIZE;
        }

    }

}
