
namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 09/09/2022  
    /// <summary>
    /// Startup message sent by marriott hotels from the property management system
    /// to the basestation.      
    
    /// </summary>

    internal class MarriottPmsStartupMesg : PmsStartupMesg, PmsWebMesg
	{

		internal MarriottPmsStartupMesg() : base()
		{
		}

		/// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
		/// or null if not. The bytes do NOT include the framing and BCC characters (which
		/// have already been checked for validity). </returns>
		internal static PmsStartupMesg decode(sbyte[] data, int offset, int size)
		{
			PmsStartupMesg res = new PmsStartupMesg();

			int minSize = CMD_SIZE + VERSION_SIZE + SALE_NUMBER_SIZE + DATE_SIZE;

			if (minSize <= size && size <= minSize+3 && data[offset] == (sbyte)'S')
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

				res.Date = parseDate(data, offset);
				offset += PmsMesg.DATE_SIZE;

				if (size == (minSize + 1))
				{
					res.SendResults = (data[offset] == (sbyte)'R');
				}
			}
			else
			{
				res = null;
			}

			return res;
		}

		// Encodes the class in a format suitable for use with HTTP.

		// This method should NEVER be called, because the decode() method above will convert any 
		// received mariott message into a standard PmsStartupMesg, and it will then be encoded as such
		// by PmsStartupMesg's encodeHTTP() logic. But this method is still provided for the sake of 
		// completing the interface.  

		public  string encodeHTTP()
		{
			string result = "";
	//		result = result + "messagetype=MarriottPmsStartupMesg"; 
	//		result = result + "&version=" + this.getVersion(); 
	//		result = result +"&saletransfernumber=" + this.getSaleXferNumber(); 
	//		result = result +"&date="+Formats.dateAndTime1(this.getDate().getTime());
	//		result = result +"&sendResults=" + false; 
			return result;
		}

		// As with the encodeHTTP method, should not be called but placed here to 
		// placate the interface requirements. 
		internal static MarriottPmsStartupMesg decodeHTTP()
		{
			return new MarriottPmsStartupMesg();
		}
	}
}