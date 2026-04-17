using Microsoft.VisualBasic;
using NTPS5.BsnsOps.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Sockets;



/// RD - 9/9/2022 
/// <summary>
/// </summary>


namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 0/09/2022  

    /// <summary>
    /// Represent a checkin message in MCS protocol. checkin can be received from
    /// PMS.    /// 
    ///  based on legacy smartcube class from apetak
    /// 
    /// </summary>

    public class McsPmsENQ : PmsMesg //,PmsWebMesg
	 {

		//private static Logger ourLogger = Logger.getLogger(typeof(McsPmsCheckInMesg));
		protected internal const int MESG_SIZE = 64 + 3;
        protected internal int myEnq;
        public static readonly char[] trimChars = new char[] {' '};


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
        ///         

        public McsPmsENQ()
        {
            myEnq = 0x05; 
        }
        public static McsPmsENQ decode(sbyte[] data, int offset, int size)
		{
            //if (size != 64 || offset < 0 || data.Length < offset + size)
            //{
            //	return null;
            //}
            //if (data[offset] != (sbyte)'I')
            //{
            //	return null;
            //}
            McsPmsENQ ret = new McsPmsENQ();		
            ret.myEnq = int.Parse(trimRoomData(StringHelper.NewString(data, offset + 1, 1)));
            return ret;
		}
        public virtual int ENQ
        {
			get
			{
                return myEnq;
            }
            set
			{
                myEnq = value;
            }
        }
        /// <summary>

        /// <summary>
        /// Generate the bytes of the PmsSaleMesg in the given buffer, ready to send
        /// (i.e. with framing and BCC ready). </summary>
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

            // Array.Resize(ref buffer, 1);
            Array.Clear(buffer, 0, buffer.Length);
            buffer[offset] = PmsMesg.ENQ;


			//temp call to check if the decode is happenning as per expectation
			//decode(buffer, 1, 64);
			//PMSSend((byte[])(Array)buffer);
            return offset;
        }

		/// <summary>
		/// String represantion of this object. Used in PmsMonitor.
		/// </summary>
		/// <seealso cref= java.lang.Object#toString() </seealso>
		public override string ToString()
		{
			return "";
            //return "McsPmsCheckInMesg:" + " roomID=" + myRoomID + " accountNumber=" + myAccountNumber + " guestName=" + myGuestName + " checkIn=" + myCheckInTimeStamp.Ticks + " expectedDeparture=" + myExpectedDeparture.Ticks + " numberOfGuests=" + myNumberOfGuests;
        }
				
		public static PmsWebMesg handleMessage(DateTime checkInTime, DateTime expectedDeparture, string roomNumber, string guestName, string accountnumber, string numberofguests)
		{
			//Commented for now RD 10/09/2022

	//		Hotel theHotel = Hotel.Hotel;
	//		if (theHotel.IsPmsLeadingZeroRoomMessages)
	//		{
	//			roomNumber = "0" + roomNumber;
	//		}

	//		guestName = guestName.Replace("\"", "");
	//		McsPmsCheckInMesg serialCheckInMsg = new McsPmsCheckInMesg(roomNumber, accountnumber, guestName, checkInTime, expectedDeparture, numberofguests);

	//		IList<Room> roomList = Room.queryByRoomNumber(serialCheckInMsg.RoomID);

	//		Room theRoom = null;
	//		foreach (Room currentRoom in roomList)
	//		{
	//			theRoom = currentRoom;
	//		}

	//		if (theRoom != null)
	//		{
	//			Event myEvent = new Event("Check In", serialCheckInMsg.RoomID, "PMS", "NONE", "NONE", "Check in message", serialCheckInMsg.CheckInTimeStamp);
	//			myEvent.save();
	////			RoomToCheck.generateRoomToCheck(theRoom.getRoomNumber(),"Room Occupied");
	//			ourLogger.debug("Checkin event = " + myEvent.ToString());


	//			try
	//			{
	//				theRoom.processCheckIn("PMS", theRoom);
	//				if (theHotel.SystemType.Equals("MCS"))
	//				{ //after the room is checked in and the system is an MCS system, add the room to the mcs refill table
	//					foreach (LogicalBar currentBar in theRoom.Bars)
	//					{ //multibar support
	//						IList<RoomRefillData> doesRefillDataExist = RoomRefillData.queryByRoomAndBarId(theRoom.RoomNumber, currentBar.BarId);
	//						if (doesRefillDataExist.Count == 0)
	//						{
	//							RoomRefillData newMCSRefill = new RoomRefillData(null, theRoom.RoomNumber, currentBar.BarId, "", Reason.ROOM_OCCUPIED, new bool?(false), null, DateTime.Now);
	//							// we set null for the refill id for an MCS system in order to indicate
	//							// that the room that the bar is in is not currently assigned to an attendant for refill
	//							newMCSRefill.save();
	//						}
	//					}
	//				}
	//			}
	//			catch (Exception e)
	//			{
	//				ourLogger.error("Unable to schedule Room as part of next refill: Room - " + theRoom.RoomNumber + " : Reason - Check In for Room received from PMS. " + e);
	//			}

	//			// MGR:  Beta Trial issue where bar lock state was getting out of sync due to consecutive hibernate calls
	//			//       with different data.
	//			// Refresh the room instance so we do not revert the logicalBar change above
	//			theRoom = Room.getRoomByRoomNumber(serialCheckInMsg.RoomID);

	//			theRoom.Status = "Occupied";
	//			theRoom.AccountNumber = serialCheckInMsg.AccountNumber;
	//			theRoom.GuestName = serialCheckInMsg.GuestName;
	//			theRoom.CheckInTime = serialCheckInMsg.CheckInTimeStamp;
	//			theRoom.CheckOutTime = serialCheckInMsg.ExpectedDeparture;
	//			theRoom.NumberOfGuests = Convert.ToInt64(serialCheckInMsg.NumberOfGuests);

	//			theRoom.update();

	//		}

	    	PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();

			return nullMsg;
		}
        static void PMSSend(byte[] inputBytes)
        {
            try
            {
                // Create a TcpClient.
                // Note, for this client to work you need to have a TcpServer
                // connected to the same address as specified by the server, port
                // combination.
                Int32 port = 13000;
                // TcpClient client = new TcpClient("192.168.0.152", 5010);
                //TcpClient client = new TcpClient("192.168.0.112", 5020);
                TcpClient client = new TcpClient(System.Configuration.ConfigurationManager.AppSettings["PMSTUBIP"].ToString(), 5010);
                // Translate the passed message into ASCII and store it as a Byte array.
                //Byte[] data = System.Text.Encoding.ASCII.GetBytes(message);

                // Get a client stream for reading and writing.
                //  Stream stream = client.GetStream();

                NetworkStream stream = client.GetStream();

                // Send the message to the connected TcpServer.
                stream.Write(inputBytes, 0, inputBytes.Length);

                Console.WriteLine("Sent: {0}", inputBytes.Length);

                // Receive the TcpServer.response.

                // Buffer to store the response bytes.
                //data = new Byte[256];

                // String to store the response ASCII representation.
                String responseData = String.Empty;

                // Read the first batch of the TcpServer response bytes.
                //Int32 bytes = stream.Read(data, 0, data.Length);
                //responseData = System.Text.Encoding.ASCII.GetString(data, 0, bytes);
                //Console.WriteLine("Received: {0}", responseData);

                // Close everything.
                stream.Close();
                client.Close();
            }
            catch (ArgumentNullException e)
            {
                Console.WriteLine("ArgumentNullException: {0}", e);
            }
            catch (SocketException e)
            {
                Console.WriteLine("SocketException: {0}", e);
            }

            Console.WriteLine("\n Press Enter to continue...");
            Console.Read();
        }

    }
}