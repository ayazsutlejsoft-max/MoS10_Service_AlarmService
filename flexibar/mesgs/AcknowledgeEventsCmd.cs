// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 31/07/2022 -               
    /// <summary>
    /// This command request that bar events with ID >= the given ID should be deleted.
    /// Expected by: DataStore plugin.
    /// </summary>
    public class AcknowledgeEventsCmd : SmallCmd<AcknowledgeEventsReply>
	{
		public AcknowledgeEventsCmd() : base(MesgTypes.ACKNOWLEDGE_EVENTS)
		{
		}

		public AcknowledgeEventsCmd(int ackEventId) : this()
		{
			myAckEventId = ackEventId;
		}

		private int myAckEventId;
		private const int DATA_SIZE = 3;

		public virtual int AckEventId
		{
			get
			{
				return myAckEventId;
			}
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			Utils.intToLittleEndian(myAckEventId, res, 0, DATA_SIZE);
			return base.encode(res);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myAckEventId = Utils.littleEndianToInt(buffer, myDataOffset, DATA_SIZE);
					myDataOffset += DATA_SIZE;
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
			return base.ToString() + ", ackEventID=" + myAckEventId;
		}

	} // end class AcknowledgeEventsCmd


}