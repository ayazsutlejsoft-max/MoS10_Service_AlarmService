using System;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class SetWiFiParamsCmd : SmallCmd<SmallReply>
	{
		public SetWiFiParamsCmd() : base(MesgTypes.SET_WIFI_PARAMS)
		{
		}

		private int myOffset;
		private int myMoreFollows;
		private static readonly int DATA_SIZE = 2 * Limits.SIZEOF_BYTE; // offset and moreFollows.
		private sbyte[] myParamData;

		public virtual int MoreFollows
		{
			get
			{
				return myMoreFollows;
			}
		}

		public virtual int Offset
		{
			get
			{
				return myOffset;
			}
		}

		public virtual sbyte[] ParamData
		{
			get
			{
				return myParamData;
			}
		}

		/// <summary>
		/// Set the param data from the given encodedData, starting from currentOffset. </summary>
		/// <returns> new value of currentOffset. </returns>
		public virtual int setParamData(sbyte[] encodedData, int currentOffset)
		{
			if (currentOffset >= encodedData.Length)
			{
				throw new Exception("SetWiFiParamsCmd.setParamData() - currentOffset is past the end of the data!");
			}
	//		int size = Math.min(16,	encodedData.length-currentOffset);
			int size = Math.Min(Limits.MAX_GIP_MESG_DATA_SIZE-6, encodedData.Length - currentOffset);
			myParamData = new sbyte[size];
			Array.Copy(encodedData, currentOffset, myParamData, 0, size);
			myOffset = currentOffset;
			currentOffset += size;
			myMoreFollows = currentOffset < encodedData.Length ? 1 : 0;
			return currentOffset;
		}

		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[2 + myParamData.Length];
			res[0] = (sbyte) myOffset;
			res[1] = (sbyte) myMoreFollows;
			Array.Copy(myParamData, 0, res, 2, myParamData.Length);
			return base.encode(res);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + 2 <= buffer.Length)
				{
					myOffset = (int) buffer[myDataOffset++];
					myMoreFollows = (int) buffer[myDataOffset++];
					if (myDataOffset < buffer.Length)
					{
						int size = buffer.Length - myDataOffset;
						myParamData = new sbyte[size];
						Array.Copy(buffer, myDataOffset, myParamData, 0, size);
						myDataOffset += size;
					}
					else
					{
						//throw new MesgTooSmallException();
					}
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}
	} // end class SetWiFiParamsCmd

}