// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;	
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;
    /// RD - 31/07/2022 -           
    /// <summary>            
    /// </summary>
    public class RefillEvent : InternalEvent
	{
		public RefillEvent() : base(BarEvent.REFILL_EVENT)
		{
		}

		public RefillEvent(RefillEventData eventData) : base(BarEvent.REFILL_EVENT)
		{
            mySubCode = eventData.getSubCode();
        }

		public RefillEvent(int size, int id, int time, int gipN, int gipAddress, int subCode) : this()
		{
			myEventSize = size;
			myEventId = id;
			myEventTime = time;
			myGipN = gipN;
			myGipAddress = gipAddress;
			mySubCode = subCode;
		}	

		private int mySubCode;

        public int getSubCode()
        {
            return mySubCode;
        }

        public void setSubCode(int subCode)
        {
            mySubCode = subCode;
        }

        public String getSubCodeName()
        {
            return SUB_CODE_NAMES[mySubCode - 1];
        }

        public new const int REFILL_START_EVENT = 1;
		public new const int REFILL_END_EVENT = 2;

		private static string[] SUB_CODE_NAMES = new string[] {"REFILL_START_EVENT", "REFILL_END_EVENT"};

		public override string ToString()
		{
			return base.ToString() + " " + (0 < mySubCode && mySubCode <= SUB_CODE_NAMES.Length ? SUB_CODE_NAMES[mySubCode-1] : (mySubCode + "(unknown)"));
		}

		public override sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) mySubCode});
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.REFILL_EVENT)
				{
					if (myDataOffset + 1 <= buffer.Length)
					{
						mySubCode = Utils.byteToInt(buffer[myDataOffset++]);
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
			return base.isSame(other) && mySubCode == ((RefillEvent)other).getSubCode();
		}
	} // end class RefillEvent


}