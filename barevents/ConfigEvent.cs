// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    using FlexiBarStub4.flexibar.mesgs;
    //using InvalidEventTypeException = com.minibar.flexibar.mesgs.InvalidEventTypeException;
    //using Limits = FlexiBarStub4.flexibar.mesgs.Limits;
    using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	//using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
	//using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;
    /// RD - 26/07/2022 -   
    /// <summary>	
    /// </summary>
    public class ConfigEvent : InternalEvent
	{
		public ConfigEvent() : base(BarEvent.CONFIG_EVENT)
		{
		}

		public ConfigEvent(ConfigEventData configEventData) : base(BarEvent.CONFIG_EVENT)
		{
			myConfigType = configEventData.getConfigType();
		}

		private int myConfigType;
		private new static readonly int DATA_SIZE = 1 * Limits.SIZEOF_BYTE;

		// Values of myConfigType
		public const int SAVE_CONFIG = 0;
		public const int SAVE_SETTABLE_PARAMS = 1;

		public static readonly string[] typeString = new string[] {"SAVE_CONFIG", "SAVE_SETTABLE_PARAMS"};

		public static string getTypeString(int type)
		{
			return (SAVE_CONFIG <= type && type <= SAVE_SETTABLE_PARAMS) ? typeString[type] : ("???(" + type + ")");
		}

        public int getConfigType()
        {
            return myConfigType;
        }

        public void setConfigType(int configType)
        {
            myConfigType = configType;
        }

        public String getParams()
        {
            return "ConfigEvent: params ??";
        }

        public override string ToString()
		{
			return base.ToString() + " configType=" + getTypeString(myConfigType);
		}

		public override sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) myConfigType});
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.CONFIG_EVENT)
				{
					if (myDataOffset + DATA_SIZE <= buffer.Length)
					{
						myConfigType = Utils.byteToInt(buffer[myDataOffset++]);
						if (myConfigType != SAVE_CONFIG && myConfigType != SAVE_SETTABLE_PARAMS)
						{
							//throw new UndecodableFlexibarMesgException("Invalid value of configType: " + myConfigType);
						}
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
			return base.isSame(other) && myConfigType == ((ConfigEvent)other).getConfigType();
		}
	} // end class ConfigEvent

}