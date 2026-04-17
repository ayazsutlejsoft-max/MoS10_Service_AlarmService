// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 - 
    /// <summary>
    /// </summary>
    public class GetLogicalConfigCmd : SmallCmd<GetLogicalConfigReply>
	{
		public GetLogicalConfigCmd() : base(MesgTypes.GET_LOGICAL_CONFIG)
		{
		}

		public GetLogicalConfigCmd(int firstUnitN) : base(MesgTypes.GET_LOGICAL_CONFIG)
		{
			myFirstUnitN = firstUnitN;
		}

		private int myFirstUnitN;
		private const int DATA_SIZE = 1;

		public virtual int FirstUnitN
		{
			get
			{
				return myFirstUnitN;
			}
			set
			{
				myFirstUnitN = value;
			}
		}


		public virtual sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) myFirstUnitN});
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myFirstUnitN = Utils.byteToInt(buffer[myDataOffset++]);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class GetLogicalConfigCmd

}