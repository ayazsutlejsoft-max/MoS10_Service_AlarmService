// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	//using InvalidEventTypeException = FlexiBarStub4.flexibar.mesgs.InvalidEventTypeException;
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	//using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
	//using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;
	using ConfigSts = FlexiBarStub4.flexibar.pluginstatus.ConfigStatus;
    /// RD - 31/07/2022 -           
    /// <summary>
    /// </summary>
    public class MisconfiguredEvent : InternalEvent
	{
		/// <summary>
		/// Logger instance
		/// </summary>
		//private static readonly org.apache.log4j.Logger ourLogger = org.apache.log4j.Logger.getLogger(typeof(MisconfiguredEvent));

		public MisconfiguredEvent() : base(BarEvent.MISCONFIGURED_EVENT)
		{
		}

		public MisconfiguredEvent(MisconfiguredEventData eventData) : base(BarEvent.MISCONFIGURED_EVENT)
		{
            myConfigStatus = eventData.getConfigStatus();
            myIsMisconfigured = eventData.getIsMisconfigured();
        }

		private int myConfigStatus;
		private int myIsMisconfigured;
		private new const int DATA_SIZE = 2;
		public const int NO_SAVED_CONFIG = 0;
		public const int DAMAGED_CONFIG = 1;
		public const int VALID_CONFIG = 2;
		private static readonly string[] STATUS_NAMES = new string[] {"NO_SAVED_CONFIG", "DAMAGED_CONFIG", "VALID_CONFIG"};

		/// <summary>
		/// Resolves a status code to a name </summary>
		/// <param name="code"> the code </param>
		/// <returns> the name </returns>
		public static string getStatusName(int code)
		{
			string name;
			if (code >= 0 && code < STATUS_NAMES.Length)
			{
				name = STATUS_NAMES[code];
			}
			else
			{
				name = "<unknown>";
				//ourLogger.error("Unknown status code " + code);
			}
			return name;
		}

        public int getConfigStatus()
        {
            return myConfigStatus;
        }

        public void setConfigStatus(int configStatus)
        {
            myConfigStatus = configStatus;
        }

        public int getIsMisconfigured()
        {
            return myIsMisconfigured;
        }

        public void setIsMisconfigured(int isMisconfigured)
        {
            myIsMisconfigured = isMisconfigured;
        }

        public override string ToString()
		{
			return base.ToString() + " configStatus=" + ConfigSts.configStatusName(myConfigStatus) + " misconfigured=" + (myIsMisconfigured != 0);
		}

		public override sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) myConfigStatus, (sbyte) myIsMisconfigured});
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.MISCONFIGURED_EVENT)
				{
					if (myDataOffset + DATA_SIZE <= buffer.Length)
					{
						myConfigStatus = Utils.byteToInt(buffer[myDataOffset++]);
						myIsMisconfigured = Utils.byteToInt(buffer[myDataOffset++]);
					}
					else
					{
						//throw new MesgTooSmallException();
					}
				}
				else
				{
					//throw new InvalidEventTypeException();
				}
			}

			return res;
		}

		public override bool isSame(BarEvent other)
		{
			return base.isSame(other) && myConfigStatus == ((MisconfiguredEvent)other).getConfigStatus() && myIsMisconfigured == ((MisconfiguredEvent)other).getIsMisconfigured();
        }
	} // end class MisconfiguredEvent

}