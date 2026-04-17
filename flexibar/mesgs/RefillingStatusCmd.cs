// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //
    /// </summary>
    public class RefillingStatusCmd : SmallCmd<SmallReply>
	{
		public RefillingStatusCmd() : base(MesgTypes.REFILLING_STATUS)
		{
		}
		public RefillingStatusCmd(int refilling) : base(MesgTypes.REFILLING_STATUS)
		{
			myRefilling = refilling;
		}

		private int myRefilling;

		public virtual int Refilling
		{
			get
			{
				return myRefilling;
			}
			set
			{
				myRefilling = value;
			}
		}


		public virtual sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) myRefilling});
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + 1 <= buffer.Length)
				{
					myRefilling = Utils.byteToInt(buffer[myDataOffset++]);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class RefillingStatusCmd


}