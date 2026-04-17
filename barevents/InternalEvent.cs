using FlexiBarStub4.flexibar.mesgs;
using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	//using Limits = FlexiBarStub4.flexibar.mesgs.Limits;
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	//using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
	//using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;

    /// RD - 31/07/2022 -           
    /// <summary>
    /// Superclass of internal bar events.
    /// </summary>
    public abstract class InternalEvent : BarEvent
	{
		public InternalEvent()
		{
		}

		public InternalEvent(int eventType) : base(eventType)
		{
		}

		// All three of these are filled in by the Datastore plugin.
		protected internal int myEventTime; // 4 bytes, LSB..MSB
		protected internal int myGipN; // 1 byte
		protected internal int myGipAddress; // 1 byte

		private new static readonly int DATA_SIZE = Limits.SIZEOF_LONG + 2 * Limits.SIZEOF_BYTE;

        public int getEventTime()
        {
            return myEventTime;
        }

        public void setEventTime(int eventTime)
        {
            myEventTime = eventTime;
        }

        public int getGipN()
        {
            return myGipN;
        }

        public void setGipN(int gipN)
        {
            myGipN = gipN;
        }

        public int getGipAddress()
        {
            return myGipAddress;
        }

        public void setGipAddress(int gipAddress)
        {
            myGipAddress = gipAddress;
        }


        public override string ToString()
		{
			return base.ToString() + " barTime=" + myEventTime + " gip=" + myGipN + " addr=" + myGipAddress;
		}

		public override sbyte[] encode()
		{
			return this.encode(new sbyte[0]);
		}

		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;
			Utils.intToLittleEndian(myEventTime, res, offset, Limits.SIZEOF_LONG);
			offset += Limits.SIZEOF_LONG;
			res[offset++] = (sbyte) myGipN;
			res[offset++] = (sbyte) myGipAddress;
			if (tail != null)
			{
				Array.Copy(tail, 0, res, offset, tail.Length);
			}
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myEventTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG);
					myDataOffset += Limits.SIZEOF_LONG;
					myGipN = Utils.byteToInt(buffer[myDataOffset++]);
					myGipAddress = Utils.byteToInt(buffer[myDataOffset++]);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}

		public override bool isSame(BarEvent other)
		{
			return base.isSame(other) && myEventTime == ((InternalEvent)other).getEventTime() && myGipN == ((InternalEvent)other).getGipN() && myGipAddress == ((InternalEvent)other).getGipAddress();
        }
	} // end class InternalEvent

}