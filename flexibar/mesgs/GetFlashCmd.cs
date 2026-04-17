// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 -  
	/// <summary>	
	/// </summary>
    public class GetFlashCmd : SmallCmd<SmallReply>
	{
		public GetFlashCmd() : base(MesgTypes.GET_FLASH)
		{
		}

		public GetFlashCmd(int flashAddress) : this()
		{
			myFlashAddress = flashAddress;
		}

		private int myFlashAddress;
		private const int DATA_SIZE = Limits.SIZEOF_WORD;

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


		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian(myFlashAddress, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			return base.encode(res);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE == buffer.Length)
				{
					myFlashAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}
			return res;
		}
	} // end class GetFlashCmd


}