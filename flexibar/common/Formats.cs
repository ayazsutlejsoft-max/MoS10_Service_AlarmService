using System;
using System.Text;

//---------------------------------------------
// Copyright (c) Automatic Minibar Systems 2002
//---------------------------------------------

namespace FlexiBarStub4.flexibar.common
{

	/*
	 * Common date and time and other formatting.
	 * <br>
	 * $Id: Formats.java,v 1.11 2004/01/13 15:01:40 ftoth Exp $
	 */
	public class Formats
	{
		//private Formats()
		//{
		//}

		//public static SimpleDateFormat DT0_FMT, DT1_FMT, DT2_FMT, T0_FMT, T1_FMT, D0_FMT, DT_SALE, MCS_DATE, MCS_TIME, MCS_DATETIME, MCS_TIMEDATE;

		//static Formats()
		//{
		//	/*
		//	 * setTimeZone("GMT", 0, Calendar.MARCH, -1, Calendar.SUNDAY, 2*60*60*1000, Calendar.OCTOBER, -1, Calendar.SUNDAY, 2*60*60*1000);
		//	 */

		//	DT0_FMT = new SimpleDateFormat("dd/MM/yyyy HH:mm:ss.SSS");
		//	DT1_FMT = new SimpleDateFormat("dd/MM/yyyy HH:mm:ss");
		//	DT2_FMT = new SimpleDateFormat("dd/MM/yyyy HH:mm");
		//	T0_FMT = new SimpleDateFormat("HH:mm:ss.SSS");
		//	T1_FMT = new SimpleDateFormat("HH:mm:ss");
		//	D0_FMT = new SimpleDateFormat("dd/MM/yyyy");
		//	DT_SALE = new SimpleDateFormat("yyMMddHHmm");
		//	MCS_DATE = new SimpleDateFormat("ddMMyyyy");
		//	MCS_TIME = new SimpleDateFormat("HHmm");
		//	MCS_DATETIME = new SimpleDateFormat("ddMMyyyyHHmm");
		//	MCS_TIMEDATE = new SimpleDateFormat("HHmmddMMyyyy");
		//}

		//public static void setTimeZone(string name, int offsetHours)
		//{
		//	setTimeZone(name, offsetHours, 3, -1, DayOfWeek.Sunday, 2 * 60 * 60 * 1000, 10, -1, DayOfWeek.Sunday, 2 * 60 * 60 * 1000);
		//}

		///// <summary>
		///// offset = number of hours ahead of GMT
		///// </summary>
		//public static void setTimeZone(string name, int offsetHours, int startMonth, int startDay, int startDayOfWeek, int startTime, int endMonth, int endDay, int endDayOfWeek, int endTime)
		//{
		//	if (name.Equals("GMT"))
		//	{
		//		DT0_FMT = new SimpleDateFormat("dd/MM/yyyy HH:mm:ss.SSS");
		//		DT1_FMT = new SimpleDateFormat("dd/MM/yyyy HH:mm:ss");
		//		DT2_FMT = new SimpleDateFormat("dd/MM/yyyy HH:mm");
		//		T0_FMT = new SimpleDateFormat("HH:mm:ss.SSS");
		//		T1_FMT = new SimpleDateFormat("HH:mm:ss");
		//		D0_FMT = new SimpleDateFormat("dd/MM/yyyy");
		//		DT_SALE = new SimpleDateFormat("yyMMddhhmm");
		//	}
		//	else
		//	{
		//		DT0_FMT = new SimpleDateFormat("MM/dd/yyyy HH:mm:ss.SSS");
		//		DT1_FMT = new SimpleDateFormat("MM/dd/yyyy HH:mm:ss");
		//		DT2_FMT = new SimpleDateFormat("MM/dd/yyyy HH:mm");
		//		T0_FMT = new SimpleDateFormat("HH:mm:ss.SSS");
		//		T1_FMT = new SimpleDateFormat("HH:mm:ss");
		//		D0_FMT = new SimpleDateFormat("MM/dd/yyyy");
		//		DT_SALE = new SimpleDateFormat("yyMMddhhmm");
		//	}
		//	MCS_DATE = new SimpleDateFormat("ddMMyyyy");
		//	MCS_TIME = new SimpleDateFormat("HHmm");
		//	MCS_DATETIME = new SimpleDateFormat("ddMMyyyyHHmm");

		//	SimpleTimeZone stz = new SimpleTimeZone(offsetHours * 60 * 60 * 1000, name, startMonth, startDay, startDayOfWeek, startTime, endMonth, endDay, endDayOfWeek, endTime);

		//	TimeZone.Default = stz;

