using System;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   

    /// <summary>
    /// Message from bar comm module to bar (direct or host comm plugin), or vice versa.
    /// </summary>
    public class HostToBarReply : SmallReply
	{
		public HostToBarReply()
		{
		}

		public HostToBarReply(int type) : base(type)
		{
		}

		public virtual void setParams(HostToBarCmd<HostToBarReply> cmd, int result)
		{
			myResult = result;
			mySeqN = cmd.getSeqN();
			myBarAddress = cmd.BarAddress;
		}

		protected internal int myBarAddress;
		protected internal const int DATA_SIZE = 2;
		protected internal bool myMisconfigured;
		protected internal bool myDirectConnected;

		public virtual int BarAddress
		{
			get
			{
				return myBarAddress;
			}
			set
			{
				myBarAddress = value;
			}
		}


		public virtual bool Misconfigured
		{
			get
			{
				return myMisconfigured;
			}
			set
			{
				myMisconfigured = value;
			}
		}


		public virtual bool DirectConnected
		{
			get
			{
				return myDirectConnected;
			}
			set
			{
				myDirectConnected = value;
			}
		}


		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			Utils.intToBigEndian(myBarAddress, res, 0, DATA_SIZE);
			if (tail != null)
			{
				Array.Copy(tail,0,res,DATA_SIZE,tail.Length);
			}
			res = base.encode(res);

			int resultOffset = res.Length - ((tail == null ? 0 : tail.Length) + DATA_SIZE+3) + 1;

			res[resultOffset] = (sbyte)(res[resultOffset] | (myMisconfigured ? MesgResults.MISCONFIGURED_MASK : 0) | (myDirectConnected ? MesgResults.DIRECT_CONNECTED_MASK : 0));

			return res;
		}

		/// <summary>
		/// Attempt to decode the given message to a HostToBarReply.
		/// Complete messages are never of this class; only sub-classes are complete, so
		/// don't try to decode the data[] part of the message (that will be done by the
		/// sub-classes). </summary>
		/// <param name="buffer"> the array of sbytes containing the message. </param>
		/// <param name="offset"> the index where the message starts. </param> </returns>
		/// <returns> the result of the decoding (<seealso cref= mesg.MesgResults). </seealso>
		/// <exception cref="UndecodableFlexibarMesgException">  </exception>
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			myMisconfigured = ((buffer[offset + 1] & MesgResults.MISCONFIGURED_MASK) != 0);
			myDirectConnected = ((buffer[offset + 1] & MesgResults.DIRECT_CONNECTED_MASK) != 0);

			if (myDataOffset + DATA_SIZE <= buffer.Length)
			{
				myBarAddress = Utils.bigEndianToInt(buffer, myDataOffset, DATA_SIZE);
				myDataOffset += DATA_SIZE;
			}
			else
			{
				//throw new MesgTooSmallException();
			}

			return res;
		}

		public override string ToString()
		{
			return base.ToString() + " barAddress=" + myBarAddress + " misconfigured=" + myMisconfigured + " directConnected=" + myDirectConnected;
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && myBarAddress == ((HostToBarReply)other).BarAddress && myMisconfigured == ((HostToBarReply)other).Misconfigured && myDirectConnected == ((HostToBarReply)other).DirectConnected;
		}
	} // end class HostToBarReply


}