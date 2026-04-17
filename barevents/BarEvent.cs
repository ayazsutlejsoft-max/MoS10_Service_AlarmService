using FlexiBarStub4.utility;
using FlexiBarStub4.flexibar.mesgs;
using S5NTP.ResourcesBsnsOps;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    //using Logger = org.apache.log4j.Logger;

    using Formats = FlexiBarStub4.utility.Formats;
    using IntToStringMap = FlexiBarStub4.flexibar.bartools.util.IntToStringMap;
    //using Limits = FlexiBarStub4.flexibar.mesgs.Limits;
    using MesgCodec = FlexiBarStub4.flexibar.mesgs.MesgCodec;
    using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
    //using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
    //using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
    using Utils = FlexiBarStub4.flexibar.mesgs.Utils;

    /// RD - 26/07/2022 -       

    /// <summary>
    /// Superclass of events logged in the bar. Logged events have the following form (as an array of bytes) within the
    /// Datastore plugins's event log, and when retrieved by GET_FIRST_EVENT, GET_NEXT_EVENT or GET_EVENTS
    /// commands:
    /// <pre>
    /// <loggedEvent>			::= <eventSize><eventType><eventID><theRest>
    /// <eventSize>			::= 1 byte (= number of bytes in <eventID><theRest>).
    /// <eventID>				::= 3 byte unsigned integer (LSB..MSB, unique identifier, starts at 1).
    /// <eventType>			::= 1 byte (= unique code for each type of event, see below).
    /// <theRest>				::= <internalEvent> | <externalEventParams>
    /// <internalEvent>		::= <barTime><gipN><pluginAddress><internalEventParams>
    /// <barTime>				::= 4 byte unsigned integer (LSB..MSB, value of bar's 1Hz clock).
    /// <gipN>				::= 1 byte (= the gip where the originating plugin is).
    /// <pluginAddress>		::= 1 byte (= the address of the originating plugin is).
    /// 
    /// The Datastore plugin automatically fills in these fields:
    /// 	<eventSize>, <eventID>, <barTime>, <gipN>, <pluginAddress>.
    /// 
    /// The originator of the event to be logged provides:
    /// 	<eventType><internalEventParams> and <eventType><externalEventParams>.
    /// </pre>
    /// 
    /// Thus, logged events have only three common fields: size, type and id, which are always stored
    /// 'at the front' of the logged event.
    /// <br>
    /// The mechanism for causing an event to be logged by the Datastore plugin, is to send a command to it:
    /// <br>A PUT_BAR_EVENT command to log an internal event (with data = <eventType><internalEventParams>), or
    /// <br>a PUT_EXTERNAL_EVENT command to log an external event (with data = <eventType><externalEventParams>).
    /// <br><br>We separate the classes to do with events into two sorts:
    /// <br>1. BarEvent and its children, which represent <loggedEvent>, both stored (in the BarSim)
    /// and in transit (as the data part of the replies to the event retrieval commands mentioned above).
    /// <br>2. EventData and its children, which represent <internalEventParams> or <externalEventParams>.
    /// That is, the information that must be sent to the datastore plugin to request that the event should be logged.
    /// 
    /// </summary>
    /// 

    public abstract class BarEvent : MesgCodec
    {
        //private static readonly Logger ourLogger = Logger.getLogger(typeof(BarEvent));
        public BarEvent()
        {
        }

        public BarEvent(int eventType)
        {
            myEventType = eventType;
        }

        // All logged events have these three fields
        protected internal int myEventSize; // Filled in by Datastore plugin; 1 byte.
        protected internal int myEventId; // Filled in by Datastore plugin; 3 bytes (LSB..MSB)
        protected internal int myEventType; // Provided by originator of the event; 1 byte.

        // Size of the first three fields, whose position is common to all logged events.
        protected internal static readonly int DATA_SIZE = 2 * Limits.SIZEOF_BYTE + 1 * Limits.SIZEOF_TRIPLE;

        // Offset of the type byte in every stored event.
        private static readonly int EVENT_TYPE_OFFSET = 1 * Limits.SIZEOF_BYTE + 1 * Limits.SIZEOF_TRIPLE;

        protected internal int myDataOffset;

        // Internal events.
        public const int CONFIG_EVENT = 1;
        public const int DOOR_EVENT = 2;
        public const int POWER_EVENT = 3;
        public const int REFILL_EVENT = 4;
        public const int RESET_EVENT = 5;
        public const int SAFE_EVENT = 6;
        public const int SHELF_EVENT = 7;
        public const int MISCONFIGURED_EVENT = 8;
        public const int BLUETOOTH_FAULT_EVENT = 9;

        // External events.
        public const int DND_EVENT = 100;
        public const int REFILL_START_EVENT = 101;
        [Obsolete]
        public const int PRODUCT_UPDATE_EVENT = 102;
        [Obsolete]
        public const int PRODUCT_REFILL_EVENT = 103;
        public const int MENU_CHANGE_EVENT = 104;
        public const int REFILL_END_EVENT = 105;
        public const int BAR_NOT_USED_EVENT = 106;
        public const int AD_HOC_SALE_EVENT = 107;
        [Obsolete]
        public const int SALE_CORRECTION_EVENT = 108;
        public const int LOCATION_REPORT_EVENT = 109;
        public const int GRS_EVENT = 110;

        private static IntToStringMap ourEventNames = new IntToStringMap();
        //	private static Map<String,Integer> ourClassNameMap = new HashMap<String,Integer>();
        static BarEvent()
        {
            //		// Class name is the String + "Event".
            //		ourClassNameMap.put("AdHocSale", new Integer(AD_HOC_SALE_EVENT));
            //		ourClassNameMap.put("BarNotUsed", new Integer(BAR_NOT_USED_EVENT));
            //		ourClassNameMap.put("Dnd", new Integer(DND_EVENT));
            //		ourClassNameMap.put("MenuChange", new Integer(MENU_CHANGE_EVENT));
            //		ourClassNameMap.put("ProductRefill", new Integer(PRODUCT_REFILL_EVENT));
            //		ourClassNameMap.put("ProductUpdate", new Integer(PRODUCT_UPDATE_EVENT));
            //		ourClassNameMap.put("RefillEnd", new Integer(REFILL_END_EVENT));
            //		ourClassNameMap.put("RefillStart", new Integer(REFILL_START_EVENT));
            //		ourClassNameMap.put("SaleCorrection", new Integer(SALE_CORRECTION_EVENT));
            //		ourClassNameMap.put("BluetoothFault", new Integer(BLUETOOTH_FAULT_EVENT));
            //		ourClassNameMap.put("Config", new Integer(CONFIG_EVENT));
            //		ourClassNameMap.put("Door", new Integer(DOOR_EVENT));
            //		ourClassNameMap.put("Misconfigured", new Integer(MISCONFIGURED_EVENT));
            //		ourClassNameMap.put("Power", new Integer(POWER_EVENT));
            //		ourClassNameMap.put("Refill", new Integer(REFILL_EVENT));
            //		ourClassNameMap.put("Reset", new Integer(RESET_EVENT));
            //		ourClassNameMap.put("Safe", new Integer(SAFE_EVENT));
            //		ourClassNameMap.put("Shelf", new Integer(SHELF_EVENT));

            ourEventNames.add(CONFIG_EVENT, "CONFIG_EVENT");
            ourEventNames.add(DOOR_EVENT, "DOOR_EVENT");
            ourEventNames.add(POWER_EVENT, "POWER_EVENT");
            ourEventNames.add(REFILL_EVENT, "REFILL_EVENT");
            ourEventNames.add(RESET_EVENT, "RESET_EVENT");
            ourEventNames.add(SAFE_EVENT, "SAFE_EVENT");
            ourEventNames.add(SHELF_EVENT, "SHELF_EVENT");
            ourEventNames.add(MISCONFIGURED_EVENT, "MISCONFIGURED_EVENT");
            ourEventNames.add(BLUETOOTH_FAULT_EVENT, "BLUETOOTH_FAULT_EVENT");
            ourEventNames.add(DND_EVENT, "DND_EVENT");
            ourEventNames.add(REFILL_START_EVENT, "REFILL_START_EVENT");
            ourEventNames.add(PRODUCT_UPDATE_EVENT, "PRODUCT_UPDATE_EVENT");
            ourEventNames.add(PRODUCT_REFILL_EVENT, "PRODUCT_REFILL_EVENT");
            ourEventNames.add(MENU_CHANGE_EVENT, "MENU_CHANGE_EVENT");
            ourEventNames.add(REFILL_END_EVENT, "REFILL_END_EVENT");
            ourEventNames.add(BAR_NOT_USED_EVENT, "BAR_NOT_USED_EVENT");
            ourEventNames.add(AD_HOC_SALE_EVENT, "AD_HOC_SALE_EVENT");
            ourEventNames.add(SALE_CORRECTION_EVENT, "SALE_CORRECTION_EVENT");
            ourEventNames.add(LOCATION_REPORT_EVENT, "LOCATION_REPORT_EVENT");
        }

        public static string getEventTypeName(int type)
        {
            return ourEventNames.getString(type);
        }

        public int getEventSize()
        {
            return myEventSize;
        }

        public void setEventSize(int eventSize)
        {
            myEventSize = eventSize;
        }

        public int getEventId()
        {
            return myEventId;
        }

        public void setEventId(int eventId)
        {
            myEventId = eventId;
        }


        public int getType()
        {
            return myEventType;
        }

        public void setType(int type)
        {
            myEventType = type;
        }

        public int getDataOffset()
        {
            return myDataOffset;
        }

        public void setDataOffset(int dataOffset)
        {
            myDataOffset = dataOffset;
        }


        public override string ToString()
        {
            return getEventTypeName(myEventType) + ":" + " size=" + myEventSize + " id=" + myEventId;
        }

        public virtual sbyte[] encode()
        {
            return this.encode(new sbyte[0]);
        }

        public virtual sbyte[] encode(sbyte[] tail)
        {
            sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
            int offset = 0;

            Utils.intToLittleEndian(res.Length - 1, res, offset, Limits.SIZEOF_BYTE);
            offset += Limits.SIZEOF_BYTE;
            Utils.intToLittleEndian(myEventId, res, offset, Limits.SIZEOF_TRIPLE);
            offset += Limits.SIZEOF_TRIPLE;
            Utils.intToLittleEndian(myEventType, res, offset, Limits.SIZEOF_BYTE);
            offset += Limits.SIZEOF_BYTE;

            if (tail != null)
            {
                Array.Copy(tail, 0, res, offset, tail.Length);
            }
            return res;
        }


        //ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
        public virtual int decode(sbyte[] buffer, int offset)
        {
            int res = MesgResults.OK;

            if (offset + 1 <= buffer.Length)
            {
                myEventSize = Utils.littleEndianToInt(buffer, offset, Limits.SIZEOF_BYTE);
                offset += Limits.SIZEOF_BYTE;

                if (myEventSize >= DATA_SIZE - 1 && offset + myEventSize <= buffer.Length)
                {
                    myEventId = Utils.littleEndianToInt(buffer, offset, Limits.SIZEOF_TRIPLE);
                    offset += Limits.SIZEOF_TRIPLE;
                    myEventType = Utils.littleEndianToInt(buffer, offset, Limits.SIZEOF_BYTE);
                    offset += Limits.SIZEOF_BYTE;
                    myDataOffset = offset;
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

            return res;
        }


        //ORIGINAL LINE: public static BarEvent decodeEvent(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
        public static BarEvent decodeEvent(sbyte[] buffer, int offset)
        {
            BarEvent ev = null;
            if (offset + EVENT_TYPE_OFFSET + Limits.SIZEOF_BYTE > buffer.Length)
            {
                //throw new MesgTooSmallException();
            }
            int eventType = Utils.littleEndianToInt(buffer, offset + EVENT_TYPE_OFFSET, Limits.SIZEOF_BYTE);

            switch (eventType)
            {
                case AD_HOC_SALE_EVENT:
                    ev = new AdHocSaleEvent();
                    break;
                case BAR_NOT_USED_EVENT:
                    ev = new BarNotUsedEvent();
                    break;
                case BLUETOOTH_FAULT_EVENT:
                    ev = new BluetoothFaultEvent();
                    break;
                case CONFIG_EVENT:
                    ev = new ConfigEvent();
                    break;
                case DND_EVENT:
                    ev = new DndEvent();
                    break;
                case DOOR_EVENT:
                    ev = new DoorEvent();
                    break;
                //            case SALE_CORRECTION_EVENT:
                //                ev = new SaleCorrectionEvent();
                //                break;
                case MENU_CHANGE_EVENT:
                    ev = new MenuChangeEvent();
                    break;
                case MISCONFIGURED_EVENT:
                    ev = new MisconfiguredEvent();
                    break;
                case POWER_EVENT:
                    ev = new PowerEvent();
                    break;
                //			case PRODUCT_REFILL_EVENT:
                //				ev = new ProductRefillEvent();
                //				break;
                //			case PRODUCT_UPDATE_EVENT:
                //				ev = new ProductUpdateEvent();
                //				break;
                case REFILL_END_EVENT:
                    ev = new RefillEndEvent();
                    break;
                case REFILL_EVENT:
                    ev = new RefillEvent();
                    break;
                case REFILL_START_EVENT:
                    ev = new RefillStartEvent();
                    break;
                case LOCATION_REPORT_EVENT:
                    ev = new LocationReportEvent();
                    break;
                case RESET_EVENT:
                    ev = new ResetEvent();
                    break;
                case SAFE_EVENT:
                    ev = new SafeEvent();
                    break;
                case SHELF_EVENT:
                    ev = new ShelfEvent();
                    break;
                default:
                    {
                        Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + "Unknown event type " + eventType + " in " + Formats.toHexString(buffer, offset), helper_repository.TracePath);
                        return ev;
                    }
                    break;
                    //	throw new UndecodableFlexibarMesgException();
            }

            ev.decode(buffer, offset);
            return ev;
        }

        public string getSubCodeName()
        {
            return "";
        }

        public string getParams()
        {
            return "";
        }

        public virtual bool isSame(BarEvent other)
        {
            return myEventType == other.getType() && myEventSize == other.getEventSize() && myEventId == other.getEventId();
        }

        //	public static void main(String[] args)
        //	{
        //		String[] ss = new String[] {
        //			"0b 2d 00 00 04 cd c4 10 00 01 06 01",
        //			"0b 2e 00 00 04 e0 c4 10 00 01 06 02",
        //			"0c 2f 00 00 07 e0 c4 10 00 02 01 01 01",
        //			"0c 30 00 00 07 e0 c4 10 00 03 01 01 01",
        //			"0c 31 00 00 07 e0 c4 10 00 03 02 01 06",
        //			"0c 32 00 00 07 e0 c4 10 00 02 01 01 02",
        //			"0c 33 00 00 07 e0 c4 10 00 03 01 01 04",
        //			"0c 34 00 00 07 e0 c4 10 00 03 02 01 01",
        //			"0c 35 00 00 07 e0 c4 10 00 02 01 01 03",
        //			"0c 36 00 00 07 e0 c4 10 00 02 01 01 04",
        //			"0c 37 00 00 07 e0 c4 10 00 02 01 01 05",
        //			"0c 38 00 00 07 e0 c4 10 00 02 01 01 06",
        //			"0c 39 00 00 07 e0 c4 10 00 02 01 01 07",
        //			"0c 3a 00 00 07 e0 c4 10 00 02 01 01 08",
        //		};
        //		
        //		for(String s: ss)
        //		{
        //			try
        //			{
        //				System.out.println(decodeEvent(parseHexBytes(s),0));
        //			}
        //			catch (UndecodableFlexibarMesgException e)
        //			{
        //				// TODO Auto-generated catch block
        //				e.printStackTrace();
        //			}
        //		}
        //		
        //		String[] sortedClasses = new String[ourClassNameMap.size()];
        //		int i = 0;
        //		for(String s: ourClassNameMap.keySet())
        //		{
        //			sortedClasses[i++] = s;
        //		}
        //		Arrays.sort(sortedClasses);
        //		
        //		for(String cl: sortedClasses)
        //		{
        //			System.out.println( 
        //			"\t@Test\n" +
        //			"\tpublic void test_" + BinHex.showHexByte(ourClassNameMap.get(cl)) + "()  throws UndecodableFlexibarMesgException\n" +
        //			"\t{\n" +
        //			"\t\teventDecode(\n" +
        //			"\t\t\t\"\",\n" +
        //			"\t\t\tmakeEvent(" + cl + "Event.class,\n" +
        //			"\t\t\t\tnew MakeParam(\"\", ),\n" +
        //			"\t\t\t)\n" +
        //			"\t\t);\n" +
        //			"\t}\n");
        //		}
        //	}
        //	
        //	private static byte[] parseHexBytes(String s)
        //	{
        //		String[] ss = s.split(" ");
        //		byte[] res = new byte[ss.length];
        //		int i = 0;
        //		for(String t: ss)
        //		{
        //			try
        //			{
        //				res[i++] = (byte) Integer.parseInt(t, 16);
        //			}
        //			catch (NumberFormatException e)
        //			{
        //				throw new Error("Invalid hex byte: <" + t + ">");
        //			}
        //		}
        //		return res;
        //	}
    } // end class BarEvent


}