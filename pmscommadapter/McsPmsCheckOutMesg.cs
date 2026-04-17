// Version update - Build 1.24
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.utility;
using NTPS5.BsnsOps.Model;
using System;
using System.Collections.Generic;
using System.Net.Sockets;

namespace FlexiBarStub4.flexibar.pmscommadapter
{


    /// RD - 9/9/2022

    /// <summary>
    /// Represents a checkout message in MCS protocol. Checkout can be received from
    /// PMS.
    /// Based on legacy smartcube class from apetak
    /// </summary>

    public class McsPmsCheckOutMesg : PmsMesg
	 {

		protected internal const int MESG_SIZE = 54 + 3;

		public static readonly char[] trimChars = new char[] {' '};

		protected internal string myRoomID;

		protected internal string myAccountNumber;

		protected internal string myGuestName;

		protected internal string myCheckOutTimeStamp;

        /// <summary>
        /// Use <code>decode(byte[], int, int)</code> to create
        /// <code>McsPmsCheckOutMesg</code>, or the other constructor to create
        /// dummy message, or
        /// </summary>
        /// <seealso cref= #decode(byte[], int, int) </seealso>
        public McsPmsCheckOutMesg()
		{
		}

		/// <summary>
		/// Creates a dummy message. It is useful in case of old PMS communication.
		/// </summary>
		/// <param name="roomID">
		///            the only parameter which is not calculated here. </param>
		public McsPmsCheckOutMesg(string roomID)
		{
			myRoomID = roomID;
			myAccountNumber = "123456789";
			myGuestName = "";
			myCheckOutTimeStamp = DateTime.Now.ToShortDateString();
		}

		/// <summary>
		/// Convenience constructor that passes in all four parameters and constructs 
		/// a message in one line. 
		/// </summary>
		/// <param name="roomID">
		///            the room number being checked out. </param>
		/// <param name="accountNumber"> 
		///			  the account checking out of the room. </param>
		/// <param name="guestName">
		/// 			  name of the primary guest checking out of the room. </param>
		/// <param name="checkoutTimeStamp"> 
		///			  time stamp at which the checkout operation occurs.  </param>

		public McsPmsCheckOutMesg(string roomID, string accountNumber, string guestName, string checkoutTimeStamp)
		{
			myRoomID = roomID;
			myAccountNumber = accountNumber;
			myGuestName = guestName;
			myCheckOutTimeStamp = checkoutTimeStamp;
		}


		/// <summary>
		/// Creates McsPmsCheckOutMesg from byte[].
		/// </summary>
		/// <param name="data">
		///            the byte array contains message data. </param>
		/// <param name="offset">
		///            start point of message data. </param>
		/// <param name="size">
		///            size of message in byte array. </param>
		/// <returns> McsPmsCheckOutMesg, or null if the given data is not a valid
		///         McsPmsCheckOutMesg. </returns>
		public static McsPmsCheckOutMesg decode(sbyte[] data, int offset, int size)
		{
			McsPmsCheckOutMesg ret = null;
			if (data[offset] != 79)
			{
				return ret;
			}
			else
			{
				ret = new McsPmsCheckOutMesg();
                ret.myRoomID = StringHelper.NewString(data, offset + 1, 8).TrimStart(new Char[] { '0' });
                ret.myAccountNumber = StringHelper.NewString(data, offset + 9, 8);
				ret.myGuestName = PmsMesg.trimRoomData(StringHelper.NewString(data, offset + 17, 25));
				if (ret.myGuestName.Length < 2)
				{
					ret.myGuestName = "";
				}
                ret.myCheckOutTimeStamp = StringHelper.NewString(data, offset + 42, 12);
			}
			return ret;
		}

        /// <summary>
        /// Since this message cannot be sent, this method simplz returns 0.
        /// used in PMS Simulator to be commented later 
        /// </summary>
        /// <param name="buffer">
        ///            the byte array to store message data. </param>
        /// <returns> 0. </returns>
        /// <seealso cref= com.minibar.flexibar.framework.mcs.PmsMesg#encode(byte[]) </seealso>

        public override int encode(sbyte[] buffer)
        {
            if (buffer.Length < MESG_SIZE)
            {
                return 0;
            }

            int offset = 0;

            buffer[offset++] = PmsMesg.STX;
            buffer[offset++] = (sbyte)'O';

            setBytes(buffer, offset, RoomID.ToString());
            offset += PmsMesg.RoomIDSize;

            setBytes(buffer, offset, AccountNumber.ToString());
            offset += PmsMesg.RoomIDSize;

            setBytes(buffer, offset, GuestName.ToString().TrimEnd('0'));
            offset += PmsMesg.GuestNameSize;


            setBytes(buffer, offset, this.CheckOutTimeStamp);
            offset += PmsMesg.DATETM_SIZE;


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

		/// <returns> CheckOutTimeStamp </returns>
		public virtual string CheckOutTimeStamp
		{
			get
			{
				return myCheckOutTimeStamp;
			}
			set
			{
				myCheckOutTimeStamp = value;
			}
		}

		/// <summary>
		/// String represantion of this object. Used in PmsMonitor.
		/// </summary>
		public override string ToString()
		{
			return "McsPmsCheckOutMesg:" + " roomID=" + myRoomID + " accountNumber=" + myAccountNumber + " guestName=" + myGuestName + " checkOut=" + DateTime.Now.Ticks;
		}




		public static PmsWebMesg handleMessage(McsPmsCheckOutMesg mcspmchkoutmsg, string mybytesstring)
		{
            PMSDBConnector pmsdbcon = new();
            PMSLog objpmslog = new();
            string recvchkincout = mcspmchkoutmsg.RoomID + "|" + mcspmchkoutmsg.AccountNumber + "|" + mcspmchkoutmsg.GuestName + "|" + mcspmchkoutmsg.CheckOutTimeStamp ;
            objpmslog.PMSLOG_Bytes = mybytesstring;
            objpmslog.PMSLOG_Data = recvchkincout;
            objpmslog.PMSLOG_CmdTyp = (int)PMSCmdTyp.Checkin;
            objpmslog.PMSLOG_SentBy = 2;
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + recvchkincout + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());
            if (PmsCommQueue.myInnerState != PmsCommQueue.UPDATING)
            {
                pmsdbcon.ChkoutSave(mcspmchkoutmsg);
            }
            
            PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();

			return nullMsg;
		}
    }
}