// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //
    /// </summary>
    public class VirtualRefillingCmd : SmallCmd<SmallReply>
	{
		public VirtualRefillingCmd() : base(MesgTypes.VIRTUAL_REFILLING)
		{
		}

		public VirtualRefillingCmd(int refilling, int timeout) : base(MesgTypes.VIRTUAL_REFILLING)
		{
			myRefilling = refilling;
			myTimeout = timeout;
		}

		private int myRefilling;
		private int myTimeout;
		private static readonly int DATA_SIZE = Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD;

		public virtual int Refilling
		{
			get
			{
				return myRefilling;
			}
			set
			{
				myRefilling = value;
			}
		}


		public virtual int Timeout
		{
			get
			{
				return myTimeout;
			}
			set
			{
				myTimeout = value;
			}
		}


		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian((int)myRefilling, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian((int)myTimeout, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			return base.encode(res);
		}


		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myRefilling = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myTimeout = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class VirtualRefillingCmd

}