// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary>    
    /// RecordCreateReply
    /// </summary>
    public class RecordCreateReply : SmallReply
	{
		public RecordCreateReply() : base(MesgTypes.RECORD_CREATE)
		{
		}

		public RecordCreateReply(int recordNumber) : base(MesgTypes.RECORD_CREATE)
		{
			RecordNumber = recordNumber;
		}

		public const int DATA_SIZE = Limits.SIZEOF_BYTE;
		private int myRecordNumber;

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


		public override sbyte[] encode()
		{
			if (MesgResults.isOK(myResult))
			{
				sbyte[] res = new sbyte[DATA_SIZE];
				Utils.intToBigEndian(myRecordNumber, res, 0, Limits.SIZEOF_BYTE);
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
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}

			return res;
		}
	} // end class RecordCreateReply


}