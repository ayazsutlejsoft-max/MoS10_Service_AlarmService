using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary>    
    /// RecordReadReply
    /// </summary>
    public class RecordReadReply : SmallReply
	{
		public RecordReadReply() : base(MesgTypes.RECORD_READ)
		{
		}

		public RecordReadReply(sbyte[] recordData) : base(MesgTypes.RECORD_READ)
		{
			RecordData = recordData;
		}

		private sbyte[] myRecordData;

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


		public override sbyte[] encode()
		{
			if (MesgResults.isOK(myResult))
			{
				return base.encode(myRecordData);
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
				if (myDataOffset < buffer.Length)
				{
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
	} // end class RecordReadReply


}