		//	GregorianCalendar gc = new GregorianCalendar(stz);

		//	DT0_FMT.Calendar = gc;
		//	DT1_FMT.Calendar = gc;
		//	DT2_FMT.Calendar = gc;
		//	T0_FMT.Calendar = gc;
		//	T1_FMT.Calendar = gc;
		//	D0_FMT.Calendar = gc;
		//	DT_SALE.Calendar = gc;
		//	MCS_DATE.Calendar = gc;
		//	MCS_TIME.Calendar = gc;
		//	MCS_DATETIME.Calendar = gc;
		//}

		//public static string dateAndTime(long time)
		//{
		//	return dateAndTime(new DateTime(time));
		//}

		//public static string dateAndTime(DateTime time)
		//{
		//	return DT0_FMT.format(time);
		//}

		//public static string dateAndTime1(long time)
		//{
		//	return dateAndTime1(new DateTime(time));
		//}

		//public static string dateAndTime1(DateTime time)
		//{
		//	return DT1_FMT.format(time);
		//}

		//public static string dateAndTime2(long time)
		//{
		//	return dateAndTime2(new DateTime(time));
		//}

		//public static string dateAndTime2(DateTime time)
		//{
		//	return DT2_FMT.format(time);
		//}

		//public static string date(long time)
		//{
		//	return date(new DateTime(time));
		//}

		//public static string date(DateTime time)
		//{
		//	return D0_FMT.format(time);
		//}

		//public static string time1(long time)
		//{
		//	return time1(new DateTime(time));
		//}

		//public static string time1(DateTime time)
		//{
		//	return T0_FMT.format(time);
		//}

		//public static string time2(long time)
		//{
		//	return time2(new DateTime(time));
		//}

		//public static string time2(DateTime time)
		//{
		//	return T1_FMT.format(time);
		//}

		/// <summary>
		/// Return hex representation of a byte (including leading zero).
		/// </summary>
		public static string hexByte(sbyte b)
		{
			return ((0x000000ff & b) | 0xffffff00).ToString("x").Substring(6);
		}

		/// <summary>
		/// Return hex representation of a byte (including leading zero).
		/// </summary>
		public static StringBuilder hexFormattedByte(sbyte b)
		{
			if (0x20 <= b && b <= 0x7E)
			{
				return (new StringBuilder()).Append((char) b);
			}
			else
			{
				return (new StringBuilder()).Append("X'").Append(hexByte(b)).Append("'");
			}
		}

		/// <summary>
		/// Return hex representation of an int (including leading zero on two digits).
		/// </summary>
		public static string hexInt(int i)
		{
			return ((0x000000ff & i) | 0xffffff00).ToString("x").Substring(6);
		}

		/// <summary>
		/// Formats a byte[] as a hexa string.
		/// </summary>
		public static string showBytes(sbyte[] buf, int offset, int size)
		{
			StringBuilder res = new StringBuilder(size * 3);
			/*
			 * for(int i = 0; i < size; i++) { if(0 <= offset+i && offset+i < buf.length) { res.append(hexFormattedByte(buf[offset+i])); } }
			 */
			bool tx = false;
			bool bcc = false;
			if ((offset < 0) || (offset + size > buf.Length))
			{
				return null;
			}
			for (int i = offset; i < offset + size; i++)
			{
				if (bcc)
				{
					res.Append('<').Append(hexByte(buf[i])).Append('>');
					bcc = false;
					continue;
				}
				int b = buf[i] & 0xff;
				if (tx && (b >= 0x20) && (b < 0x7F))
				{
					res.Append((char) b);
					continue;
				}
				switch (b)
				{
					case 2:
						res.Append("<stx>");
						tx = true;
						break;
					case 3:
						res.Append("<etx>");
						tx = false;
						bcc = true;
						break;
					case 4:
						res.Append("<eot>");
						break;
					case 5:
						res.Append("<enq>");
						break;
					case 6:
						res.Append("<ack>");
						break;
					case 21:
						res.Append("<nak>");
						break;
					default:
						res.Append('\u00ab').Append(hexByte(buf[i])).Append('\u00bb');
					break;
				}

			}
			return res.ToString();
		}

		/// <summary>
		/// Formats a byte[] as a hexa string.
		/// </summary>
		public static string showBytes(sbyte[] buf, int size)
		{
			return showBytes(buf, 0, size);
		}

		/// <summary>
		/// Formats a byte[] as a hexa string.
		/// </summary>
		public static string showBytes(sbyte[] buf)
		{
			return showBytes(buf, 0, buf.Length);
		}

