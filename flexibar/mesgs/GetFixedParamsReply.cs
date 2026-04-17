// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
	using FixedParams = FlexiBarStub4.flexibar.pluginparams.FixedParams;
    /// RD - 07/08/2022 - 
    /// <summary>
    /// This reply contains the FixedParams from a plugin.   
    /// </summary>
    public class GetFixedParamsReply : SmallReply
	{
		public GetFixedParamsReply() : base(MesgTypes.GET_FIXED_PARAMS)
		{
		}

		public GetFixedParamsReply(FixedParams fixedParams) : base(MesgTypes.GET_FIXED_PARAMS)
		{
			myData = fixedParams;
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myData = FixedParams.decodeMesg(buffer, myDataOffset);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class GetFixedParamsReply


}