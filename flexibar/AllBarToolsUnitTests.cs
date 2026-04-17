using System;
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.util;
using FlexiBarStub4.flexibar.bartools.util;
namespace FlexiBarStub4.flexibar.AllBarToolsUnitTests
{

//	import static com.minibar.flexibar.bartools.util.MakeObject.make;

	//using RunWith = org.junit.runner.RunWith;
	//using Suite = org.junit.runners.Suite;

	//using EventDecodeTest = com.minibar.flexibar.barevents.EventDecodeTest;
	//using EventEncodeTest = com.minibar.flexibar.barevents.EventEncodeTest;
	//using MakeParam = com.minibar.flexibar.bartools.util.MakeParam;
	//using BigCmdDecodeTest = com.minibar.flexibar.mesgs.BigCmdDecodeTest;
	//using BigCmdEncodeTest = com.minibar.flexibar.mesgs.BigCmdEncodeTest;
	//using BigReplyDecodeTest = com.minibar.flexibar.mesgs.BigReplyDecodeTest;
	//using BigReplyEncodeTest = com.minibar.flexibar.mesgs.BigReplyEncodeTest;
	//using Mesg = com.minibar.flexibar.mesgs.Mesg;
	//using SmallCmdDecodeTest = com.minibar.flexibar.mesgs.SmallCmdDecodeTest;
	//using SmallCmdEncodeTest = com.minibar.flexibar.mesgs.SmallCmdEncodeTest;
	//using SmallReplyDecodeTest = com.minibar.flexibar.mesgs.SmallReplyDecodeTest;
	//using SmallReplyEncodeTest = com.minibar.flexibar.mesgs.SmallReplyEncodeTest;


//ORIGINAL LINE: @RunWith(Suite.class) @Suite.SuiteClasses({ EventEncodeTest.class, EventDecodeTest.class, BigCmdEncodeTest.class, BigCmdDecodeTest.class, BigReplyEncodeTest.class, BigReplyDecodeTest.class, SmallCmdEncodeTest.class, SmallCmdDecodeTest.class, SmallReplyEncodeTest.class, SmallReplyDecodeTest.class }) public class AllBarToolsUnitTests
	public class AllBarToolsUnitTests
	{
        public static Mesg makeMesg(Type clazz, params MakeParam[] @params)
        {
            return (Mesg)MakeObject.make(clazz, @params);
        }

        public static Mesg makeMesg(Type clazz, params string[] @params)
        {
            return (Mesg)MakeObject.make(clazz, @params);
        }

        public static sbyte[] parseHexBytes(string s)
		{
			string[] ss = s.Split(" ", true);
			sbyte[] res = new sbyte[ss.Length];
			int i = 0;
			foreach (string t in ss)
			{
				try
				{
					res[i++] = (sbyte) Convert.ToInt32(t, 16);
				}
				catch (System.FormatException)
				{
					throw new Exception("Invalid hex byte: <" + t + ">");
				}
			}
			return res;
		}

		public static int[] bytesToInts(sbyte[] b)
		{
			int[] res = new int[b.Length];
			for (int i = 0; i < res.Length; i++)
			{
				res[i] = (b[i] & 0x00ff);
			}
			return res;
		}

		public static string compareByteArrays(sbyte[] b1, sbyte[] b2)
		{
			string errs = "";
			if (b1 == null)
			{
				return "array1 is null\n";
			}
			if (b2 == null)
			{
				return "array2 is null\n";
			}
			if (b1.Length != b2.Length)
			{
				return "array1.length(" + b1.Length + ") != array2.length(" + b2.Length + ")\n";
			}

			for (int i = 0; i < b1.Length; i++)
			{
				if (b1[i] != b2[i])
				{
					errs += string.Format("b1[{0:D}]={1:X2} != b2[{2:D}]={3:X2}\n", i,b1[i],i,b2[i]);
				}
			}
			return errs;
		}
	}


}

internal static class StringHelper
{
	public static string SubstringSpecial(this string self, int start, int end)
	{
		return self.Substring(start, end - start);
	}

	public static bool StartsWith(this string self, string prefix, int toffset)
	{
		return self.IndexOf(prefix, toffset, System.StringComparison.Ordinal) == toffset;
	}

	public static string[] Split(this string self, string regexDelimiter, bool trimTrailingEmptyStrings)
	{
		string[] splitArray = System.Text.RegularExpressions.Regex.Split(self, regexDelimiter);

		if (trimTrailingEmptyStrings)
		{
			if (splitArray.Length > 1)
			{
				for (int i = splitArray.Length; i > 0; i--)
				{
					if (splitArray[i - 1].Length > 0)
					{
						if (i < splitArray.Length)
							System.Array.Resize(ref splitArray, i);

						break;
					}
				}
			}
		}

		return splitArray;
	}
	
	public static string NewString(sbyte[] bytes)
	{
		return NewString(bytes, 0, bytes.Length);
	}
	public static string NewString(sbyte[] bytes, int index, int count)
	{
		return System.Text.Encoding.UTF8.GetString((byte[])(object)bytes, index, count);
	}
	public static string NewString(sbyte[] bytes, string encoding)
	{
		return NewString(bytes, 0, bytes.Length, encoding);
	}
	public static string NewString(sbyte[] bytes, int index, int count, string encoding)
	{
		return System.Text.Encoding.GetEncoding(encoding).GetString((byte[])(object)bytes, index, count);
	}
	
	public static sbyte[] GetBytes(this string self)
	{
		return GetSBytesForEncoding(System.Text.Encoding.UTF8, self);
	}
	public static sbyte[] GetBytes(this string self, System.Text.Encoding encoding)
	{
		return GetSBytesForEncoding(encoding, self);
	}
	public static sbyte[] GetBytes(this string self, string encoding)
	{
		return GetSBytesForEncoding(System.Text.Encoding.GetEncoding(encoding), self);
	}
	private static sbyte[] GetSBytesForEncoding(System.Text.Encoding encoding, string s)
	{
		sbyte[] sbytes = new sbyte[encoding.GetByteCount(s)];
		encoding.GetBytes(s, 0, s.Length, (byte[])(object)sbytes, 0);
		return sbytes;
	}
}