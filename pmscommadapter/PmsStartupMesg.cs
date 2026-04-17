// Version update - Build 1.24
using System;

namespace FlexiBarStub4.flexibar.pmscommadapter
{

    /// RD - 9/9/2022 -  
    /// <summary>
    /// PMS --> Base Station  
    /// </summary>

    internal class PmsStartupMesg : PmsMesg, PmsWebMesg
	{

		internal PmsStartupMesg()
		{
		}

		//private static Logger ourLogger = Logger.getLogger(typeof(PmsStartupMesg));

		// Should be = 2
		private int myVersion;

		// If 0 ==> carry on from last saleXferNumber; otherwise should match last saleXferNumber.
		private int mySaleXferNumber;

		// Ignored (?!)
		private DateTime myDate;

		// If true, send result messages in reply to Change messages.
		private bool mySendResults;

		internal virtual int Version
		{
			get
			{
				return myVersion;
			}
			set
			{
				myVersion = value;
			}
		}


		internal virtual int SaleXferNumber
		{
			get
			{
				return mySaleXferNumber;
			}
			set
			{
				mySaleXferNumber = value;
			}
		}


		internal virtual DateTime Date
		{
			get
			{
				return myDate;
			}
			set
			{
				myDate = value;
			}
		}


		internal virtual bool SendResults
		{
			get
			{
				return mySendResults;
			}
			set
			{
				mySendResults = value;
			}
		}


		/// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
		/// or null if not. The bytes do NOT include the framing and BCC characters (which
		/// have already been checked for validity). </returns>
		internal static PmsStartupMesg decode(sbyte[] data, int offset, int size)
		{
			PmsStartupMesg res = new PmsStartupMesg();

			int minSize = CMD_SIZE + VERSION_SIZE + SALE_NUMBER_SIZE + FHDX_DATE_SIZE;

			if ((size == minSize || size == (minSize+1)) && data[offset] == (sbyte)'S')
			{
				offset++;

				res.Version = parseInt(data, offset, PmsMesg.VERSION_SIZE);
				offset += PmsMesg.VERSION_SIZE;

				string s = StringHelper.NewString(data, offset, PmsMesg.SALE_NUMBER_SIZE);
				if (s.Equals("     "))
				{
					res.SaleXferNumber = 0;
				}
				else
				{
					res.SaleXferNumber = parseInt(data, offset, PmsMesg.SALE_NUMBER_SIZE);
				}
				offset += PmsMesg.SALE_NUMBER_SIZE;

				res.Date = parseDateFHDX(data, offset);
				offset += PmsMesg.FHDX_DATE_SIZE;

				if (size == (minSize + 1))
				{
					res.SendResults = data[offset] == (sbyte)'R';
				}
			}
			else
			{
				res = null;
			}

			return res;
		}

		/// <summary>
		/// Generate the bytes of the PmsStartupMesg in the given buffer, ready to send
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
			return "StartupMesg:" + " version=" + myVersion + " saleXferNumber=" + mySaleXferNumber + " date=" + ((myDate == null) ? "null" : myDate.Ticks + " sendResults=" + mySendResults);
		}

		public static void handleMessage()
		{

		}
    }
}