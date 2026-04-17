
namespace FlexiBarStub4.flexibar.mesgs
{

    /// RD - 07/08/2022   
    /// <summary>	
    /// </summary>


    public class HostCommStats : MesgCodec
	{
		public HostCommStats() : base()
		{
		}

		public HostCommStats(int hostRxTimeoutCount, int hHostRxIncompleteCount, int hostRxParityCount, int hostRxOverrunCount, int hostRxFramingCount, int hostRxOverflowCount)
		{
			myHostRxTimeoutCount = hostRxTimeoutCount;
			myHostRxIncompleteCount = hHostRxIncompleteCount;
			myHostRxParityCount = hostRxParityCount;
			myHostRxOverrunCount = hostRxOverrunCount;
			myHostRxFramingCount = hostRxFramingCount;
			myHostRxOverflowCount = hostRxOverflowCount;
		}

		private const int DATA_SIZE = 7;
		private int myHostRxTimeoutCount;
		private int myHostRxIncompleteCount;
		private int myHostRxParityCount;
		private int myHostRxOverrunCount;
		private int myHostRxFramingCount;
		private int myHostRxOverflowCount;

		public virtual void clearStats()
		{
			myHostRxTimeoutCount = 0;
			myHostRxIncompleteCount = 0;
			myHostRxParityCount = 0;
			myHostRxOverrunCount = 0;
			myHostRxFramingCount = 0;
			myHostRxOverflowCount = 0;
		}

		public virtual HostCommStats Stats
		{
			set
			{
				HostRxTimeoutCount = value.HostRxTimeoutCount;
				HostRxIncompleteCount = value.HostRxIncompleteCount;
				HostRxParityCount = value.HostRxParityCount;
				HostRxOverrunCount = value.HostRxOverrunCount;
				HostRxFramingCount = value.myHostRxFramingCount;
				HostRxOverflowCount = value.HostRxOverflowCount;
			}
		}

		private int HostRxTimeoutCount
		{
			set
			{
				myHostRxTimeoutCount = value;
			}
			get
			{
				return myHostRxTimeoutCount;
			}
		}

		private int HostRxIncompleteCount
		{
			set
			{
				myHostRxIncompleteCount = value;
			}
			get
			{
				return myHostRxIncompleteCount;
			}
		}

		private int HostRxParityCount
		{
			set
			{
				myHostRxParityCount = value;
			}
			get
			{
				return myHostRxParityCount;
			}
		}

		private int HostRxOverrunCount
		{
			set
			{
				myHostRxOverrunCount = value;
			}
			get
			{
				return myHostRxOverrunCount;
			}
		}

		private int HostRxFramingCount
		{
			set
			{
				myHostRxFramingCount = value;
			}
			get
			{
				return myHostRxFramingCount;
			}
		}

		private int HostRxOverflowCount
		{
			set
			{
				myHostRxOverflowCount = value;
			}
			get
			{
				return myHostRxOverflowCount;
			}
		}

		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			res[0] = (sbyte) myHostRxTimeoutCount;
			res[1] = (sbyte) myHostRxIncompleteCount;
			res[2] = (sbyte) myHostRxParityCount;
			res[3] = (sbyte) myHostRxOverrunCount;
			Utils.intToBigEndian(myHostRxFramingCount, res, 4, Limits.SIZEOF_WORD);
			res[6] = (sbyte) myHostRxOverflowCount;
			return res;
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			return encode();
		}


		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = MesgResults.OK;
			if (offset < buffer.Length && buffer.Length - offset == DATA_SIZE)
			{
				myHostRxTimeoutCount = Utils.byteToInt(buffer[offset++]);
				myHostRxIncompleteCount = Utils.byteToInt(buffer[offset++]);
				myHostRxParityCount = Utils.byteToInt(buffer[offset++]);
				myHostRxOverrunCount = Utils.byteToInt(buffer[offset++]);
				myHostRxFramingCount = Utils.bigEndianToInt(buffer, offset, Limits.SIZEOF_WORD);
				offset += Limits.SIZEOF_WORD;
				myHostRxOverflowCount = Utils.byteToInt(buffer[offset++]);
			}
			else
			{
				//throw new InvalidMesgSizeException();
			}
			return res;
		}

	} // end class HostCommStats


}