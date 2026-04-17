// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    using FlexiBarStub4.flexibar.mesgs;
    //using InvalidEventTypeException = com.minibar.flexibar.mesgs.InvalidEventTypeException;
    //using Limits = FlexiBarStub4.flexibar.mesgs.Limits;
    using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	//using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
	//using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;
    /// RD - 26/07/2022 -   
    /// <summary>	
    /// </summary>
    public class BarNotUsedEvent : ExternalEvent, IRefillEvent
	{
		public BarNotUsedEvent() : base(BarEvent.BAR_NOT_USED_EVENT)
		{
		}

		public BarNotUsedEvent(BarNotUsedEventData data) : base(BarEvent.BAR_NOT_USED_EVENT)
		{
            setEventTime(data.getEventTime());
            setBarID(data.getBarID());
            setRefillID(data.getRefillID());
            setUserID(data.getUserID());
        }
		public BarNotUsedEvent(int pEventId, int pEventType, int pEventSize, int pDataOffset, int pEventTime, int pBarID, int pRefillID, int pUserID)
		{

			myEventId = pEventId;
			myEventType = pEventType;
			myEventSize = pEventSize; // Filled in by Datastore plugin; 1 byte.
			myDataOffset = pDataOffset;
			//myEventTime = pEventTime;
			myBarID = pBarID;
			myRefillID = pRefillID;
			myUserID = pUserID;
		}

		private int myBarID;
		private int myRefillID;
		private int myUserID;
		private new static readonly int DATA_SIZE = 3 * Limits.SIZEOF_WORD + 1 * Limits.SIZEOF_LONG;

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
            return "BarNotUsedEvent: params ??";
        }

        public override string ToString()
		{
			return base.ToString() + " barID=" + myBarID + " refillID=" + myRefillID + " userID=" + myUserID;
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToLittleEndian(getEventTime(), res, offset, Limits.SIZEOF_LONG);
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
                        setEventTime(Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG));
                        myDataOffset += Limits.SIZEOF_LONG;
						myBarID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
						myRefillID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
						myUserID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
					}
					else
					{
						//throw new MesgTooSmallException();
					}
				}
				else
				{
					//throw new InvalidEventTypeException();
				}
			}

			return res;
		}

		public override bool isSame(BarEvent other)
		{
			return base.isSame(other) 
				&& 
				myBarID == ((BarNotUsedEvent)other).getBarID()
                && 
				myRefillID == ((BarNotUsedEvent)other).getRefillID()
                && 
				myUserID == ((BarNotUsedEvent)other).getUserID();
        }
	} // end class BarNotUsedEvent

}