// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary> 
    /// </summary>
    public class RecordFindReply : SmallReply
	{
		public RecordFindReply() : base(MesgTypes.RECORD_FIND)
		{
		}

		public RecordFindReply(int recordNumber, int recordSize) : base(MesgTypes.RECORD_FIND)
		{
			RecordNumber = recordNumber;
			RecordSize = recordSize;
		}

		public static readonly int DATA_SIZE = Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD;
		private int myRecordNumber;
		private int myRecordSize;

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


		public virtual int RecordSize
		{
			get
			{
				return myRecordSize;
			}
			set
			{
				myRecordSize = value;
			}
		}


		public override sbyte[] encode()
		{
			if (MesgResults.isOK(myResult))
			{
				sbyte[] res = new sbyte[DATA_SIZE];
				int offset = 0;
				Utils.intToBigEndian(myRecordNumber,res,offset,Limits.SIZEOF_BYTE);
				offset += Limits.SIZEOF_BYTE;
				Utils.intToBigEndian(myRecordSize,res,offset,Limits.SIZEOF_WORD);
				return base.encode(res);
			}
			else
			{
				return base.encode(null);
			}
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE == buffer.Length)
				{
					myRecordNumber = Utils.bigEndianToInt(buffer,myDataOffset,Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myRecordSize = Utils.bigEndianToInt(buffer,myDataOffset,Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}

			return res;
		}
	} // end class RecordFindReply

}