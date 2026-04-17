using System;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// PMS <--> Base Station
    /// </summary>

    internal class PmsRestartMesg : PmsMesg, PmsWebMesg
	{

		 private static PmsRestartMesg ourMesg = new PmsRestartMesg();
		private static sbyte[] ourData;

		internal PmsRestartMesg()
		{
		}

		static PmsRestartMesg()
		{
			ourData = new sbyte[] {(sbyte) PmsMesg.STX, (sbyte) '*', (sbyte) PmsMesg.ETX, (sbyte) 0};
			ourData[3] = (sbyte) bcc(ourData, 1, 2);
		}

		/// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
		/// or null if not. The bytes do NOT include the framing and BCC characters (which
		/// have already been checked for validity). </returns>
		internal static PmsRestartMesg decode(sbyte[] data, int offset, int size)
		{
			return (size == 1 && data[offset] == (sbyte)'*') ? ourMesg : null;
		}

		/// <summary>
		/// Generate the bytes of the PmsRestartMesg in the given buffer, ready to send
		/// (i.e. with framing and BCC ready). </summary>
		/// <param name="buffer"> the place to put the bytes. </param>
		/// <returns> the number of bytes in the message (at offset zero),
		/// or zero if the buffer isn't big enough. </returns>
		public override int encode(sbyte[] buffer)
		{
			Array.Copy(ourData, 0, buffer, 0, ourData.Length);
			return ourData.Length;
		}

		public override string ToString()
		{
			return "PmsRestartMesg";
		}


		public static void handleMessage()
		{
			// TODO Auto-generated method stub

		}

	}
}