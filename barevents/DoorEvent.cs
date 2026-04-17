// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	//using InvalidEventTypeException = com.minibar.flexibar.mesgs.InvalidEventTypeException;
	//using Limits = FlexiBarStub4.flexibar.mesgs.Limits;
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	//using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
	using SetLockIntentionCmd = FlexiBarStub4.flexibar.mesgs.SetLockIntentionCmd;
	//using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;
	using DoorStatus = FlexiBarStub4.flexibar.pluginstatus.DoorStatus;
    using FlexiBarStub4.flexibar.mesgs;
    /// RD - 31/07/2022 -       
    /// /// <summary>	
    /// </summary>
    public class DoorEvent : InternalEvent
	{
		public DoorEvent() : base(BarEvent.DOOR_EVENT)
		{
		}

		public DoorEvent(DoorEventData doorEventData) : base(BarEvent.DOOR_EVENT)
		{
            mySubCode = doorEventData.getSubCode();
            myLockState = doorEventData.getLockState();
            myRequestor = doorEventData.getRequestor();
        }
		public DoorEvent(int pEventId, int pEventType, int pEventSize, int pDataOffset, int pEventTime, int pGipNumber, int pGipAddress, int pSubCode, int pLockState, int pRequestor, int pTemperature)
		{

			myEventId = pEventId;
			myEventType = pEventType;
			myEventSize = pEventSize; // Filled in by Datastore plugin; 1 byte.
			myDataOffset = pDataOffset;
			myEventTime = pEventTime;
			myGipN = pGipNumber;
			myGipAddress = pGipAddress;
			mySubCode = pSubCode;
			myLockState = pLockState;
			myRequestor = pRequestor;
			myTemperature = pTemperature;
		}
		// myTemperature is only defined for DOOR_TEMP_EVENT, for other events it is undefined, 
		// set to -255, which is out of range. 

		public DoorEvent(int pTemperature) : base(BarEvent.DOOR_EVENT)
		{
				mySubCode = DOOR_TEMP_EVENT;
				myTemperature = pTemperature;
		}

		private int mySubCode;
		private int myLockState;
		private int myRequestor;
		private int myTemperature = -255; // range is -127 to 127, this indicates it is uninitialized.
										// likewise, it is not included in encoding or decoding 
										// because it is not transmitted to or received from a bar. Instead, 
										// when the subcode indicates a DOOR_TEMP_EVENT this means the temperature
										// will be stored in the lock state. 
		private new static readonly int DATA_SIZE = 3 * Limits.SIZEOF_BYTE;

        public int getSubCode()
        {
            return mySubCode;
        }

        public void setSubCode(int subCode)
        {
            mySubCode = subCode;
        }

        public int getLockState()
        {
            return myLockState;
        }

        public void setLockState(int lockState)
        {
            myLockState = lockState;
        }

        public int getRequestor()
        {
            return myRequestor;
        }

        public void setRequestor(int requestor)
        {
            myRequestor = requestor;
        }

        public String getSubCodeName()
        {
            return SUB_CODE_NAMES[mySubCode - 1];
        }

        public int getTemperature()
        {
            return myTemperature;
        }

        public const int DOOR_IS_OPEN_EVENT = 1;
		public const int DOOR_IS_CLOSED_EVENT = 2;
		public const int INTENDED_LOCK_STATE_EVENT = 3;
		public const int ACTUAL_LOCK_STATE_EVENT = 4;
		public const int DOOR_TEMP_EVENT = 5;

		private static string[] SUB_CODE_NAMES = new string[] {"DOOR_IS_OPEN_EVENT", "DOOR_IS_CLOSED_EVENT", "INTENDED_LOCK_STATE_EVENT", "ACTUAL_LOCK_STATE_EVENT", "DOOR_TEMP_EVENT"};

		public override string ToString()
		{
			string res = base.ToString() + " subCode=" + (0 < mySubCode && mySubCode <= SUB_CODE_NAMES.Length ? SUB_CODE_NAMES[mySubCode-1] : (mySubCode + "(unknown)")) + " lockState=";

			switch (mySubCode)
			{
				case DOOR_IS_OPEN_EVENT:
				case DOOR_IS_CLOSED_EVENT:
					res += DoorStatus.lockStateName(myLockState);
					break;

				case INTENDED_LOCK_STATE_EVENT:
					res += SetLockIntentionCmd.intentionName(myLockState);
					break;

				case ACTUAL_LOCK_STATE_EVENT:
					res += DoorStatus.lockStateName(myLockState);
					break;

				case DOOR_TEMP_EVENT:
					res += " temp= " + myTemperature;
					break;
			}

			if (myRequestor != SetLockIntentionCmd.REQ_INVALID)
			{
				res += " requestor=" + SetLockIntentionCmd.requestorName(myRequestor);
			}
			return res;
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			res[offset++] = (sbyte) mySubCode;
			res[offset++] = (sbyte) myLockState;
			res[offset++] = (sbyte) myRequestor;
			return base.encode(res);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.DOOR_EVENT)
				{
					if (myDataOffset < buffer.Length)
					{
						mySubCode = Utils.byteToInt(buffer[myDataOffset++]);
						if (mySubCode == DOOR_TEMP_EVENT)
						{
							myTemperature = (int) buffer[myDataOffset]; // temperature stored in lockstate.
						}
						myLockState = Utils.byteToInt(buffer[myDataOffset++]);
						myRequestor = Utils.byteToInt(buffer[myDataOffset++]);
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
			bool temperatureOk = true;
			if ((mySubCode == DOOR_TEMP_EVENT) && (mySubCode == ((DoorEvent)other).getSubCode()))
			{
				if (myTemperature != ((DoorEvent) other).getTemperature())
				{
					temperatureOk = false;
				}
			}
			return base.isSame(other) && mySubCode == ((DoorEvent)other).getSubCode() && myLockState == ((DoorEvent)other).getLockState() && myRequestor == ((DoorEvent)other).getRequestor() && temperatureOk;
		}
	} // end class DoorEvent

}