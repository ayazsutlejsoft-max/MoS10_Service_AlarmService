// Version update - Build 1.24
using FlexiBarStub4.utility;
using NTPS5.BsnsOps.Model;
using System;
using System.Collections.Generic;
using System.Net.Sockets;
using FlexiBarStub4.utility;

namespace FlexiBarStub4.flexibar.pmscommadapter
{

	/// RD - 9/9/2022 -  
	/// <summary>
	/// PMS --> Base Station   
	/// </summary>
	public class PmsUpdateOrChangeMesg : PmsMesg //, PmsWebMesg
    {

		//private static Logger ourLogger = Logger.getLogger(typeof(PmsUpdateOrChangeMesg));

		private char myType; // 'C' or 'U'
		private string[] myRoomID;
		private char[] myOp; // I,O,L,U
		private const string I = "I"; //per spec; represents "Check In"
		private const string O = "O"; //per spec; represents "Check Out"
		private const string L = "L"; //per spec; represents (Bar) "Lock"
		private const string U = "U"; //per spec; represents (Bar) "Unlock"

        public PmsUpdateOrChangeMesg()
		{

		}

        public PmsUpdateOrChangeMesg(int nRooms)
		{
                myRoomID = null;
            myRoomID = new string[nRooms];
			myOp = new char[nRooms];
		}

        public virtual char Type
		{
			get
			{
				return myType;
			}
			set
			{
				myType = value;
			}
		}


        public virtual string[] RoomID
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


        public virtual string getRoomID(int i)
		{
			return myRoomID[i];
		}

        public virtual void setRoomID(int i, string roomID)
		{
			myRoomID[i] = roomID;
		}

        public virtual char[] Op
		{
			get
			{
				return myOp;
			}
			set
			{
				myOp = value;
			}
		}

        public virtual char getOp(int i)
		{
			return myOp[i];
		}

        public virtual void setOp(int i, char op)
		{
			myOp[i] = op;
		}

        /// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
        /// or null if not. The bytes do NOT include the framing and BCC characters (which
        /// have already been checked for validity). </returns>
        public static PmsUpdateOrChangeMesg decode(sbyte[] data, int offset, int size)
		{
			//ourLogger.debug("PMSUpdateOrChange decode :: offset : " + offset + " size : " + size);
			//ourLogger.debug("PMSUpdateOrChange decode :: dataSize : " + data.Length + " data [] : " + Arrays.toString(data));

			if (((size - 1) % (PmsMesg.RoomIDFDXSize + 1)) != 0 || (data[offset] != (sbyte)'C' && data[offset] != (sbyte)'U'))
			{
				//ourLogger.debug("[PMSDEBUG] Returning null in decode");
				return null;
			}
			int n = (size - 1) / (PmsMesg.RoomIDFDXSize + 1);
			PmsUpdateOrChangeMesg res = new PmsUpdateOrChangeMesg(n);
			res.Type = (char)data[offset++];
			//ourLogger.debug("[PMSDEBUG] Decoding for Room ID: n Size : " + n);

			for (int i = 0; i < n; i++)
			{
				//Exit out of loop if there is no data after the last room as
				//room data can be sent from 1 to 15 at one go
				
				if (StringHelper.NewString(data, offset, PmsMesg.RoomIDFDXSize) == "" || data[offset - 1] == 03 || data[offset ] == 03)
                    break;
                //res.setRoomID(i, PmsMesg.trimRoomData(StringHelper.NewString(data, offset, PmsMesg.RoomIDFDXSize)));
                res.setRoomID(i, StringHelper.NewString(data, offset, PmsMesg.RoomIDFDXSize).TrimStart(new Char[] { '0' }));
                offset += PmsMesg.RoomIDFDXSize;
				res.setOp(i, (char)data[offset++]);
			}
			//ourLogger.debug("[PMSDEBUG] PMSUpdateOrChange decoded offset result: " + offset);
			//ourLogger.debug("[PMSDEBUG] PMSUpdateOrChange decoded " + res.RoomID.Length + " " + res.ToString());
			return res;
		}

