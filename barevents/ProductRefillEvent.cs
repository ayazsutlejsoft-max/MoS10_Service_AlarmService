using FlexiBarStub4.flexibar.mesgs;
using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	
	[Obsolete]
    /// RD - 31/07/2022 -           
    /// <summary>    
    /// </summary>
    public class ProductRefillEvent : ExternalEvent, IProductEvent
	{
		public ProductRefillEvent() : base(BarEvent.PRODUCT_REFILL_EVENT)
		{
		}

		public ProductRefillEvent(ProductRefillEventData eventData) : base(BarEvent.PRODUCT_REFILL_EVENT)
		{
            setProductID(eventData.getProductID());
            setProductQty(eventData.getProductQty());
        }

		private int myProductID;
		private int myProductQty;
		private new static readonly int DATA_SIZE = 1 * Limits.SIZEOF_WORD + 1 * Limits.SIZEOF_BYTE;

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

        public String getParams()
        {
            return "ProductRefillEvent: params ??";
        }
        public override string ToString()
		{
			return base.ToString() + " productID=" + myProductID + " productQty=" + myProductQty;
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToLittleEndian(myProductID, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myProductQty, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.PRODUCT_REFILL_EVENT)
				{
					if (myDataOffset + DATA_SIZE <= buffer.Length)
					{
						myProductID = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
						myDataOffset += Limits.SIZEOF_WORD;
						myProductQty = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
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
			return base.isSame(other) && myProductID == ((ProductRefillEvent)other).getProductID() && myProductQty == ((ProductRefillEvent)other).getProductQty();
        }
	} // end class ProductRefillEvent

}