// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary>     
    /// RecordSwapCmd
    /// </summary>
    public class RecordSwapCmd : SmallCmd<SmallReply>
	{
		public RecordSwapCmd() : base(MesgTypes.RECORD_SWAP)
		{
		}

		public RecordSwapCmd(int recordNumber1, int recordNumber2) : base(MesgTypes.RECORD_SWAP)
		{
			RecordNumber1 = recordNumber1;
			RecordNumber2 = recordNumber2;
		}

		private int myRecordNumber1;
		private int myRecordNumber2;
		private static readonly int DATA_SIZE = 2 * Limits.SIZEOF_BYTE;

		public virtual int RecordNumber1
		{
			get
			{
				return myRecordNumber1;
			}
			set
			{
				myRecordNumber1 = value;
			}
		}


		public virtual int RecordNumber2
		{
			get
			{
				return myRecordNumber2;
			}
			set
			{
				myRecordNumber2 = value;
			}
		}


		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian(myRecordNumber1, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myRecordNumber2, res, offset, Limits.SIZEOF_BYTE);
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
					myRecordNumber1 = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myRecordNumber2 = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}
			return res;
		}

		public override string ToString()
		{
			return base.ToString() + " myRecordNumber1=" + myRecordNumber1 + " myRecordNumber2=" + myRecordNumber2;
		}
	} // end class RecordSwapCmd


}