		/// <summary>
		/// Generate the bytes of the PmsUpdateOrChangeMesg in the given buffer, ready to send
		/// (i.e. with framing and BCC ready). </summary>
		/// <param name="buffer"> the place to put the bytes. </param>
		/// <returns> the number of bytes in the message (at offset zero),
		/// or zero if the buffer isn't big enough. </returns>
		
        public override int encode(sbyte[] buffer)
        {
            if (buffer.Length == 0)
            {
                return 0;
            }

            int offset = 0;

            buffer[offset++] = PmsMesg.STX;
            buffer[offset++] = (sbyte) + myType  ;

			for (int i = 0; i < myRoomID.Count(); i++)
			{
				setBytes(buffer, offset, myRoomID[i].ToString());//;.TrimEnd('0')); 
                offset += PmsMesg.RoomIDFDXSize;
                setBytes(buffer, offset++, myOp[i].ToString());//;.TrimEnd('0')); 
			}

            buffer[offset++] = PmsUpdateOrChangeMesg.ETX; ;
            buffer[offset] = (sbyte)fcc(buffer, offset - 1);
            offset++;

            //temp call to check if the decode is happenning as per expectation
            //decode(buffer, 1, 64);
            //PMSSend((byte[])(Array)buffer);
            return offset;
        }
        public static PmsWebMesg handleMessage(PmsUpdateOrChangeMesg pmschngupdt, string mybytesstring)
        {
            //recvstrmflg = "I";
            string[] stroomno;
            char[] strop;
            PMSDBConnector pmsdbcon = new();
            string recvchkincout = String.Empty; 
            //Need to normalize and put in one place -- PMS Log RD - -10/11/2022
            stroomno = pmschngupdt.RoomID.ToArray();
            strop = pmschngupdt.Op.ToArray();
            for (int j = 0; j < stroomno.Count(); j++)
            {
                if (stroomno[j] != null)
                {
                    if (j == 0)
                        recvchkincout = (pmschngupdt.Type) + "|" + stroomno[j] + "^" + strop[j];
                    else
                        recvchkincout = recvchkincout + "|" + stroomno[j] + "^" + strop[j];
                }
                else
                    break;
            }
            //Need to normalize and put in one place -- PMS Log RD - -10/11/2022

            PMSLog objpmslog = new();
            objpmslog.PMSLOG_Bytes = mybytesstring;
            objpmslog.PMSLOG_Data = recvchkincout;
            objpmslog.PMSLOG_CmdTyp = (int)PMSCmdTyp.Checkin;
            objpmslog.PMSLOG_SentBy = 2;
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " GP --- " + recvchkincout + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());
            if (PmsCommQueue.myInnerState != PmsCommQueue.UPDATING)
            {
                pmsdbcon.ChkinSave(pmschngupdt);
            }
			//pmsdbcon.PMSLogSave(objpmslog, "PMS: ");

			PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();

