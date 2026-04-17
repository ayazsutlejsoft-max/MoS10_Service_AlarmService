// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //RefillLedCmd
    /// </summary> 
    public class RefillLedCmd : SmallCmd<SmallReply>
	{
		public RefillLedCmd() : base(MesgTypes.REFILL_LED)
		{
		}

		public RefillLedCmd(int refillLedOn) : base(MesgTypes.REFILL_LED)
		{
			myRefillLedOn = refillLedOn;
		}

		private int myRefillLedOn;

		public virtual int RefillLedOn
		{
			get
			{
				return myRefillLedOn;
			}
		}

		public virtual sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte)myRefillLedOn});
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + 1 <= buffer.Length)
				{
					myRefillLedOn = Utils.byteToInt(buffer[myDataOffset++]);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class RefillLedCmd

}