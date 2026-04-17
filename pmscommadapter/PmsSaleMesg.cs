// Version update - Build 1.24
using FlexiBarStub4.flexibar.common;
using FlexiBarStub4.utility;
using Microsoft.VisualBasic;
using System;
using System.Globalization;
using System.Text;


namespace FlexiBarStub4.flexibar.pmscommadapter
{


    /// RD - 9/9/2022 -  
    /// <summary>
    /// PMS <-- Base Station
    /// </summary>

    public class PmsSaleMesg : PmsMesg, PmsSale//, PmsWebMesg
	{
		//private static Logger ourLogger = Logger.getLogger(typeof(PmsSaleMesg));
		protected internal string myDescription;
		protected internal int myItemNumber;
		protected internal int myPriceInSmallestCurrencyUnit;
		protected internal double myPrice;
		protected internal string myRoomID;
		protected internal int mySaleNumber;
		protected internal DateTime mySaleTime;

		private static readonly int MESG_SIZE = FRAMING_SIZE + CMD_SIZE + SALE_NUMBER_SIZE + PmsMesg.RoomIDSize + ITEM_NUMBER_SIZE + SALE_PRICE_SIZE + DESCRIPTION_SIZE + DATE_SIZE;

        public PmsSaleMesg ()
		{			

        }
        public  PmsSaleMesg(int pSaleNumber, string pRoomID, string pDescription, int pItemNumber, double pPrice, DateTime pSaleTime)
		{
			mySaleNumber = pSaleNumber;
			myDescription = pDescription;
			myItemNumber = pItemNumber;
			setPrice(pPrice);
			myRoomID = pRoomID;
			mySaleTime = pSaleTime;
		}

			/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getDescription() </seealso>
		public virtual string Description
		{
			get
			{
				return myDescription;
			}
			set
			{
				myDescription= value;
			}
		}
        public int Price
        {
			get
			{
				return myPriceInSmallestCurrencyUnit;
			}
            set
            {
                myPriceInSmallestCurrencyUnit = value;
            }
        }

