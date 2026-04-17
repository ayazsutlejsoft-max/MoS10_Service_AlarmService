using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class RefillStatus : Status
	{
		public RefillStatus() : base(PluginTypes.REFILL)
		{
			//myLogger = Logger.getLogger(this.GetType().FullName);
		}

		private int myRefillState;
		private int myRefillLockState;
		private int myRefillLedIsOn;
		private const int DATA_SIZE = 3;

		public const int UNKNOWN_REFILL_STATE = 0;
		public const int NOT_REFILLING_REFILL_STATE = 1;
		public const int IS_REFILLING_REFILL_STATE = 2;

		public static readonly string[] REFILL_STATE_NAMES = new string[] { "UNKNOWN", "NOT_REFILLING", "REFILLING" };

		public static string getRefillStateName(int refillState)
		{
			return (0 <= refillState && refillState < REFILL_STATE_NAMES.Length) ? REFILL_STATE_NAMES[refillState] : "???";
		}

		public const int UNKNOWN_REFILL_LOCK_STATE = 0;
		public const int LOCKED_REFILL_LOCK_STATE = 1;
		public const int UNLOCKED_REFILL_LOCK_STATE = 2;
		public static readonly string[] REFILL_LOCK_STATE_NAMES = new string[] { "UNKNOWN", "LOCKED", "UNLOCKED" };

		public static string refillLockStateName(int refillLockState)
		{
			return (0 <= refillLockState && refillLockState < REFILL_LOCK_STATE_NAMES.Length) ? REFILL_LOCK_STATE_NAMES[refillLockState] : "???";
		}

        public RefillStatus(int pRefillState, int pRefillLockState,
                        int pRefillLedIsOn, int pVersion) : base(PluginTypes.REFILL)
        {
            myRefillState = pRefillState;
            myRefillLockState = pRefillLockState;
            myRefillLedIsOn = pRefillLedIsOn;
            myVersion = pVersion;
        }
        public virtual void reset()
		{
			myRefillState = UNKNOWN_REFILL_STATE;
			myRefillLockState = UNKNOWN_REFILL_LOCK_STATE;
			myRefillLedIsOn = (sbyte)0;
			updateDisplay();
		}

		public virtual Status Status
		{
			set
			{
				if (value is RefillStatus)
				{
					RefillStatus s = (RefillStatus)value;

					RefillState = s.RefillState;
					RefillLockState = s.RefillLockState;
					RefillLedIsOn = s.RefillLedIsOn;
					updateDisplay();
				}
			}
		}

		public virtual int RefillState
		{
			get
			{
				return myRefillState;
			}
			set
			{
				myRefillState = value;
				updateDisplay();
			}
		}


		public virtual int RefillLockState
		{
			get
			{
				return myRefillLockState;
			}
			set
			{
				myRefillLockState = value;
				updateDisplay();
			}
		}


		public virtual int RefillLedIsOn
		{
			get
			{
				return myRefillLedIsOn;
			}
			set
			{
				//myLogger.debug("setRefillLedIsOn(" + value + ")");
				myRefillLedIsOn = value;
				updateDisplay();
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			res[offset++] = (sbyte)myRefillState;
			res[offset++] = (sbyte)myRefillLockState;
			res[offset++] = (sbyte)myRefillLedIsOn;
			return base.encode(res);
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;
			res[offset++] = (sbyte)myRefillState;
			res[offset++] = (sbyte)myRefillLockState;
			res[offset++] = (sbyte)myRefillLedIsOn;

			if (tail != null)
			{
				Array.Copy(tail, 0, res, DATA_SIZE, tail.Length);
			}

			return base.encode(res);
		}

		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myRefillState = Utils.byteToInt(buffer[myDataOffset++]);
					myRefillLockState = Utils.byteToInt(buffer[myDataOffset++]);
					myRefillLedIsOn = Utils.byteToInt(buffer[myDataOffset++]);
					mySize += DATA_SIZE;
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}

		public override string ToString()
		{
			return base.ToString() + ", refillState=" + getRefillStateName(myRefillState) + ", refillLockState=" + refillLockStateName(myRefillLockState) + ", refillLedIsOn=" + (myRefillLedIsOn != 0) + ")";
		}

	} // end class RefillStatus

}
