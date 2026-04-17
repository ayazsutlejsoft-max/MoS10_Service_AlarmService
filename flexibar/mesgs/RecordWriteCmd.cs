using FlexiBarStub4.utility;
using System;


namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    

    /// </summary>

    public class RecordWriteCmd : SmallCmd<SmallReply>
	{
		public RecordWriteCmd() : base(MesgTypes.RECORD_WRITE)
		{
		}

		public RecordWriteCmd(int recordNumber, int recordOffset, sbyte[] recordData) : this()
		{
			myRecordNumber = recordNumber;
			myRecordOffset = recordOffset;
			myRecordData = recordData;
		}

		private int myRecordNumber;
		private int myRecordOffset;
		private sbyte[] myRecordData;
		private static readonly int DATA_SIZE = Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD;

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


		public virtual sbyte[] RecordData
		{
			get
			{
				return myRecordData;
			}
			set
			{
				myRecordData = value;
			}
		}


		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE + myRecordData.Length];
			int offset = 0;
			Utils.intToBigEndian(myRecordNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myRecordOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Array.Copy(myRecordData,0,res,offset,myRecordData.Length);
			return base.encode(res);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE < buffer.Length)
				{
					myRecordNumber = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myRecordOffset = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
					myRecordData = new sbyte[buffer.Length - myDataOffset];
					Array.Copy(buffer,myDataOffset,myRecordData,0,myRecordData.Length);
					myDataOffset += myRecordData.Length;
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
			return base.ToString() + " myRecordNumber=" + myRecordNumber + " myRecordOffset=" + myRecordOffset + " myRecordData=" + Formats.byteArrayToString(myRecordData, 0, myRecordData.Length);
		}
	} // end class RecordWriteCmd

}