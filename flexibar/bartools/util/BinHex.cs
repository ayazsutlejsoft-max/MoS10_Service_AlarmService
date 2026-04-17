using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.utility;
using System.Text;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.bartools.util
{
	/// RD - 31/07/2022 -           
	/// <summary>
	/// <br>    
	/// </summary>
	public class BinHex
	{
		private BinHex()
		{
		}

		private static readonly char[] hexDigits = new char[] {'0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};

		/// <summary>
		/// Compute string representation of lower nibbles of given integer. </summary>
		/// <param name="val"> the integer to represent. </param>
		/// <param name="nNibbles"> the number of nibbles to use (in 1..8). </param>
		/// <returns> the string represenation of val in the form 0xhh..hh. </returns>
		public static string toHex(int val, int nNibbles)
		{
			if (1 <= nNibbles && nNibbles <= 8)
			{
				StringBuilder sb = new StringBuilder(nNibbles);
				for (int i = 0; i < nNibbles; i++)
				{
					sb.Append(hexDigits[(val >> (4 * i)) & 0x0000000F]);
				}								
				return new string("0x" + sb.ToString().Reverse().ToString());
			}
			else
			{
				throw new Exception("BinHex.toHex() nNibbles=" + nNibbles + ", should be in range [1,8].");
			}
		}

		/// <summary>
		/// This formats the given integer as a four-nibble hex value. </summary>
		/// <param name="val"> integer in the range 0..65535 (i.e two bytes). </param>
		/// <returns> representation of the form hhhh (h = hex digit). </returns>
		public static string showHex(int val)
		{
			string res = Formats.hexByte(unchecked((sbyte)((val >> 8) & 0x000000ff))) + Formats.hexByte(unchecked((sbyte)(val & 0x000000ff)));
			if (res.Length < 4)
			{
				res = replicate("0", 4 - res.Length);
			}
			return res;
		}

		public static string showHexByte(int val)
		{
			string res = Formats.hexByte(unchecked((sbyte)(val & 0x000000ff)));
			if (res.Length < 2)
			{
				res = replicate("0", 2 - res.Length);
			}
			return res;
		}

		public static string toBin(int val, int nBits)
		{
			if (1 <= nBits && nBits <= 32)
			{
				StringBuilder sb = new StringBuilder(nBits + 1);
				for (int i = 0; i < nBits; i++)
				{
					sb.Append((val & (1 << i)) != 0 ? '1' : '0');
				}	
				return new string("%"+ sb.ToString().Reverse().ToString());
			}
			else
			{
				throw new Exception("BinHex.toBin() nBits =" + nBits + ", should be in range [1,32].");
			}
		}

		public static string showHexAndAscii(int address, sbyte[] data)
		{
			if (data != null && data.Length > 0)
			{
				StringBuilder hexBytes = (new StringBuilder(showHex(address))).Append(':');
				StringBuilder readable = new StringBuilder();
				for (int i = 0; i < data.Length; i++)
				{
					hexBytes.Append(' ').Append(Formats.hexByte(data[i]));
					readable.Append(getReadableChar(data[i]));
				}
				hexBytes.Append(' ').Append(readable);
				return hexBytes.ToString();
			}
			else
			{
				throw new Exception("BinHex.showHexAndAscii() - data[] is null or empty");
			}
		}

		public static string showIPAddress(int address)
		{
			sbyte[] b = new sbyte[4];
			Utils.intToBigEndian(address, b, 0, 4);
			string s = "";
			for (int i = 0; i < 4; i++)
			{
				s += (i == 0 ? "" : ".") + (((int)b[i]) & 0x00ff);
			}
			return s;
		}

		public static string showMACAddress(int[] address)
		{
			if (address != null && address.Length > 0)
			{
				string s = "";
				for (int i = 0; i < address.Length; i++)
				{
					s += (i == 0 ? "" : ":") + Formats.hexByte(unchecked((sbyte)(address[i] & 0x00ff)));
				}
				return s;
			}
			else
			{
				throw new Exception("BinHex.showMACAddress() - address[] is null or empty");
			}
		}

		/// <summary>
		/// Converts a byte to a printable character </summary>
		/// <param name="b"> the byte </param>
		/// <returns> the char </returns>
		private static char getReadableChar(sbyte b)
		{
			int value = b & 0xff;
			return (0x20 < value && value < 0x7f ? (char) value : '.');
		}

		public static string showHexAndAscii(sbyte[] data, int offset, int size)
		{
			string me = "BinHex.showHexAndAscii() - ";

			if (data != null && data.Length > 0)
			{
				if (0 <= offset && offset < data.Length)
				{
					if (1 <= size && size <= data.Length - offset)
					{
						string s = Formats.byteArrayToString(data, offset, size);
						StringBuilder t = new StringBuilder(s);
						t.Append(' ');
						for (int i = 0; i < size; i++)
						{
							t.Append(getReadableChar(data[offset + i]));
						}
						return t.ToString();
					}
					else
					{
						throw new Exception(me + "size is invalid");
					}
				}
				else
				{
					throw new Exception(me + "offset is invalid");
				}
			}
			else
			{
				throw new Exception(me + "data[] is null or empty");
			}
		}

		/// <param name="val"> the value to be represented. </param>
		/// <returns> the representation of val as 0xhhhhhhhh (h = hex digit). </returns>
		public static string intToHex(int val)
		{
			return toHex(val,8);
		}

		/// <param name="val"> the value to be represented. </param>
		/// <returns> the representation the least significant 2 bytes of val
		/// as 0xhhhh (h = hex digit). </returns>
		public static string shortToHex(int val)
		{
			return toHex(val, 4);
		}

		/// <param name="val"> the value to be represented. </param>
		/// <returns> the representation the least significant byte of val
		/// as 0xhh (h = hex digit). </returns>
		public static string byteToHex(int val)
		{
			return toHex(val, 2);
		}

		/// <param name="val"> the value to be represented. </param>
		/// <returns> the representation of val as %bb..bb (b = binary digit, 32 of them). </returns>
		public static string intToBin(int val)
		{
			return toBin(val, 32);
		}

		/// <param name="val"> the value to be represented. </param>
		/// <returns> the representation the least significant 2 bytes of val
		/// as %bb..bb (b = binary digit, 16 of them). </returns>
		public static string shortToBin(int val)
		{
			return toBin(val, 16);
		}

		/// <param name="val"> the value to be represented. </param>
		/// <returns> the representation the least significant byte of val
		/// as %bb..bb (b = binary digit, 8 of them). </returns>
		public static string byteToBin(int val)
		{
			return toBin(val, 8);
		}

		/// <summary>
		/// This extends the built-in number parsing in Integer.decode by adding
		/// binary format: %bbb...bbb, where b = 0 or 1. </summary>
		/// <param name="token"> the string to be parsed. </param>
		/// <returns> the parsed value. </returns>
		/// <exception cref="NumberFormatException"> if the string cannot be parsed. </exception>

//ORIGINAL LINE: public static int parseInt(String token) throws NumberFormatException
		public static int parseInt(string token)
		{
			int res = 0;

			if (!string.ReferenceEquals(token, null) && token.Length > 0)
			{
				if (token[0] == '%')
				{
					if (token.Length > 1)
					{
						for (int i = 1; i < token.Length; i++)
						{
							char c = token[i];
							if (c == '0' || c == '1')
							{
								res <<= 1;
								res |= (c == '1' ? 1 : 0);
							}
							else
							{
								throw new System.FormatException("Invalid binary format: '" + token + "'");
							}
						}
					}
					else
					{
						throw new System.FormatException("Invalid binary format: '" + token + "'");
					}
				}
				else
				{
					
					res = decode(token);
				}
			}
			else
			{
				throw new System.FormatException("Null input token");
			}
			return res;
		}

		/// <summary>
		/// Parse a string of the form "hh..hh" where h = hex digit.
		/// This method is the inverse of hexToString(). </summary>
		/// <param name="token"> the string to be parsed. </param>
		/// <returns> an array of the parsed bytes. </returns>
		/// <exception cref="Error"> if there are an odd number of hex digits. </exception>
		/// <exception cref="NumberFormatException"> if any of the pairs cannot be parsed. </exception>

//ORIGINAL LINE: public static byte[] stringToHex(String token) throws NumberFormatException
		public static sbyte[] stringToHex(string token)
		{
			if (!string.ReferenceEquals(token, null) && token.Length > 0)
			{
				if ((token.Length & 1) == 0)
				{
					sbyte[] res = new sbyte[token.Length / 2];
					for (int i = 0; i < res.Length; i++)
					{
						string s = token.Substring(2 * i, 2);
						res[i] = (sbyte) Convert.ToInt32(token.Substring(2 * i, 2),16);
					}
					return res;
				}
				else
				{
					throw new Exception("BinHex.stringToHex() - token must be an even number of nibbles");
				}
			}
			else
			{
				throw new Exception("BinHex.stringToHex() - token is null or empty");
			}
		}

		/// <summary>
		/// Represent the given (partial) array of bytes in the form hh..hh (h = hex digit).
		/// This method is the inverse of stringToHex(). </summary>
		/// <param name="data"> the array of bytes. </param>
		/// <param name="offset"> the index of the first byte to represent. </param>
		/// <param name="size"> the number of bytes to represent. </param>
		/// <returns> the string representation. </returns>
		/// <exception cref="Error"> if the array is null or empty; or the offset is invalid
		/// or the size is invalid. </exception>
		public static string hexToString(sbyte[] data, int offset, int size)
		{
			string me = "HexBin.hexToString() - ";
			if (data != null && data.Length > 0)
			{
				if (0 <= offset && offset < data.Length)
				{
					if (1 <= size && size <= data.Length - offset)
					{
						StringBuilder res = new StringBuilder();
						for (int i = 0; i < size; i++)
						{
							res.Append(showHexByte(data[offset + i]));
						}
						return res.ToString();
					}
					else
					{
						throw new Exception(me + "size is invalid");
					}
				}
				else
				{
					throw new Exception(me + "offset is invalid");
				}
			}
			else
			{
				throw new Exception(me + "data is null or empty");
			}
		}

		public static void Main(string[] args)
		{
			//console.WriteLine("intToHex(0x12345678)=" + intToHex(0x12345678));
			//console.WriteLine("shortToHex(0x12345678)=" + shortToHex(0x12345678));
			//console.WriteLine("byteToHex(0x12345678)=" + byteToHex(0x12345678));

			//console.WriteLine("intToBin(0x12345678)=" + intToBin(0x12345678));
			//console.WriteLine("shortToBin(0x12345678)=" + shortToBin(0x12345678));
			//console.WriteLine("byteToBin(0x12345678)=" + byteToBin(0x12345678));

			//console.WriteLine("toHex(0x12345678,3)=" + toHex(0x12345678,3));
			//console.WriteLine("toBin(0x12345678,5)=" + toBin(0x12345678,5));

			int i = parseInt("0x76543210");
			//console.WriteLine("parseInt(0x76543210)=" + intToHex(i));

			i = parseInt("%1010100110000111");
			//console.WriteLine("parseInt(%1010100110000111)=" + intToHex(i));

			//console.WriteLine("stringToHex(0102030405060708090a0b0c0d)=" + Formats.byteArrayToString(stringToHex("0102030405060708090a0b0c0d")));

			//console.WriteLine("hexToString(01 02 03 04 05 06 07 08 09 0A 0B 0C 0D)=" + hexToString(new sbyte[] {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13},0,13));

			// Error
			//i = parseInt("%");
			//System.out.println("parseInt(%)=" + intToHex(i));

			// Error
			//i = parseInt("%123");
			//System.out.println("parseInt(%123)=" + intToHex(i));

			// Error
			//i = parseInt("0xabcg");
			//System.out.println("parseInt(0xabcg)=" + intToHex(i));

			// Error
			//System.out.println("toHex(0x12345678,9)=" + toHex(0x12345678,9));
		} // end main
		public static string replicate(string str, int nTimes)
		{
			StringBuilder sb = new StringBuilder(nTimes * str.Length);
			for (int i = 0; i < nTimes; i++)
			{
				sb.Append(str);
			}
			return sb.ToString();
		}

		public static int decode(string nm)
		{
			int radix = 10;
			int index = 0;
			bool negative = false;
			int result;

			if (nm.Length == 0)
			{
				throw new System.FormatException("Zero length string");
			}
			char firstChar = nm[0];
			// Handle sign, if present
			if (firstChar == '-')
			{
				negative = true;
				index++;
			}
			else if (firstChar == '+')
			{
				index++;
			}

			// Handle radix specifier, if present
			if (nm.StartsWith("0x", index) || nm.StartsWith("0X", index))
			{
				index += 2;
				radix = 16;
			}
			else if (nm.StartsWith("#", index))
			{
				index++;
				radix = 16;
			}
			else if (nm.StartsWith("0", index) && nm.Length > 1 + index)
			{
				index++;
				radix = 8;
			}

			if (nm.StartsWith("-", index) || nm.StartsWith("+", index))
			{
				throw new System.FormatException("Sign character in wrong position");
			}

			try
			{
				result = Convert.ToInt32(nm.Substring(index), radix);
				result = negative ? Convert.ToInt32(-result) : result;
			}
			catch (System.FormatException)
			{
				// If number is Integer.MIN_VALUE, we'll end up here. The next line
				// handles this case, and causes any genuine format error to be
				// rethrown.
				string constant = negative ? ("-" + nm.Substring(index)) : nm.Substring(index);
				result = Convert.ToInt32(constant, radix);
			}
			return result;
		}
	} // end BinHex


}