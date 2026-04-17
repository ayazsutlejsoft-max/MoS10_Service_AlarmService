// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 - 
    /// <summary>
    /// This is always embedded in an IPCommReply.
    /// </summary>
    public class EventsFromBarReply : SmallReply
	{
		public EventsFromBarReply() : base(MesgTypes.EVENTS_FROM_BAR)
		{
		}

		public EventsFromBarReply(int ackID) : this()
		{
			myAckID = ackID;
		}

		private int myAckID;
		private const int DATA_SIZE = Limits.SIZEOF_TRIPLE;

		public virtual int AckID
		{
			get
			{
				return myAckID;
			}
			set
			{
				myAckID = value;
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			Utils.intToLittleEndian(myAckID, res, 0, Limits.SIZEOF_TRIPLE);
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myAckID = Utils.littleEndianToInt(buffer,myDataOffset,Limits.SIZEOF_TRIPLE);
					myDataOffset += Limits.SIZEOF_TRIPLE;
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && myAckID == ((EventsFromBarReply)other).AckID;
		}
	} // end class EventsFromBarReply

}