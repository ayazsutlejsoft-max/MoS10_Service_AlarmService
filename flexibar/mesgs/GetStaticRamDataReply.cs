using FlexiBarStub4.flexibar.mesgs;
using System;


namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022  
    /// <summary>
    /// Reply containing 16 bytes of static RAM.    
    /// </summary>
    public class GetStaticRamDataReply : SmallReply
	{
		public GetStaticRamDataReply() : base(MesgTypes.GET_STATIC_RAM_DATA)
		{
		}

		public GetStaticRamDataReply(int ramBank, int ramOffset, sbyte[] ramData) : this()
		{
			myRamBank = ramBank;
			myRamOffset = ramOffset;
			myRamData = ramData;
		}

		private int myRamBank;
		private int myRamOffset;
		private sbyte[] myRamData;
		private static readonly int DATA_SIZE = Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD + Limits.RAM_DATA_SIZE;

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


		public virtual sbyte[] RamData
		{
			get
			{
				return myRamData;
			}
			set
			{
				myRamData = value;
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian(myRamBank, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myRamOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Array.Copy(myRamData,0,res,offset,myRamData.Length);
			return base.encode(res);
		}
		public override int decode(sbyte[] buffer, int offset)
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
					myRamData = new sbyte[Limits.RAM_DATA_SIZE];
					Array.Copy(buffer,myDataOffset,myRamData,0,Limits.RAM_DATA_SIZE);
					myDataOffset += Limits.RAM_DATA_SIZE;
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}
			return res;
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && myRamBank == ((GetStaticRamDataReply)other).RamBank && myRamOffset == ((GetStaticRamDataReply)other).RamOffset && Array.Equals(myRamData, ((GetStaticRamDataReply)other).RamData);

		}
	} // end class GetStaticRamDataReply


}