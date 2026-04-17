// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// 
    /// RD - 07/08/2022 
    /// <summary>    
    /// </summary>
    public class GetModuleDateReply : SmallReply
	{
		public GetModuleDateReply() : base(MesgTypes.GET_MODULE_DATE)
		{
		}

		public GetModuleDateReply(string moduleDate) : base(MesgTypes.GET_MODULE_DATE)
		{
			myModuleDate = moduleDate;
		}

		private const int DATA_SIZE = 12;
		private string myModuleDate;

		public virtual string ModuleDate
		{
			get
			{
				return myModuleDate;
			}
		}

		public virtual string ModelName
		{
			set
			{
				myModuleDate = value;
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = null;
			if (myModuleDate.Length == DATA_SIZE)
			{
				res = myModuleDate.GetBytes();
			}
			else
			{
				res = "YYYYMMDDhhmm".GetBytes();
			}
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myModuleDate = StringHelper.NewString(buffer, myDataOffset, DATA_SIZE);
					myDataOffset += DATA_SIZE;
				}
				else
				{
				//	throw new MesgTooSmallException();
				}
			}
			return res;
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && myModuleDate.Equals(((GetModuleDateReply)other).myModuleDate);
		}
	} // end class GetModuleDateReply

}