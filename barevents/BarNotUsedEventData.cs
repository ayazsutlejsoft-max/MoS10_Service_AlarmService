// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    using FlexiBarStub4.flexibar.mesgs;
    using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	//using Limits = FlexiBarStub4.flexibar.mesgs.Limits;
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;
    /// RD - 26/07/2022 -   
    /// <summary>	
    /// </summary>
    public class BarNotUsedEventData : ExternalEventData
	{
		public BarNotUsedEventData() : base(BarEvent.BAR_NOT_USED_EVENT)
		{
		}

		public BarNotUsedEventData(int eventTime, int barID, int refillID, int userID) : base(BarEvent.BAR_NOT_USED_EVENT)
		{
			myEventTime = eventTime;
			myBarID = barID;
			myRefillID = refillID;
			myUserID = userID;
		}

		private int myEventTime;
		private int myBarID;
		private int myRefillID;
		private int myUserID;
		private static readonly int DATA_SIZE = 3 * Limits.SIZEOF_WORD + 1 * Limits.SIZEOF_LONG;

        public override BarEvent getEvent()
        {
            return new BarNotUsedEvent(this);
        }

        public int getEventTime()
        {
            return myEventTime;
        }

        public void setEventTime(int eventTime)
        {
            myEventTime = eventTime;
        }

        public int getBarID()
        {
            return myBarID;
        }

        public void setBarID(int barID)
        {
            myBarID = barID;
        }

        public int getRefillID()
        {
            return myRefillID;
        }

        public void setRefillID(int refillID)
        {
            myRefillID = refillID;
        }

        public int getUserID()
        {
            return myUserID;
        }

        public void setUserID(int userID)
        {
            myUserID = userID;
        }

        public String getParams()
        {
            return "BarNotUsedEventData: params ??";
        }

        public override string ToString()
		{
			return base.ToString() + "[" + "eventTime=" + myEventTime + ",barID=" + myBarID + ",refillID=" + myRefillID + ",userID=" + myUserID + "]";
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToLittleEndian(myEventTime, res, offset, Limits.SIZEOF_LONG);
			offset += Limits.SIZEOF_LONG;
			Utils.intToLittleEndian(myBarID, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myRefillID, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myUserID, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.BAR_NOT_USED_EVENT)
				{
					if (myDataOffset + DATA_SIZE <= buffer.Length)
					{
						myEventTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG);
						myDataOffset += Limits.SIZEOF_LONG;
						myBarID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
						myRefillID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
						myUserID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
						mySize += DATA_SIZE;
					}
					else
					{
						res = MesgResults.MESG_TOO_SMALL;
					}
				}
				else
				{
					res = MesgResults.INVALID_MESG_PARAMETER;
				}
			}

			return res;
		}
	} // end class BarNotUsedEventData

}