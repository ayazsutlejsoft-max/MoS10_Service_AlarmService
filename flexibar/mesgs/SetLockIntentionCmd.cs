// ============================================

// ============================================

using FlexiBarStub4.flexibar.bartools.util;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //
    /// </summary>

    /// 
    public class SetLockIntentionCmd : SmallCmd<SmallReply>
	{
		public SetLockIntentionCmd() : base(MesgTypes.SET_LOCK_INTENTION)
		{
		}

		public SetLockIntentionCmd(int intendedState) : this(intendedState,REQ_FROM_BS, 0)
		{
		}

		public SetLockIntentionCmd(int intendedState, int requestor, int timeout) : base(MesgTypes.SET_LOCK_INTENTION)
		{
			IntendedState = intendedState;
			Requestor = requestor;
			Timeout = timeout;
		}

		// The intended states.
		public const int INTENDED_NONE = 0;
		public const int INTENDED_UNLOCKED = 1;
		public const int INTENDED_LOCKED = 2;

		// Where the request came from.
		public const int REQ_FROM_BS = 0;
		public const int REQ_FROM_TEST_SET = 1;
		public const int REQ_FROM_REFILLER = 2;
		public const int REQ_FROM_COMM_FAIL = 3;
		public const int REQ_FROM_MAINS_FAIL = 4;
		public const int REQ_FROM_POWER_FAIL = 5;
		public const int N_REQUESTORS = 6;
		public const int REQ_INVALID = 255;

		private static readonly int DATA_SIZE = 2 * Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD;
		private static IntToStringMap intentionMap = new IntToStringMap();
		private static IntToStringMap requestorMap = new IntToStringMap();

		static SetLockIntentionCmd()
		{
			// Find string: <public static final int ([A-Z_]+)[^\n]+>
			// Replace string: <toStringMap.add\($1,"$1"\);>
			intentionMap.add(INTENDED_NONE,"NONE");
			intentionMap.add(INTENDED_UNLOCKED,"UNLOCKED");
			intentionMap.add(INTENDED_LOCKED,"LOCKED");

			requestorMap.add(REQ_FROM_BS,"BS");
			requestorMap.add(REQ_FROM_TEST_SET,"TEST_SET");
			requestorMap.add(REQ_FROM_REFILLER,"REFILLER");
			requestorMap.add(REQ_FROM_COMM_FAIL,"COMM_FAIL");
			requestorMap.add(REQ_FROM_MAINS_FAIL,"MAINS_FAIL");
			requestorMap.add(REQ_FROM_POWER_FAIL,"POWER_FAIL");
			requestorMap.add(REQ_INVALID,"INVALID");
		}

		private int myIntendedState;
		private int myRequestor;
		private int myTimeout;

		public static string intentionName(int value)
		{
			return intentionMap.getString(value);
		}

		public static bool isValidIntention(int intention)
		{
			return INTENDED_NONE <= intention && intention <= INTENDED_LOCKED;
		}

		public static bool isValidRequestor(int requestor)
		{
			return REQ_FROM_BS <= requestor && requestor <= REQ_FROM_POWER_FAIL;
		}

		public static string requestorName(int value)
		{
			return requestorMap.getString(value);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE == buffer.Length)
				{
					myIntendedState = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myRequestor = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myTimeout = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}
			return res;
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian(myIntendedState, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myRequestor, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myTimeout, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			return base.encode(res);
		}

		public virtual int IntendedState
		{
			get
			{
				return myIntendedState;
			}
			set
			{
				myIntendedState = value;
			}
		}

		public virtual int Requestor
		{
			get
			{
				return myRequestor;
			}
			set
			{
				myRequestor = value;
			}
		}

		public virtual int Timeout
		{
			get
			{
				return myTimeout;
			}
			set
			{
				myTimeout = value;
			}
		}

		public virtual bool ValidIntention
		{
			get
			{
				return isValidIntention(myIntendedState);
			}
		}

		public virtual bool ValidRequestor
		{
			get
			{
				return isValidRequestor(myRequestor);
			}
		}




		public override string ToString()
		{
			return MesgTypes.mesgTypeName(getType()) + " intendedState=" + intentionName(myIntendedState) + " requestor=" + requestorName(myRequestor);

		}
	} // end class SetLockIntentionCmd

}