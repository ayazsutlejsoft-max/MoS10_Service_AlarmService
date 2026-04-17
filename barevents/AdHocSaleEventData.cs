// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    using FlexiBarStub4.flexibar.mesgs;
    using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	//using Limits = FlexiBarStub4.flexibar.mesgs.Limits;
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;


    /// RD - 26/07/2022 -   
    /// <summary>	
    /// </summary>

    public class AdHocSaleEventData : ExternalEventData
	{
		public AdHocSaleEventData() : base(BarEvent.AD_HOC_SALE_EVENT)
		{
		}

		public AdHocSaleEventData(int eventTime, int roomID, int userID, int productID, int productQty, int couponQty) : base(BarEvent.AD_HOC_SALE_EVENT)
		{
			myEventTime = eventTime;
			myRoomID = roomID;
			myUserID = userID;
			myProductID = productID;
			myProductQty = productQty;
			myCouponQty = couponQty;
		}

		private int myEventTime;
		private int myRoomID;
		private int myUserID;
		private int myProductID;
		private int myProductQty;
		private int myCouponQty;
		private static readonly int DATA_SIZE = 1 * Limits.SIZEOF_LONG + 3 * Limits.SIZEOF_WORD + 2 * Limits.SIZEOF_BYTE;

        public override ExternalEvent getEvent()
        {
            return new AdHocSaleEvent(this);
        }
        public int getEventTime()
        {
            return myEventTime;
        }

        public void setEventTime(int externalTime)
        {
            myEventTime = externalTime;
        }

        public int getRoomID()
        {
            return myRoomID;
        }

        public void setRoomID(int roomID)
        {
            myRoomID = roomID;
        }

        public int getUserID()
        {
            return myUserID;
        }

        public void setUserID(int userID)
        {
            myUserID = userID;
        }

        public int getProductID()
        {
            return myProductID;
        }

        public void setProductID(int productID)
        {
            myProductID = productID;
        }

        public int getProductQty()
        {
            return myProductQty;
        }

        public void setProductQty(int productQty)
        {
            myProductQty = productQty;
        }

        public int getCouponQty()
        {
            return myCouponQty;
        }

        public void setCouponQty(int couponQty)
        {
            myCouponQty = couponQty;
        }

        public String getParams()
        {
            return "AdHocSaleEventData: params ??";
        }
        public override string ToString()
		{
			return base.ToString() + "[" + "externalTime=" + myEventTime + ",roomID=" + myRoomID + ",userID=" + myUserID + ",productID=" + myProductID + ",productQty=" + myProductQty + ",couponQty=" + myCouponQty + "]";
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToLittleEndian(myEventTime, res, offset, Limits.SIZEOF_LONG);
			offset += Limits.SIZEOF_LONG;
			Utils.intToLittleEndian(myRoomID, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myUserID, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myProductID, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myProductQty, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myCouponQty, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.AD_HOC_SALE_EVENT)
				{
					if (myDataOffset + DATA_SIZE <= buffer.Length)
					{
						myEventTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG);
						myDataOffset += Limits.SIZEOF_LONG;
						myRoomID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
						myUserID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
						myProductID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
						myProductQty = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
						myDataOffset += Limits.SIZEOF_BYTE;
						myCouponQty = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
						myDataOffset += Limits.SIZEOF_BYTE;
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
	} // end class AdHocSaleEventData

}