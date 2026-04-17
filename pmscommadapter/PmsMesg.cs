using FlexiBarStub4.flexibar.common;
using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using System.Globalization;

namespace FlexiBarStub4.flexibar.pmscommadapter
{

    /// RD - 9/9/2022 -  
    /// <summary>
    /// Superclass of all messages exchanged between PMS and the serial adapter.
    /// <br>    
    /// </summary>

    public abstract class PmsMesg : Sendable
    {

        internal PmsMesg()
        {
            myMesgTime = DateTime.Now.Ticks;// flexibar.utility.Clock.currentTimeMillis();
        }

        public const int STX = 0x02;
        public const int ETX = 0x03;
        public const int EOT = 0x04;
        public const int ENQ = 0x05;
        public const int ACK = 0x06;
        public const int NAK = 0x15;

        /// <summary>
        /// Logger instance for logging.
        /// </summary>
        //private static Logger ourLogger = Logger.getLogger("FlexiBarStub4.flexibar.pmscommadapter.PmsMesg");

        //RD 01/23/2023 -- 
        protected internal BlockingCollection<PmsMesg> myIncomingMessagesFromPMS_Queue = new();
        protected internal static BlockingCollection<PmsMesg> myOutgoingMessageToPMS_Queue = new();
        public static string controlChar(int b)
        {
            string res = "???";

            switch (b)
            {
                case STX:
                    res = "STX";
                    break;
                case ETX:
                    res = "ETX";
                    break;
                case ENQ:
                    res = "ENQ";
                    break;
                case ACK:
                    res = "ACK";
                    break;
                case NAK:
                    res = "NAK";
                    break;
            }

            return res;
        }

        public const int MAX_DATA_LENGTH = 78;
        public const int CMD_SIZE = 1;
        public const int SALE_NUMBER_SIZE = 5;
        public const int ITEM_NUMBER_SIZE = 2;
        public const int SALE_PRICE_SIZE = 7;
        public const int DESCRIPTION_SIZE = 20;
        public const int PRICE_CODE_SIZE = 3;
        public const int VERSION_SIZE = 2;
        public const int DATETM_SIZE = 12;
        public const int DATE_SIZE = 8;
        public const int FHDX_DATE_SIZE = 10;


        public const int CHARGE_TYPE_SIZE = 1;
        public const int CHARGE_POST_TYPE_SIZE = 1;
        public const int CHARGE_POST_FLAG_SIZE = 1;
        public const int ACCOUNTING_NUMBER_SIZE = 8;
        public const int FOLIO_NUMBER_SIZE = 1;
        public const int TIME_SIZE = 4;
        public const int PRODUCT_NUMBER_SIZE = 3;
        public const int CHARGE_AMOUNT_SIZE = 10;
        public const int CHEQUE_NO_SIZE = 8;
        

        public const int FRAMING_SIZE = 3; // STX ETX BCC
        

        // MUST be filled in before any PmsMesgs are created.
        private static int ourRoomIDSize=8;
        private static int ourGuestNameSize = 25;
        private static int ourNumberOfGuests = 2;
        private static int ourRoomIDFDXSize = 4;

        //For Encodoing of PMSMCSSALE for PMSSTUB RD 12/19/2022
        private static int ourAccountNumber = 8;
        private static int ourTimeofCharge = 4;
        private static int ourProductNumber = 3;
        private static int ourPriceInSmallestCurrencyUnit = 10;
        private static int ourSaleNumber = 3;
        private static string mybytesstring;
        internal static int RoomIDSize
        {
            get
            {
                return ourRoomIDSize;
            }
            set
            {
                //ourLogger.debug("roomIDSize=" + value);
                ourRoomIDSize = value;
            }
        }
        internal static int RoomIDFDXSize
        {
            get
            {
                return ourRoomIDFDXSize;
            }
            set
            {
                //ourLogger.debug("roomIDSize=" + value);
                ourRoomIDFDXSize = value;
            }

        }
        internal static int GuestNameSize
        {
            get
            {
                return ourGuestNameSize;
            }
            set
            {
                //ourLogger.debug("roomIDSize=" + value);
                ourGuestNameSize = value;
            }
        }

