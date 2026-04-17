// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    using FlexiBarStub4.flexibar.mesgs;    
    using Utils = FlexiBarStub4.flexibar.mesgs.Utils;

    /// RD - 31/07/2022 -           
    /// <summary>                
    /// </summary>
    
    public class ShelfEventData : EventData
	{
		public ShelfEventData() : base(BarEvent.SHELF_EVENT)
		{
		}

		public ShelfEventData(int subCode, int sensorN) : this()
		{
			mySubCode = subCode;
			mySensorN = sensorN;
		}

		private int mySubCode;
		private int mySensorN;
		private static readonly int DATA_SIZE = 2 * Limits.SIZEOF_BYTE;

        public override BarEvent getEvent()
        {
            return new ShelfEvent(this);
        }

        public int getSubCode()
        {
            return mySubCode;
        }

        public void setSubCode(int subCode)
        {
            mySubCode = subCode;
        }

        public int getSensorN()
        {
            return mySensorN;
        }

        public void setSensorN(int sensorN)
        {
            mySensorN = sensorN;
        }
        public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToLittleEndian(mySubCode, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(mySensorN, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			return base.encode(res);
		}

		public override bool isSame(EventData other)
		{
			return base.isSame(other) && mySubCode == ((ShelfEventData)other).getSubCode() && mySensorN == ((ShelfEventData)other).getSensorN();
        }
	} // end class ShelfEventData

}