using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class IrShelfSensor
	{
		private bool myOccupied;
		private int myState;
		private int myVendCount; // Modulo 8.

		public virtual bool isSame(IrShelfSensor other)
		{
			return myOccupied == other.Occupied && myState == other.State && myVendCount == other.VendCount;
		}

		public virtual IrShelfSensor Values
		{
			set
			{
				Occupied = value.Occupied;
				State = value.State;
				VendCount = value.VendCount;
			}
		}

		public virtual bool Occupied
		{
			get
			{
				return myOccupied;
			}
			set
			{
				myOccupied = value;
			}
		}


		public virtual int State
		{
			get
			{
				return myState;
			}
			set
			{
				myState = value;
			}
		}


		public virtual int VendCount
		{
			get
			{
				return myVendCount;
			}
			set
			{
				myVendCount = value;
			}
		}


		public virtual void reset()
		{
			myState = myVendCount = 0;
		}

		public virtual void incrementVendCount()
		{
			myVendCount++;
			myVendCount %= 8;
		}

		public virtual int PackedState
		{
			get
			{
				return (sbyte)(((myState << IrShelfStatus.FSM_STATE_SHIFT) & ~IrShelfStatus.VEND_COUNT_MASK) | (myVendCount & IrShelfStatus.VEND_COUNT_MASK));
			}
		}

		public virtual int FromPackedState
		{
			set
			{
				myState = (sbyte)((value >> IrShelfStatus.FSM_STATE_SHIFT) & IrShelfStatus.FSM_STATE_MASK);
				myVendCount = (sbyte)(value & IrShelfStatus.VEND_COUNT_MASK);
			}
		}
	}

}