        internal static int NumberOfGuestsSize
        {
            get
            {
                return ourNumberOfGuests;
            }
            set
            {
                //ourLogger.debug("roomIDSize=" + value);
                ourNumberOfGuests = value;
            }
        }

        internal static int Enquiry
        {
            get
            {
                return ENQ;
            }
            
        }

        // Trims leading spaces and zeros, trailing spaces, from roomID
        internal static string trimRoomData(string roomdata)
        {
            if (PmsCommQueue.StripLeadingZeroes)
            {
                roomdata = Regex.Replace(roomdata, @"[^0-9a-zA-Z]+", "");
                return roomdata.Trim(new char[] { ' ', '0' });// Strings.Trim(roomID, new char[] { ' ', '0' }, new char[] { ' ' });
            }
            else
            {
                return roomdata.Trim(new char[] { ' ' });
            }

        }

        /// <returns> true if the BCC of the given bytes is zero. </returns>
        internal static bool bccOK(sbyte[] data, int offset, int size)
        {
            bool result = false;

            if (arrayOK(data, offset, size))
            {
                result = bcc(data, offset, size) == 0;
            }

            return result;
        }
        internal static int fcc(sbyte[] data, int size)
        {

            // store value of first character
            int ans = (data[2]);

            for (int i = 3; i < size; i++)
            {

                // Traverse String to find the XOR
                ans = (ans ^ ((data[i])));
            }

            // Return the XOR
            return ans;
        }
        /// <returns> the BCC of the given bytes. </returns>
        internal static int bcc(sbyte[] data, int offset, int size)
        {
            int result = 0;

            if (arrayOK(data, offset, size))
            {
                for (int i = 0; i < size; i++)
                {
                    result ^= data[offset + i];
                }
            }

            return (result & 0x00ff);
        }

        /// <returns> a (subclass of) PmsMesg if the given bytes are a valid PMS message,
        /// or null if not. The bytes do NOT include the framing and BCC characters (which
        /// have already been checked for validity). </returns>
        internal static PmsMesg fromBytes(sbyte[] data, int offset, int size)
        {
            PmsMesg m = null;

            if (arrayOK(data, offset, size))
            {
                if ((m = McsPmsRestartMesg.decode(data, offset, size)) != null ||
                    (m = McsPmsCheckInMesg.decode(data, offset, size)) != null || 
                    (m = McsPmsCheckOutMesg.decode(data, offset, size)) != null || 
                    (m = (PmsMesg)PmsRestartMesg.decode(data, offset, size)) != null || 
                    (m = (PmsMesg)PmsStartupMesg.decode(data, offset, size)) != null || 
                    (m = (PmsMesg)MarriottPmsStartupMesg.decode(data, offset, size)) != null || 
                    (m = (PmsMesg)PmsUpdateOrChangeMesg.decode(data, offset, size)) != null || 
                    (m = (PmsMesg)PmsSaleMesg.decode(data, offset, size)) != null || 
                    (m = (PmsMesg)PmsPriceCodeMesg.decode(data, offset, size)) != null || 
                    (m = (PmsMesg)PmsAllowanceMesg.decode(data, offset, size)) != null || 
                    (m = (PmsMesg)PmsGuestProfileMesg.decode(data, offset, size)) != null)
                {
                    // .. just for side effect ..
                }
                else
                {
                    //ourLogger.debug("recvd mesg not recognized: " + Formats.byteArrayToString(data, offset, size));
                }
            }
            else
            {
                //ourLogger.debug("arrayOK()=false");
            }

            return m;
        }

