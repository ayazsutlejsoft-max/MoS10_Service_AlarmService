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
    public class BluetoothFaultEvent : InternalEvent
	{
		public BluetoothFaultEvent() : base(BarEvent.BLUETOOTH_FAULT_EVENT)
		{
		}

		public BluetoothFaultEvent(BluetoothFaultEventData eventData) : base(BarEvent.BLUETOOTH_FAULT_EVENT)
		{
			mySubCode = eventData.SubCode;
		}

		private int mySubCode;
		private new static readonly int DATA_SIZE = 1 * Limits.SIZEOF_BYTE;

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

        public const int BLUETOOTH_OK = 0;
		public const int BLUETOOTH_FAULTY = 1;

		private static string[] SUB_CODE_NAMES = new string[] {"BLUETOOTH_OK", "BLUETOOTH_FAULTY"};

		public override string ToString()
		{
			return base.ToString() + " subCode=" + ((0 < mySubCode && mySubCode <= SUB_CODE_NAMES.Length) ? SUB_CODE_NAMES[mySubCode-1] : (mySubCode + "(unknown)"));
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
				if (myEventType == BarEvent.BLUETOOTH_FAULT_EVENT)
				{
					if (myDataOffset + DATA_SIZE <= buffer.Length)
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
			return base.isSame(other) && mySubCode == ((BluetoothFaultEvent)other).getSubCode();
		}
	} // end class BluetoothFaultEvent


}