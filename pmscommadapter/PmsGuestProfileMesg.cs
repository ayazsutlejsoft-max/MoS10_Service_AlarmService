// Version update - Build 1.24
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.utility;
using NTPS5.BsnsOps.Model;
using System;
using System.Net.Sockets;
using System.Reflection.Metadata;
using FlexiBarStub4.utility;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// PMS --> Base Station
    /// <br>    
    /// </summary>
	public class PmsGuestProfileMesg : PmsMesg, PmsWebMesg
	{

		//private static Logger ourLogger = Logger.getLogger(typeof(PmsGuestProfileMesg));

		internal const int PROFILE_NUMBER_SIZE = 3;
		internal const int GUESTS_IN_ROOM_SIZE = 2;

		private string myRoomID;
		private char myOp; // S, D, N
		private string myProfileNumber;
        private int myNumberOfGuests;
        public PmsGuestProfileMesg()
		{
		}

        public PmsGuestProfileMesg(string pRoomId, char pMyOp, string pProfileNumber,int pNumberOfGuests)
		{

			myRoomID = pRoomId;
			myOp = pMyOp;
			myProfileNumber = pProfileNumber;
			myNumberOfGuests = pNumberOfGuests;

        }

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


        public virtual char Op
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


        public virtual string ProfileNumber
		{
			get
			{
				return myProfileNumber;
			}
			set
			{
				myProfileNumber = value;
			}
		}

        public virtual int NumberOfGuests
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

        /// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
        /// or null if not. The bytes do NOT include the framing and BCC characters (which
        /// have already been checked for validity). </returns>
        public static PmsGuestProfileMesg decode(sbyte[] data, int offset, int size)
		{
			PmsGuestProfileMesg res = null;
            //RD 11/10/2022
            // The size should not contain the following data -- not sure
            // if in real PMS software sends this data or not -- though
            // the document says it expects this data. Stripping them
            // as of now need to ensure this is done in a wrapper object
            //can remove this once this is handled.

            if (data[0] == PmsMesg.STX)
                size--;
            if (data[data.Length - 2] == PmsMesg.ETX)
                size--;
            if (data[data.Length - 1] > 0)
                size--;



            int expectedSize = PmsMesg.CMD_SIZE + PmsMesg.RoomIDFDXSize + PROFILE_NUMBER_SIZE + GUESTS_IN_ROOM_SIZE + 1;
			int opOffset = offset + expectedSize - 1;
            //&& size == expectedSize 
            //Removed this as size is not matching need to check once the the basic to and fro works 
            if (data[offset] == (sbyte)'G'  && (data[opOffset] == (sbyte)'S' || data[opOffset] == (sbyte)'D' || data[opOffset] == (sbyte)'N'))
			{
				res = new PmsGuestProfileMesg();
				offset++;

				res.RoomID = StringHelper.NewString(data, offset, PmsMesg.RoomIDFDXSize);
				offset += PmsMesg.RoomIDFDXSize;

                //res.ProfileNumber = parseInt(data, offset, PROFILE_NUMBER_SIZE);
                //RD 01/03/2023 ProfileNumber changed from int to string as integer padded with zeros are not supported  
                res.ProfileNumber = StringHelper.NewString(data, offset, PROFILE_NUMBER_SIZE);
                offset += PROFILE_NUMBER_SIZE;

                res.NumberOfGuests = parseInt(data, offset, 1);//RD 01/03/2023 GUESTS_IN_ROOM_SIZE  > 9 seems impossible in one room hence hardwiered to 1 as guest room size
                offset += GUESTS_IN_ROOM_SIZE; // ignore

				res.Op = (char) data[offset];
			}

			return res;
		}

        public override int encode(sbyte[] buffer)
        {

            if (buffer.Length == 0)
            {
                return 0;
            }

            int offset = 0;

            Array.Clear(buffer, 0, buffer.Length);
            buffer[offset++] = PmsMesg.STX;
            buffer[offset++] = (sbyte)'G';



            setBytes(buffer, offset, RoomID.ToString());//;.TrimEnd('0')); 
            offset += PmsMesg.RoomIDFDXSize;

            setBytes(buffer, offset, ProfileNumber.ToString());//.TrimEnd('0'));
            offset += PROFILE_NUMBER_SIZE;

            setBytes(buffer, offset, NumberOfGuests.ToString());//.TrimEnd('0'));
            offset += GUESTS_IN_ROOM_SIZE;

            setBytes(buffer, offset++, Op.ToString());

            buffer[offset++] = PmsUpdateOrChangeMesg.ETX; ;
            buffer[offset] = (sbyte)fcc(buffer, offset - 1);
            offset++;

            //temp call to check if the decode is happenning as per expectation
            //decode(buffer, 1, 64);
            //PMSSend((byte[])(Array)buffer);
            return offset;
        }

  //      /// <summary>
  //      /// Generate the bytes of the PmsGuestProfileMesg in the given buffer, ready to send
  //      /// (i.e. with framing and BCC ready). </summary>
  //      /// <param name="buffer"> the place to put the bytes. </param>
  //      /// <returns> the number of bytes in the message (at offset zero),
  //      /// or zero if the buffer isn't big enough. </returns>
  //      public override int encode(sbyte[] buffer)
		//{
		//	return 0;
		//}

		public override string ToString()
		{
			return "PmsGuestProfileMesg:" + " op=" + (myOp == 'S' ? "Set" : (myOp == 'D' ? "Default" : "None")) + " roomID=" + myRoomID + " profileNumber=" + myProfileNumber;
		}

        public static PmsWebMesg handleMessage(PmsGuestProfileMesg pmsgstprofmsg, string mybytesstring)
        {
            //recvstrmflg = "I";
            string[] stroomno;
            char[] strop;
            PMSDBConnector pmsdbcon = new();
            string recvchkincout = String.Empty;
            recvchkincout = pmsgstprofmsg.RoomID + "|" + pmsgstprofmsg.ProfileNumber + "|" + pmsgstprofmsg.NumberOfGuests + "|" + pmsgstprofmsg.Op.ToString();
            //Need to normalize and put in one place -- PMS Log RD - -10/11/2022
          
            PMSLog objpmslog = new();
            objpmslog.PMSLOG_Bytes = mybytesstring;
            objpmslog.PMSLOG_Data = recvchkincout;
            objpmslog.PMSLOG_CmdTyp = (int)PMSCmdTyp.Checkin;
            objpmslog.PMSLOG_SentBy = 2;
            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " GP --- " + recvchkincout + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());
            pmsdbcon.ChkinSave(pmsgstprofmsg);
            //pmsdbcon.PMSLogSave(objpmslog, "PMS: ");

            PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();

            return nullMsg;
        }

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
        // Encodes the class in a format suitable for use with HTTP. 



    }
}