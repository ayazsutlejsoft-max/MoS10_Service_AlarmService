// Version update - Build 1.24
using FlexiBarStub4.flexibar.common;
using Microsoft.VisualBasic;
using System;
using System.Data.SqlTypes;
using System.Globalization;
using System.Security.Policy;
using System.Text;
using System.Xml.Linq;
using FlexiBarStub4.utility;


namespace FlexiBarStub4.flexibar.pmscommadapter
{

    /// RD - 9/9/2022 -  
    /// <summary>
    /// Represent a sale message in MCS protocol. Sale is sent to PMS.        
    /// 
    /// </summary>

    public class McsPmsSaleMesg : PmsMesg,  PmsVoidSale
	 {

		//private static Logger ourLogger = Logger.getLogger(typeof(McsPmsSaleMesg));

		protected internal const int MESG_SIZE = 56;

		protected internal bool myIsSafe;

		protected internal bool myIsCredit;

		protected internal string myRoomID;

		protected internal string myAccountNumber;

		protected internal DateTime myTimeStamp;

		protected internal DateTime mySaleTime;

		protected internal int myProductNumber;

		protected internal string myProductName;

		protected internal double myPrice;

		protected internal int myPriceInSmallestCurrencyUnit;

		protected internal int mySaleNumber;

		protected internal int myItemNumber;

        protected internal int myChequeNumber;

        protected internal string myChargeType;
        protected internal string myPostType;
        protected internal string myPostFlag;
        protected internal string myFolioNo;

        protected internal int myVoidSaleNumber;

		protected internal double myTaxes;

		protected internal double myServiceCharges;



		public McsPmsSaleMesg ()
		{

		}
	   /// <summary>
	   /// Creates check (debit) message which is sum of elementary product sales.
	   /// </summary>
	   public McsPmsSaleMesg(bool pIsCredit, bool pIsSafe, string pRoomId, string pAccountNumber, DateTime pSaleTime, DateTime pTimeStamp, int pProductNumber, string pProductName, double pPrice, double pNetPrice, int pSaleNumber, int pItemNumber, int pVoidSaleNumber)
	   {
		   myIsCredit = pIsCredit;
		   myIsSafe = pIsSafe;
		   myRoomID = pRoomId;
		   myAccountNumber = pAccountNumber;
		   mySaleTime = pSaleTime;
		   myTimeStamp = pTimeStamp;
		   myProductNumber = pProductNumber;
		   myProductName = pProductName;
		   setPrice(pNetPrice);
		   mySaleNumber = pSaleNumber;
		   myItemNumber = pItemNumber;
		   myVoidSaleNumber = pVoidSaleNumber;
	   }

