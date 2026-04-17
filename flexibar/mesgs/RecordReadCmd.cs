

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary> 
    /// </summary>
    public class RecordReadCmd : SmallCmd<SmallReply>
	{
		public RecordReadCmd() : base(MesgTypes.RECORD_READ)
		{
		}

		public RecordReadCmd(int recordNumber, int recordOffset, int recordReadSize) : base(MesgTypes.RECORD_READ)
		{
			myRecordNumber = recordNumber;
			myRecordOffset = recordOffset;
			myRecordReadSize = recordReadSize;
		}

		private int myRecordNumber;
		private int myRecordOffset;
		private int myRecordReadSize;
		private static readonly int DATA_SIZE = 2 * Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD;

		public virtual int RecordNumber
		{
			get
			{
				return myRecordNumber;
			}
			set
			{
				myRecordNumber = value;
			}
		}


		public virtual int RecordOffset
		{
			get
			{
				return myRecordOffset;
			}
			set
			{
				myRecordOffset = value;
			}
		}


		public virtual int RecordReadSize
		{
			get
			{
				return myRecordReadSize;
			}
			set
			{
				myRecordReadSize = value;
			}
		}


		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian(myRecordNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myRecordOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToBigEndian(myRecordReadSize, res, offset, Limits.SIZEOF_BYTE);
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
					myRecordNumber = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myRecordOffset = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
					myRecordReadSize = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}
			return res;
		}
	} // end class RecordReadCmd

}