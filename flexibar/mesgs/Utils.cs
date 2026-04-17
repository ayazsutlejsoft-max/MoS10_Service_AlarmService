using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    //using BinHex = com.minibar.flexibar.bartools.util.BinHex;

    /// RD - 08/08/2022  
    /// <summary>
    /// <br>
    /// Utils
    /// </summary>
    public class Utils
	{
		private Utils()
		{
		}

		public static int intFromString(string s)
		{
			int res = 0;
			try
			{
				res = (Convert.ToInt32(s));
			}
			catch (System.FormatException)
			{
			}
			return res;
		}
	
		public static int byteToInt(sbyte b)
		{
			return ((int) b) & 0x00ff;
		}

		public static int bigEndianToInt(sbyte[] data, int offset, int size)
		{
			int res = 0;

			if (size >= 1)
			{
				res = (((int) data[offset + size-1]) & 0x000000ff);
			}

			if (size >= 2)
			{
				res += ((((int) data[offset + size-2]) << 8) & 0x0000ff00);
			}

			if (size >= 3)
			{
				res += ((((int) data[offset + size-3]) << 16) & 0x00ff0000);
			}

			if (size >= 4)
			{
				res += ((((int) data[offset + size-4]) << 24) & unchecked((int)0xff000000));
			}

			return res;
		}

		public static int littleEndianToInt(sbyte[] data, int offset, int size)
		{
			int res = 0;

			if (size >= 1)
			{
				res = (((int) data[offset]) & 0x000000ff);
			}

			if (size >= 2)
			{
				res += ((((int) data[offset + 1]) << 8) & 0x0000ff00);
			}

			if (size >= 3)
			{
				res += ((((int) data[offset + 2]) << 16) & 0x00ff0000);
			}

			if (size >= 4)
			{
				res += ((((int) data[offset + 3]) << 24) & unchecked((int)0xff000000));
			}

			return res;
		}

		public static void intToBigEndian(int val, sbyte[] data, int offset, int size)
		{
			if (size >= 1)
			{
				data[offset + size-1] = unchecked((sbyte)(val & 0x000000ff));
			}

			if (size >= 2)
			{
				data[offset + size-2] = unchecked((sbyte)((val >> 8) & 0x000000ff));
			}

			if (size >= 3)
			{
				data[offset + size-3] = unchecked((sbyte)((val >> 16) & 0x000000ff));
			}

			if (size >= 4)
			{
				data[offset + size-4] = unchecked((sbyte)((val >> 24) & 0x000000ff));
			}
		}

		public static void intToLittleEndian(int val, sbyte[] data, int offset, int size)
		{
			if (size >= 1)
			{
				data[offset] = unchecked((sbyte)(val & 0x000000ff));
			}

			if (size >= 2)
			{
				data[offset + 1] = unchecked((sbyte)((val >> 8) & 0x000000ff));
			}

			if (size >= 3)
			{
				data[offset + 2] = unchecked((sbyte)((val >> 16) & 0x000000ff));
			}

			if (size >= 4)
			{
				data[offset + 3] = unchecked((sbyte)((val >> 24) & 0x000000ff));
			}
		}

		/// <summary>
		/// Set bits in target (at the given bit position) to the given value (masked with mask). </summary>
		/// <param name="target"> </param>
		/// <param name="value"> </param>
		/// <param name="shift"> </param>
		/// <param name="mask"> </param>
		/// <returns> the result </returns>
		public static int setBits(int target, int value, int bitN, int mask)
		{
			return (target & ~(mask << bitN)) | ((value & mask) << bitN);
		}

		public static void Main(string[] args)
		{
			int[] v = new int[] {0x11223344, 5, 0, 0x0f, 0x11223344, 5, 4, 0x0f, 0x11223344, 5, 8, 0x0f, 0x11223344, 5, 12, 0x0f, 0x11223344, 5, 16, 0x0f, 0x11223344, 5, 20, 0x0f, 0x11223344, 5, 24, 0x0f, 0x11223344, 5, 28, 0x0f, 0x11223344, 0, 0, 0x0f, 0x11223344, 0, 4, 0x0f, 0x11223344, 0, 8, 0x0f, 0x11223344, 0, 12, 0x0f, 0x11223344, 0, 16, 0x0f, 0x11223344, 0, 20, 0x0f, 0x11223344, 0, 24, 0x0f, 0x11223344, 0, 28, 0x0f};

			//for (int i = 0; i < 64; i += 4)
			//{
			//	//console.WriteLine(BinHex.toHex(setBits(v[i], v[i + 1], v[i + 2], v[i + 3]),8));
			//}
		}
	} // end class Utils


}