		/// <summary>
		/// Represent array of Strings as c-separated String.
		/// </summary>
		public static string strArrayToString(string[] arr, string c)
		{
			string result = "";

			if (arr != null)
			{
				for (int i = 0; i < arr.Length; i++)
				{
					result += (i > 0 ? c : "") + arr[i];
				}
			}
			return result;
		}

		/// <summary>
		/// Represent array of Objects as c-separated String.
		/// </summary>
		public static string objArrayToString(object[] arr, string c)
		{
			string result = "";

			if (arr != null)
			{
				for (int i = 0; i < arr.Length; i++)
				{
					result += (i > 0 ? c : "") + arr[i].ToString();
				}
			}

			return result;
		}

		/// <summary>
		/// Represent array of integers as c-separated String.
		/// </summary>
		public static string intArrayToString(int[] arr, string c)
		{
			string result = "";

			if (arr != null)
			{
				for (int i = 0; i < arr.Length; i++)
				{
					result += (i > 0 ? c : "") + arr[i];
				}
			}
			return result;
		}

		/// <summary>
		/// Represent array of bytes as space-separated String (of hex bytes). </summary>
		/// <param name="b"> the bytes to format </param>
		public static string byteArrayToString(sbyte[] b)
		{
			return byteArrayToString(b, 0, b.Length);
		}

		/// <summary>
		/// Represent array of bytes as space-separated String (of hex bytes).
		/// </summary>
		public static string byteArrayToString(sbyte[] b, int offset, int size)
		{
			StringBuilder s = new StringBuilder(3 * size);

			for (int i = 0; i < size; i++)
			{
				s.Append(i > 0 ? " " : "").Append(Formats.hexByte(b[offset + i]));
			}

			return s.ToString();
		}

		/// <summary>
		/// Represent array of booleans as space-separated String (of T/F).
		/// </summary>
		public static string booleanArrayToString(bool[] b, int offset, int size)
		{
			string s = "";

			for (int i = 0; i < size; i++)
			{
				s += (i > 0 ? " " : "") + (b[offset + i] ? "T" : "F");
			}

			return s;
		}

		/// <summary>
		/// Encode a byte array into its hex string representation
		/// </summary>
		/// <param name="buffer"> </param>
		/// <param name="offset"> </param>
		/// <param name="length"> </param>
		/// <returns> the bytes as hexa string </returns>
		public static string toHexString(sbyte[] buffer, int offset, int length)
		{
			StringBuilder sb = new StringBuilder();
			for (int i = offset; i < offset + length; i++)
			{
				sb.Append(string.Format("{0:X2} ", buffer[i]));
			}
			return sb.ToString();
		}

		/// <summary>
		/// Encode a byte array into its hex string representation
		/// </summary>
		/// <param name="buffer">
		/// @return </param>
		public static string toHexString(sbyte[] buffer)
		{
			return toHexString(buffer, 0, buffer.Length);
		}

		/// <summary>
		/// Encode a byte array into its hex string representation
		/// </summary>
		/// <param name="buffer"> </param>
		/// <param name="offset">
		/// @return </param>
		public static string toHexString(sbyte[] buffer, int offset)
		{
			return toHexString(buffer, offset, buffer.Length - offset);
		}

		/// <param name="macAddress"> Array of 6 ints (in network order MSB..LSB). </param>
		/// <returns> String representation of MAC address in form hh:hh:hh:hh:hh:hh </returns>
		public static string macAddressToString(int[] address)
		{
			return string.Format("{0:x2}.{1:x2}.{2:x2}.{3:x2}.{4:x2}.{5:x2}", (address[0] & 0x00ff), (address[1] & 0x00ff), (address[2] & 0x00ff), (address[3] & 0x00ff), (address[4] & 0x00ff), (address[5] & 0x00ff));
		}

		/// <param name="ipAddress"> Array of 4 ints (in network order MSB..LSB). </param>
		/// <returns> String representation of IP address in form d.d.d.d </returns>
		public static string ipAddressToString(int[] address)
		{
			return string.Format("{0:D}.{1:D}.{2:D}.{3:D}", (address[0] & 0x00ff), (address[1] & 0x00ff), (address[2] & 0x00ff), (address[3] & 0x00ff));
		}

		/// <param name="ipAddress"> in network order (MSB..LSB) </param>
		/// <returns> String representation of IP address in form d.d.d.d </returns>
		public static string ipAddressToString(int address)
		{
			return string.Format("{0:D}.{1:D}.{2:D}.{3:D}", ((address >> 24) & 0x00ff), ((address >> 16) & 0x00ff), ((address >> 8) & 0x00ff), (address & 0x00ff));
		}
	}

}