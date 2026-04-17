

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 - 
    /// <summary>    
    /// </summary>
    public class GetEventsCmd : HostToBarCmd<GetEventsReply>
	{
		public GetEventsCmd() : base(MesgTypes.GET_EVENTS)
		{
		}

		public GetEventsCmd(int firstEventId, int ackEventId) : base(MesgTypes.GET_EVENTS)
		{
			myFirstEventId = firstEventId;
			myAckEventId = ackEventId;
		}

		public GetEventsCmd(int barAddress, int firstEventId, int ackEventId) : base(MesgTypes.GET_EVENTS, barAddress)
		{
			myFirstEventId = firstEventId;
			myAckEventId = ackEventId;
		}

		private int myFirstEventId;
		private int myAckEventId;
		private new static readonly int DATA_SIZE = Limits.SIZEOF_TRIPLE * 2;

		public virtual int FirstEventId
		{
			get
			{
				return myFirstEventId;
			}
			set
			{
				myFirstEventId = value;
			}
		}


		public virtual int AckEventId
		{
			get
			{
				return myAckEventId;
			}
			set
			{
				myAckEventId = value;
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			Utils.intToLittleEndian(myFirstEventId, res, 0, Limits.SIZEOF_TRIPLE);
			Utils.intToLittleEndian(myAckEventId, res, Limits.SIZEOF_TRIPLE, Limits.SIZEOF_TRIPLE);
			return base.encode(res);
		}

		public override sbyte[] encode(sbyte[] data)
		{
			return new sbyte[0];
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myFirstEventId = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_TRIPLE);
					myDataOffset += Limits.SIZEOF_TRIPLE;
					if (myDataOffset + Limits.SIZEOF_TRIPLE <= buffer.Length)
					{
						myAckEventId = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_TRIPLE);
						myDataOffset += Limits.SIZEOF_TRIPLE;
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
			return base.ToString() + ", firstEventId: " + myFirstEventId + ", ackEventId: " + myAckEventId;
		}

	} // end class GetEventsCmd

}