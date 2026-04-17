// ============================================

// ============================================

using FlexiBarStub4.flexibar.pluginparams;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //SetParams message to plugin.
    ///SetParamsCmd
    /// </summary>
  
    public class SetParamsCmd : SmallCmd<SetParamsReply>
	{
		public SetParamsCmd() : base(MesgTypes.SET_PARAMS)
		{
		}

		public SetParamsCmd(SettableParams @params) : base(MesgTypes.SET_PARAMS)
		{
			myData = @params;
		}

		public override sbyte[] encode()
		{
			return base.encode(((SettableParams)myData).encode());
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
	}


}