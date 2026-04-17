// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{

    /// RD - 07/08/2022  
    /// <summary>
    /// The static ram info from the bar.
    /// <br>
    ///StaticRamInfo
    /// </summary>
    public class StaticRamInfo : MesgCodec
	{
		public StaticRamInfo()
		{
		}

		public StaticRamInfo(int nSections, int[] sectionType, int[] sectionPage, int[] sectionSize)
		{
			myNSections = nSections;
			mySectionType = sectionType;
			mySectionPage = sectionPage;
			mySectionSize = sectionSize;
		}

		private int myNSections;
		private int[] mySectionType;
		private int[] mySectionPage;
		private int[] mySectionSize; // In pages (256 bytes)

		public virtual int NSections
		{
			get
			{
				return myNSections;
			}
		}

		public virtual int[] SectionType
		{
			get
			{
				return mySectionType;
			}
		}

		public virtual int[] SectionPage
		{
			get
			{
				return mySectionPage;
			}
		}

		public virtual int[] SectionSize
		{
			get
			{
				return mySectionSize;
			}
		}

		public virtual int getSectionType(int sectionN)
		{
			int res = 0x00ff;
			if (0 <= sectionN && sectionN < myNSections)
			{
				res = mySectionType[sectionN];
			}
			return res;
		}

		public virtual int getSectionPage(int sectionN)
		{
			int res = 0x00ff;
			if (0 <= sectionN && sectionN < myNSections)
			{
				res = mySectionPage[sectionN];
			}
			return res;
		}

		public virtual int getSectionSize(int sectionN)
		{
			int res = 0x00ff;
			if (0 <= sectionN && sectionN < myNSections)
			{
				res = mySectionSize[sectionN];
			}
			return res;
		}

		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[1 + 3 * myNSections];
			res[0] = (sbyte) myNSections;
			int offset = 1;
			for (int i = 0; i < myNSections; i++)
			{
				res[offset++] = (sbyte) mySectionType[i];
				res[offset++] = (sbyte) mySectionPage[i];
				res[offset++] = (sbyte) mySectionSize[i];
			}
			return res;
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			return encode();
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = MesgResults.OK;
			if (offset < buffer.Length)
			{
				myNSections = Utils.byteToInt(buffer[offset++]);
				if (myNSections > 0 && offset + 3 * myNSections == buffer.Length)
				{
					mySectionType = new int[myNSections];
					mySectionPage = new int[myNSections];
					mySectionSize = new int[myNSections];
					for (int i = 0; i < myNSections; i++)
					{
						mySectionType[i] = Utils.byteToInt(buffer[offset++]);
						mySectionPage[i] = Utils.byteToInt(buffer[offset++]);
						mySectionSize[i] = Utils.byteToInt(buffer[offset++]);
					}
				}
				else
				{
					//throw new InvalidMesgSizeException();
				}
			}
			else
			{
				//throw new MesgTooSmallException();
			}
			return res;
		}

		public virtual bool isSame(StaticRamInfo other)
		{
			return myNSections == other.NSections && Array.Equals(mySectionType, other.SectionType) && Array.Equals(mySectionPage, other.SectionPage) && Array.Equals(mySectionSize, other.SectionSize);
		}
	} // end class StaticRamInfo


}