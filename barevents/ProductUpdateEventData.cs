using FlexiBarStub4.flexibar.mesgs;
using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	//using Limits = com.minibar.flexibar.mesgs.Limits;
	//using MesgResults = com.minibar.flexibar.mesgs.MesgResults;
	//using Utils = com.minibar.flexibar.mesgs.Utils;

	[Obsolete]
    /// RD - 31/07/2022 -           
    /// <summary>            
    /// </summary>
    public class ProductUpdateEventData : ExternalEventData
	{
		public ProductUpdateEventData() : base(BarEvent.PRODUCT_UPDATE_EVENT)
		{
		}

		public ProductUpdateEventData(int productID, int productQty, int couponQty, float price, float couponPrice) : base(BarEvent.PRODUCT_UPDATE_EVENT)
		{
			myProductID = productID;
			myProductQty = productQty;
			myCouponQty = couponQty;
			myPrice = price;
			myCouponPrice = couponPrice;
		}

		private int myProductID;
		private int myProductQty;
		private int myCouponQty;
		private float myPrice;
		private float myCouponPrice;

		private static readonly int DATA_SIZE = 1 * Limits.SIZEOF_WORD + 2 * Limits.SIZEOF_BYTE + 1 * Limits.SIZEOF_FLOAT;

        public override ExternalEvent getEvent()
        {
            return new ProductUpdateEvent(this);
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

        public float getCouponPrice()
        {
            return myCouponPrice;
        }

        public void setCouponPrice(float couponPrice)
        {
            myCouponPrice = couponPrice;
        }

        public float getPrice()
        {
            return myPrice;
        }

        public void setPrice(float price)
        {
            myPrice = price;
        }

        public string getParams()
        {
            return "ProductUpdateEventData: params ??";
        }

        public override string ToString()
		{
			return base.ToString() + "[" + "productID=" + myProductID + ",productQty=" + myProductQty + ",couponQty=" + myCouponQty + ",price=" + myPrice + ",couponPrice=" + myCouponPrice + "]";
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
				Utils.intToLittleEndian(int.Parse(myCouponPrice.ToString()), res, offset, Limits.SIZEOF_FLOAT);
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
						//Not sure if this woudl work as there is no conversion ofintbitstofloat --- 
						//RD 27/06/2022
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
								mySize += Limits.SIZEOF_FLOAT;
							}
							else
							{
								res = MesgResults.MESG_TOO_SMALL;
							}
						}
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

	} // end class ProductUpdateEventData

}