        // Referred in PmsImpl only.
        /// <seealso cref= com.minibar.flexibar.framework.PmsSale#getItemNumber() </seealso>
        public virtual int ItemNumber
		{
			get
			{
				// Hack: Product code should be sent instead of location number
				// return myItemNumber;
				return myItemNumber % 100;
			}
            set
            {
                myItemNumber = value;
            }
        }

		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getPrice() </seealso>
		public virtual int getPrice()
		{
			return myPriceInSmallestCurrencyUnit;
		}

		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getProductSalePrice() </seealso>
		public virtual double ProductSalePrice
		{
			get
			{
				return myPrice;
			}
            set
            {
                myPrice = value;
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

		// Referred in PMSInterfaceStatusAgentMiddle and PmsImpl.
		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getRoomID() </seealso>
		public virtual string RoomID
		{
			get
			{
				return myRoomID;
			}
            set
            {
                myRoomID = value;
            }
		}

		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getSaleNumber() </seealso>
		public virtual int SaleNumber
		{
			get
			{
				return mySaleNumber;
			}
            set
            {
                mySaleNumber = value;
            }
		}

		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getSaleTime() </seealso>
		public virtual DateTime SaleTime
		{
			get
			{
				return mySaleTime;
			}
            set
            {
                mySaleTime = value;
            }
		}

		

		/// <summary>
		/// Generate the bytes of the PmsSaleMesg in the given buffer, ready to send
		/// (i.e. with framing and BCC ready). </summary>
		/// <param name="buffer"> the place to put the bytes. </param>
		/// <returns> the number of bytes in the message (at offset zero),
		/// or zero if the buffer isn't big enough. </returns>
		public override int encode(sbyte[] buffer)
		{
            FlexiBarStub4.utility.Formats.FormatDate();
            if (buffer.Length < MESG_SIZE)
			{
				return 0;
			}

			int offset = 0;
            int offset2 = 2;

            buffer[offset++] = PmsMesg.STX;
			buffer[offset++] = (sbyte) 'V';


            setBytes(buffer, offset, Helper.right(SaleNumber.ToString(), PmsMesg.SALE_NUMBER_SIZE, '0'));
			offset += PmsMesg.SALE_NUMBER_SIZE;

			setBytes(buffer, offset, Helper.right(RoomID.ToString(),PmsMesg.RoomIDFDXSize, '0')); // PmsMesg.fillRoomID(mySale.getRoomID())
            offset += PmsMesg.RoomIDFDXSize;

            setBytes(buffer, offset, Helper.right(ItemNumber.ToString(), PmsMesg.ITEM_NUMBER_SIZE, '0')); // PmsMesg.fillRoomID(mySale.getRoomID())
			offset += PmsMesg.ITEM_NUMBER_SIZE;

            setBytes(buffer, offset, Helper.right(getPrice().ToString(), PmsMesg.SALE_PRICE_SIZE, '0')); // PmsMesg.fillRoomID(mySale.getRoomID())
			offset += PmsMesg.SALE_PRICE_SIZE;

            setBytes(buffer, offset, Helper.left(Description, PmsMesg.DESCRIPTION_SIZE, ' ')); // PmsMesg.fillRoomID(mySale.getRoomID())
			offset += PmsMesg.DESCRIPTION_SIZE;

            //setBytes(buffer, offset, this.SaleTime.ToString("dMyyyy"));
            setBytes(buffer, offset, this.SaleTime.ToString(FlexiBarStub4.utility.Formats.SimpleDateFormat.DT_SALE));
            offset += PmsMesg.FHDX_DATE_SIZE;
			/*Decode test script for PMS
			 * Start 
            int imySaleNumber = int.Parse(StringHelper.NewString(buffer, offset2, 5));
            string strmyRoomID = StringHelper.NewString(buffer, offset2 + 5, 4).TrimStart(new Char[] { '0' });
            int imyItemNumber = int.Parse(StringHelper.NewString(buffer, offset2 + 9, 2));
            double dblmyPrice = double.Parse(StringHelper.NewString(buffer, offset2 + 11, 7));
            string strmyDescription = StringHelper.NewString(buffer, offset2 + 18, 20).TrimStart(new Char[] { ' ' });
            DateTime dtemp = DateTime.ParseExact(StringHelper.NewString(buffer, 40, PmsMesg.FHDX_DATE_SIZE), FlexiBarStub4.utility.Formats.SimpleDateFormat.DT_SALE, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
            /* End */

            buffer[offset++] = PmsMesg.ETX;
			buffer[offset] = (sbyte) bcc(buffer, 1, offset - 1);
			offset++;

			return offset;
		}


        /// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
        /// or null if not. The bytes do NOT include the framing and BCC characters (which
        /// have already been checked for validity). </returns>
        public static PmsSaleMesg decode(sbyte[] data, int offset, int size)
        {
            PmsSaleMesg res = null;
            //RD 11/10/2022
            // The size should not contain the following data -- not sure
            // if in real PMS software sends this data or not -- though
            // the document says it expects this data. Stripping them
            // as of now need to ensure this is done in a wrapper object
            //can remove this once this is handled.

			//commented for decode in mos10interface --- 
            //if (size == 64 || offset >= 0 || data.Length >= offset + size)
            //{
            //    res = new PmsSaleMesg();

            //    res.mySaleNumber = int.Parse(StringHelper.NewString(data, offset + 1, 5));
            //    res.myRoomID = StringHelper.NewString(data, offset + 6, 8).TrimStart(new Char[] { '0' });
            //    res.myItemNumber = int.Parse(StringHelper.NewString(data, offset + 14, 2));
            //    res.myPrice = double.Parse(StringHelper.NewString(data, offset + 16, 7));
            //    res.myDescription = StringHelper.NewString(data, offset + 23, 20).TrimStart(new Char[] { ' ' }); ;
            //    res.mySaleTime = DateTime.ParseExact(StringHelper.NewString(data, offset + 43, PmsMesg.DATE_SIZE), "dMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);

            //}

            return res;
        }

        public override string ToString()
		{
			return "PmsSaleMesg:" + " roomID=" + this.RoomID + " saleNumber=" + this.SaleNumber + " saleTime=" + this.SaleTime.ToString() + " description=" + this.Description + " itemNumber=" + this.ItemNumber + " price=" + ProductSalePrice.ToString();
		}

		// Encodes the class in a format suitable for use with HTTP. 


	}
}