using FlexiBarStub4.flexibar.mesgs;
using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -           
    /// <summary>
    /// </summary>
    [Obsolete]
	public class ProductRefillEventData : ExternalEventData
	{
		public ProductRefillEventData() : base(BarEvent.PRODUCT_REFILL_EVENT)
		{
		}

		public ProductRefillEventData(int productID, int productQty) : base(BarEvent.PRODUCT_REFILL_EVENT)
		{
			myProductID = productID;
			myProductQty = productQty;
		}

		private int myProductID;
		private int myProductQty;
		private static readonly int DATA_SIZE = 1 * Limits.SIZEOF_WORD + 1 * Limits.SIZEOF_BYTE;

        public override ExternalEvent getEvent()
        {
            return new ProductRefillEvent(this);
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

        public string getParams()
        {
            return "ProductRefillEventData: params ??";
        }

        public override string ToString()
		{
			return base.ToString() + "[" + "productID=" + myProductID + ",productQty=" + myProductQty + "]";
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
	} // end class ProductRefillEventData

}