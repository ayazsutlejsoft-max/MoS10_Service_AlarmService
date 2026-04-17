using System;

/*-------------------------------------------------
* Copyright (c) Minibar North America. 2011
*-------------------------------------------------*/

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// Represent a restart message in MCS protocol. restart is sent to PMS or can be
    /// received from PMS.
    ///     
    /// 
    /// </summary>

    public class McsPmsRestartMesg : PmsMesg, PmsWebMesg
	 {
		/// <summary>
		/// All McsPmsRestartMesg contains the same data.
		/// </summary>
		public static readonly McsPmsRestartMesg RESTART = new McsPmsRestartMesg();

		protected internal static readonly sbyte[] ourData;

		static McsPmsRestartMesg()
		{
			ourData = new sbyte[] {(sbyte) PmsMesg.STX, (sbyte) 'S', (sbyte) '0', (sbyte) '3', (sbyte) PmsMesg.ETX, (sbyte) 0};
			ourData[5] = (sbyte) bcc(ourData, 1, 4);
		}

		/// <summary>
		/// Creates McsPmsRestartMesg from byte[].
		/// </summary>
		/// <param name="data">
		///            the byte array contains message data. </param>
		/// <param name="offset">
		///            start point of message data. </param>
		/// <param name="size">
		///            size of message in byte array. </param>
		/// <returns> McsPmsRestartMesg, or null if the given data is not a valid
		///         McsPmsRestartMesg. </returns>
		public static McsPmsRestartMesg decode(sbyte[] data, int offset, int size)
		{
			if (size == 3 && offset >= 0 && data.Length >= offset + size && data[offset] == (sbyte)'S' && data[offset + 1] == (sbyte)'0' && data[offset + 2] == (sbyte)'3')
			{
				return RESTART;
			}
			return null;

		}

		/// <param name="buffer">
		///            the byte array to store message data. </param>
		/// <returns> 0. </returns>
		/// <seealso cref= com.minibar.flexibar.framework.mcs.PmsMesg#encode(byte[]) </seealso>
		public override int encode(sbyte[] buffer)
		{
			Array.Copy(ourData, 0, buffer, 0, ourData.Length);
			return ourData.Length;
		}

		/// <summary>
		/// String represantion of this object. Used in PmsMonitor.
		/// </summary>
		/// <seealso cref= java.lang.Object#toString() </seealso>
		public override string ToString()
		{
			return "McsPmsRestartMesg";
		}


		public static void handleMessage()
		{
			// TODO Auto-generated method stub

		}

	 }
}