        /// <returns> a (subclass of) PmsMesg if the given bytes are a valid PMS message,
        /// or null if not. The bytes do NOT include the framing and BCC characters (which
        /// have already been checked for validity). </returns>
        internal static PmsMesg fromBytes(sbyte[] data, int offset, int size,bool blnONQ)
        {
            PmsMesg m = null;

            if (arrayOK(data, offset, size))
            {
                if ((m = OnQPmsCheckInMesg.decode(data, offset, size)) != null ||
                        (m = OnQPmsCheckOutMesg.decode(data, offset, size)) != null ||
                        (m = OnQPmsInfoNameChangeMesg.decode(data, offset, size)) != null ||
                        (m = OnQPmsRoomMoveMesg.decode(data, offset, size)) != null ||
                        (m = OnQPmsRoomEquipmentStatusMesg.decode(data, offset, size)) != null ||
                        (m = OnQPmsPstAnsMsg.decode(data, offset, size)) != null ||
                        (m = OnQPmsDataSwapRequest.decode(data, offset, size)) != null ||
                        (m = OnQPmsDataSwapStart.decode(data, offset, size)) != null ||
                        (m = OnQPmsDataSwapEnd.decode(data, offset, size)) != null)
                {
                    // .. just for side effect ..
                }
                else
                {
                    //ourLogger.debug("recvd mesg not recognized: " + Formats.byteArrayToString(data, offset, size));
                }
            }
            else
            {
                //ourLogger.debug("arrayOK()=false");
            }

            return m;
        }
        /// <summary>
        /// Generate the bytes of the PmsMesg in the given buffer, ready to send
        /// (i.e. with framing and BCC ready). </summary>
        /// <param name="buffer"> the place to put the bytes. </param>
        /// <returns> the number of bytes in the message (at offset zero),
        /// or zero if the buffer isn't big enough. </returns>
        public abstract int encode(sbyte[] buffer);

        internal static bool arrayOK(sbyte[] data, int offset, int size)
        {
            return data != null && offset >= 0 && size > 0 && offset + size <= data.Length;
        }

        /// <summary>
        /// Put the characters of src into dest[offset...]
        /// </summary>
        internal static void setBytes(sbyte[] dest, int offset, string src)
        {
            for (int i = 0; i < src.Length;  i++)
            {
                dest[offset + i] = (sbyte)src[i];
            }
        }


        /// <returns> the integer parsed from data[offset..offset+size-1] or -1 if
        /// it is not a valid positive decimal integer, of the form:
        /// <P> <integer> := <digit><digit>*
        /// <P> <digit> := '0' | '1' | .. | '9'
        /// <P> and X* means 'zero or more X'. </returns>
        internal static int parseInt(sbyte[] data, int offset, int size)
        {
            int result = 0;

            for (int i = 0; i < size; i++)
            {
                if ((sbyte)'0' <= data[offset + i] && data[offset + i] <= (sbyte)'9')
                {
                    result = result * 10 + (data[offset + i] - '0');
                }
                else
                {
                    result = -1;
                    break;
                }
            }

            return result;
        }

        /// <returns> the String parsed from data[offset..offset+size-1], of the form:
        /// <P> <string> := <any><notspace><space>*
        /// <P> <any> := any character in [0x20, 0x7e]
        /// <P> <notspace> := any character in [0x21, 0x7e]
        /// <P> <space> := 0x20
        /// <P> and X* means 'zero or more X'.
        /// <P> The returned string does NOT contain the (optional) trailing spaces.
        /// <P> If any invalid character is found, the result is null. </returns>
        internal static string parseString(sbyte[] data, int offset, int size)
        {
            int n = 0;

            for (int i = 0; i < size; i++)
            {
                sbyte b = data[offset + i];

                if (0x20 < b && b <= 0x7e)
                {
                    n++;
                }
                else
                {
                    break;
                }
            }

            return StringHelper.NewString(data, offset, n);
        }

        /// <returns> the Date parsed from data[offset..offset+9], assumed to be of the form:
        /// <P> YYMMDDhhmm
        /// <P> or null if it is not of that form. </returns>
        internal static DateTime parseDate(sbyte[] data, int offset)
        {            
            return DateTime.Parse(StringHelper.NewString(data, offset, DATE_SIZE)); ;// Formats.DT_SALE.parse(StringHelper.NewString(data, offset, DATE_SIZE), new ParsePosition(0));
        }
        /// <returns> the Date parsed from data[offset..offset+9], assumed to be of the form:
        /// <P> yyMMddHHmm
        /// <P> or null if it is not of that form. </returns>
        internal static DateTime parseDateFHDX(sbyte[] data, int offset)
        {
            return DateTime.ParseExact(StringHelper.NewString(data, offset, FHDX_DATE_SIZE), "yyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);            
        }
        private long myMesgTime;
        public virtual long MesgTime
        {
            get
            {
                return myMesgTime;
            }
        }

      

    }
}