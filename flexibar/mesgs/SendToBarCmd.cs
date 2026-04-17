using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //
    /// </summary>
    public class SendToBarCmd : BSToBarCommCmd
	{
		public SendToBarCmd() : base(MesgTypes.SEND_TO_BAR)
		{
		}

		public SendToBarCmd(int channelN, int cmdFreq, int replyFreq, MesgEncoder mesg) : this()
		{
			myChannelN = channelN;
			myCmdFreq = cmdFreq;
			myReplyFreq = replyFreq;
			myData = mesg;
		}

		public const int DIRECT_CHANNEL = 1;
		public const int TP_CHANNEL = 2;
		public const int COAX_CHANNEL = 3;

		public static readonly string[] CHANNEL_NAMES = new string[] { "Direct", "Twisted pair", "Coax" };

		public static readonly string[] CMD_FREQ_NAMES = new string[] { "72 MHz" };

		public static readonly sbyte[] CMD_FREQS = new sbyte[] { 72 };

		public static readonly string[] REPLY_FREQ_NAMES = new string[] { "10 MHz", "18 MHz", "24 MHz" };

		public static readonly sbyte[] REPLY_FREQS = new sbyte[] { 10, 18, 24 };

		protected internal int myChannelN;
		protected internal int myCmdFreq;
		protected internal int myReplyFreq;
		private const int DATA_SIZE = 3;

		public static string getChannelName(int channelN)
		{
			string res = "???";
			if (DIRECT_CHANNEL <= channelN && channelN <= COAX_CHANNEL)
			{
				res = CHANNEL_NAMES[channelN - 1];
			}
			return res;
		}

		public static string getCmdFreqName(int cmdFreq)
		{
			string res = "???";
			for (int i = 0; i < CMD_FREQS.Length; i++)
			{
				if (CMD_FREQS[i] == cmdFreq)
				{
					res = CMD_FREQ_NAMES[i];
				}
			}
			return res;
		}

		public static string getReplyFreqName(int replyFreq)
		{
			string res = "???";
			for (int i = 0; i < REPLY_FREQS.Length; i++)
			{
				if (REPLY_FREQS[i] == replyFreq)
				{
					res = REPLY_FREQ_NAMES[i];
				}
			}
			return res;
		}

		public virtual int ChannelN
		{
			get
			{
				return myChannelN;
			}
		}

		public virtual int CmdFreq
		{
			get
			{
				return myCmdFreq;
			}
		}

		public virtual int ReplyFreq
		{
			get
			{
				return myReplyFreq;
			}
		}

		public virtual sbyte[] encode()
		{
			return encode(myData != null ? ((MesgEncoder)myData).encode() : new sbyte[0]);
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];

			res[0] = (sbyte)myChannelN;
			res[1] = (sbyte)myCmdFreq;
			res[2] = (sbyte)myReplyFreq;

			if (tail != null)
			{
				Array.Copy(tail, 0, res, DATA_SIZE, tail.Length);
			}

			return base.encode(res);
		}

		/// <summary>
		/// Attempt to decode the given message to a SendToBarCmd. </summary>
		/// <param name="buffer"> the array of bytes containing the message. </param>
		/// <param name="offset"> the index where the message starts. </param> </returns>
		/// <returns> the result of the decoding (<seealso cref= mesg.MesgResults). </seealso>
		/// <exception cref="UndecodableFlexibarMesgException">  </exception>
		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myChannelN = Utils.byteToInt(buffer[myDataOffset++]);
					myCmdFreq = Utils.byteToInt(buffer[myDataOffset++]);
					myReplyFreq = Utils.byteToInt(buffer[myDataOffset++]);
					myData = HostToBarCmd<HostToBarReply>.decodeMesg(buffer, myDataOffset);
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
			return base.ToString() + " channel=" + getChannelName(myChannelN) + " cmdFreq=" + getCmdFreqName(myCmdFreq) + " replyFreq=" + getReplyFreqName(myReplyFreq) + " data=" + (myData == null ? "null" : myData.ToString());
		}
	} // end class SendToBarCmd


}
