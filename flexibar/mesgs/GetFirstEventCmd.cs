// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 - 
    /// <summary>
    /// Get first event message to datastore plugin.        
    /// </summary>
    public class GetFirstEventCmd : SmallCmd<SmallReply>
	{
		public GetFirstEventCmd() : base(MesgTypes.GET_FIRST_EVENT)
		{
		}

		public GetFirstEventCmd(int firstEventId) : base(MesgTypes.GET_FIRST_EVENT)
		{
			myFirstEventId = firstEventId;
		}

		private int myFirstEventId;
		private const int DATA_SIZE = 3;

		public virtual int FirstEventId
		{
			get
			{
				return myFirstEventId;
			}
			set
			{
				myFirstEventId = value;
			}
		}


		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			Utils.intToLittleEndian(myFirstEventId, res, 0, DATA_SIZE);
			return base.encode(res);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myFirstEventId = Utils.littleEndianToInt(buffer, myDataOffset, DATA_SIZE);
					myDataOffset += DATA_SIZE;
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class GetFirstEventCmd


}