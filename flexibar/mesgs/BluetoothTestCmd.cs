using System;

namespace FlexiBarStub4.flexibar.mesgs
{
	public class BluetoothTestCmd : SmallCmd<SmallReply>
	{
        /// RD - 31/07/2022 -           
        /// <summary>                
        /// </summary>
        public BluetoothTestCmd() : base(MesgTypes.BLUETOOTH_TEST)
		{
		}

		public const int FREQ_SUBCMD = 1;
		public const int TRANSMIT_SUBCMD = 2;
		public const int RECEIVE_SUBCMD = 3;
		public const int LAST_RESULT_SUBCMD = 4;

		private const int DATA_SIZE = 5;

		private int mySubCmd;
		private int myRxFreq;
		private int myTxFreq;
		private int myPayload;
		private int myPacketType;
		private string myCmdText;

		public virtual int RxFreq
		{
			get
			{
				return myRxFreq;
			}
			set
			{
				myRxFreq = value;
			}
		}


		public virtual int TxFreq
		{
			get
			{
				return myTxFreq;
			}
			set
			{
				myTxFreq = value;
			}
		}


		public virtual int PacketType
		{
			get
			{
				return myPacketType;
			}
			set
			{
				myPacketType = value;
			}
		}


		public virtual int Payload
		{
			get
			{
				return myPayload;
			}
			set
			{
				myPayload = value;
			}
		}


		public virtual int SubCmd
		{
			get
			{
				return mySubCmd;
			}
			set
			{
				mySubCmd = value;
			}
		}


		public virtual sbyte[] encode()
		{
			myCmdText = "";
			switch (mySubCmd)
			{
				case FREQ_SUBCMD:
					myCmdText = "freq " + myRxFreq + " " + myTxFreq + "\x000D\x0000";
					break;
				case TRANSMIT_SUBCMD:
					myCmdText = "txtestnew " + myPayload + " " + myPacketType + "\x000D\x0000";
					break;
				case RECEIVE_SUBCMD:
					myCmdText = "preparedut\x000D\x0000";
					break;
			}
			sbyte[] textBytes = myCmdText.GetBytes();
			sbyte[] res = new sbyte[DATA_SIZE + textBytes.Length];

			int offset = 0;
			res[offset++] = (sbyte) mySubCmd;
			res[offset++] = (sbyte) myRxFreq;
			res[offset++] = (sbyte) myTxFreq;
			res[offset++] = (sbyte) myPayload;
			res[offset++] = (sbyte) myPacketType;

			if (textBytes.Length > 0)
			{
				Array.Copy(textBytes, 0, res, 5, textBytes.Length);
			}
			return base.encode(res);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					mySubCmd = Utils.littleEndianToInt(buffer, myDataOffset++, 1);
					myRxFreq = Utils.littleEndianToInt(buffer, myDataOffset++, 1);
					myTxFreq = Utils.littleEndianToInt(buffer, myDataOffset++, 1);
					myPayload = Utils.littleEndianToInt(buffer, myDataOffset++, 1);
					myPacketType = Utils.littleEndianToInt(buffer, myDataOffset++, 1);
					if (mySize > DATA_SIZE)
					{
						myCmdText = StringHelper.NewString(buffer, myDataOffset, buffer.Length - myDataOffset);
					}
					else
					{
						myCmdText = "";
					}
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}

		public override string ToString()
		{
			string res = base.ToString() + " subCmd=";

			switch (mySubCmd)
			{
				case LAST_RESULT_SUBCMD:
					res += "LAST_RESULT";
					break;
				case RECEIVE_SUBCMD:
					res += "RECEIVE";
					break;
				case FREQ_SUBCMD:
					res += "FREQ(rxFreq=" + myRxFreq + ", txFreq=" + myTxFreq + ")";
					break;
				case TRANSMIT_SUBCMD:
					res += "TRANSMIT(payload=" + payload() + ", packetType=" + packetType() + ")";
					break;
			}

			return res;
		}

		private string payload()
		{
			string res = "???";
			switch (myPayload)
			{
				case 0:
					res = "all zeros";
					break;
				case 1:
					res = "all ones";
					break;
				case 2:
					res = "1010";
					break;
				case 3:
					res = "111000";
					break;
				case 4:
					res = "PRBS9";
					break;
			}
			return res;
		}

		private string packetType()
		{
			string res = "???";
			switch (myPacketType)
			{
				case 0:
					res = "Null";
					break;
				case 1:
					res = "DH1";
					break;
				case 2:
					res = "DH3";
					break;
				case 3:
					res = "DH5";
					break;
			}
			return res;
		}
	} // end class BluetoothTestCmd

}