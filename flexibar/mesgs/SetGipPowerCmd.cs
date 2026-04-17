// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class SetGipPowerCmd : SmallCmd<SmallReply>
	{
		public SetGipPowerCmd() : base(MesgTypes.SET_GIP_POWER)
		{
		}

		public SetGipPowerCmd(int turnOn) : this()
		{
			myTurnOn = turnOn;
		}

		private int myTurnOn;
		private const int DATA_SIZE = Limits.SIZEOF_BYTE;

		public virtual int TurnOn
		{
			get
			{
				return myTurnOn;
			}
			set
			{
				myTurnOn = value;
			}
		}


		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			res[0] = (sbyte) myTurnOn;
			return base.encode(res);
		}
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myTurnOn = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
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
			return base.ToString() + " turnOn=" + myTurnOn;
		}
	} // end class SetGipPowerCmd

}