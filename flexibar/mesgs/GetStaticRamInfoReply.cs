
namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   
	/// <summary>	
	/// </summary>
    public class GetStaticRamInfoReply : SmallReply
	{
		public GetStaticRamInfoReply() : base(MesgTypes.GET_STATIC_RAM_INFO)
		{
		}

		public GetStaticRamInfoReply(StaticRamInfo info) : this()
		{
			myData = info;
		}

		public override sbyte[] encode()
		{
			sbyte[] res = (myData != null ? ((MesgCodec)myData).encode() : null);
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myData = new StaticRamInfo();
					res = ((StaticRamInfo)myData).decode(buffer, myDataOffset);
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
			return base.isSame(other) && ((StaticRamInfo)myData).isSame((StaticRamInfo)((GetStaticRamInfoReply)other).getData());
		}
	} // end class GetStaticRamInfoReply


}