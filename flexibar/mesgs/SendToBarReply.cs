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
    public class SendToBarReply : BSToBarCommReply
	{
		protected internal int mySignalStrength;
		private const int DATA_SIZE = 1;

		public SendToBarReply() : base(11)
		{
		}

		public SendToBarReply(SendToBarCmd stbc, int result) : base(11)
		{
			this.myResult = result;
			this.mySeqN = stbc.getSeqN();
		}

		public SendToBarReply(int result, int size, int seqN, int signalStrength, SmallReply data) : base(11)
		{
			this.myResult = result;
			this.mySize = size;
			this.mySeqN = seqN;
			this.mySignalStrength = signalStrength;
			this.myData = data;
		}

		public virtual int SignalStrength
		{
			get
			{
				return this.mySignalStrength;
			}
			set
			{
				this.mySignalStrength = value;
			}
		}


		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[1 + (tail == null ? 0 : tail.Length)];
			res[0] = (sbyte)this.mySignalStrength;
			if (tail != null)
			{
				Array.Copy(tail, 0, res, 1, tail.Length);
			}

			return base.encode(res);
		}

		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (this.myDataOffset + 1 <= buffer.Length)
			{
				this.mySignalStrength = Utils.byteToInt(buffer[this.myDataOffset++]);
				if (MesgResults.isOK(res) && this.myDataOffset < buffer.Length)
				{
					this.myData = HostToBarReply.decodeMesg(buffer, this.myDataOffset);
				}

				return res;
			}
			else
			{
				//throw new MesgTooSmallException();
			}
			return res;
		}

		public override string ToString()
		{
			return base.ToString() + " signalStrength=" + this.mySignalStrength + " data=" + (this.myData == null ? "null" : this.myData.ToString());
		}

		public virtual bool isSame(Mesg other)
		{
			return base.isSame(other) && this.mySignalStrength == ((SendToBarReply)other).SignalStrength;
		}
	}

}
