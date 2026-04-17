

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   
    /// <summary>	
    /// </summary>

    public class HostCommStatusCmd : SmallCmd<SmallReply>
	{
		public HostCommStatusCmd() : base(MesgTypes.HOST_COMM_STATUS)
		{
		}

		public HostCommStatusCmd(int commFailed) : base(MesgTypes.HOST_COMM_STATUS)
		{
			myCommFailed = commFailed;
		}

		private int myCommFailed;
		private const int DATA_SIZE = 1;

		public virtual int CommFailed
		{
			get
			{
				return myCommFailed;
			}
			set
			{
				myCommFailed = value;
			}
		}


		public virtual sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) myCommFailed});
		}


		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myCommFailed = Utils.byteToInt(buffer[myDataOffset++]);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class HostCommStatusCmd


}