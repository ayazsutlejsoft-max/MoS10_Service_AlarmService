using FlexiBarStub4.flexibar.common;
using FlexiBarStub4.flexibar.util;
using System;
using System.Collections.Generic;
using System.Text;
using FlexiBarStub4.utility;

namespace FlexiBarStub4.flexibar.pmscommadapter.pmsmonitor
{


	/// <summary
	/// 
	/// </summary>

	 public class PmsCommMonitor<T> : TimerUser where T : PmsCommData
	 {

		//private static Logger ourLogger = Logger.getLogger(typeof(PmsCommMonitor));
		//private static Logger ourEventLogger = Logger.getLogger("pms_event");

		/// <summary>
		/// The PMS communication data is sent collected information in <code>MONITOR_DELAY</code> milliseconds interval.
		/// </summary>
		private const int MONITOR_DELAY = 1500;

		// the maximum size of the raw storage buffer.  If we exceed this number
		// we'll clear the buffer and start fresh. 

		private const int MAX_RAW_MESSAGES = 10000;
		/// <summary>
		/// <code>true</code> if data collection period is started.
		/// </summary>
		private bool mySending;

		/// <summary>
		/// Stores the listeners.
		/// </summary>
	//	private Collection<PmsCommListener<T>> myListeners = new CopyOnWriteArraySet<PmsCommListener<T>>();

		/// <summary>
		/// Stores the PMS communication data which should be sent to listeners.
		/// </summary>
	//	private Collection<T> myPmsData = new Vector<T>();

		private volatile LinkedList<string> myPmsRawStrings = new LinkedList<string>();
		/// <summary>
		/// The <code>PmsCommMonitor</code> instance responsible for Raw data.
		/// </summary>
		private static PmsCommMonitor<PmsCommDataRaw> ourRawMonitor = new PmsCommMonitor<PmsCommDataRaw>();

		/// <summary>
		/// The <code>PmsCommMonitor</code> instance responsible for Cooked data.
		/// </summary>
		private static PmsCommMonitor<PmsCommDataCooked> ourCookedMonitor = new PmsCommMonitor<PmsCommDataCooked>();

		public sealed class MonitorType
		{
			public static readonly MonitorType RAW = new MonitorType("RAW", InnerEnum.RAW, typeof(PmsCommDataRaw));
			public static readonly MonitorType COOKED = new MonitorType("COOKED", InnerEnum.COOKED, typeof(PmsCommDataCooked));

			private static readonly IList<MonitorType> valueList = new List<MonitorType>();

			static MonitorType()
			{
				valueList.Add(RAW);
				valueList.Add(COOKED);
			}

			public enum InnerEnum
			{
				RAW,
				COOKED
			}

			public readonly InnerEnum innerEnumValue;
			private readonly string nameValue;
			private readonly int ordinalValue;
			private static int nextOrdinal = 0;
			internal Type myDataClass;

			internal MonitorType(string name, InnerEnum innerEnum, Type dataClass)
			{
				myDataClass = dataClass;

				nameValue = name;
				ordinalValue = nextOrdinal++;
				innerEnumValue = innerEnum;
			}
            //RD commented for now 12/09/2022
            /// <returns> the dataClass </returns>
            //public Type<T> getDataClass<T>()
            //{
            //	get
            //	{
            //		return (Type<T>) myDataClass;
            //	}
            //}

            public static IList<MonitorType> values()
			{
				return valueList;
			}

			public int ordinal()
			{
				return ordinalValue;
			}

			public override string ToString()
			{
				return nameValue;
			}

			public static MonitorType valueOf(string name)
			{
				foreach (MonitorType enumInstance in MonitorType.valueList)
				{
					if (enumInstance.nameValue == name)
					{
						return enumInstance;
					}
				}
				throw new System.ArgumentException(name);
			}
		}

		/// <summary>
		/// Does nothing.
		/// </summary>
		public PmsCommMonitor()
		{
		}

		/// <param name="type"> </param>
		/// <returns> the <code>PmsCommMonitor</code> instance for the given type. </returns>

		public static PmsCommMonitor<PmsCommData> getMonitor(MonitorType type)
		{
            //RD commented for now 12/09/2022
            //switch (type.innerEnumValue)
            //{
            //	case MonitorType.InnerEnum.RAW:
            //		return ourRawMonitor;
            //	case MonitorType.InnerEnum.COOKED:
            //		return ourCookedMonitor;
            //	default:
            return new PmsCommMonitor<PmsCommData>();
			//}
		}

		/// <param name="c"> class object which must implement <code>PmsCommData</code> interface </param>
		/// <returns> the <code>PmsCommMonitor</code> object which generic type is <code>c</code>. </returns>
		public static PmsCommMonitor<PmsCommData> getMonitor(Type c) //where T : PmsCommData
        {
			//RD commented for now 12/09/2022
			if (c.IsAssignableFrom(typeof(PmsCommDataRaw)))
			{
				//return (PmsCommMonitor<PmsCommData>)ourRawMonitor;
			}
			if (c.IsAssignableFrom(typeof(PmsCommDataCooked)))
			{
			//	return (PmsCommMonitor<PmsCommData>) ourCookedMonitor;
			}
			return new PmsCommMonitor<PmsCommData>();
		}

		/// <returns> the <code>ourRawMonitor</code> </returns>
		public static PmsCommMonitor<PmsCommDataRaw> RawMonitor
		{
			get
			{
				return ourRawMonitor;
			}
		}

