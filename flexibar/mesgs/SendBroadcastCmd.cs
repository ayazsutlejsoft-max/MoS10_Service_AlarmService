// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>        //
    /// </summary>
    public class SendBroadcastCmd : HostToBarCmd<SendBroadcastReply>
	{
		public SendBroadcastCmd() : base(MesgTypes.SEND_BROADCAST)
		{
		}

		public SendBroadcastCmd(SmallCmd<SmallReply> broadcastMesg) : base(MesgTypes.SEND_BROADCAST)
		{
			myData = broadcastMesg;
		}

		public SendBroadcastCmd(int barAddress, SmallCmd<SmallReply> broadcastMesg) : base(MesgTypes.SEND_BROADCAST, barAddress)
		{
			myData = broadcastMesg;
		}

		public override sbyte[] encode()
		{
			sbyte[] data = new sbyte[0];
			if (myData != null)
			{
				data = ((SmallCmd<SmallReply>) myData).encode();
			}
			return base.encode(data);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myData = SmallCmd<SmallReply>.decodeMesg(buffer, myDataOffset);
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
			return base.ToString() + " - wrapped msg: " + myData;
		}

	} // end class SendBroadcastCmd


}