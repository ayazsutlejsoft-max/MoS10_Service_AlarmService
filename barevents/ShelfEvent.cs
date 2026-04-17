// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;	
	using Utils = FlexiBarStub4.flexibar.mesgs.Utils;
    /// RD - 31/07/2022 -           
    /// <summary>            
    /// </summary>
    public class ShelfEvent : InternalEvent
	{
		/// <summary>
		/// Subtypes
		/// </summary>
		public enum SubType
		{
			/// <summary>
			/// Subcode is invalid
			/// </summary>
			 INVALID,
			 /// <summary>
			 /// Sensor is unoccupied when refilling ends
			 /// </summary>
			 EMPTY,
			 /// <summary>
			 /// Empty sensor now occupied
			 /// </summary>
			 EMPTY_OCCUPIED,
			 /// <summary>
			 /// Empty sensor now unoccupied (again)
			 /// </summary>
			 EMPTY_UNOCCUPIED,
			 /// <summary>
			 /// Inactive sensor is occupied
			 /// </summary>
			 INACTIVE_OCCUPIED,
			 /// <summary>
			 /// Inactive sensor is unoccupied
			 /// </summary>
			 INACTIVE_UNOCCUPIED,
			 /// <summary>
			 /// Product removed then put back quickly
			 /// </summary>
			REPLACED,
			/// <summary>
			/// Product removed longer than vend time
			/// </summary>
			SOLD,
			/// <summary>
			/// Sold product location occupied
			/// </summary>
			SOLD_OCCUPIED,
			/// <summary>
			/// Sold product location unoccupied
			/// </summary>
			SOLD_UNOCCUPIED,
			/// <summary>
			/// On power on, as if refill ended then.
			/// </summary>
			IMPLICIT_REFILL,
			/// <summary>
			/// On power on, needing refill before vending can begin.
			/// </summary>
			AWAITING_REFILL
		}

		public ShelfEvent() : base(BarEvent.SHELF_EVENT)
		{
		}

		public ShelfEvent(ShelfEventData eventData) : base(BarEvent.SHELF_EVENT)
		{
            setSubCode(eventData.getSubCode());
            mySensorN = eventData.getSensorN();
        }

		public ShelfEvent(int size, int id, int time, int gipN, int gipAddress, int subCode, int sensorN) : this()
		{
			myEventSize = size;
			myEventId = id;
			myEventTime = time;
			myGipN = gipN;
			myGipAddress = gipAddress;
			mySubCode = subCode;
			mySensorN = sensorN;
		}
		
		public ShelfEvent(int pEventId, int pEventType, int pEventSize, int pDataOffset, int pEventTime, int pGipNumber, int pGipAddress, int pSubCode, int pSensorN)
		{

			myEventId = pEventId;
			myEventType = pEventType;
			myEventSize = pEventSize; // Filled in by Datastore plugin; 1 byte.
			myDataOffset = pDataOffset;
			myEventTime = pEventTime;
			myGipN = pGipNumber;
			myGipAddress = pGipAddress;
			mySubCode = pSubCode;
			mySensorN = pSensorN;
		}

		private int mySubCode;
		/// <summary>
		/// Event subtype
		/// </summary>
		private SubType mySubType;
		private int mySensorN;

		/* old events 
		public static final int REPLACEMENT_EVENT 	= 1;
		public static final int OCCLUSION_EVENT 	= 2;
		public static final int UNOCCLUSION_EVENT 	= 3;
		public static final int SALE_EVENT 		= 4;
		public static final int SANDWICH_EVENT		= 5;
		public static final int EMPTY_EVENT		= 6;
	
		private static final String[] SUB_CODE_NAMES = new String[]
		{
			"REPLACEMENT_EVENT",
			"OCCLUSION_EVENT",
			"UNOCCLUSION_EVENT",
			"SALE_EVENT",
			"SANDWICH_EVENT",
			"EMPTY_EVENT",
		};	
		*/

		public override string ToString()
		{
			SubType[] types = (SubType[])Enum.GetValues(typeof(SubType));
			return base.ToString() + ((0 < mySubCode && mySubCode <= types.Length) ? (" [" + Enum.GetName(typeof(SubType), mySubType) + "(" + mySubCode + ")" + " SensorN=" + mySensorN + "]") : (" [Unknown subCode=" + mySubCode + "]"));
		}

        public int getSubCode()
        {
            return mySubCode;
        }

        public void setSubCode(int subCode)
        {
			mySubCode = subCode;
            SubType[] types = (SubType[])Enum.GetValues(typeof(SubType));
			if (subCode > 0 && subCode < types.Length)
            {
                mySubType = types[subCode];
			}
            else
            {
                mySubType = SubType.INVALID;
            }
        }

		public virtual SubType getSubType()
		{
			return mySubType;
		}


        public int getSensorN()
        {
            return mySensorN;
        }

        public void setSensorN(int sensorN)
        {
            mySensorN = sensorN;
        }

        public string getSubCodeName()
        {
			return Enum.GetName(typeof(SubType), mySubType);
        }

        public string getParams()
        {
            return "Sensor " + mySensorN;
        }

        public override sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) mySubCode, (sbyte) mySensorN});
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.SHELF_EVENT)
				{
					if (myDataOffset + 2 <= buffer.Length)
					{
                        setSubCode(Utils.byteToInt(buffer[myDataOffset++]));
                        mySensorN = Utils.byteToInt(buffer[myDataOffset++]);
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
			return base.isSame(other) && mySubCode == ((ShelfEvent)other).getSubCode() && mySensorN == ((ShelfEvent)other).getSensorN();
        }
	} // end class ShelfEvent


}