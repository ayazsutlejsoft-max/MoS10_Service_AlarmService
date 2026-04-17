// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    using FlexiBarStub4.flexibar.mesgs;
    //using Limits = FlexiBarStub4.flexibar.mesgs.Limits;
    using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;
    /// RD - 31/07/2022 -           
    /// <summary>
    /// </summary>
    public class MenuChangeEventData : ExternalEventData
	{
		public MenuChangeEventData() : base(BarEvent.MENU_CHANGE_EVENT)
		{
		}

		public MenuChangeEventData(int newMenuID) : base(BarEvent.MENU_CHANGE_EVENT)
		{
			myNewMenuID = newMenuID;
		}

		private int myNewMenuID;
		private static readonly int DATA_SIZE = 1 * Limits.SIZEOF_WORD;

        public override ExternalEvent getEvent()
        {
            return new MenuChangeEvent(this);
        }

        public int getNewMenuID()
        {
            return myNewMenuID;
        }

        public void setNewMenuID(int newMenuID)
        {
            myNewMenuID = newMenuID;
        }

        public String getParams()
        {
            return "MenuChangeEventData: params ??";
        }

        public override string ToString()
		{
			return base.ToString() + "[" + "newMenuID=" + myNewMenuID + "]";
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
						mySize += DATA_SIZE;
					}
					else
					{
						res = MesgResults.MESG_TOO_SMALL;
					}
				}
				else
				{
					res = MesgResults.INVALID_MESG_PARAMETER;
				}
			}

			return res;
		}

	} // end class MenuChangeEventData

}