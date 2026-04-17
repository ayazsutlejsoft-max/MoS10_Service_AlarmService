using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class StaticRam
	{
		private StaticRam()
		{
		}

		private const int RAM_SIZE = 0x20000;

		// The division of static ram.
		public const int N_DATA_SECTIONS = 8;
		public const int PAGE_SIZE = 256;
		public static readonly int GIP_DATA_SIZE = (PAGE_SIZE * 1);
		public static readonly int DIRECT_DATA_SIZE = (PAGE_SIZE * 1);
		public static readonly int CONFIG_DATA_SIZE = (PAGE_SIZE * 32);
		public static readonly int GLOBAL_DATA_SIZE = (PAGE_SIZE * 1);
		public static readonly int POWER_DATA_SIZE = (PAGE_SIZE * 1);
		public static readonly int REFILL_DATA_SIZE = (PAGE_SIZE * 1);
		public static readonly int SAFE_DATA_SIZE = (PAGE_SIZE * 1);

		public const int GIP_DATA_START = 0;
		public static readonly int DIRECT_DATA_START = (GIP_DATA_START + GIP_DATA_SIZE);
		public static readonly int CONFIG_DATA_START = (DIRECT_DATA_START + DIRECT_DATA_SIZE);
		public static readonly int GLOBAL_DATA_START = (CONFIG_DATA_START + CONFIG_DATA_SIZE);
		public static readonly int POWER_DATA_START = (GLOBAL_DATA_START + GLOBAL_DATA_SIZE);
		public static readonly int REFILL_DATA_START = (POWER_DATA_START + POWER_DATA_SIZE);
		public static readonly int SAFE_DATA_START = (REFILL_DATA_START + REFILL_DATA_SIZE);
		public static readonly int DATASTORE_DATA_START = (SAFE_DATA_START + SAFE_DATA_SIZE);
		public static readonly int DATASTORE_DATA_SIZE = (0x10000 - DATASTORE_DATA_START);

		public static readonly int RECORD_STORE_START = StaticRam.DATASTORE_DATA_START;
		public static readonly int RECORD_STORE_SIZE = 0x10000 - RECORD_STORE_START;
		public static readonly int RECORD_INDEX_ENTRY_SIZE = 2 * Limits.SIZEOF_WORD;
		public const int RECORD_INDEX_N_ENTRIES = 256;
		public static readonly int RECORD_INDEX_SIZE = RECORD_INDEX_ENTRY_SIZE * RECORD_INDEX_N_ENTRIES;

		private static sbyte[] ourRam = new sbyte[RAM_SIZE];
		private static bool ourHighBankEnabled;
		private static Semaphore ourSema = new Semaphore(1,1000);

		//JAVA TO C# CONVERTER WARNING: The .NET Type.FullName property will not always yield results identical to the Java Class.getName method:
		//private static Logger ourLogger = Logger.getLogger(typeof(StaticRam).FullName);

		static StaticRam()
		{
			//ourSema.signal();//Commented for now need to find
			// method that executes what the above code is doing RD 12/07/2022
			//ourLogger.info("PAGE_SIZE=" + showIntAsHex(PAGE_SIZE));
			//ourLogger.info("GIP_DATA_SIZE=" + showIntAsHex(GIP_DATA_SIZE));
			//ourLogger.info("DIRECT_DATA_SIZE=" + showIntAsHex(DIRECT_DATA_SIZE));
			//ourLogger.info("CONFIG_DATA_SIZE=" + showIntAsHex(CONFIG_DATA_SIZE));
			//ourLogger.info("GLOBAL_DATA_SIZE=" + showIntAsHex(GLOBAL_DATA_SIZE));
			//ourLogger.info("POWER_DATA_SIZE=" + showIntAsHex(POWER_DATA_SIZE));
			//ourLogger.info("REFILL_DATA_SIZE=" + showIntAsHex(REFILL_DATA_SIZE));
			//ourLogger.info("SAFE_DATA_SIZE=" + showIntAsHex(SAFE_DATA_SIZE));
			//ourLogger.info("GIP_DATA_START=" + showIntAsHex(GIP_DATA_START));
			//ourLogger.info("DIRECT_DATA_START=" + showIntAsHex(DIRECT_DATA_START));
			//ourLogger.info("CONFIG_DATA_START=" + showIntAsHex(CONFIG_DATA_START));
			//ourLogger.info("GLOBAL_DATA_START=" + showIntAsHex(GLOBAL_DATA_START));
			//ourLogger.info("POWER_DATA_START=" + showIntAsHex(POWER_DATA_START));
			//ourLogger.info("REFILL_DATA_START=" + showIntAsHex(REFILL_DATA_START));
			//ourLogger.info("SAFE_DATA_START=" + showIntAsHex(SAFE_DATA_START));
			//ourLogger.info("DATASTORE_DATA_START=" + showIntAsHex(DATASTORE_DATA_START));
			//ourLogger.info("DATASTORE_DATA_SIZE=" + showIntAsHex(DATASTORE_DATA_SIZE));
			enableHighBank(false);
		}

		public static StaticRamInfo Info
		{
			get
			{
				return new StaticRamInfo(N_DATA_SECTIONS, new int[] { 0, PluginTypes.DIRECT_COMM, PluginTypes.CONFIG, PluginTypes.GLOBAL, PluginTypes.POWER, PluginTypes.REFILL, PluginTypes.SAFE, PluginTypes.DATASTORE }, new int[] { (GIP_DATA_START / 256), (DIRECT_DATA_START / 256), (CONFIG_DATA_START / 256), (GLOBAL_DATA_START / 256), (POWER_DATA_START / 256), (REFILL_DATA_START / 256), (SAFE_DATA_START / 256), (DATASTORE_DATA_START / 256) }, new int[] { (GIP_DATA_SIZE / 256), (DIRECT_DATA_SIZE / 256), (CONFIG_DATA_SIZE / 256), (GLOBAL_DATA_SIZE / 256), (POWER_DATA_SIZE / 256), (REFILL_DATA_SIZE / 256), (SAFE_DATA_SIZE / 256), (DATASTORE_DATA_SIZE / 256) });
			}
		}

		public static string showIntAsHex(int i)
		{
			string s = i.ToString("x");
			return "0x" + ((s.Length % 2 == 1) ? "0" : "") + s;
		}

		public static void lockRam()
		{
			//ourLogger.debug("lockRam(): waiting");
			//ourSema.await();
			enableHighBank(false);
			//ourLogger.debug("lockRam(): locked");
		}

		public static void unlockRam()
		{
			enableHighBank(false);
			//ourSema.signal();
			//ourLogger.debug("unlockRam(): unlocked");
		}

		public static void enableHighBank(bool yes)
		{
			ourHighBankEnabled = yes;
			//ourLogger.debug("highBankEnabled=" + ourHighBankEnabled);
		}

		private static int getRamIndex(int ramOffset)
		{
			return (ramOffset & 0x0000ffff) + (ourHighBankEnabled ? 0x10000 : 0);
		}

		public static sbyte getRamByte(int ramOffset)
		{
			int index = getRamIndex(ramOffset);
			sbyte res = ourRam[index];
			//ourLogger.debug("getRamByte(" + showIntAsHex(ramOffset) + ")=" + showIntAsHex(res));
			return res;
		}

		public static int getRamWord(int ramOffset)
		{
			if (ramOffset == 0x0ffff || ramOffset == 0x01ffff)
			{
				throw new Exception("StaticRam: trying to read WORD at top of RAM");
			}
			int res = ((getRamByte(ramOffset) << 8) & 0x0ff00) | (getRamByte(ramOffset + 1) & 0x0ff);
			//ourLogger.debug("getRamWord(" + showIntAsHex(ramOffset) + ")=" + showIntAsHex(res));
			return res;
		}

		public static void setRamByte(int ramOffset, sbyte val)
		{
			int offset = (ramOffset & 0x0000ffff) + (ourHighBankEnabled ? 0x10000 : 0);
			//ourLogger.debug("setRamByte(" + showIntAsHex(ramOffset) + ", " + showIntAsHex(val) + ")");
			ourRam[offset] = val;
		}

		public static void setRamWord(int ramOffset, int val)
		{
			setRamByte(ramOffset, unchecked((sbyte)((val >> 8) & 0x0ff)));
			setRamByte(ramOffset + 1, unchecked((sbyte)(val & 0x0ff)));
		}

		public static void copyToRam(int ramOffset, sbyte[] src)
		{
			copyToRam(ramOffset, src, 0, src.Length);
		}

		public static void copyToRam(int ramOffset, sbyte[] src, int offset, int size)
		{
			if (ramOffset + size - 1 >= 0x10000)
			{
				throw new Exception("StaticRam.copyToRam(ramOffset=" + ramOffset + ", size=" + size + "): ramOffset + size - 1 >= 0x10000");
			}
			else
			{
				if (offset + size - 1 >= src.Length)
				{
					throw new Exception("StaticRam.copyToRam(offset=" + ramOffset + ", size=" + size + "): offset + size - 1 >= src.length");
				}
			}

			//System.arraycopy(src, offset, ourRam, (ramOffset & 0x0000ffff) + (ourHighBankEnabled ? 0x10000 : 0), size);
			for (int i = 0; i < size; i++)
			{
				setRamByte(ramOffset + i, src[i]);
			}
		}

		public static sbyte[] copyFromRam(int ramOffset, int size)
		{
			sbyte[] res = new sbyte[size];
			return copyFromRam(ramOffset, res, 0, size);
		}

		public static sbyte[] copyFromRam(int ramOffset, sbyte[] dest, int offset, int size)
		{
			if (ramOffset + size - 1 >= 0x10000)
			{
				throw new Exception("StaticRam.copyFromRam(ramOffset=" + ramOffset + ", size=" + size + "): ramOffset + size - 1 >= 0x10000");
			}
			else
			{
				if (offset + size - 1 >= dest.Length)
				{
					throw new Exception("StaticRam.copyFromRam(offset=" + ramOffset + ", size=" + size + "): offset + size - 1 >= dest.length");
				}
			}

			//System.arraycopy(ourRam, (ramOffset & 0x0000ffff) + (ourHighBankEnabled ? 0x10000 : 0), dest, offset, size);
			for (int i = 0; i < size; i++)
			{
				dest[i] = getRamByte(ramOffset + i);
			}
			return dest;
		}

		public static void swapRamBytes(int ramOffset1, int ramOffset2, int size)
		{
			while (size > 0)
			{
				sbyte temp = getRamByte(ramOffset1);
				setRamByte(ramOffset1, getRamByte(ramOffset2));
				setRamByte(ramOffset2, temp);
				ramOffset1++;
				ramOffset2++;
				size--;
			}
		}

		public static void swapRamWord(int ramOffset1, int ramOffset2)
		{
			int temp;
			temp = getRamWord(ramOffset1);
			setRamWord(ramOffset1, getRamWord(ramOffset2));
			setRamWord(ramOffset2, temp);
		}

	} // end class StaticRam

}
