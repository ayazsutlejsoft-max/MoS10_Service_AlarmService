// ============================================

// ============================================

using FlexiBarStub4.flexibar.pluginparams;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022  
    /// <summary>	
    /// </summary>
    public class GetSettableParamsReply : SmallReply
	{
		public GetSettableParamsReply() : base(MesgTypes.GET_SETTABLE_PARAMS)
		{
		}

		public GetSettableParamsReply(SettableParams settableParams) : base(MesgTypes.GET_SETTABLE_PARAMS)
		{
			myData = settableParams;
		}

		public GetSettableParamsReply(int result, int size, SettableParams settableParams) : base(MesgTypes.GET_SETTABLE_PARAMS)
		{
			myResult = result;
			mySize = size;
			myData = settableParams;
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myData = SettableParams.decodeMesg(buffer, myDataOffset);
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
			return base.isSame(other) && ((SettableParams)myData).isSame((SettableParams)((GetSettableParamsReply)other).getData());
		}
	} // end class GetSettableParamsReply

}