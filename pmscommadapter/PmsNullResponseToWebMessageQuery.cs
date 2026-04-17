using System;


namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// Web application responds to a PmsWebMessageQuery 
    /// message from the Serial Adapter with this message if 
    /// there are no more sales available. 

    /// </summary>

    public class PmsNullResponseToWebMessageQuery : PmsMesg, PmsWebMesg
	{

	public PmsNullResponseToWebMessageQuery()
	{
	}

		/// 
		/// <summary>
		/// Placeholder method to fulfill requirements of extending abstract class PmsMesg. 
		/// </summary>

		public override int encode(sbyte[] buffer)
		{
			return 0;
		}
		public override string ToString()
		{
			return "PmsNullResponseToWebMessageQuery";
		}

			// Encodes the class in a format suitable for use with HTTP. 

	}

}