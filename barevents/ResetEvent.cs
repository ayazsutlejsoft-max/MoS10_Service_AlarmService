// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
    /// RD - 31/07/2022 -           
    /// <summary>            
    /// </summary>

    public class ResetEvent : InternalEvent
	{
		public ResetEvent() : base(BarEvent.RESET_EVENT)
		{
		}

		public ResetEvent(ResetEventData resetEvent) : base(BarEvent.RESET_EVENT)
		{
		}
		public ResetEvent(int pEventId, int pEventType, int pEventSize, int pDataOffset, int pEventTime, int pGipN, int pGipAddress)
		{

			myEventId = pEventId;
			myEventType = pEventType;
			myEventSize = pEventSize; // Filled in by Datastore plugin; 1 byte.
			myDataOffset = pDataOffset;
			myEventTime = pEventTime;
			myGipN = pGipN;
			myGipAddress = pGipAddress;
		}

		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType != BarEvent.RESET_EVENT)
				{
					//throw new InvalidEventTypeException();
				}
			}

			return res;
		}
	} // end class ResetEvent

}