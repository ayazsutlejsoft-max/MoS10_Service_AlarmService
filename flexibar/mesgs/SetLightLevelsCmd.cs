// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class SetLightLevelsCmd : SmallCmd<SmallReply>
	{
		public SetLightLevelsCmd() : base(MesgTypes.SET_LIGHT_LEVELS)
		{
		}

		public SetLightLevelsCmd(int interiorChange, int interiorLevel, int exteriorChange, int exteriorLevel) : this()
		{
			myInteriorChange = interiorChange;
			myInteriorLevel = interiorLevel;
			myExteriorChange = exteriorChange;
			myExteriorLevel = exteriorLevel;
		}

		private int myInteriorChange;
		private int myInteriorLevel;
		private int myExteriorChange;
		private int myExteriorLevel;
		private static readonly int DATA_SIZE = 4 * Limits.SIZEOF_BYTE;

		public virtual int ExteriorChange
		{
			get
			{
				return myExteriorChange;
			}
			set
			{
				myExteriorChange = value;
			}
		}


		public virtual int ExteriorLevel
		{
			get
			{
				return myExteriorLevel;
			}
			set
			{
				myExteriorLevel = value;
			}
		}


		public virtual int InteriorChange
		{
			get
			{
				return myInteriorChange;
			}
			set
			{
				myInteriorChange = value;
			}
		}


		public virtual int InteriorLevel
		{
			get
			{
				return myInteriorLevel;
			}
			set
			{
				myInteriorLevel = value;
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			res[offset++] = (sbyte) myInteriorChange;
			res[offset++] = (sbyte) myInteriorLevel;
			res[offset++] = (sbyte) myExteriorChange;
			res[offset++] = (sbyte) myExteriorLevel;
			return base.encode(res);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myInteriorChange = (int) buffer[myDataOffset++];
					myInteriorLevel = (int) buffer[myDataOffset++];
					myExteriorChange = (int) buffer[myDataOffset++];
					myExteriorLevel = (int) buffer[myDataOffset++];
					myDataOffset += DATA_SIZE;
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}

	} // end class SetLightLevelsCmd

}