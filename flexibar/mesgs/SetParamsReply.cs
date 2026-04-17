// ============================================

// ============================================

using FlexiBarStub4.flexibar.pluginparams;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    /// SetParams reply from plugin.
	/// SetParamsReply
    /// </summary>

    public class SetParamsReply : SmallReply
	{
		public SetParamsReply() : base(MesgTypes.SET_PARAMS)
		{
		}

		public SetParamsReply(Params @params) : base(MesgTypes.SET_PARAMS)
		{
			myData = @params;
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myData = Params.decodeMesg(buffer, myDataOffset);
					res = myResult;
				}
				else
				{
				//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class SetParamsReply

}