// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	//using InvalidEventTypeException = com.minibar.flexibar.mesgs.InvalidEventTypeException;
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	//using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
	//using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;
    /// RD - 31/07/2022 -           
    /// <summary>
    /// </summary>
    public class PowerEvent : InternalEvent
	{
		public PowerEvent() : base(BarEvent.POWER_EVENT)
		{
		}

		public PowerEvent(PowerEventData eventData) : base(BarEvent.POWER_EVENT)
		{
            mySubCode = eventData.getSubCode();
        }
		public PowerEvent(int pEventId, int pEventType, int pEventSize, int pDataOffset, int pEventTime, int pGipN, int pGipAddress, int pSubCode)
		{

			myEventId = pEventId;
			myEventType = pEventType;
			myEventSize = pEventSize; // Filled in by Datastore plugin; 1 byte.
			myDataOffset = pDataOffset;
			myEventTime = pEventTime;
			myGipN = pGipN;
			myGipAddress = pGipAddress;
			mySubCode = pSubCode;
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

        public const int BATTERY_NOT_OK_EVENT = 1;
		public const int MAINS_OFF_EVENT = 2;
		public const int MAINS_ON_EVENT = 3;
		public const int STANDBY_START_EVENT = 4;
		public const int STANDBY_STOP_EVENT = 5;
		public const int TEMP_NOT_OK_EVENT = 6;
		public const int TEMP_OK_EVENT = 7;
		private static string[] SUB_CODE_NAMES = new string[] {"BATTERY_NOT_OK_EVENT", "MAINS_OFF_EVENT", "MAINS_ON_EVENT", "STANDBY_START_EVENT", "STANDBY_STOP_EVENT", "TEMP_NOT_OK_EVENT", "TEMP_OK_EVENT"};

		public override string ToString()
		{
			return base.ToString() + " subCode=" + (mySubCode >= 1 && mySubCode <= 4 ? SUB_CODE_NAMES[mySubCode-1] : (mySubCode + "unknown"));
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
				if (myEventType == BarEvent.POWER_EVENT)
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
			return base.isSame(other) && mySubCode == ((PowerEvent)other).getSubCode();
		}
	} // end class PowerEvent

}