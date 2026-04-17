// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022    
    /// <summary>
    /// Command to get (up to) 16 bytes of static RAM.
    /// </summary>
    public class GetStaticRamDataCmd : SmallCmd<SmallReply>
	{
		public GetStaticRamDataCmd() : base(MesgTypes.GET_STATIC_RAM_DATA)
		{
		}

		public GetStaticRamDataCmd(int ramBank, int ramOffset) : this()
		{
			myRamBank = ramBank;
			myRamOffset = ramOffset;
		}

		private int myRamBank;
		private int myRamOffset;
		private static readonly int DATA_SIZE = Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD;

		public virtual int RamOffset
		{
			get
			{
				return myRamOffset;
			}
			set
			{
				myRamOffset = value;
			}
		}


		public virtual int RamBank
		{
			get
			{
				return myRamBank;
			}
			set
			{
				myRamBank = value;
			}
		}


		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian(myRamBank, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myRamOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			return base.encode(res);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE == buffer.Length)
				{
					myRamBank = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myRamOffset = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}
			return res;
		}
	} // end class GetStaticRamDataCmd


}