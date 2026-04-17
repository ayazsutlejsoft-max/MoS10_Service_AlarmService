// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022          
    /// <summary>
    /// This command tells the host the barID corresponding to an IP address;
    /// the IP address is implicit - it is obtained as a side-effect of the UDP
    /// packet that is received. The barID is part of the IPCommCmd that wraps this.
    /// </summary>
    public class RegisterBarCmd : SmallCmd<RegisterBarReply>
	{
		public RegisterBarCmd() : base(MesgTypes.REGISTER_BAR)
		{
		}

		private bool myDirectConnected;
		private bool myMisconfigured;

		public virtual bool DirectConnected
		{
			get
			{
				return myDirectConnected;
			}
			set
			{
				myDirectConnected = value;
			}
		}


		public virtual bool Misconfigured
		{
			get
			{
				return myMisconfigured;
			}
			set
			{
				myMisconfigured = value;
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = base.encode();
			res[1] |= (sbyte)(myDirectConnected ? MesgResults.DIRECT_CONNECTED_MASK : 0);
			res[1] |= (sbyte)(myMisconfigured ? MesgResults.MISCONFIGURED_MASK : 0);
			return res;
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				myDirectConnected = (buffer[offset + 1] & MesgResults.DIRECT_CONNECTED_MASK) != 0;
				myMisconfigured = (buffer[offset + 1] & MesgResults.MISCONFIGURED_MASK) != 0;
			}
			return res;
		}

		/// <seealso cref= com.minibar.flexibar.mesgs.SmallCmd#toString() </seealso>
		public override string ToString()
		{
			return base.ToString() + " directConnected=" + myDirectConnected + ", misconfigured=" + myMisconfigured;
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && myDirectConnected == ((RegisterBarCmd)other).DirectConnected && myMisconfigured == ((RegisterBarCmd)other).Misconfigured;
		}
	} // end class RegisterBarCmd

}