// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	//using InvalidEventTypeException = com.minibar.flexibar.mesgs.InvalidEventTypeException;
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
    //using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
    /// RD - 31/07/2022 -           
    /// <summary>            
    /// </summary>
    public class RefillEndEvent : ExternalEvent
	{
		public RefillEndEvent() : base(BarEvent.REFILL_END_EVENT)
		{
		}

		public RefillEndEvent(RefillEndEventData eventData) : base(BarEvent.REFILL_END_EVENT)
		{
		}
		public RefillEndEvent(int pEventId, int pEventType, int pEventSize, int pDataOffset, int pEventTime)
		{

			myEventId = pEventId;
			myEventType = pEventType;
			myEventSize = pEventSize; // Filled in by Datastore plugin; 1 byte.
			myDataOffset = pDataOffset;
			//myEventTime = pEventTime; Commented due to protection level RD 04/07/2022
		}

		public override sbyte[] encode()
		{
			return base.encode(null);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType != BarEvent.REFILL_END_EVENT)
				{
					//throw new InvalidEventTypeException();
				}
			}

			return res;
		}
	} // end class RefillEndEvent

}