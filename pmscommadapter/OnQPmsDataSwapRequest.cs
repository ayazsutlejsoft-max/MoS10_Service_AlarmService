// Version update - Build 1.23 ONQ
using FlexiBarStub4.utility;
using NTPS5.BsnsOps.Model;
using System.Text;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    public class OnQPmsDataSwapRequest : PmsMesg
    {
        public const int MESG_SIZE = 256;

        protected internal string myDate { get; set; }
        protected internal string myTime { get; set; }

        OnQPmsDataSwapRequest()
        {

        }
        public OnQPmsDataSwapRequest(string date, string time)
        {
            myDate = date;
            myTime = time;
            //PmsStartupIntf.stopSaleTimer();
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


        public static OnQPmsDataSwapRequest decode(sbyte[] data, int offset, int size)
        {

            OnQPmsDataSwapRequest? ret = null;

            if (size == 256 || offset >= 0 || data.Length >= offset + size)
            {
                if (data[offset] == 68 && data[offset + 1] == 82)
                {
                    ret = new();

                    string strbytevalue = StringHelper.NewString(data, offset, size).TrimStart(new Char[] { '0' });
                    string[] bufferarray = strbytevalue.Split('|');
                    foreach (string strvalue in bufferarray)
                    {                      //strvalue
                        if (strvalue.Trim().Length > 1)
                        {
                            string strvaluestr = strvalue.Trim().Substring(0, 2);

                            switch (strvaluestr)
                            {
                                case "DA":
                                    ret.Date = Formats.removeFlagOnq(strvalue); ;
                                    break;
                                case "TI":
                                    ret.Time = Formats.removeFlagOnq(strvalue);
                                    break;
                            }
                        }
                    }
                    // KRTK - 16/05/2023
                    // We are stopping the sale timer as we received data resync message
		            //PmsStartupIntf.stopSaleTimer();
                }

            }
            return ret;
        }

        public override int encode(sbyte[] buffer)
        {

            int offset = 0;
            StringBuilder strbuild = new();

            buffer[offset++] = STX;

            strbuild.Append("DR|");
            strbuild.Append("DA" + myDate + "|");
            strbuild.Append("TI" + myTime + "|");

            setBytes(buffer, offset, strbuild.ToString());
            offset = strbuild.ToString().Length + offset + 1;

            buffer[offset] = ETX;

            return MESG_SIZE;
        }
    }
}
