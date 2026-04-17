using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 - 
    /// <summary>
    /// Reply containing 16 bytes of flash ROM.
    /// </summary>
    public class GetFlashReply : SmallReply
	{
		public GetFlashReply() : base(MesgTypes.GET_FLASH)
		{
		}

		public GetFlashReply(int flashAddress, sbyte[] flashData) : this()
		{
			myFlashAddress = flashAddress;
			myFlashData = flashData;
		}

		private int myFlashAddress;
		private sbyte[] myFlashData;
		private static readonly int DATA_SIZE = Limits.SIZEOF_WORD + Limits.FLASH_DATA_SIZE;

		public virtual int FlashAddress
		{
			get
			{
				return myFlashAddress;
			}
			set
			{
				myFlashAddress = value;
			}
		}


		public virtual sbyte[] FlashData
		{
			get
			{
				return myFlashData;
			}
			set
			{
				myFlashData = value;
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian(myFlashAddress, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Array.Copy(myFlashData,0,res,offset,Limits.FLASH_DATA_SIZE);
			return base.encode(res);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE == buffer.Length)
				{
					myFlashAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
					myFlashData = new sbyte[Limits.FLASH_DATA_SIZE];
					Array.Copy(buffer,myDataOffset,myFlashData,0,Limits.FLASH_DATA_SIZE);
					myDataOffset += Limits.FLASH_DATA_SIZE;
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}
			return res;
		}
	} // end class GetFlashReply


}