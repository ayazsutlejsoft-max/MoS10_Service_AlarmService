using Microsoft.VisualBasic;
using System;
using System.Text;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// PMS <-- Base Station
    /// </summary>

    internal class PmsVoidSaleMesg : PmsMesg, PmsVoidSale, PmsWebMesg
	{

		//private static Logger ourLogger = Logger.getLogger(typeof(PmsVoidSaleMesg));
		protected internal string myRoomID;
		protected internal int mySaleNumber;
		protected internal string myDescription;
		protected internal int myItemNumber;
		protected internal int myPriceInSmallestCurrencyUnit;
		protected internal double myPrice;
		protected internal DateTime mySaleTime;
		protected internal DateTime myVoidSaleTime;

		internal PmsVoidSaleMesg(int pSaleNumber, string pRoomID, string pDescription, int pItemNumber, double pPrice, DateTime pSaleTime, DateTime pVoidSaleTime)
		{
			mySaleNumber = pSaleNumber;
			myRoomID = pRoomID;
			myDescription = pDescription;
			myItemNumber = pItemNumber;
			setPrice(pPrice);
			mySaleTime = pSaleTime;
			myVoidSaleTime = pVoidSaleTime;
		}

		private static readonly int MESG_SIZE = FRAMING_SIZE + CMD_SIZE + SALE_NUMBER_SIZE + PmsMesg.RoomIDSize + ITEM_NUMBER_SIZE + SALE_PRICE_SIZE + DESCRIPTION_SIZE + 2 * DATE_SIZE;


		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getRoomID() </seealso>
		public virtual string RoomID
		{
			get
			{
				return myRoomID;
			}
		}
        public int Price
        {
			get
			{
				return myPriceInSmallestCurrencyUnit;
            }
        }

        /// <seealso cref= com.minibar.flexibar.framework.PmsSale#getDescription() </seealso>
        public virtual string Description
		{
			get
			{
				return myDescription;
			}
		}
		public virtual int ItemNumber
		{
			get
			{
				// Hack: Product code should be sent instead of location number
				// return myItemNumber;
				return myItemNumber % 100;
			}
		}

		public virtual int SaleNumber
		{
			get
			{
				return mySaleNumber;
			}
		}
		public virtual int VoidSaleNumber
		{
			get
			{
				return mySaleNumber;
			}
		}
		public virtual int getPrice()
		{
			return myPriceInSmallestCurrencyUnit;
		}

		public virtual double ProductSalePrice
		{
			get
			{
				return myPrice;
			}
		}

		/// <summary>
		/// Calculates the double myPrice and int myPriceInSmallestCurrencyUnit
		/// fields using Hotel parameters.
		/// This calculation must be performed on the web application, not here. 
		/// The price will be calculated in the web application before it is passed here. </summary>
		/// <param name="pPrice">
		///            price </param>
		/// <param name="netPrice"> </param>
		protected internal virtual void setPrice(double pPrice)
		{
				myPrice = pPrice;
				myPriceInSmallestCurrencyUnit = (int) (long)Math.Round(Math.Pow(10,2) * myPrice, MidpointRounding.AwayFromZero);

		}

		public virtual DateTime SaleTime
		{
			get
			{
				return mySaleTime;
			}
		}
		public virtual DateTime VoidSaleTime
		{
			get
			{
				return myVoidSaleTime;
			}
		}

		/// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
		/// or null if not. The bytes do NOT include the framing and BCC characters (which
		/// have already been checked for validity). </returns>
		internal static PmsVoidSaleMesg decode(sbyte[] data, int offset, int size)
		{
			return null; // pro tem
		}

		/// <summary>
		/// Generate the bytes of the PmsVoidSaleMesg in the given buffer, ready to send
		/// (i.e. with framing and BCC ready). </summary>
		/// <param name="buffer"> the place to put the bytes. </param>
		/// <returns> the number of bytes in the message (at offset zero),
		/// or zero if the buffer isn't big enough. </returns>
		public override int encode(sbyte[] buffer)
		{
			if (buffer.Length < MESG_SIZE)
			{
				return 0;
			}

			int offset = 0;

			buffer[offset++] = PmsMesg.STX;
			buffer[offset++] = (sbyte) 'O';

			setBytes(buffer, offset, SaleNumber.ToString().TrimEnd('0'));
			offset += PmsMesg.SALE_NUMBER_SIZE;

			setBytes(buffer, offset, RoomID.ToString().TrimEnd('0'));
			offset += PmsMesg.RoomIDSize;

			setBytes(buffer, offset, ItemNumber.ToString().TrimEnd('0'));
			offset += PmsMesg.ITEM_NUMBER_SIZE;

			setBytes(buffer, offset, this.getPrice().ToString().TrimEnd('0'));
			offset += PmsMesg.SALE_PRICE_SIZE;

			setBytes(buffer, offset, this.Description.TrimStart('0')); 
			offset += PmsMesg.DESCRIPTION_SIZE;

			setBytes(buffer, offset, this.SaleTime.ToString()) ;
			offset += PmsMesg.DATE_SIZE;

			setBytes(buffer, offset, this.VoidSaleTime.ToString());
			offset += PmsMesg.DATE_SIZE;

			buffer[offset++] = PmsMesg.ETX;
			buffer[offset] = (sbyte) bcc(buffer, 1, offset - 1);
			offset++;

			return offset;
		}

		public override string ToString()
		{
			return "PmsVoidSaleMesg:" + " roomID=" + this.RoomID + " saleNumber=" + this.SaleNumber + " saleTime=" + this.SaleTime.ToString() + " voidSaleTime=" + this.VoidSaleTime.ToString() + " description=" + this.Description + " itemNumber=" + this.ItemNumber + " price=" + this.getPrice();
		}

		// Encodes the class in a format suitable for use with HTTP.

	}
}