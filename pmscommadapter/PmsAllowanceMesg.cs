using System;


namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// PMS --> Base Station
    /// <br>    /// 
    /// </summary>

    internal class PmsAllowanceMesg : PmsMesg, PmsWebMesg
	{

		//private static Logger ourLogger = Logger.getLogger(typeof(PmsAllowanceMesg));
		private char myType;
		private int mySaleNumber;

		internal PmsAllowanceMesg()
		{
		}

		internal PmsAllowanceMesg(char pAllowanceType, int pSaleNumber)
		{
			myType = pAllowanceType;
			mySaleNumber = pSaleNumber;
		}

		internal virtual char Type
		{
			get
			{
				return myType;
			}
			set
			{
				myType = value;
			}
		}


		internal virtual int SaleNumber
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


		/// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
		/// or null if not. The bytes do NOT include the framing and BCC characters (which
		/// have already been checked for validity). </returns>
		internal static PmsAllowanceMesg decode(sbyte[] data, int offset, int size)
		{
			PmsAllowanceMesg res = null;

			if (data[offset] == (sbyte)'A' && size == PmsMesg.CMD_SIZE + PmsMesg.SALE_NUMBER_SIZE + 1 && (data[offset + 1] == (sbyte)'C' || data[offset + 1] == (sbyte)'D'))
			{
				res = new PmsAllowanceMesg();
				offset++;
				res.Type = (char) data[offset++];
				res.SaleNumber = parseInt(data, offset, PmsMesg.SALE_NUMBER_SIZE);

				if (res.SaleNumber < 0)
				{
					res = null;
				}
			}

			return res;
		}

        /// <summary>
        /// Generate the bytes of the PmsAllowanceMesg in the given buffer, ready to send
        /// (i.e. with framing and BCC ready). </summary>
        /// <param name="buffer"> the place to put the bytes. </param>
        /// <returns> the number of bytes in the message (at offset zero),
        /// or zero if the buffer isn't big enough. </returns>
        public override int encode(sbyte[] buffer)
		{
			return 0;
		}

		public override string ToString()
		{
			return "PmsAllowanceMesg:" + " type=" + (myType == 'C' ? "Complimentary" : "Dispute") + " saleNumber=" + mySaleNumber;
		}

	}

}