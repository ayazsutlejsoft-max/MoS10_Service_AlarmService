

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary> 
    /// </summary>
    public class RecordFindCmd : SmallCmd<SmallReply>
	{
		public RecordFindCmd() : base(MesgTypes.RECORD_FIND)
		{
		}

		public RecordFindCmd(string name) : base(MesgTypes.RECORD_FIND)
		{
			RecordName = name;
		}

		private string myRecordName;
		private const int DATA_SIZE = Limits.RECORD_NAME_SIZE;

		public virtual string RecordName
		{
			get
			{
				return myRecordName;
			}
			set
			{
				myRecordName = RecordCreateCmd.fixRecordName(value);
			}
		}


		public virtual sbyte[] encode()
		{
			return base.encode(myRecordName.GetBytes());
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE == buffer.Length)
				{
					myRecordName = StringHelper.NewString(buffer, myDataOffset, DATA_SIZE);
					myDataOffset += DATA_SIZE;
				}
				else
				{
			//		throw new InvalidMesgSizeException();
				}
			}
			return res;
		}
	} // end class RecordFindCmd


}