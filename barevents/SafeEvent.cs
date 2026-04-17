// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;	
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;
    /// RD - 31/07/2022 -           
    /// <summary>            
    /// </summary>
    public class SafeEvent : InternalEvent
	{
		public SafeEvent() : base(BarEvent.SAFE_EVENT)
		{
		}

		public SafeEvent(SafeEventData eventData) : base(BarEvent.SAFE_EVENT)
		{
			mySubCode = eventData.getSubCode();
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

        public const int SAFE_DISCONNECTED_EVENT = 1;
		public const int SAFE_CONNECTED_EVENT = 2;
		public const int SAFE_LOCKED_EVENT = 3;
		public const int SAFE_UNLOCKED_EVENT = 4;

		private static string[] SUB_CODE_NAMES = new string[] {"SAFE_DISCONNECTED_EVENT", "SAFE_CONNECTED_EVENT", "SAFE_LOCKED_EVENT", "SAFE_UNLOCKED_EVENT"};

		public override string ToString()
		{
			return base.ToString() + " subCode=" + (0 < mySubCode && mySubCode <= SUB_CODE_NAMES.Length ? SUB_CODE_NAMES[mySubCode-1] : (mySubCode + "(unknown)"));
		}

		public override sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) mySubCode});
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.SAFE_EVENT)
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
			return base.isSame(other) && mySubCode == ((SafeEvent)other).getSubCode();
        }
	} // end class SafeEvent


}