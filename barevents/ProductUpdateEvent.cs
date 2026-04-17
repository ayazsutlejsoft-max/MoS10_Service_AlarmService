using FlexiBarStub4.flexibar.mesgs;
using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -           
    /// <summary>        
    /// @deprecated
    /// </summary>
    [Obsolete]
	public class ProductUpdateEvent : ExternalEvent, IProductEvent
	{
		public ProductUpdateEvent() : base(BarEvent.PRODUCT_UPDATE_EVENT)
		{
		}

		public ProductUpdateEvent(ProductUpdateEventData eventData) : base(BarEvent.PRODUCT_UPDATE_EVENT)
		{
            setProductID(eventData.getProductID());
            setProductQty(eventData.getProductQty());
            setCouponQty(eventData.getCouponQty());
            setPrice(eventData.getPrice());
            setCouponPrice(eventData.getCouponPrice());
        }

		private int myProductID;
		private int myProductQty;
		private int myCouponQty;
		private float myPrice;
		private float myCouponPrice = 0f;

		private new static readonly int DATA_SIZE = 1 * Limits.SIZEOF_WORD + 2 * Limits.SIZEOF_BYTE + 1 * Limits.SIZEOF_FLOAT;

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

        public float getPrice()
        {
            return myPrice;
        }

        public void setPrice(float price)
        {
            myPrice = price;
        }

        public float getCouponPrice()
        {
            return myCouponPrice;
        }

        public void setCouponPrice(float couponPrice)
        {
            myCouponPrice = couponPrice;
        }

        public string getParams()
        {
            return "ProductUpdateEvent: params ??";
        }

        public override string ToString()
		{
			return base.ToString() + " productID=" + myProductID + " productQty=" + myProductQty + " couponQty=" + myCouponQty + " price=" + myPrice + (myCouponQty == 0 ? "" : (" couponPrice=" + myCouponPrice));
		}

		public override sbyte[] encode()
		{
			int size = DATA_SIZE;
			// in case we have coupons, a coupon price will be included
			if (myCouponQty > 0)
			{
				size += Limits.SIZEOF_FLOAT;
			}
			sbyte[] res = new sbyte[size];
			int offset = 0;
			Utils.intToLittleEndian(myProductID, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myProductQty, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myCouponQty, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			//Utils.intToLittleEndian(Float.floatToIntBits(myPrice), res, offset, Limits.SIZEOF_FLOAT);
			Utils.intToLittleEndian(int.Parse(myPrice.ToString()), res, offset, Limits.SIZEOF_FLOAT);
			offset += Limits.SIZEOF_FLOAT;
			if (myCouponQty > 0)
			{
				//Utils.intToLittleEndian(Float.floatToIntBits(myCouponPrice), res, offset, Limits.SIZEOF_FLOAT);
				//Not sure if this would work as there is no conversion ofintbitstofloat --- 
				//RD 27/06/2022
				myPrice = float.Parse(myCouponPrice.ToString());

				offset += Limits.SIZEOF_FLOAT;
			}
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.PRODUCT_UPDATE_EVENT)
				{
					if (myDataOffset + DATA_SIZE <= buffer.Length)
					{
						myProductID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
						myProductQty = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
						myDataOffset += Limits.SIZEOF_BYTE;
						myCouponQty = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
						myDataOffset += Limits.SIZEOF_BYTE;
						//myPrice = Float.intBitsToFloat(Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_FLOAT));
						myPrice = float.Parse(Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_FLOAT).ToString());
						myDataOffset += Limits.SIZEOF_FLOAT;
						if (myCouponQty > 0)
						{
							// we have coupon price also
							if (myDataOffset + Limits.SIZEOF_FLOAT <= buffer.Length)
							{
								//myCouponPrice = Float.intBitsToFloat(Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_FLOAT));
								myCouponPrice = float.Parse(Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_FLOAT).ToString());
								myDataOffset += Limits.SIZEOF_FLOAT;
							}
							else
							{
								//throw new MesgTooSmallException();
							}
						}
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
			return base.isSame(other) && myProductID == ((ProductUpdateEvent)other).getProductID() && myProductQty == ((ProductUpdateEvent)other).getProductQty() && myCouponQty == ((ProductUpdateEvent)other).getCouponQty() && myPrice == ((ProductUpdateEvent)other).getPrice() && myCouponPrice == ((ProductUpdateEvent)other).getCouponPrice();
		}
	} // end class ProductUpdateEvent

}