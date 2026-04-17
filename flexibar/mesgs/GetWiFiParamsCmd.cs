// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   
    /// <summary>	
    /// </summary>
    public class GetWiFiParamsCmd : SmallCmd<SmallReply>
	{
		public GetWiFiParamsCmd() : base(MesgTypes.GET_WIFI_PARAMS)
		{
		}

		public GetWiFiParamsCmd(int offset) : this()
		{
			myOffset = offset;
		}

		private int myOffset;
		private static readonly int DATA_SIZE = 1 * Limits.SIZEOF_BYTE; // offset

		public virtual int Offset
		{
			get
			{
				return myOffset;
			}
		}

		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			res[0] = (sbyte) myOffset;
			return base.encode(res);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myOffset = (int) buffer[myDataOffset++];
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}

		public virtual bool isSame(Mesg other)
		{
			return base.isSame(other) && myOffset == ((GetWiFiParamsCmd)other).Offset;
		}
	} // end class GetWiFiParamsCmd

}