		/// <returns> the <code>ourCookedMonitor</code> </returns>
		public static PmsCommMonitor<PmsCommDataCooked> CookedMonitor
		{
			get
			{
				return ourCookedMonitor;
			}
		}

		/// <param name="data"> </param>
		/// <param name="size"> </param>
		/// <param name="sent"> </param>
		public static string rawMonitor(sbyte[] data, int size, bool sent)
		{
			string strdecode = decode(data, size);
	//		if (ourRawMonitor.myListeners.size() > 0) {
	//			ourRawMonitor.monitor(new PmsCommDataRaw(sent, decode));
	//		}
			if (string.ReferenceEquals(strdecode, null))
			{
				//ourLogger.debug("Inside rawMonitor method.  decode is null");
			}
			if (strdecode.Length > 0)
			{
				ourRawMonitor.pushRawMessage((sent ? "BS: " : "PMS: ") + strdecode);
				//ourLogger.debug("Inside rawMonitor method. param 'sent' is: " + sent + ", " + (sent ? "BS: " : "PMS: ") + decode + " decode size = " + decode.Length);
			}			
			return strdecode;
		}

		/// <param name="data"> </param>
		/// <param name="size">
		/// @return </param>
		private static string decode(sbyte[] data, int size)
		{
			StringBuilder res = new StringBuilder();
			bool tx = false;
			bool bcc = false;
			if (size > data.Length)
			{
				return null;
			}
			for (int i = 0; i < size; i++)
			{
				if (bcc)
				{
					res.Append('<').Append(Formats.hexByte(data[i])).Append('>');
					bcc = false;
					continue;
				}
				int b = data[i] & 0xff;
				if (tx && (b >= 0x20) && (b < 0x7F))
				{
					res.Append((char) b);
					continue;
				}
				switch (data[i])
				{
					case 2:
						res.Append("<stx>");
						tx = true;
						break;
					case 3:
						res.Append("<etx>");
						tx = false;
						bcc = true;
						break;
					case 4:
						res.Append("<eot>");
						break;
					case 5:
						res.Append("<enq>");
						break;
					case 6:
						res.Append("<ack>");
						break;
					case 21:
						res.Append("<nak>");
						break;
                    case 0:
                        break;
                    default:					
                        res.Append('\u00ab').Append(Formats.hexByte(data[i])).Append('\u00bb');
					break;
				}
			}
			return res.ToString();
		}

		/// <param name="data"> </param>
		public static void cookedMonitor(string data)
		{
	//		if (ourCookedMonitor.myListeners.size() > 0) {
	//			ourCookedMonitor.monitor(new PmsCommDataCooked(Clock.date(), data));
	//		}
			//ourEventLogger.debug(data);
		}

		/// <param name="listener"> </param>
	//	public void addListener(PmsCommListener<T> listener) {
	//		ourLogger.debug("addListener(" + listener + ")");
	//		if (listener == null) {
	//			return;
	//		}
	//		myListeners.add(listener);
	//		ourLogger.debug("myListeners: " + myListeners);
		//}

	//	public void removeListener(PmsCommListener<T> listener) {
	//		ourLogger.debug("removeListener(" + listener + ")");
	//		if (listener == null) {
	//			return;
	//		}
	//		myListeners.remove(listener);
	//		ourLogger.debug("myListeners: " + myListeners);
	//	}

		/// <summary>
		/// Pass bar communication data to the monitor. The data will be send to the listeners collected.
		/// </summary>
		/// <param name="d"> </param>
		public virtual void monitor(T d)
		{
			// ourLogger.debug("monitor(" + d + ")");
			if (d == null)
			{
				return;
			}
	//		if (myListeners.size() > 0) {
	//			myPmsData.add(d);
				// ourLogger.debug("myPmsData: " + myPmsData);
	//			if (!mySending) {
	//				mySending = true;
	//				Timers.getHandle().startTimer(MONITOR_DELAY, null, this);
	//			}
	//		}
		}

		/// <seealso cref= com.minibar.flexibar.common.TimerUser#timerExpired(int, java.lang.Object) </seealso>
		public virtual void timerExpired(int timerId, object obj)
		{
			// ourLogger.debug("timerExpired()");
	//		Collection<T> pmsData;
	//		synchronized (myPmsData) {
	//			pmsData = new ArrayList<T>(myPmsData);
	//			myPmsData.clear();
	//		}
	//		for (PmsCommListener<T> listener : myListeners) {
	//			try {
	//				listener.receiveData(pmsData);
	//			} catch (Exception e) {
	//				ourLogger.error("Error in listener.receiveData(). Listener: " + listener, e);
	//			}
	//		}
			mySending = false;
		}

		/// <summary>
		/// Stores the first message to be passed on to the web application.
		///  Dump the cache if it has reached maximum size 
		/// </summary>
		public virtual void pushRawMessage(string pRawMessage)
		{
			if (myPmsRawStrings.Count > MAX_RAW_MESSAGES)
			{
				myPmsRawStrings.Clear();
			}
			myPmsRawStrings.AddFirst(pRawMessage);
		}

		/// <summary>
		/// Pull the oldest message off the list to be passed on to the
		///  web application. 
		/// </summary>

		public virtual string popRawMessage()
		{
			string message = "";
			try
			{	
                message = myPmsRawStrings.Last();
                myPmsRawStrings.RemoveLast();
            }
			catch (Exception ex)
			{
				message = ex.Message;
			}
			return message;
		}
	 }

}