using FlexiBarStub4.flexibar.mesgs;
using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	//using Limits = FlexiBarStub4.flexibar.mesgs.Limits;
	using MesgCodec = FlexiBarStub4.flexibar.mesgs.MesgCodec;
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;

    /// RD - 31/07/2022 -           
    /// <summary>
    /// Superclass of the event data sent by plugins to the datastore plugin.
    /// </summary>
    public abstract class EventData : MesgCodec
	{

		public EventData()
		{
		}

		public EventData(int eventType)
		{
			myEventType = eventType;
		}

		protected internal int myEventType;
		protected internal int mySize;
		protected internal int myDataOffset;
		private static readonly int DATA_SIZE = 1 * Limits.SIZEOF_BYTE;

        public abstract BarEvent getEvent();

        public int getEventType()
        {
            return myEventType;
        }

        public void setEventType(int eventType)
        {
            myEventType = eventType;
        }

        public int getSize()
        {
            return mySize;
        }

        public void setSize(int size)
        {
            mySize = size;
        }

        public int getDataOffset()
        {
            return myDataOffset;
        }

        public void setDataOffset(int dataOffset)
        {
            myDataOffset = dataOffset;
        }


        public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToLittleEndian(myEventType, res, offset, Limits.SIZEOF_BYTE);
			return res;
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;
			Utils.intToLittleEndian(myEventType, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			if (tail != null)
			{
				Array.Copy(tail, 0, res, offset, tail.Length);
			}
			return res;
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = MesgResults.OK;
			if (offset + DATA_SIZE <= buffer.Length)
			{
				myEventType = Utils.littleEndianToInt(buffer, offset, Limits.SIZEOF_BYTE);
				offset += Limits.SIZEOF_BYTE;
				myDataOffset = offset;
				mySize = DATA_SIZE;
			}
			else
			{
				res = MesgResults.MESG_TOO_SMALL;
			}

			return res;
		}

		public static EventData decodeEventData(sbyte[] buffer, int offset)
		{
			EventData ev = null;

			if ((ev = new DndEventData()).decode(buffer,offset) == MesgResults.OK || (ev = new RefillStartEventData()).decode(buffer,offset) == MesgResults.OK || (ev = new MenuChangeEventData()).decode(buffer,offset) == MesgResults.OK || (ev = new RefillEndEventData()).decode(buffer,offset) == MesgResults.OK || (ev = new BarNotUsedEventData()).decode(buffer,offset) == MesgResults.OK || (ev = new AdHocSaleEventData()).decode(buffer,offset) == MesgResults.OK)
			{
			}
			else
			{
				ev = null;
			}

			return ev;
		}

		public virtual bool isSame(EventData other)
		{
			return myEventType == other.getEventType() && mySize == other.getSize();
		}
	} // end class EventData

}