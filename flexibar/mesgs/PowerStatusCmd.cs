// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022          
    /// <summary>
    /// PowerStatus message to plugin.
    /// </summary>
    public class PowerStatusCmd : SmallCmd<ColdResetReply>
	{
		public PowerStatusCmd() : base(MesgTypes.POWER_STATUS)
		{
		}

		public PowerStatusCmd(int mainsHasFailed, int batteryIsLow) : base(MesgTypes.POWER_STATUS)
		{
			myMainsHasFailed = mainsHasFailed;
			myBatteryIsLow = batteryIsLow;
		}

		private int myMainsHasFailed;
		private int myBatteryIsLow;
		private const int DATA_SIZE = 2;

		public virtual int MainsHasFailed
		{
			get
			{
				return myMainsHasFailed;
			}
			set
			{
				myMainsHasFailed = value;
			}
		}


		public virtual int BatteryIsLow
		{
			get
			{
				return myBatteryIsLow;
			}
			set
			{
				myBatteryIsLow = value;
			}
		}


		public override sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) myMainsHasFailed, (sbyte) myBatteryIsLow});
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myMainsHasFailed = Utils.byteToInt(buffer[myDataOffset++]);
					myBatteryIsLow = Utils.byteToInt(buffer[myDataOffset++]);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}
	} // end class HostCommStatusCmd


}