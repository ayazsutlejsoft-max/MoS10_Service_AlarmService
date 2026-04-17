using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022           
    /// <summary>    
    /// RecordCreateCmd
    /// </summary>
    public class RecordCreateCmd : SmallCmd<SmallReply>
	{
		public RecordCreateCmd() : base(MesgTypes.RECORD_CREATE)
		{
		}

		public RecordCreateCmd(string name, int size) : base(MesgTypes.RECORD_CREATE)
		{
			RecordName = name;
			RecordSize = size;
		}

		private string myRecordName;
		private int myRecordSize;
		private static readonly int DATA_SIZE = Limits.RECORD_NAME_SIZE + Limits.SIZEOF_WORD;

		public virtual string RecordName
		{
			get
			{
				return myRecordName;
			}
			set
			{
				myRecordName = fixRecordName(value);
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


		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			sbyte[] rn = myRecordName.GetBytes();
			int offset = 0;
			Array.Copy(rn, 0, res, offset, rn.Length);
			offset += rn.Length;
			Utils.intToBigEndian(myRecordSize, res, offset, Limits.SIZEOF_WORD);
			return base.encode(res);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE == buffer.Length)
				{
					myRecordName = StringHelper.NewString(buffer, myDataOffset, Limits.RECORD_NAME_SIZE);
					myDataOffset += Limits.RECORD_NAME_SIZE;
					myRecordSize = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}
			return res;
		}

		public static string fixRecordName(string name)
		{
			return name.Substring(0, Limits.RECORD_NAME_SIZE);
			//return Strings.left(name, Limits.RECORD_NAME_SIZE,' ');
		}

		public override string ToString()
		{
			return base.ToString() + " myRecordName=\"" + myRecordName + "\"" + " myRecordSize=" + myRecordSize;
		}
	} // end class RecordCreateCmd

}