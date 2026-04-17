// ============================================
// Copyright (c) Minibar Systems 2009
// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 - 
    /// <summary>
    /// Command to get (up to) 16 bytes of banked RAM.
    /// </summary>
    public class GetBankedRamDataCmd : SmallCmd<SmallReply>
	{
		public GetBankedRamDataCmd() : base(MesgTypes.GET_BANKED_RAM_DATA)
		{
		}

		public GetBankedRamDataCmd(int ramBank, int ramOffset) : this()
		{
			myRamBank = ramBank;
			myRamOffset = ramOffset;
		}

		private int myRamBank;
		private int myRamOffset;
		private static readonly int DATA_SIZE = 2 * Limits.SIZEOF_BYTE;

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
			Utils.intToBigEndian(myRamOffset, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			return base.encode(res);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE == buffer.Length)
				{
					myRamBank = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myRamOffset = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}
			return res;
		}
	} // end class GetBankedRamDataCmd


}