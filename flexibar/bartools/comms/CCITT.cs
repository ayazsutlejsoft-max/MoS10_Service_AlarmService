using System;
using System.Collections.Generic;
using System.Numerics;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.bartools.comms
{
    /// RD - 01/07/2022 -           
    /// <summary>
    /// CCITT CRC calculation, using the polynomial x^16 + x^12 + x^5 + 1.
    /// For details of the algorith, see:
    /// <pre>
    /// High-Speed Computation of Cyclic Redundancy Checks by Eric E. Johnson
    /// November 1995 (NMSU-ECE-95-011)
    /// </pre>
    /// </summary>
    public class CCITT
	{
		private CCITT()
		{
		}

		private static readonly int[] crcTable = new int[] {0x0000, 0x1021, 0x2042, 0x3063, 0x4084, 0x50A5, 0x60C6, 0x70E7, 0x8108, 0x9129, 0xA14A, 0xB16B, 0xC18C, 0xD1AD, 0xE1CE, 0xF1EF, 0x1231, 0x0210, 0x3273, 0x2252, 0x52B5, 0x4294, 0x72F7, 0x62D6, 0x9339, 0x8318, 0xB37B, 0xA35A, 0xD3BD, 0xC39C, 0xF3FF, 0xE3DE, 0x2462, 0x3443, 0x0420, 0x1401, 0x64E6, 0x74C7, 0x44A4, 0x5485, 0xA56A, 0xB54B, 0x8528, 0x9509, 0xE5EE, 0xF5CF, 0xC5AC, 0xD58D, 0x3653, 0x2672, 0x1611, 0x0630, 0x76D7, 0x66F6, 0x5695, 0x46B4, 0xB75B, 0xA77A, 0x9719, 0x8738, 0xF7DF, 0xE7FE, 0xD79D, 0xC7BC, 0x48C4, 0x58E5, 0x6886, 0x78A7, 0x0840, 0x1861, 0x2802, 0x3823, 0xC9CC, 0xD9ED, 0xE98E, 0xF9AF, 0x8948, 0x9969, 0xA90A, 0xB92B, 0x5AF5, 0x4AD4, 0x7AB7, 0x6A96, 0x1A71, 0x0A50, 0x3A33, 0x2A12, 0xDBFD, 0xCBDC, 0xFBBF, 0xEB9E, 0x9B79, 0x8B58, 0xBB3B, 0xAB1A, 0x6CA6, 0x7C87, 0x4CE4, 0x5CC5, 0x2C22, 0x3C03, 0x0C60, 0x1C41, 0xEDAE, 0xFD8F, 0xCDEC, 0xDDCD, 0xAD2A, 0xBD0B, 0x8D68, 0x9D49, 0x7E97, 0x6EB6, 0x5ED5, 0x4EF4, 0x3E13, 0x2E32, 0x1E51, 0x0E70, 0xFF9F, 0xEFBE, 0xDFDD, 0xCFFC, 0xBF1B, 0xAF3A, 0x9F59, 0x8F78, 0x9188, 0x81A9, 0xB1CA, 0xA1EB, 0xD10C, 0xC12D, 0xF14E, 0xE16F, 0x1080, 0x00A1, 0x30C2, 0x20E3, 0x5004, 0x4025, 0x7046, 0x6067, 0x83B9, 0x9398, 0xA3FB, 0xB3DA, 0xC33D, 0xD31C, 0xE37F, 0xF35E, 0x02B1, 0x1290, 0x22F3, 0x32D2, 0x4235, 0x5214, 0x6277, 0x7256, 0xB5EA, 0xA5CB, 0x95A8, 0x8589, 0xF56E, 0xE54F, 0xD52C, 0xC50D, 0x34E2, 0x24C3, 0x14A0, 0x0481, 0x7466, 0x6447, 0x5424, 0x4405, 0xA7DB, 0xB7FA, 0x8799, 0x97B8, 0xE75F, 0xF77E, 0xC71D, 0xD73C, 0x26D3, 0x36F2, 0x0691, 0x16B0, 0x6657, 0x7676, 0x4615, 0x5634, 0xD94C, 0xC96D, 0xF90E, 0xE92F, 0x99C8, 0x89E9, 0xB98A, 0xA9AB, 0x5844, 0x4865, 0x7806, 0x6827, 0x18C0, 0x08E1, 0x3882, 0x28A3, 0xCB7D, 0xDB5C, 0xEB3F, 0xFB1E, 0x8BF9, 0x9BD8, 0xABBB, 0xBB9A, 0x4A75, 0x5A54, 0x6A37, 0x7A16, 0x0AF1, 0x1AD0, 0x2AB3, 0x3A92, 0xFD2E, 0xED0F, 0xDD6C, 0xCD4D, 0xBDAA, 0xAD8B, 0x9DE8, 0x8DC9, 0x7C26, 0x6C07, 0x5C64, 0x4C45, 0x3CA2, 0x2C83, 0x1CE0, 0x0CC1, 0xEF1F, 0xFF3E, 0xCF5D, 0xDF7C, 0xAF9B, 0xBFBA, 0x8FD9, 0x9FF8, 0x6E17, 0x7E36, 0x4E55, 0x5E74, 0x2E93, 0x3EB2, 0x0ED1, 0x1EF0};

		public static int updateCCITT(int sum, sbyte c)
		{
			int index = ((c ^ (sum >> 8)) & 0x000000ff);
			sum = ((((sum << 8) & 0x0000ff00) ^ crcTable[index]) & 0x0000ffff);
			return sum;
		}


		/// <summary>
		/// Calculate the CCITT CRC for the given message. </summary>
		/// <param name="buffer"> this contains the message sbytes. </param>
		/// <param name="offset"> starting at this offset in buffer. </param>
		/// <param name="size"> this many sbytes. </param>
		/// <returns> the calculated CRC. </returns>
		public static int computeCCITT(sbyte[] buffer, int offset, int size)
		{
			int sum = 0;

			for (int i = 0; i < size; i++)
			{
				sum = updateCCITT(sum, buffer[offset + i]);
			}

			return sum;
		}

		public static void Main(string[] args)
		{
	//		sbyte m[] = intsTosbytes(
	//			new int[] {
	//				0xb2, 0x00, 0x0b, 0x00, 0x01, 0x33, 0x33, 0x06, 0x01, 0x00, 0x00, 0x00, 0x00, 0x00, 0x38, 0x9c
	//			}
	//		);
			/*
			sbyte[] m = new sbyte[]
			{
				(sbyte) 0x00,
				(sbyte) 0x11,
				(sbyte) 0x00,
				(sbyte) 0x1C,
				(sbyte) 0x00,
				(sbyte) 0x00,
				(sbyte) 0x00,
				(sbyte) 0x00,
				(sbyte) 0xB2,
				(sbyte) 0x00,
				(sbyte) 0x09,
				(sbyte) 0x00,
				(sbyte) 0x00,
				(sbyte) 0xA8,
				(sbyte) 0x00,
				(sbyte) 0x04,
				(sbyte) 0x06,
				(sbyte) 0x01,
				(sbyte) 0x00,
				(sbyte) 0x00,
				(sbyte) 0xBC,
				(sbyte) 0xC2,
			};
			*/

	//		System.out.println(Integer.toHexString(computeCCITT(m,0,m.length-2)));
	//		System.out.println(Integer.toHexString(computeCCITT(m,0,m.length)));

			check(mesg1);
			check(mesg2);
		}

		//bad crc -- nsbytes=512, crcShouldBe=0x00008084, crsIs=0x00001202
		internal static string mesg1 = "02 06 00 01 fe 00 33 07 00 00 00 00 1b 03 0b 7f 09 00 00 00 00 33 09 01 29 29 09 00 00 00 00 77 09 01 02 02 09 00 00 00 1b 03 3f 09 01 02 02 09 00 00 00 15 f8 09 01 02 02" + " 09 00 00 00 18 21 09 01 02 02 09 00 00 00 18 ef 09 01 01 02 09 00 00 00 1a 0b 09 01 02 02 09 00 00 00 1a b8 09 01 01 02 09 00 00 00 1c 20 09 01 02 02 09 00 00 00 1c 98 09" + " 01 02 02 09 00 00 00 1d 6e 09 01 02 02 09 00 00 00 1d c3 09 01 01 02 09 00 00 00 1e 51 09 01 02 02 09 00 00 00 1f ac 09 01 02 02 09 00 00 00 21 38 09 01 02 02 09 00 00 00" + " 22 0d 09 01 29 02 09 00 00 00 22 26 09 bd 65 66 09 00 00 00 22 89 09 01 02 02 09 00 00 00 27 de 09 01 02 02 09 00 00 00 28 e0 09 01 02 02 09 00 00 00 29 6a 09 bd 65 66 09" + " 00 00 00 29 a7 09 01 02 02 09 00 00 00 29 da 09 01 02 02 09 00 00 00 2a 93 09 01 01 02 09 00 00 00 2a a9 09 bd 65 66 09 00 00 00 2a d7 09 01 29 02 09 00 00 00 2b 27 09 bd" + " 65 66 09 00 00 00 2b 70 09 01 02 02 09 00 00 00 2e 78 09 01 02 02 09 00 00 00 30 b0 09 01 02 02 09 00 00 00 32 12 09 01 01 02 09 00 00 00 33 0d 09 01 02 02 09 00 00 00 33" + " aa 09 01 02 02 09 00 00 00 34 6a 09 01 02 02 09 00 00 00 35 c3 09 01 02 02 09 00 00 00 36 7b 09 01 02 02 09 00 00 00 36 f8 09 01 02 02 09 00 00 00 38 17 09 01 02 02 09 00" + " 00 00 3a 48 09 01 02 02 09 00 00 00 40 24 09 bd 65 66 09 00 00 00 40 b1 09 01 02 02 09 00 00 00 41 7c 09 01 02 02 09 00 00 00 48 50 09 bd 65 66 09 00 00 00 48 7e 09 01 02" + " 02 09 00 00 00 48 b4 09 01 02 02 09 00 00 00 4d 8c 09 01 02 02 09 00 00 00 4f 70 09 01 02 02 09 00 00 00 4f d6 09 bd 65 66 09 00 00 00 50 18 09 01 02 02 09 00 00 00 50 41" + " 09 01 12 02 03";

		internal static string mesg2 = "02 3b 40 f8 35 37 30 30 35 00 00 00 00 00 00 00 00 00 00 00 16 00 00 00 34 40 e1 22 05 00 00 11 0a 01 00 00 05 01 00 00 00 01 02 0b 02 00 00 06 02 00 00 00 01 07 01 0d 1b 03 00 00 02 02 00 00 00 07 02 02 00 ff 0d 04 00 00 02 02 00 00 00 07 02 04 01 00 0c 05 00 00 08 02 00 00 00 01 1b 03 00 01 0c 06 00 00 07 1b 03 00 00 00 1b 03 01 0a 01 0c 07 00 00 07 1b 03 00 00 00 1b 03 02 0a 01 0c 08 00 00 07 1b 03 00 00 00 1b 03 01 01 05 0c 09 00 00 07 1b 03 00 00 00 1b 03 02 01 06 0c 0a 00 00 07 1b 03 00 00 00 1b 03 01 01 06 0c 0b 00 00 07 1b 03 00 00 00 1b 03 02 01 07 0c 0c 00 00 07 1b 03 00 00 00 1b 03 01 01 07 0c 0d 00 00 07 1b 03 00 00 00 1b 03 02 01 08 0c 0e 00 00 07 1b 03 00 00 00 1b 03 01 01 08 0c 0f 00 00 07 1b 03 00 00 00 1b 03 02 01 02 0c 10 00 00 07 1b 03 00 00 00 1b 03 01 01 01 0c 11 00 00 07 1b 03 00 00 00 1b 03 02 01 1b 03 f3 10 03";

		internal static void check(string mesg)
		{
		//	sbyte[] m = parseMesg(mesg);
		//	//console.WriteLine("mesg.length=" + (m.Length - 2));
			////console.WriteLine(computeCCITT(m,0,m.Length - 2).ToString("x"));
		//	//console.WriteLine(computeCCITT(m,0,m.Length).ToString("x"));
		}

		private static sbyte[] intsTosbytes(BigInteger[] i)
		{
			int[] res = new int[i.Length];
			for (int j = 0; j < i.Length; j++)
			{
				res[j] = (int)i[j];
			}
			return intsTosbytes(res);
		}

		private static sbyte[] intsTosbytes(int[] i)
		{
			sbyte[] b = new sbyte[i.Length];
			for (int j = 0; j < b.Length; j++)
			{
				b[j] = (sbyte) i[j];
			}
			return b;
		}

	/*	private static sbyte[] parseMesg(string mesg)
		{
			IList<int> x = new List<int>();
			int state = 0;
			StringTokenizer st = new StringTokenizer(mesg);
			while (st.hasMoreTokens())
			{
				string t = st.nextToken();
				int v = Integer.decode("0x00" + t);

				switch (state)
				{
					case 0: // wait for STX
						if (v == 0x02)
						{
							state = 1;
						}
						break;
					case 1: // wait for normal sbyte
						if (v == 0x03)
						{
							goto doneBreak;
						}
						else
						{
						if (v == 0x1b)
						{
							state = 2;
						}
						else
						{
							x.Add(v);
						}
						}
						break;
					case 2: // wait for escaped sbyte
						x.Add(v);
						state = 1;
						break;
				}
				doneContinue:;
			}
			doneBreak:
			int[] res = new int[x.Count];
			for (int i = 0; i < res.Length; i++)
			{
				res[i] = x[i];
			}
			return intsTosbytes(res);
		}*/
	} // end class CCITT

}