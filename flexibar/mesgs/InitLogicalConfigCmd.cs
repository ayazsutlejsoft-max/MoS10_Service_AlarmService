
namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary>
    /// </summary>
    public class InitLogicalConfigCmd : SmallCmd<SmallReply>
	{
		public InitLogicalConfigCmd() : base(MesgTypes.INIT_LOGICAL_CONFIG)
		{
		}

		public InitLogicalConfigCmd(string modelName) : base(MesgTypes.INIT_LOGICAL_CONFIG)
		{
			myModelName = modelName;
		}

		private string myModelName;

		public virtual string ModelName
		{
			get
			{
				return myModelName;
			}
			set
			{
				myModelName = value;
			}
		}


		public virtual sbyte[] encode()
		{
			return base.encode(!string.ReferenceEquals(myModelName, null) ? myModelName.GetBytes() : new sbyte[0]);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myModelName = StringHelper.NewString(buffer, myDataOffset, mySize);
					myDataOffset += mySize;
				}
				else
				{
				//	throw new MesgTooSmallException();
				}
			}

			return res;
		}
	} // end class InitLogicalConfigCmd

}