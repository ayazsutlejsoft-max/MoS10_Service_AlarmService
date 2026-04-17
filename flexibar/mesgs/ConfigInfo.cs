// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -               
    /// <summary>
    /// The config location info from the bar.
    /// </summary>
    public class ConfigInfo : MesgCodec
	{
		public ConfigInfo()
		{
		}

		public ConfigInfo(int[] ramAddresses, int[] flashAddresses, int[] ramSizes, int[] flashSizes)
		{
			myRamAddresses = ramAddresses;
			myFlashAddresses = flashAddresses;
			myRamSizes = ramSizes;
			myFlashSizes = flashSizes;
		}

		private int[] myRamAddresses;
		private int[] myFlashAddresses;
		private int[] myRamSizes;
		private int[] myFlashSizes;
		public const int N_RAM_ADDRESSES = 4;
		public const int N_FLASH_ADDRESSES = 3;
		private static readonly int DATA_SIZE = 2 * (N_RAM_ADDRESSES + N_FLASH_ADDRESSES) * Limits.SIZEOF_WORD;

		private static readonly string[] myRamTypes = new string[] {"Actual physical config", "Saved physical config", "Logical config", "Settable params"};

		private static readonly string[] myFlashTypes = new string[] {"Physical config", "Logical config", "Settable params"};

		public virtual int NRamEntries
		{
			get
			{
				return N_RAM_ADDRESSES;
			}
		}

		public virtual int NFlashEntries
		{
			get
			{
				return N_FLASH_ADDRESSES;
			}
		}

		public virtual int[] RamAddresses
		{
			get
			{
				return myRamAddresses;
			}
			set
			{
				myRamAddresses = value;
			}
		}


		public virtual int[] FlashAddresses
		{
			get
			{
				return myFlashAddresses;
			}
			set
			{
				myFlashAddresses = value;
			}
		}


		public virtual int[] RamSizes
		{
			get
			{
				return myRamSizes;
			}
			set
			{
				myRamSizes = value;
			}
		}


		public virtual int[] FlashSizes
		{
			get
			{
				return myFlashSizes;
			}
			set
			{
				myFlashSizes = value;
			}
		}


		public virtual string getRamType(int i)
		{
			return myRamTypes[i];
		}

		public virtual string getFlashType(int i)
		{
			return myFlashTypes[i];
		}

		public virtual int getRamAddress(int i)
		{
			return myRamAddresses[i];
		}

		public virtual int getFlashAddress(int i)
		{
			return myFlashAddresses[i];
		}

		public virtual int getRamSize(int i)
		{
			return myRamSizes[i];
		}

		public virtual int getFlashSize(int i)
		{
			return myFlashSizes[i];
		}

		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			for (int i = 0; i < N_RAM_ADDRESSES; i++)
			{
				Utils.intToBigEndian(myRamAddresses[i], res, offset, Limits.SIZEOF_WORD);
				offset += Limits.SIZEOF_WORD;
			}
			for (int i = 0; i < N_FLASH_ADDRESSES; i++)
			{
				Utils.intToBigEndian(myFlashAddresses[i], res, offset, Limits.SIZEOF_WORD);
				offset += Limits.SIZEOF_WORD;
			}
			for (int i = 0; i < N_RAM_ADDRESSES; i++)
			{
				Utils.intToBigEndian(myRamSizes[i], res, offset, Limits.SIZEOF_WORD);
				offset += Limits.SIZEOF_WORD;
			}
			for (int i = 0; i < N_FLASH_ADDRESSES; i++)
			{
				Utils.intToBigEndian(myFlashSizes[i], res, offset, Limits.SIZEOF_WORD);
				offset += Limits.SIZEOF_WORD;
			}
			return res;
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			return encode();
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = MesgResults.OK;
			if (offset + DATA_SIZE <= buffer.Length)
			{
				myRamAddresses = new int[N_RAM_ADDRESSES];
				myRamSizes = new int[N_RAM_ADDRESSES];

				myFlashAddresses = new int[N_FLASH_ADDRESSES];
				myFlashSizes = new int[N_FLASH_ADDRESSES];

				for (int i = 0; i < N_RAM_ADDRESSES; i++)
				{
					myRamAddresses[i] = Utils.bigEndianToInt(buffer, offset, Limits.SIZEOF_WORD);
					offset += Limits.SIZEOF_WORD;
				}
				for (int i = 0; i < N_FLASH_ADDRESSES; i++)
				{
					myFlashAddresses[i] = Utils.bigEndianToInt(buffer, offset, Limits.SIZEOF_WORD);
					offset += Limits.SIZEOF_WORD;
				}
				for (int i = 0; i < N_RAM_ADDRESSES; i++)
				{
					myRamSizes[i] = Utils.bigEndianToInt(buffer, offset, Limits.SIZEOF_WORD);
					offset += Limits.SIZEOF_WORD;
				}
				for (int i = 0; i < N_FLASH_ADDRESSES; i++)
				{
					myFlashSizes[i] = Utils.bigEndianToInt(buffer, offset, Limits.SIZEOF_WORD);
					offset += Limits.SIZEOF_WORD;
				}
			}
			else
			{
				//throw new MesgTooSmallException();
			}
			return res;
		}

		public virtual bool isSame(ConfigInfo other)
		{
			return Array.Equals(myRamAddresses, ((ConfigInfo)other).RamAddresses) && Array.Equals(myFlashAddresses, ((ConfigInfo)other).FlashAddresses) && Array.Equals(myRamSizes, ((ConfigInfo)other).RamSizes) && Array.Equals(myFlashSizes, ((ConfigInfo)other).FlashSizes);

		}
	} // end class ConfigInfo


}