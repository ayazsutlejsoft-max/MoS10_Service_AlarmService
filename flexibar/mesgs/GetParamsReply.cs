// ============================================

// ============================================

using FlexiBarStub4.flexibar.pluginparams;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 
    /// <summary>
    /// GetParams reply from plugin.
    /// </summary>
    public class GetParamsReply : SmallReply
	{
		public GetParamsReply() : base(MesgTypes.GET_PARAMS)
		{
		}

		public GetParamsReply(Params @params) : this()
		{
			myData = @params;
		}

		public GetParamsReply(int size, int result, Params @params) : this(@params)
		{
			myResult = result;
			mySize = size;
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myData = Params.decodeMesg(buffer, myDataOffset);
					res = MesgResults.OK;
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
			return base.isSame(other) && ((Params)myData).isSame((Params)other.getData());
		}
	}


}