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
    /// RD - 31/07/2022 -           
    /// <summary>
    /// </summary>
    public class MenuChangeEvent : ExternalEvent
	{
		public MenuChangeEvent() : base(BarEvent.MENU_CHANGE_EVENT)
		{
		}

		public MenuChangeEvent(MenuChangeEventData eventData) : base(BarEvent.MENU_CHANGE_EVENT)
		{
            setNewMenuID(eventData.getNewMenuID());
        }
		public MenuChangeEvent(int pEventId, int pEventType, int pEventSize, int pDataOffset, int pEventTime, int pNewMenuId)
		{

			myEventId = pEventId;
			myEventType = pEventType;
			myEventSize = pEventSize; // Filled in by Datastore plugin; 1 byte.
			myDataOffset = pDataOffset;
			//myEventTime = pEventTime; Commented due to protection level RD 31/07/2022
			//myNewMenuId = pNewMenuId;
		}

		private int myNewMenuID;
		private new static readonly int DATA_SIZE = 1 * Limits.SIZEOF_WORD;

        public int getNewMenuID()
        {
            return myNewMenuID;
        }

        public void setNewMenuID(int newMenuID)
        {
            myNewMenuID = newMenuID;
        }

        public string getParams()
        {
            return "MenuChangeEvent: params ??";
        }

        public string toString()
        {
			return base.ToString() + " newMenuID=" + myNewMenuID;
        }

        public override string ToString()
		{
			return base.ToString() + " newMenuID=" + myNewMenuID;
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToLittleEndian(myNewMenuID, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.MENU_CHANGE_EVENT)
				{
					if (myDataOffset + DATA_SIZE <= buffer.Length)
					{
						myNewMenuID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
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
			return base.isSame(other) && myNewMenuID == ((MenuChangeEvent)other).getNewMenuID();
		}
	} // end class MenuChangeEvent

}