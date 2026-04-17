// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 
    /// <summary>  
    /// </summary>
    public class GetPhysicalConfigCmd : SmallCmd<SmallReply>
	{
		public GetPhysicalConfigCmd() : base(MesgTypes.GET_PHYSICAL_CONFIG)
		{
		}

		public GetPhysicalConfigCmd(int firstPluginN) : base(MesgTypes.GET_PHYSICAL_CONFIG)
		{
			myFirstPluginN = firstPluginN;
		}

		private int myFirstPluginN;
		private const int DATA_SIZE = 1;

		public virtual int FirstPluginN
		{
			get
			{
				return myFirstPluginN;
			}
			set
			{
				myFirstPluginN = value;
			}
		}


		public virtual sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) myFirstPluginN});
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myFirstPluginN = Utils.byteToInt(buffer[myDataOffset++]);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}

		public override string ToString()
		{
			return base.ToString() + " firstPluginN=" + myFirstPluginN;
		}
	} // end class GetPhysicalConfigCmd

}