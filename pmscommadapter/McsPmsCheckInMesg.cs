// Version update - Build 1.24
using FlexiBarStub4.flexibar.mesgs;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Sockets;
using NTPS5.BsnsOps.Model;
using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.utility;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022  

    /// <summary>
    /// Represents a checkin message in MCS protocol. Checkin can be received from
    /// PMS. 
    /// Based on legacy smartcube class from apetak
    /// </summary>

    public class McsPmsCheckInMesg : PmsMesg
	 {

		protected internal const int MESG_SIZE = 64 + 3;

		public static readonly char[] trimChars = new char[] {' '};

		protected internal string myRoomID;

		protected internal string myAccountNumber;

		protected internal string myGuestName;

		protected internal string myCheckInTimeStamp;

		protected internal string myExpectedDeparture;

		protected internal string myNumberOfGuests;


        /// <summary>
        /// Use <code>decode(byte[], int, int)</code> to create
        /// <code>McsPmsCheckInMesg</code>, or the other constructor to create
        /// dummy message, or
        /// </summary>
        /// <seealso cref= #decode(byte[], int, int) </seealso>
        public McsPmsCheckInMesg()
		{
		}

		/// <summary>
		/// Creates a dummy message. It is useful in case of old PMS communication.
		/// </summary>
		/// <param name="roomID">
		///            the only parameter which is not calculated here. </param>
		public McsPmsCheckInMesg(string roomID)
		{
			myRoomID = roomID;
			myAccountNumber = "123456789";
			myGuestName = "";
			myCheckInTimeStamp = DateTime.Now.ToShortDateString();
			myNumberOfGuests = "0";
		}

		/// <summary>
		/// Convenience constructor that passes in all six parameters and constructs 
		/// a message in one line. 
		/// </summary>
		/// <param name="roomID">
		///            the room number being checked in. </param>
		/// <param name="accountNumber"> 
		///			  the account checking into the room. </param>
		/// <param name="guestName">
		/// 			  name of the primary guest checking into the room. </param>
		/// <param name="checkInTimeStamp"> 
		///			  time stamp at which the checkin operation occurs. </param>
		/// <param name="expectedDeparture">
		///			  time stamp at which the customer is expected to leave. </param>
		/// <param name="numberOf"> Guests
		/// 			   the number of guests on this account checking to the room.  </param>
		public McsPmsCheckInMesg(string roomID, string accountNumber, string guestName, string checkInTimeStamp, string expectedDeparture, string numberOfGuests)
		{
			myRoomID = roomID;
			myAccountNumber = accountNumber;
			myGuestName = guestName;
			myCheckInTimeStamp = checkInTimeStamp;
			myExpectedDeparture = expectedDeparture;
			myNumberOfGuests = numberOfGuests;
		}


		/// <summary>
		/// Creates McsPmsCheckInMesg from byte[].
		/// </summary>
		/// <param name="data">
		///            the byte array contains message data. </param>
		/// <param name="offset">
		///            start point of message data. </param>
		/// <param name="size">
		///            size of message in byte array. </param>
		/// <returns> McsPmsCheckInMesg, or null if the given data is not a valid
		///         McsPmsCheckInMesg. </returns>
		public static McsPmsCheckInMesg decode(sbyte[] data, int offset, int size)
		{

			McsPmsCheckInMesg ret=null;

			if (size == 64 || offset >= 0 || data.Length >= offset + size)
			{
				if (data[offset] != 73)
				{
					return null;
				}
				else
				{
					ret = new McsPmsCheckInMesg();
                    ret.myRoomID = StringHelper.NewString(data, offset + 1, 8).TrimStart(new Char[] { '0' });
                    ret.myAccountNumber = Strings.Trim(StringHelper.NewString(data, offset + 9, 8)); 
					ret.myGuestName = Strings.Trim((StringHelper.NewString(data, offset + 17, 25)));
                    ret.myCheckInTimeStamp = StringHelper.NewString(data, offset + 42, 12);
                    ret.myExpectedDeparture = StringHelper.NewString(data, offset + 54, 8);
                    ret.myNumberOfGuests = trimRoomData(StringHelper.NewString(data, offset + 62, 2));

				}

			}
            return ret;
        }

        /// <summary>
        /// Generate the bytes of the PmsSaleMesg in the given buffer, ready to send
        /// (i.e. with framing and BCC ready).
		/// </summary>
        /// <param name="buffer"> the place to put the bytes. </param>
        /// <returns> the number of bytes in the message (at offset zero),
        /// or zero if the buffer isn't big enough. </returns>
        public override int encode(sbyte[] buffer)
        {
            if (buffer.Length < MESG_SIZE)
            {
                return 0;
            }

            int offset = 0;

            buffer[offset++] = PmsMesg.STX;
            buffer[offset++] = (sbyte)'I';

			setBytes(buffer, offset, RoomID.ToString());//;.TrimEnd('0')); 
            offset += PmsMesg.RoomIDSize;

            setBytes(buffer, offset, AccountNumber.ToString());//.TrimEnd('0'));
            offset += PmsMesg.RoomIDSize;          

            setBytes(buffer, offset, GuestName.ToString().TrimEnd('0'));
            offset += PmsMesg.GuestNameSize;

			setBytes(buffer, offset, NumberOfGuests.ToString());
            offset += PmsMesg.NumberOfGuestsSize;

            setBytes(buffer, offset, this.CheckInTimeStamp);
            offset += PmsMesg.DATETM_SIZE;

            setBytes(buffer, offset, this.ExpectedDeparture);
            offset += PmsMesg.DATE_SIZE;


            buffer[offset++] = McsPmsCheckInMesg.ETX;
            buffer[offset] = (sbyte)bcc(buffer, 1, offset - 1);
            offset++;

            return offset;
        }

        /// <returns> RoomID </returns>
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

		/// <returns> AccountNumber </returns>
		public virtual string AccountNumber
		{
			get
			{
				return myAccountNumber;
			}
			set
			{
				myAccountNumber = value;
			}
		}

		/// <returns> GuestName </returns>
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

		/// <returns> CheckInTimeStamp </returns>
		public virtual string CheckInTimeStamp
		{
			get
			{
				return myCheckInTimeStamp;
			}
			set
			{
				myCheckInTimeStamp = value;
			}
		}

		/// <returns> ExpectedDeparture </returns>
		public virtual string ExpectedDeparture
		{
			get
			{
				return myExpectedDeparture;
			}
			set
			{
				myExpectedDeparture = value;
			}
		}

		/// <returns> NumberOfGuests </returns>
		public virtual string NumberOfGuests
		{
			get
			{
				return myNumberOfGuests;
			}
			set
			{
				myNumberOfGuests = value;
			}
		}
        /// <summary>
        /// String represantion of this object. Used in PmsMonitor.
        /// </summary>
        public override string ToString()
		{
			return "McsPmsCheckInMesg:" + " roomID=" + myRoomID + " accountNumber=" + myAccountNumber + " guestName=" + myGuestName + " checkIn=" + myCheckInTimeStamp + " expectedDeparture=" + myExpectedDeparture + " numberOfGuests=" + myNumberOfGuests;
		}

		public static PmsWebMesg handleMessage(McsPmsCheckInMesg mcspmchkinrmsg, string mybytesstring)
		{
			PMSDBConnector pmsdbcon = new();
			string recvchkincout = mcspmchkinrmsg.RoomID + "|" + mcspmchkinrmsg.AccountNumber + "|" + mcspmchkinrmsg.GuestName + "|" + mcspmchkinrmsg.CheckInTimeStamp + "|" + mcspmchkinrmsg.ExpectedDeparture + "|" + mcspmchkinrmsg.NumberOfGuests;
			PMSLog objpmslog = new();
			objpmslog.PMSLOG_Bytes = mybytesstring;
			objpmslog.PMSLOG_Data = recvchkincout;
			objpmslog.PMSLOG_CmdTyp = (int)PMSCmdTyp.Checkin;
			objpmslog.PMSLOG_SentBy = 2;
			Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + recvchkincout + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());
			if (PmsCommQueue.myInnerState != PmsCommQueue.UPDATING)
			{
				pmsdbcon.ChkinSave(mcspmchkinrmsg);
			}

			PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();

			return nullMsg;
		}
    }
}