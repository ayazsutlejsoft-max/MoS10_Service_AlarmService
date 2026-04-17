// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022           

    /// <summary>
    /// This command request that a bar sets its SettableParams.vendTime to the
    /// specified value. Sent as a broadcast, it sets all IRShelves' vendTime to the
    /// specified value.
    /// Expected by: IrShelf plugin.
    /// <br>
    /// </summary>
    public class SetVendTimeCmd : SmallCmd<SetVendTimeReply>
	{
		public SetVendTimeCmd() : base(MesgTypes.SET_VEND_TIME)
		{
		}

		public SetVendTimeCmd(int vendTime) : this()
		{
			myVendTime = vendTime;
		}

		private int myVendTime;
		private static readonly int DATA_SIZE = 1 * Limits.SIZEOF_BYTE;

		public virtual int VendTime
		{
			get
			{
				return myVendTime;
			}
			set
			{
				myVendTime = value;
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			res[offset++] = (sbyte) myVendTime;
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myVendTime = buffer[myDataOffset++];
					myDataOffset += DATA_SIZE;
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}

	} // end class SetVendTimeCmd


}