		public McsPmsSaleMesg(bool pIsCredit, bool pIsSafe, string pRoomId, string pAccountNumber, DateTime pSaleTime, DateTime pTimeStamp, int pProductNumber, string pProductName, double pPrice, double pNetPrice, int pSaleNumber, int pItemNumber, int pVoidSaleNumber, double pTaxes, double pServiceCharges)
		{
			myIsCredit = pIsCredit;
			myIsSafe = pIsSafe;
			myRoomID = pRoomId;
			myAccountNumber = pAccountNumber;
			mySaleTime = pSaleTime;
			myTimeStamp = pTimeStamp;
			myProductNumber = pProductNumber;
			myProductName = pProductName;
			setPrice(pNetPrice);
			mySaleNumber = pSaleNumber;
			myItemNumber = pItemNumber;
			myVoidSaleNumber = pVoidSaleNumber;
			myTaxes = pTaxes;
			myServiceCharges = pServiceCharges;
		}
        /// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
        /// or null if not. The bytes do NOT include the framing and BCC characters (which
        /// have already been checked for validity). </returns>
        public static  McsPmsSaleMesg decode(sbyte[] data, int offset, int size)
        {
            McsPmsSaleMesg res = null;
            //RD 11/10/2022
            // The size should not contain the following data -- not sure
            // if in real PMS software sends this data or not -- though
            // the document says it expects this data. Stripping them
            // as of now need to ensure this is done in a wrapper object
            //can remove this once this is handled.

            if (size == 64 || offset >= 0 || data.Length >= offset + size)
            {
                res = new McsPmsSaleMesg();
                
                res.myChargeType = trimRoomData(StringHelper.NewString(data, offset + 1, 1));
                res.myPostType = trimRoomData(StringHelper.NewString(data, offset + 2, 1));
                res.myPostFlag = trimRoomData(StringHelper.NewString(data, offset + 3, 1));
                res.myRoomID = trimRoomData(StringHelper.NewString(data, offset + 4, 8));
                res.AccountNumber = trimRoomData(StringHelper.NewString(data, offset + 12, 8));
				res.myFolioNo = "0";// trimRoomData(StringHelper.NewString(data, offset + 19, 1));

                IEnumerable<string> strtime = Helper.Split(StringHelper.NewString(data, offset + 21, 4), 2);			

				res.mySaleTime = DateTime.ParseExact("01/01/0001 " + string.Join(":", strtime), "M/d/yyyy HH:mm", CultureInfo.InvariantCulture);
                res.myTimeStamp = DateTime.ParseExact(StringHelper.NewString(data, offset + 25, 8), "dMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
                //res.myTimeStamp = DateTime.ParseExact(StringHelper.NewString(data, offset + 24, 8), "dMyyyy", CultureInfo.InvariantCulture);
                res.myProductNumber = int.Parse(StringHelper.NewString(data, offset + 33, 3));
                res.myPriceInSmallestCurrencyUnit = int.Parse(StringHelper.NewString(data, offset + 36, 10));
                res.myChequeNumber = int.Parse(StringHelper.NewString(data, offset + 46, 8));

            }

            return res;
        }
        /// <summary>
        /// Calculates the double myPrice and int myPriceInSmallestCurrencyUnit
        /// fields using Hotel parameters.
        /// This calculation must be performed on the web application, not here. 
        /// The price will be calculated in the web application before it is passed here. </summary>
        /// <param name="pPrice"> price </param>
        protected internal virtual void setPrice(double pPrice)
		{
            //commented for now RD 10/09/2022
            //ourLogger.debug("Setting McsPmsSaleMesg values...");
            //bool sendTax = Hotel.Hotel.SendTaxToPMS;
            //bool sendServiceCharge = Hotel.Hotel.SendServiceChargeToPMS;
            //int decimalLength = Hotel.Hotel.SystemCurrencyDecimalLength;
            ////ourLogger.debug("McsPmsSaleMesg Price: " + pPrice + " Hotel Decimal Length: " + decimalLength);
            //myPrice = pPrice;

            //if (sendTax)
            //{
            //	myPrice += myTaxes;
            //	//ourLogger.debug("McsPmsSaleMesg Tax: " + myTaxes);
            //}
            //if (sendServiceCharge)
            //{
            //	myPrice += myServiceCharges;
            //	//ourLogger.debug("McsPmsSaleMesg Service Charge: " + myServiceCharges);
            //}
            ////ourLogger.debug("McsPmsSaleMesg Price after adjustments: " + pPrice);
            //myPriceInSmallestCurrencyUnit = (int) (long)Math.Round(Math.Pow(10,decimalLength) * myPrice, MidpointRounding.AwayFromZero); //e.g. if price = 4.8 this makes that 480
            //ourLogger.debug("McsPmsSaleMesg Final Price Sent Over: " + myPriceInSmallestCurrencyUnit);
            myPrice = pPrice;
            myPriceInSmallestCurrencyUnit = (int)(long)Math.Round(Math.Pow(10, 2) * myPrice, MidpointRounding.AwayFromZero);
        }

		/// <param name="buffer">
		///            the byte array to store message data. </param>
		/// <returns> the message size in bytes. </returns>
		/// <seealso cref= com.minibar.flexibar.framework.mcs.PmsMesg#encode(byte[]) </seealso>
		public override int encode(sbyte[] buffer)
		{
            FlexiBarStub4.utility.Formats.FormatDate();
            if (buffer.Length < MESG_SIZE)
			{
				return 0;
			}
			buffer[0] = PmsMesg.STX;
			if (myIsSafe)
			{
				buffer[1] = (sbyte)'S'; // safe
			}
			else
			{
				buffer[1] = (sbyte)'B'; // bar
			}
			if (myIsCredit)
			{
				buffer[2] = (sbyte)'C'; // credit
			}
			else
			{
				buffer[2] = (sbyte)'D'; // sale
			}
			
            buffer[3] = (sbyte)'A'; // always
			//setBytes(buffer, 4, myRoomID.TrimEnd(' '));
			//setBytes(buffer, 12, myAccountNumber.TrimEnd(' '));	
   //         buffer[20] = (sbyte)'0'; // always
			//setBytes(buffer, 21, myTimeStamp.ToString("Hmm"));
			//setBytes(buffer, 25, myTimeStamp.ToString("dMyyyy"));
   //         setBytes(buffer, 33, myProductNumber.ToString().TrimEnd('0'));
			//setBytes(buffer, 36, myPriceInSmallestCurrencyUnit.ToString().TrimEnd('0'));
			//setBytes(buffer, 46, mySaleNumber.ToString().TrimEnd('0'));
			//buffer[54] = PmsMesg.ETX;
			//buffer[55] = (sbyte) bcc(buffer, 1, 54);
			//return MESG_SIZE;

			setBytes(buffer, 4, Helper.right(myRoomID, 8, ' ')); ;
            setBytes(buffer, 12, Helper.right(myAccountNumber, 8, ' '));
            buffer[20] = (sbyte)'0'; // always
            //setBytes(buffer, 21, myTimeStamp.ToString("Hmm"));
            //setBytes(buffer, 25, myTimeStamp.ToString("dMyyyy"));
            setBytes(buffer, 21, myTimeStamp.ToString(FlexiBarStub4.utility.Formats.SimpleDateFormat.MCS_TIME));
            setBytes(buffer, 25, myTimeStamp.ToString(FlexiBarStub4.utility.Formats.SimpleDateFormat.MCS_DATE));

            setBytes(buffer, 33, Helper.right(myProductNumber.ToString(), 3, '0'));
            setBytes(buffer, 36, Helper.right(myPriceInSmallestCurrencyUnit.ToString(), 10, '0'));
            setBytes(buffer, 46, Helper.right(mySaleNumber.ToString(), 8, '0'));
            buffer[54] = PmsMesg.ETX;
            buffer[55] = (sbyte)bcc(buffer, 1, 54);

            return MESG_SIZE;
        }




        /// <summary>
        /// String represantion of this object. Used in PmsMonitor.
        /// </summary>
        /// <seealso cref= java.lang.Object#toString() </seealso>
        public override string ToString()
		{
			return "McsPmsSaleMesg:" + (myIsSafe ? " Safe" : " Bar") + (myIsCredit ? " Credit" : " Debit") + " postFlag=A roomID=" + myRoomID + " accountNumber=" + myAccountNumber + " folioNumber=0 time=" + myTimeStamp.ToString() + " productName =" + myProductName + " productNumber=" + myProductNumber + " price=" + myPriceInSmallestCurrencyUnit + " saleNumber=" + mySaleNumber + " voidSaleNumber=" + myVoidSaleNumber;
		}

		/// <returns> true if it represent an VoidSale, false in case of sale. </returns>
		public virtual bool Credit
		{
			get
			{
				return myIsCredit;
			}
		}

		public virtual bool IsCredit
		{
			set
			{
				myIsCredit = value;
			}
		}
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
        // PmsSale Interface
			
        // Referred in PMSInterfaceStatusAgentMiddle and PmsImpl.
        /// <seealso cref= com.minibar.flexibar.framework.PmsSale#getDescription() </seealso>
        public virtual string Description
		{
			get
			{
				return myProductName;
            }
            set
            {
                myProductName = value;
            }
        }

		// Referred in PmsImpl only.
		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getItemNumber() </seealso>
		public virtual int ItemNumber
		{
			get
			{
				// Hack: Produc code should be sent instead of location number
				// return myItemNumber;
				return myProductNumber % 100;
			}
		}

		// Never called.
		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getPrice() </seealso>
		public virtual int getPrice()
		{
			return myPriceInSmallestCurrencyUnit;
		}
        public virtual int Price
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
        public virtual double PriceAsDouble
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
		// Referred in PmsImpl only.
		// And in PMSInterfaceStatusAgentMiddle now.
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

		public virtual int ProductNumber
		{
			get
			{
				return myProductNumber;
			}
			set
			{
				myProductNumber = value;

            }
		}
		// Referred in PMSInterfaceStatusAgentMiddle and PmsImpl.
		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getRoomID() </seealso>
	

		// Referred in PMSInterfaceStatusAgentMiddle and PmsImpl.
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

        public virtual int ChequeNumber
        {
            get
            {
                return myChequeNumber;
            }
			set
			{
				myChequeNumber = value;

            }
        }
        

        // PmsVoidSale Interface

        // Referred in PmsImpl only.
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

		// Referred in PmsImpl only.
		/// <seealso cref= com.minibar.flexibar.framework.PmsVoidSale#getVoidSaleTime() </seealso>
		public virtual DateTime VoidSaleTime
		{
			get
			{
				return myTimeStamp;
			}

			set
			{
				value = myTimeStamp;
			}
		}

		// Referred in PMSInterfaceStatusAgentMiddle and PmsImpl.
		/// <seealso cref= com.minibar.flexibar.framework.PmsVoidSale#getVoidSaleNumber() </seealso>
		public virtual int VoidSaleNumber
		{
			get
			{
				return myVoidSaleNumber;
			}
		}

		public virtual string AccountNumber
        {
            get
            {
                return myAccountNumber;
            }
            set
            {
				myAccountNumber = value ;
            }
        }


        // Encodes the class in a format suitable for use with HTTP.

    }
}