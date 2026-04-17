using System;
using System.Collections.Generic;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// PMS --> Base Station

    /// </summary>


	internal class PmsPriceCodeMesg : PmsMesg, PmsWebMesg
	{


		//private static Logger ourLogger = Logger.getLogger(typeof(PmsPriceCodeMesg));
		/// <summary>
		/// Null means 'apply to all rooms'.
		/// </summary>
		private string[] myRoomID;

		private int myPriceCode;

		internal PmsPriceCodeMesg()
		{

		}

		internal PmsPriceCodeMesg(int nRooms)
		{
			myRoomID = new string[nRooms];
		}

		internal virtual string[] RoomID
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

		internal virtual string getRoomID(int i)
		{
			return myRoomID == null ? null : myRoomID[i];
		}


		internal virtual void setRoomID(int i, string roomID)
		{
			if (myRoomID != null)
			{
				myRoomID[i] = roomID;
			}
		}

		internal virtual int PriceCode
		{
			get
			{
				return myPriceCode;
			}
			set
			{
				myPriceCode = value;
			}
		}


		/// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
		/// or null if not. The bytes do NOT include the framing and BCC characters (which
		/// have already been checked for validity). </returns>
		internal static PmsPriceCodeMesg decode(sbyte[] data, int offset, int size)
		{
			PmsPriceCodeMesg res = null;

			int minSize = PmsMesg.CMD_SIZE + PmsMesg.PRICE_CODE_SIZE; // 'P'+priceCode

			if (size > minSize && data[offset] == (sbyte)'P' && ((size - minSize) % PmsMesg.RoomIDSize) == 0)
			{
				offset++;

				int n = (size - minSize) / PmsMesg.RoomIDSize;
				res = new PmsPriceCodeMesg(n);
				res.PriceCode = parseInt(data, offset, PmsMesg.PRICE_CODE_SIZE);

				if (res.PriceCode >= 0)
				{
					offset += PmsMesg.PRICE_CODE_SIZE;

					for (int i = 0; i < n; i++)
					{
						res.setRoomID(i, PmsMesg.trimRoomData(StringHelper.NewString(data, offset, PmsMesg.RoomIDSize)));
						if (res.getRoomID(i).Equals(""))
						{
							res.RoomID = (string[])null; // All rooms.
							break;
						}
						offset += PmsMesg.RoomIDSize;
					}
				}
				else
				{
					res = null;
				}
			}

			return res;
		}

		/// <summary>
		/// Generate the bytes of the PmsPriceCodeMesg in the given buffer, ready to send
		/// (i.e. with framing and BCC ready). </summary>
		/// <param name="buffer"> the place to put the bytes. </param>
		/// <returns> the number of bytes in the message (at offset zero),
		/// or zero if the buffer isn't big enough. </returns>
		public override int encode(sbyte[] buffer)
		{
			return 0;
		}

		public override string ToString()
		{
			string res = "PriceCodeMesg: code=" + myPriceCode + " rooms=";
			if (myRoomID == null)
			{
				res += "all";
			}
			else
			{
				for (int i = 0; i < myRoomID.Length; i++)
				{
					res += " " + myRoomID[i];
				}
			}

			return res;
		}

		// Encodes the class in a format suitable for use with HTTP. 



	}
}