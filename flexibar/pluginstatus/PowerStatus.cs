using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class PowerStatus : Status
	{
		public PowerStatus() : base(PluginTypes.POWER)
		{
			setDefaults();
		}

		private int myMainsConnected;
		private int myBatteryOK;
		private int myBatteryLevel;
		private static readonly int DATA_SIZE = 3 * Limits.SIZEOF_BYTE;

        

        public virtual void setDefaults()
		{
			myMainsConnected = 1;
			myBatteryOK = 1;
			myBatteryLevel = 89;
		}

		public virtual Status Status
		{
			set
			{
				if (value is PowerStatus)
				{
					PowerStatus s = (PowerStatus)value;

					MainsConnected = s.MainsConnected;
					BatteryOK = s.BatteryOK;
					BatteryLevel = s.BatteryLevel;
				}
			}
		}

		public virtual void setValue(string name, string value)
		{
			if (name.Equals("batteryOK"))
			{
				BatteryOK = value.Equals("true") ? 1 : 0;
			}
			else
			{
				if (name.Equals("mainsConnected"))
				{
					MainsConnected = value.Equals("true") ? 1 : 0;
				}
				else
				{
					if (name.Equals("batteryLevel"))
					{
						try
						{
							myBatteryLevel = (Convert.ToInt32(value));
						}
						catch (Exception)
						{
						}
					}
				}
			}
		}

		public virtual int MainsConnected
		{
			get
			{
				return myMainsConnected;
			}
			set
			{
				myMainsConnected = value;
				updateDisplay();
			}
		}


		public virtual int BatteryOK
		{
			get
			{
				return myBatteryOK;
			}
			set
			{
				myBatteryOK = value;
				updateDisplay();
			}
		}


		public virtual int BatteryLevel
		{
			get
			{
				return myBatteryLevel;
			}
			set
			{
				myBatteryLevel = value;
				updateDisplay();
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			res[0] = (sbyte)myMainsConnected;
			res[1] = (sbyte)myBatteryOK;
			res[2] = (sbyte)myBatteryLevel;
			return base.encode(res);
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];

			res[0] = (sbyte)myMainsConnected;
			res[1] = (sbyte)myBatteryOK;
			res[2] = (sbyte)myBatteryLevel;

			if (tail != null)
			{
				Array.Copy(tail, 0, res, DATA_SIZE, tail.Length);
			}

			return base.encode(res);
		}

		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myMainsConnected = Utils.byteToInt(buffer[myDataOffset++]);
					myBatteryOK = Utils.byteToInt(buffer[myDataOffset++]);
					myBatteryLevel = Utils.byteToInt(buffer[myDataOffset++]);
					mySize += DATA_SIZE;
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
			return base.ToString() + ", mainsConnected=" + (myMainsConnected != 0) + ", batteryOK=" + (myBatteryOK != 0) + ", batteryLevel=" + myBatteryLevel;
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

		//private class MyDisplay : BorderedFormPanel
		//{
		//	private readonly PowerStatus outerInstance;

		//	internal MyDisplay(PowerStatus outerInstance, object param)
		//	{
		//		this.outerInstance = outerInstance;
		//		try
		//		{
		//			add(new JLabel("Mains connected"));
		//			add(myMainsConnectedCB = new JCheckBox(""));
		//			myMainsConnectedCB.Enabled = false;

		//			add(new JLabel("Battery OK"));
		//			add(myBatteryOKCB = new JCheckBox(""));
		//			myBatteryOKCB.Enabled = false;

		//			add(new JLabel("Battery level"));
		//			add((myBatteryLevelM = new IntNameMapping(0, 255)).Viewer);
		//		}
		//		catch (IntNameMappingException e)
		//		{
		//			Fatal.fatalError(e);
		//		}

		//		updateDisplay();
		//	}

		//	internal JCheckBox myMainsConnectedCB;
		//	internal JCheckBox myBatteryOKCB;
		//	internal IntNameMapping myBatteryLevelM;
		//	internal int myMainsConnectedV = -1;
		//	internal int myBatteryOKV = -1;
		//	internal int myBatteryLevelV = -1;

		//	public virtual void updateDisplay()
		//	{
		//		try
		//		{
		//			if (myMainsConnectedV == -1 || myMainsConnectedV != outerInstance.myMainsConnected)
		//			{
		//				myMainsConnectedV = outerInstance.myMainsConnected;
		//				myMainsConnectedCB.Selected = myMainsConnectedV != 0;
		//			}

		//			if (myBatteryOKV == -1 || myBatteryOKV != outerInstance.myBatteryOK)
		//			{
		//				myBatteryOKV = outerInstance.myBatteryOK;
		//				myBatteryOKCB.Selected = myBatteryOKV != 0;
		//			}

		//			if (myBatteryLevelV == -1 || myBatteryLevelV != outerInstance.myBatteryLevel)
		//			{
		//				myBatteryLevelV = outerInstance.myBatteryLevel;
		//				myBatteryLevelM.Selected = myBatteryLevelV & 0x00ff;
		//			}
		//		}
		//		catch (IntNameMappingException e)
		//		{
		//			Fatal.fatalError(e);
		//		}
		//	}
		//} // end class MyDisplay
	} // end class PowerStatus

}
