// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 - 
    /// <summary>
    /// Reply containing the config location info.
    /// </summary>
    public class GetConfigInfoReply : SmallReply
	{
		public GetConfigInfoReply() : base(MesgTypes.GET_CONFIG_INFO)
		{
		}

		public GetConfigInfoReply(ConfigInfo info) : this()
		{
			myData = info;
		}

		public override sbyte[] encode()
		{
			sbyte[] res = (myData != null ? ((MesgCodec)myData).encode() : null);
			return base.encode(res);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myData = new ConfigInfo();
					res = ((ConfigInfo)myData).decode(buffer, myDataOffset);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && (myData == null ? true : ((ConfigInfo)myData).isSame((ConfigInfo)((GetConfigInfoReply)other).getData()));
		}
	} // end class GetConfigInfoReply


}