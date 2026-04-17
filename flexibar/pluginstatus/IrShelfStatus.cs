using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.pluginparams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{

	public class IrShelfStatus : Status
	{
		public IrShelfStatus() : base(PluginTypes.IR_SHELF)
		{
			//myLogger = Logger.getLogger(this.GetType().FullName);
		}

		public IrShelfStatus(IrShelfFixedParams fixedParams) : this()
		{
			initialize(fixedParams);
		}

		public static readonly int VEND_COUNT_MASK = (sbyte)0x07;
		public static readonly int FSM_STATE_MASK = (sbyte)0x1F;
		public const int FSM_STATE_SHIFT = 3;

		//protected internal Logger myLogger = Logger.getLogger(this.GetType().FullName);
		private int myDepth;
		private int myWidth;
		private int myNSensors;
		private int myRefilling = RefillStatus.NOT_REFILLING_REFILL_STATE;
		private int myPendingInactive;
		private IrShelfSensor[] mySensors;
		private int DATA_SIZE;

		// Vending FSM states
		public sealed class FsmState
		{
			/// <summary>
			/// Before refilling state is known or stable sensor state is established.
			/// </summary>
			public static readonly FsmState UNDEFINED = new FsmState("UNDEFINED", InnerEnum.UNDEFINED, true, false, false);
			/// <summary>
			/// Before first refill, unoccupied.
			/// </summary>
			public static readonly FsmState UNFILLED_UNOCCUPIED = new FsmState("UNFILLED_UNOCCUPIED", InnerEnum.UNFILLED_UNOCCUPIED, true, false, false);
			/// <summary>
			/// Before first refill, occupied.
			/// </summary>
			public static readonly FsmState UNFILLED_OCCUPIED = new FsmState("UNFILLED_OCCUPIED", InnerEnum.UNFILLED_OCCUPIED, true, true, false);
			/// <summary>
			/// Product removed from inactive occupied sensor – occlusion timer running.
			/// </summary>
			public static readonly FsmState MAYBE_INACTIVE_UNOCCUPIED = new FsmState("MAYBE_INACTIVE_UNOCCUPIED", InnerEnum.MAYBE_INACTIVE_UNOCCUPIED, false, false, false);
			/// <summary>
			/// Inactive sensor is unoccupied, longer than occlusion time.
			/// </summary>
			public static readonly FsmState INACTIVE_UNOCCUPIED = new FsmState("INACTIVE_UNOCCUPIED", InnerEnum.INACTIVE_UNOCCUPIED, true, false, false);
			/// <summary>
			/// Product placed on inactive unoccupied sensor – occlusion timer running.
			/// </summary>
			public static readonly FsmState MAYBE_INACTIVE_OCCUPIED = new FsmState("MAYBE_INACTIVE_OCCUPIED", InnerEnum.MAYBE_INACTIVE_OCCUPIED, false, true, false);
			/// <summary>
			/// Inactive sensor is occupied, longer than occlusion time.
			/// </summary>
			public static readonly FsmState INACTIVE_OCCUPIED = new FsmState("INACTIVE_OCCUPIED", InnerEnum.INACTIVE_OCCUPIED, true, true, false);
			/// <summary>
			/// Bar is refilling – sensor is unoccupied.
			/// </summary>
			public static readonly FsmState REFILLING_UNOCCUPIED = new FsmState("REFILLING_UNOCCUPIED", InnerEnum.REFILLING_UNOCCUPIED, true, false, false);
			/// <summary>
			/// Bar is refilling – sensor is occupied.
			/// </summary>
			public static readonly FsmState REFILLING_OCCUPIED = new FsmState("REFILLING_OCCUPIED", InnerEnum.REFILLING_OCCUPIED, true, true, false);
			/// <summary>
			/// Beginning of refilling (transient state).
			/// </summary>
			public static readonly FsmState START_REFILLING = new FsmState("START_REFILLING", InnerEnum.START_REFILLING, false, false, false);
			/// <summary>
			/// Product is ready to sell.
			/// </summary>
			public static readonly FsmState READY_TO_SELL = new FsmState("READY_TO_SELL", InnerEnum.READY_TO_SELL, true, true, true);
			/// <summary>
			/// Ready to sell product was removed – vend timer running.
			/// </summary>
			public static readonly FsmState MAYBE_REPLACED = new FsmState("MAYBE_REPLACED", InnerEnum.MAYBE_REPLACED, false, false, true);
			/// <summary>
			/// Ready-to-sell or replaced product was put back before vend timer expired.
			/// </summary>
			public static readonly FsmState REPLACED = new FsmState("REPLACED", InnerEnum.REPLACED, true, true, true);
			/// <summary>
			/// Replaced product was removed – vend timer running (again).
			/// </summary>
			public static readonly FsmState MAYBE_SOLD = new FsmState("MAYBE_SOLD", InnerEnum.MAYBE_SOLD, false, false, true);
			/// <summary>
			/// Vend timer expired – sale generated.
			/// </summary>
			public static readonly FsmState SOLD = new FsmState("SOLD", InnerEnum.SOLD, true, false, false);
			/// <summary>
			/// Product placed on sold sensor – occlusion timer running.
			/// </summary>
			public static readonly FsmState MAYBE_SOLD_OCCUPIED = new FsmState("MAYBE_SOLD_OCCUPIED", InnerEnum.MAYBE_SOLD_OCCUPIED, false, true, false);
			/// <summary>
			/// Sold product was put back.
			/// </summary>
			public static readonly FsmState SOLD_OCCUPIED = new FsmState("SOLD_OCCUPIED", InnerEnum.SOLD_OCCUPIED, true, true, false);
			/// <summary>
			/// Sold occupied product was removed – occlusion timer running.
			/// </summary>
			public static readonly FsmState MAYBE_SOLD_UNOCCUPIED = new FsmState("MAYBE_SOLD_UNOCCUPIED", InnerEnum.MAYBE_SOLD_UNOCCUPIED, false, false, false);
			/// <summary>
			/// Sensor was empty after refill.
			/// </summary>
			public static readonly FsmState EMPTY = new FsmState("EMPTY", InnerEnum.EMPTY, true, false, false);
			/// <summary>
			/// Product placed on empty sensor – occlusion timer running.
			/// </summary>
			public static readonly FsmState MAYBE_EMPTY_OCCUPIED = new FsmState("MAYBE_EMPTY_OCCUPIED", InnerEnum.MAYBE_EMPTY_OCCUPIED, false, true, false);
			/// <summary>
			/// Sensor that was empty after refill no has product.
			/// </summary>
			public static readonly FsmState EMPTY_OCCUPIED = new FsmState("EMPTY_OCCUPIED", InnerEnum.EMPTY_OCCUPIED, true, true, false);
			/// <summary>
			/// Empty occupied sensor now unoccupied – occlusion timer running.
			/// </summary>
			public static readonly FsmState MAYBE_EMPTY = new FsmState("MAYBE_EMPTY", InnerEnum.MAYBE_EMPTY, true, false, false);

			private static readonly IList<FsmState> valueList = new List<FsmState>();

			static FsmState()
			{
				valueList.Add(UNDEFINED);
				valueList.Add(UNFILLED_UNOCCUPIED);
				valueList.Add(UNFILLED_OCCUPIED);
				valueList.Add(MAYBE_INACTIVE_UNOCCUPIED);
				valueList.Add(INACTIVE_UNOCCUPIED);
				valueList.Add(MAYBE_INACTIVE_OCCUPIED);
				valueList.Add(INACTIVE_OCCUPIED);
				valueList.Add(REFILLING_UNOCCUPIED);
				valueList.Add(REFILLING_OCCUPIED);
				valueList.Add(START_REFILLING);
				valueList.Add(READY_TO_SELL);
				valueList.Add(MAYBE_REPLACED);
				valueList.Add(REPLACED);
				valueList.Add(MAYBE_SOLD);
				valueList.Add(SOLD);
				valueList.Add(MAYBE_SOLD_OCCUPIED);
				valueList.Add(SOLD_OCCUPIED);
				valueList.Add(MAYBE_SOLD_UNOCCUPIED);
				valueList.Add(EMPTY);
				valueList.Add(MAYBE_EMPTY_OCCUPIED);
				valueList.Add(EMPTY_OCCUPIED);
				valueList.Add(MAYBE_EMPTY);
			}

			public enum InnerEnum
			{
				UNDEFINED = 0,
				UNFILLED_UNOCCUPIED = 1,
				UNFILLED_OCCUPIED = 2,
				MAYBE_INACTIVE_UNOCCUPIED = 3,
				INACTIVE_UNOCCUPIED = 4,
				MAYBE_INACTIVE_OCCUPIED = 5,
				INACTIVE_OCCUPIED = 6,
				REFILLING_UNOCCUPIED = 7,
				REFILLING_OCCUPIED = 8,
				START_REFILLING = 9,
				READY_TO_SELL = 10,
				MAYBE_REPLACED = 11,
				REPLACED = 12,
				MAYBE_SOLD = 13,
				SOLD = 14,
				MAYBE_SOLD_OCCUPIED = 15,
				SOLD_OCCUPIED = 16,
				MAYBE_SOLD_UNOCCUPIED = 17,
				EMPTY = 18,
				MAYBE_EMPTY_OCCUPIED = 19,
				EMPTY_OCCUPIED = 20,
				MAYBE_EMPTY = 21
			}

			public readonly InnerEnum innerEnumValue;
			private readonly string nameValue;
			private readonly int ordinalValue;
			private static int nextOrdinal = 0;

			/// <summary>
			/// Indicates whether this is a stable or transient state
			/// </summary>
			internal bool myStable;
			/// <summary>
			/// Indicates whether the sensor is occupied
			/// </summary>
			internal bool myOccupied;
			/// <summary>
			/// Indicates whether the product can be sold
			/// </summary>
			internal bool myVendable;

			/// <summary>
			/// Creates an instance </summary>
			/// <param name="stable"> indicates whether the state is stable or transient </param>
			/// <param name="occupied"> indicates whether the sensor is occupied (covered) </param>
			/// <param name="vendable"> indicates whether the product can be sold </param>
			internal FsmState(string name, InnerEnum innerEnum, bool stable, bool occupied, bool vendable)
			{
				myStable = stable;
				myOccupied = occupied;
				myVendable = vendable;

				nameValue = name;
				ordinalValue = nextOrdinal++;
				innerEnumValue = innerEnum;
			}

			/// <summary>
			/// Indicates whether the state is stable or transient (e.g. waiting for a timer to elapse) </summary>
			/// <returns> true if the state is stable </returns>
			public bool Stable
			{
				get
				{
					return myStable;
				}
			}
			/// <returns> true if the sensor is occupied </returns>
			public bool Occupied
			{
				get
				{
					return myOccupied;
				}
			}
			/// <returns> true if the product can be sold </returns>
			public bool Vendable
			{
				get
				{
					return myVendable;
				}
			}

			public static IList<FsmState> values()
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

			public static FsmState valueOf(string name)
			{
				foreach (FsmState enumInstance in FsmState.valueList)
				{
					if (enumInstance.nameValue == name)
					{
						return enumInstance;
					}
				}
				throw new System.ArgumentException(name);
			}
		}

		public virtual int Depth
		{
			get
			{
				return myDepth;
            }	/* RD 24/04/23 Done for load testing app to be commented in prod release*/
            set
            {
                this.myDepth = value;
            }
        }

		public virtual int Width
		{
			get
			{
				return myWidth;
            }   /* RD 24/04/23 Done for load testing app to be commented in prod release*/
            set
            {
                this.myWidth = value;
            }
        }

		public static string getFsmStateName(int state)	
		{
			FsmState[] states  = Enum.GetValues(typeof(FsmState)).Cast<FsmState>().ToArray();
			return (0 <= state && state < states.Length) ? states[state].ToString() : "???";
		}

		public virtual FsmState getFsmState(int sensorN)
		{
			return (FsmState)Enum.Parse(typeof(FsmState), getSensorState(sensorN).ToString());

		}

		public static string LongestStateName
		{
			get
			{
				string res = null;
				int maxLen = 0;
				foreach (FsmState state in (FsmState[])Enum.GetValues(typeof(FsmState)))
				{				
					string name = state.ToString();
					int currentLen = name.Length;
					if (currentLen > maxLen)
					{
						maxLen = currentLen;
						res = name;
					}
				}
				return res;
			}
		}

		public virtual void initialize(IrShelfFixedParams @params)
		{
			myDepth = @params.Depth;
			myWidth = @params.Width;
			myNSensors = (sbyte)(myDepth * myWidth);
			mySensors = new IrShelfSensor[myNSensors];
			for (int i = 0; i < myNSensors; i++)
			{
				mySensors[i] = new IrShelfSensor();
			}
			DATA_SIZE = myNSensors + 5;
		}

        //* RD 24/04/23 Done for load testing app to be commented in prod release; */
        public virtual void initialize(IrShelfFixedParams @params,bool blnldtst)
        {
            myDepth = @params.Depth;
            myWidth = @params.Width;
            myNSensors = (sbyte)(myDepth * myWidth);
            mySensors = new IrShelfSensor[myNSensors];
            for (int i = 0; i < myNSensors; i++)
            {
                mySensors[i] = new IrShelfSensor();
                mySensors[i].Occupied = true;
				mySensors[i].State = FsmState.READY_TO_SELL.ordinal();
				mySensors[i].VendCount = 0;
				
            }
            DATA_SIZE = myNSensors + 5;
        }
        //ORIGINAL LINE: public void setStatus(Status status) throws ClassCastException
        public virtual Status Status
		{
			set
			{
				if (value is IrShelfStatus)
				{
					IrShelfStatus s = (IrShelfStatus)value;

					if (s.NSensors == myNSensors)
					{
						Refilling = s.Refilling;
						for (int i = 1; i <= myNSensors; i++)
						{
							mySensors[i - 1].Values = s.getSensor(i);
						}
						PendingInactive = s.PendingInactive;
						updateDisplay();
					}
				}
				else
				{
					throw new System.InvalidCastException("Expected " + this.GetType() + " got " + value.GetType());
				}
			}
		}

		public virtual int NSensors
		{
			get
			{
				return myNSensors;
            }
			/* RD 24/04/23 Done for load testing app to be commented in prod release*/
            set
            {
                this.myNSensors = value;
            }
        }

		public virtual int Refilling
		{
			get
			{
				return myRefilling;
			}
			set
			{
				myRefilling = value;
				updateDisplay();
			}
		}


		public virtual int PendingInactive
		{
			get
			{
				return myPendingInactive;
			}
			set
			{
				myPendingInactive = value;
				updateDisplay();
			}
		}


		public virtual IrShelfSensor getSensor(int sensorN)
		{
			return mySensors[sensorN - 1];
		}

		// sensorN in [1..myNSensors].
		public virtual int getSensorState(int sensorN)
		{
			return mySensors[sensorN - 1].State;
		}

		public virtual sbyte[] SensorState
		{
			get
			{
				sbyte[] res = new sbyte[myNSensors];
				for (int i = 0; i < myNSensors; i++)
				{
					res[i] = (sbyte)mySensors[i].PackedState;
				}
				return res;
			}
		}

		// sensorN in [1..myNSensors].
		public virtual void setSensorOccupied(int sensorN, bool val)
		{
			mySensors[sensorN - 1].Occupied = val;
			updateDisplay();
		}

		// sensorN in [1..myNSensors].
		public virtual void setSensorState(int sensorN, int state)
		{
			mySensors[sensorN - 1].State = state;
			updateDisplay();
		}

		public virtual void reset()
		{
			myRefilling = RefillStatus.NOT_REFILLING_REFILL_STATE;
			for (int i = 0; i < myNSensors; i++)
			{
				mySensors[i].reset();
			}
			updateDisplay();
		}

		// sensorN in [1..myNSensors].
		public virtual void clearVendCount(int sensorN)
		{
			mySensors[sensorN - 1].VendCount = (sbyte)0;
		}

		// sensorN in [1..myNSensors].
		public virtual int getVendCount(int sensorN)
		{
			return mySensors[sensorN - 1].VendCount;
		}

		// sensorN in [1..myNSensors].
		public virtual void incrementVendCount(int sensorN)
		{
			mySensors[sensorN - 1].incrementVendCount();
			updateDisplay();
		}

		public virtual int Occupied
		{
			get
			{
				int res = 0;
				for (int i = 0; i < myNSensors; i++)
				{
					if (mySensors[i].Occupied)
					{
						res |= (1 << i);
					}
				}
				return res;
			}
		}

		public virtual int Inactive
		{
			get
			{
				int res = 0;
				for (int i = 0; i < myNSensors; i++)
				{
					if (mySensors[i].State == FsmState.INACTIVE_OCCUPIED.ordinal() || mySensors[i].State == FsmState.INACTIVE_UNOCCUPIED.ordinal() || mySensors[i].State == FsmState.MAYBE_INACTIVE_OCCUPIED.ordinal() || mySensors[i].State == FsmState.MAYBE_INACTIVE_UNOCCUPIED.ordinal())
					{
						res |= (1 << i);
					}
				}
				return res;
			}
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			res[0] = unchecked((sbyte)((myNSensors & 0x0000001f) | ((myRefilling << 5) & 0x000000e0)));
			Utils.intToBigEndian(myPendingInactive, res, 1, 2);
			Utils.intToBigEndian(Occupied, res, 3, 2);
			for (int i = 0; i < myNSensors; i++)
			{
				res[5 + i] = (sbyte)mySensors[i].PackedState;
			}
			return base.encode(res);
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];

			res[0] = unchecked((sbyte)((myNSensors & 0x0000001f) | ((myRefilling << 5) & 0x000000e0)));
			Utils.intToBigEndian(myPendingInactive, res, 1, 2);
			Utils.intToBigEndian(Occupied, res, 3, 2);
			for (int i = 0; i < myNSensors; i++)
			{
				res[5 + i] = (sbyte)mySensors[i].PackedState;
			}

			if (tail != null)
			{
				Array.Copy(tail, 0, res, DATA_SIZE, tail.Length);
			}

			return base.encode(res);
		}

		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myNSensors = (sbyte)(buffer[myDataOffset] & 0x0000001f);
					DATA_SIZE = myNSensors + 5;
					myRefilling = (sbyte)((buffer[myDataOffset++] >> 5) & 0x00000007);
					if (myDataOffset + DATA_SIZE - 1 <= buffer.Length)
					{
						myPendingInactive = Utils.bigEndianToInt(buffer, myDataOffset, 2);
						myDataOffset += 2;
						int occupied = Utils.bigEndianToInt(buffer, myDataOffset, 2);
						myDataOffset += 2;
						mySensors = new IrShelfSensor[myNSensors];
						for (int i = 0; i < myNSensors; i++)
						{
							mySensors[i] = new IrShelfSensor();
							mySensors[i].Occupied = (occupied & (1 << i)) != 0;
							mySensors[i].FromPackedState = buffer[myDataOffset++];
						}
						mySize += DATA_SIZE;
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

		public override string ToString()
		{
			string res = base.ToString() + ", ...)";
			return res;
		}

		public virtual bool isSame(Status other)
		{
			bool res = base.isSame(other) && myDepth == ((IrShelfStatus)other).Depth && myWidth == ((IrShelfStatus)other).Width && myNSensors == ((IrShelfStatus)other).NSensors && myRefilling == ((IrShelfStatus)other).Refilling && myPendingInactive == ((IrShelfStatus)other).PendingInactive;

			if (res)
			{
				if (mySensors != null && myNSensors == ((IrShelfStatus)other).NSensors)
				{
					for (int i = 1; i <= myNSensors; i++)
					{
						if (!mySensors[i - 1].isSame(((IrShelfStatus)other).getSensor(i)))
						{
							res = false;
							break;
						}
					}
				}
				else
				{
					res = false;
				}
			}
			return res;
		}

		//private MyDisplay myViewer;

		//public virtual void updateDisplay()
		//{
		//	if (myViewer != null)
		//	{
		//		myViewer.updateDisplay();
		//	}
		//}

		//public virtual JComponent getViewer(object param)
		//{
		//	if (myViewer == null)
		//	{
		//		myViewer = new MyDisplay(this, param);
		//	}
		//	return myViewer;
		//}

		//private class MyDisplay : BorderedFormPanel, SensorSelector, SensorClicker, SensorHighlighter
		//{
		//	private readonly IrShelfStatus outerInstance;

		//	internal MyDisplay(IrShelfStatus outerInstance, object param)
		//	{
		//		this.outerInstance = outerInstance;
		//		try
		//		{
		//			add(new JLabel("Refilling"));
		//			add((myRefillingM = new IntNameMapping(0, RefillStatus.REFILL_STATE_NAMES.length - 1, RefillStatus.REFILL_STATE_NAMES)).Viewer);

		//			add(new JLabel("Occupied"));
		//			add(myOccupiedDisplay = new OccupiedDisplay(this));

		//			add(new JLabel("Pending inactive"));
		//			add(myPendingInactiveDisplay = new PendingInactiveDisplay(this));

		//			add(new JLabel("Sensors"));
		//			add(myStateDisplay = new StateDisplay(this));
		//		}
		//		catch (IntNameMappingException e)
		//		{
		//			Fatal.fatalError(e);
		//		}

		//		//updateDisplay();
		//	}

		//	//internal Logger myLogger = Logger.getLogger(this.GetType().FullName);
		//	internal IntNameMapping myRefillingM;
		//	internal OccupiedDisplay myOccupiedDisplay;
		//	internal PendingInactiveDisplay myPendingInactiveDisplay;
		//	internal StateDisplay myStateDisplay;
		//	internal StateDisplayModel myStateDisplayModel;

		//	public virtual SensorSelectedListener SensorSelectedListener
		//	{
		//		set
		//		{
		//			((SensorSelector)myOccupiedDisplay).SensorSelectedListener = value;
		//		}
		//	}

		//	public virtual SensorClickedListener SensorClickedListener
		//	{
		//		set
		//		{
		//			((SensorClicker)myOccupiedDisplay).SensorClickedListener = value;
		//		}
		//	}

		//	public virtual void setSensorHighlight(int sensorN, bool yes)
		//	{
		//		myLogger.debug("setSensorHighlight(" + sensorN + ", " + yes + ")");
		//		myStateDisplay.highlightRow(sensorN, yes);
		//	}

		//	//public virtual void updateDisplay()
		//	//{
		//	//	try
		//	//	{
		//	//		myRefillingM.Selected = outerInstance.myRefilling;
		//	//		myOccupiedDisplay.setOccupied();
		//	//		myStateDisplayModel.States = outerInstance.SensorState;
		//	//		myPendingInactiveDisplay.updateDisplay();
		//	//	}
		//	//	catch (IntNameMappingException e)
		//	//	{
		//	//		Fatal.fatalError(e);
		//	//	}
		//	//}

		//	//private class OccupiedDisplay : ShelfDisplay
		//	//{
		//	//	private readonly IrShelfStatus.MyDisplay outerInstance;

		//	//	internal OccupiedDisplay(IrShelfStatus.MyDisplay outerInstance) : base(outerInstance.outerInstance.myDepth, outerInstance.outerInstance.myWidth, false, true, "Unoccupied", "Occupied", DisplayColors.PRODUCT_ABSENT_COLOR, DisplayColors.PRODUCT_PRESENT_COLOR, DisplayColors.SENSOR_UNSELECTED_COLOR, DisplayColors.SENSOR_SELECTED_COLOR)
		//	//	{
		//	//		this.outerInstance = outerInstance;
		//	//		setOccupied();
		//	//	}

		//	//	internal virtual void setOccupied()
		//	//	{
		//	//		Active = outerInstance.outerInstance.Occupied;
		//	//	}
		//	//} // end class OccupiedDisplay

		//	//private class PendingInactiveDisplay : ShelfDisplay
		//	//{
		//	//	private readonly IrShelfStatus.MyDisplay outerInstance;

		//	//	internal PendingInactiveDisplay(IrShelfStatus.MyDisplay outerInstance) : base(outerInstance.outerInstance.myDepth, outerInstance.outerInstance.myWidth, false, false, "No change", "Reverse", DisplayColors.PRODUCT_ABSENT_COLOR, DisplayColors.PRODUCT_PRESENT_COLOR, DisplayColors.SENSOR_UNSELECTED_COLOR, DisplayColors.SENSOR_SELECTED_COLOR)
		//	//	{
		//	//		this.outerInstance = outerInstance;
		//	//		updateDisplay();
		//	//	}

		//	//	internal virtual void updateDisplay()
		//	//	{
		//	//		Active = outerInstance.outerInstance.PendingInactive;
		//	//	}
		//	//} // end class PendingInactiveDisplay

		//	//private class StateDisplay : JPanel
		//	//{
		//	//	private readonly IrShelfStatus.MyDisplay outerInstance;

		//	//	internal StateDisplay(IrShelfStatus.MyDisplay outerInstance) : base(new BorderLayout())
		//	//	{
		//	//		this.outerInstance = outerInstance;

		//	//		myTable = new JTable(outerInstance.myStateDisplayModel = new StateDisplayModel(outerInstance));
		//	//		myTable.SelectionForeground = DisplayColors.ROW_SELECTED_FOREGROUND_COLOR;
		//	//		myTable.SelectionBackground = DisplayColors.ROW_SELECTED_BACKGROUND_COLOR;
		//	//		//myTable.setRowSelectionAllowed(false);
		//	//		add(myTable.TableHeader, BorderLayout.NORTH);
		//	//		add(myTable, BorderLayout.CENTER);

		//	//		sizeColumns();
		//	//	}

		//	//	internal Logger myLogger = Logger.getLogger(this.GetType().FullName);
		//	//	internal JTable myTable;
		//	//	internal readonly int[] myPreferredWidths = new int[] { 55, 200, 66 };

		//	//	internal virtual void sizeColumns()
		//	//	{
		//	//		for (int i = 0; i < 3; i++)
		//	//		{
		//	//			TableColumn tc = myTable.ColumnModel.getColumn(i);
		//	//			tc.PreferredWidth = myPreferredWidths[i];
		//	//		}
		//	//	}

		//	//	internal virtual void highlightRow(int sensorN, bool val)
		//	//	{
		//	//		myLogger.debug("highlightRow(" + sensorN + ", " + val + ")");
		//	//		if (val)
		//	//		{
		//	//			myTable.setRowSelectionInterval(sensorN - 1, sensorN - 1);
		//	//		}
		//	//		else
		//	//		{
		//	//			myTable.clearSelection();
		//	//		}
		//	//	}
		//	//} // end class StateDisplay

		//	//private class StateDisplayModel : DefaultTableModel
		//	//{
		//	//	internal bool InstanceFieldsInitialized = false;

		//	//	internal virtual void InitializeInstanceFields()
		//	//	{
		//	//		myStates = new int[outerInstance.outerInstance.myDepth * outerInstance.outerInstance.myWidth];
		//	//		myVendCounts = new int[outerInstance.outerInstance.myDepth * outerInstance.outerInstance.myWidth];
		//	//	}

		//	//	private readonly IrShelfStatus.MyDisplay outerInstance;

		//	//	internal StateDisplayModel(IrShelfStatus.MyDisplay outerInstance)
		//	//	{
		//	//		this.outerInstance = outerInstance;

		//	//		if (!InstanceFieldsInitialized)
		//	//		{
		//	//			InitializeInstanceFields();
		//	//			InstanceFieldsInitialized = true;
		//	//		}
		//	//		List<object> myColumnTitles = new List<object>(3);
		//	//		myColumnTitles.Add("SensorN");
		//	//		myColumnTitles.Add("State");
		//	//		myColumnTitles.Add("Vend count");

		//	//		for (int i = 0; i < outerInstance.outerInstance.myDepth * outerInstance.outerInstance.myWidth; i++)
		//	//		{
		//	//			List<object> v = new List<object>(3);
		//	//			v.Add(new int(i + 1));
		//	//			v.Add(IrShelfStatus.getFsmStateName(myStates[i]));
		//	//			v.Add(new int(myVendCounts[i]));
		//	//			myDataVector.Add(v);
		//	//		}

		//	//		setDataVector(myDataVector, myColumnTitles);
		//	//	}

		//	//	internal List<object> myDataVector = new List<object>();
		//	//	internal int[] myStates;
		//	//	internal int[] myVendCounts;

		//	//	public virtual bool isCellEditable(int row, int column)
		//	//	{
		//	//		return false;
		//	//	}

		//	//	internal virtual int sensorState(int state)
		//	//	{
		//	//		return (sbyte)((state >> FSM_STATE_SHIFT) & FSM_STATE_MASK);
		//	//	}

		//	//	internal virtual int vendCount(int state)
		//	//	{
		//	//		return (sbyte)(state & VEND_COUNT_MASK);
		//	//	}

		//	//	internal virtual sbyte[] States
		//	//	{
		//	//		set
		//	//		{
		//	//			if (value != null && value.Length == myDataVector.Count)
		//	//			{
		//	//				for (int i = 0; i < value.Length; i++)
		//	//				{
		//	//					List<object> v = (List<object>)myDataVector[i];

		//	//					int newState = sensorState(value[i]);
		//	//					int newVendCount = vendCount(value[i]);

		//	//					if (newState != myStates[i])
		//	//					{
		//	//						v[1] = IrShelfStatus.getFsmStateName(myStates[i] = newState);
		//	//						base.fireTableCellUpdated(i, 1);
		//	//					}

		//	//					if (newVendCount != myVendCounts[i])
		//	//					{
		//	//						v[2] = new int(myVendCounts[i] = newVendCount);
		//	//						base.fireTableCellUpdated(i, 2);
		//	//					}
		//	//				}
		//	//			}
		//	//		}
		//	//	}
		//	//} // end class StateDisplayModel
		//} // end class MyDisplay
	} // end class IrShelfStatus

}