            return nullMsg;
        }
        public override string ToString()
		{
			string res = (myType == 'C' ? "ChangeMesg:" : "UpdateMesg:");
			for (int i = 0; i < myRoomID.Length; i++)
			{
				res += " " + myRoomID[i] + "(" + (myOp[i] == 'O' ? "Out" : myOp[i] == 'I' ? "In" : myOp[i] == 'L' ? "Lock" : myOp[i] == 'U' ? "Unlock" : "???") + ")";
			}

			return res;
		}
        /*
		public static PmsWebMesg handleMessage(string[] roomIds, char[] ops)
		{

			//ourLogger.debug("[PMSDebug] PmsUpdateOrChangeMesg handleMessage received."); //TODO Added log specifier
			//Hotel theHotel = Hotel.Hotel;
			//if (theHotel == null)
			//{
			//	ourLogger.error("ERROR: Received web query but no hotel object in database!");
			//	PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();


			//	return nullMsg;
			//}

			// PMS update or change passes an array of rooms to be operated on. There are four
			// possible operations: I (check in), O, (check out), L (lock), U (Unlock). 

			//ourLogger.debug("[PMSDEBUG] Update/Change handleMessage :: operation length - " + ops.Length + " Operation data " + Arrays.toString(ops));
			//for (int i = 0;i < ops.Length; i++)
			//{
			//	// Room ID is our current room. So what do we want to do with it? 
			//	 string roomId = roomIds[i];
			//	ourLogger.debug("[PMSDEBUG] Update/Change handleMessage :: roomId - " + roomId);
			//	if (theHotel.IsPmsLeadingZeroRoomMessages)
			//	{
			//		roomId = "0" + roomId;
			//	}
			//	char[] arrayOp = new char[1];
			//	arrayOp[0] = ops[i];
			//	ourLogger.debug("[PMSDEBUG] executeOpteration( " + new string(arrayOp) + " roomId: " + roomId);
			//	executeOperation(new string(arrayOp), roomId);

			//}

			PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();
			return nullMsg;


		}
		/*
		 * 
		private static void executeOperation(string roomOperation, string roomId)
		{
			//Commented by RD 10/09/2022 to be reviewed later
			//		ourLogger.debug("[PMSDEBUG] ExecuteOperation " + roomOperation + " For room " + roomId);

			//		if (roomOperation.Equals(I))
			//		{
			//			// check in room.
			//			DateTime checkInTime = DateTime.Now;
			//			DateTime expectedDeparture = null;
			//			GregorianCalendar aCalendar = new GregorianCalendar();
			//			aCalendar.Time = checkInTime;
			//			aCalendar.add(DateTime.HOUR, 24);
			//			expectedDeparture = aCalendar.Time;

			//			Event myEvent = new Event("Check In", roomId, "PMS", "NONE", "NONE", "Check in message", checkInTime);
			//			ourLogger.debug("Update message Checkin event = " + myEvent.ToString());
			//			myEvent.save();

			//			IList<Room> roomList = Room.queryByRoomNumber(roomId);

			//			Room theRoom = null;
			//			if (roomList != null && roomList.Count > 0)
			//			{
			//				theRoom = roomList[0];
			//			}
			//			if (theRoom == null)
			//			{
			//				ourLogger.error("Room " + roomId + " does not exist in database! Ignoring Update/Change event.");
			//				return;
			//			}
			//			try
			//			{
			//				theRoom.processCheckIn("PMS", theRoom);
			//			}
			//			catch (System.NullReferenceException e)
			//			{
			//				Console.WriteLine(e.ToString());
			//				Console.Write(e.StackTrace);
			//			}


			//			// MGR:  Beta Trial issue where bar lock state was getting out of sync due to consecutive hibernate calls
			//			//       with different data.
			//			// Refresh the room instance so we do not revert the logicalBar change above
			//			theRoom = Room.getRoomByRoomNumber(roomId);
			//			theRoom.Status = "Occupied";
			//			theRoom.CheckInTime = checkInTime;
			//			theRoom.CheckOutTime = expectedDeparture;
			//			theRoom.update();

			//		}
			//		else if (roomOperation.Equals(O))
			//		{
			//			// check out room. 

			//			ourLogger.debug("received update/change checkout message");
			//			DateTime checkOutTime = DateTime.Now;
			//			Event myEvent = new Event("Check Out", roomId, "PMS", "NONE", "NONE", "Checkout message", checkOutTime);
			//			myEvent.save();
			//			ourLogger.debug("Checkout event = " + myEvent.ToString());

			//			IList<Room> roomList = Room.queryByRoomNumber(roomId);

			//			Room theRoom = null;
			//			if (roomList != null && roomList.Count > 0)
			//			{
			//				theRoom = roomList[0];
			//			}
			//			if (theRoom == null)
			//			{
			//				ourLogger.error("Checkout message for " + roomId + " but that room is not in the database");
			//			}
			//			else
			//			{
			//				if (!(theRoom.Status.Equals("Vacant")))
			//				{
			//					if (Hotel.Hotel.SystemType.Equals("MCS"))
			//					{
			//						if (theRoom.shouldCheckRoomDueToCheckOut())
			//						{
			//							RoomToCheck.generateRoomToCheck(theRoom.RoomNumber,"Checked Out");
			//						}
			//						else
			//						{
			//							foreach (RoomToCheck roomToCheck in RoomToCheck.queryByRoomNumber(theRoom.RoomNumber))
			//							{
			//								ReportRoomToCheck.deleteByReasonToVisit(roomToCheck.ReasonToVisit);
			//							}
			//							RoomToCheck.deleteByRoomNumber(theRoom.RoomNumber);
			//						}
			//					}
			//					IList<LogicalBar> barList = theRoom.Bars;
			//					if (barList.Count > 0)
			//					{
			//						LogicalBar targetBar = barList[0];
			//						targetBar.securityLock("PMS");
			//					}

			////					if (Hotel.getHotel().getSystemType().equals("MCS")){
			////						if (Room.getRoomIsOccupiedMCSRefillReason(theRoom.getRoomNumber())){
			////							RoomToCheck.generateRoomToCheck(theRoom.getRoomNumber(),"Room Occupied");
			////						}
			////					}
			//					// MGR:  Beta Trial issue where bar lock state was getting out of sync due to consecutive hibernate calls
			//					//       with different data.
			//					// Refresh the room instance so we do not revert the logicalBar change above
			//					theRoom = Room.getRoomByRoomNumber(roomId);

			//					theRoom.Status = "Vacant";
			//					theRoom.GuestName = "";
			//					theRoom.CheckOutTime = null;
			//					theRoom.NumberOfGuests = new long?(0);
			//					theRoom.update();
			//				}
			//			}
			//		}
			//		else if (roomOperation.Equals(L))
			//		{
			//			IList<Room> roomList = Room.queryByRoomNumber(roomId);
			//			Room theRoom = null;
			//			if (roomList != null && roomList.Count > 0)
			//			{
			//				theRoom = roomList[0];
			//				IList<LogicalBar> barList = theRoom.Bars;
			//				if (barList != null && barList.Count > 0)
			//				{ //TODO in the future Inspect Mode / Kill Switch feature needs to add check here to prevent sending security lock if the bar has inspected sensors
			//					foreach (LogicalBar targetBar in barList)
			//					{
			//						targetBar.securityLock(Constants.pms_lock);
			//						ourLogger.debug("Lock message for Room:" + roomId + " received from PMS. Sending security lock to Bar: " + targetBar.BarId);
			//					}
			//				}
			//				else
			//				{
			//					ourLogger.error("Unlock message for Room:" + roomId + " received from PMS. No Bars detected for room.");
			//				}
			//			}
			//			else
			//			{
			//				ourLogger.error("Lock message for " + roomId + " but that room is not in the database");
			//			}
			//		}
			//		else if (roomOperation.Equals(U))
			//		{
			//			IList<Room> roomList = Room.queryByRoomNumber(roomId);
			//			Room theRoom = null;
			//			if (roomList != null && roomList.Count > 0)
			//			{
			//				theRoom = roomList[0];
			//				IList<LogicalBar> barList = theRoom.Bars;
			//				if (barList != null && barList.Count > 0)
			//				{
			//					foreach (LogicalBar targetBar in barList)
			//					{
			//						targetBar.securityUnlock(Constants.pms_unlock);
			//						ourLogger.debug("Unlock message for Room:" + roomId + " received from PMS. Sending security lock to Bar: " + targetBar.BarId);
			//					}
			//				}
			//				else
			//				{
			//					ourLogger.error("Unlock message for Room:" + roomId + " received from PMS. No Bars detected for room.");
			//				}
			//			}
			//			else
			//			{
			//				ourLogger.error("Unlock message for " + roomId + " but that room is not in the database");
			//			}
			//		}
			//		ourLogger.debug("Update / change operation = " + roomOperation + " received for Room " + roomId);
			//	}

		}
		*/
        /// <summary>Indicates whether the specified array is null or has a length of zero.</summary>
        /// <param name="array">The array to test.</param>
        /// <returns>true if the array parameter is null or has a length of zero; otherwise, false.</returns>
        //public static bool IsNullOrEmpty(this Array array)
        //{
        //    return (array == null || array.Length == 0);
        //}
        // Need to make this into a Single method -- used in checkin, check out and enquiry
        //RD 21/10/2022
        static void PMSSend(byte[] inputBytes)
        {
            try
            {
                // Create a TcpClient.
                // Note, for this client to work you need to have a TcpServer
                // connected to the same address as specified by the server, port
                // combination.
                Int32 port = 13000;
                //TcpClient client = new TcpClient("192.168.0.134", 5020);
                TcpClient client = new TcpClient(System.Configuration.ConfigurationManager.AppSettings["MOSPMSIP"].ToString(), 5020);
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