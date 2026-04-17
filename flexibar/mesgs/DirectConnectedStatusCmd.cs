// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class DirectConnectedStatusCmd : SmallCmd<SmallReply>
	{
		public DirectConnectedStatusCmd() : base(MesgTypes.DIRECT_CONNECTED_STATUS)
		{
		}

		public DirectConnectedStatusCmd(int isConnected) : base(MesgTypes.DIRECT_CONNECTED_STATUS)
		{
			myIsConnected = isConnected;
		}

		private int myIsConnected;
		private const int DATA_SIZE = 1;

		public virtual int IsConnected
		{
			get
			{
				return myIsConnected;
			}
			set
			{
				myIsConnected = value;
			}
		}


		public sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) myIsConnected});
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myIsConnected = Utils.byteToInt(buffer[myDataOffset++]);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class DirectConnectedStatusCmd


}