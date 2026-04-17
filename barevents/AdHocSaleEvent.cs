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

    /// RD - 26/07/2022 -   
    /// <summary>	
    /// </summary>
    public class AdHocSaleEvent : ExternalEvent, IRoomEvent, IProductEvent
    {
		public AdHocSaleEvent() : base(BarEvent.AD_HOC_SALE_EVENT)
		{
		}

		public AdHocSaleEvent(AdHocSaleEventData data) : base(BarEvent.AD_HOC_SALE_EVENT)
		{
            setEventTime(data.getEventTime());
            setRoomID(data.getRoomID());
            setUserID(data.getUserID());
            setProductID(data.getProductID());
            setProductQty(data.getProductQty());
            setCouponQty(data.getCouponQty());
        }
		public AdHocSaleEvent(int pEventId, int pEventType, int pEventSize, int pDataOffset, int pEventTime, int pRoomID, int pUserID, int pProductID, int pProductQty, int pCouponQty)
		{

			myEventId = pEventId;
			myEventType = pEventType;
			myEventSize = pEventSize; // Filled in by Datastore plugin; 1 byte.
			myDataOffset = pDataOffset;
			//myEventTime = pEventTime; commented for now RD 04/07/2022
			myRoomID = pRoomID;
			myUserID = pUserID;
			myProductID = pProductID;
			myProductQty = pProductQty;
			myCouponQty = pCouponQty;
		}

		private int myRoomID=0;
		private int myUserID = 0;
		private int myProductID = 0;
		private int myProductQty = 0;
		private int myCouponQty = 0;
		private new static readonly int DATA_SIZE = 1 * Limits.SIZEOF_LONG + 3 * Limits.SIZEOF_WORD + 2 * Limits.SIZEOF_BYTE;

        public int getRoomID()
        {
            return myRoomID;
        }

        public void setRoomID(int barID)
        {
            myRoomID = barID;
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
            return "AdHocSaleEvent: params ??";
        }

        public override string ToString()
		{
			return base.ToString() 
				+ " barID=" + myRoomID 
				+ " userID=" + myUserID 
				+ " productID=" + myProductID 
				+ " productQty=" + myProductQty 
				+ " couponQty=" + myCouponQty;
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToLittleEndian(getEventTime(), res, offset, Limits.SIZEOF_LONG);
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


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.AD_HOC_SALE_EVENT)
				{
					if (myDataOffset + DATA_SIZE <= buffer.Length)
					{
                        setEventTime(Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG));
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
			return base.isSame(other) 
				&& 
				myRoomID == ((AdHocSaleEvent)other).getRoomID() 
				&& 
				myUserID == ((AdHocSaleEvent)other).getUserID() 
				&& 
				myProductID == ((AdHocSaleEvent)other).getProductID() 
				&& 
				myProductQty == ((AdHocSaleEvent)other).getProductQty() 
				&& 
				myCouponQty == ((AdHocSaleEvent)other).getCouponQty();
		}
	} // end class AdHocSaleEvent

}