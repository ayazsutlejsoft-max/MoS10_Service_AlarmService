using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class SafeStatus : Status
	{
		public SafeStatus() : base(PluginTypes.SAFE)
		{
			//myLogger = Logger.getLogger(this.GetType().FullName);
		}

		private int myConnected;
		private int myLocked;
		private const int DATA_SIZE = 2;

		public virtual Status Status
		{
			set
			{
				if (value is SafeStatus)
				{
					SafeStatus s = (SafeStatus)value;

					Connected = s.Connected;
					Locked = s.Locked;
				}
			}
		}

		public virtual int Connected
		{
			get
			{
				return myConnected;
			}
			set
			{
				myConnected = value;
				updateDisplay();
			}
		}


		public virtual int Locked
		{
			get
			{
				return myLocked;
			}
			set
			{
				myLocked = value;
				updateDisplay();
			}
		}


		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			res[0] = (sbyte)myConnected;
			res[1] = (sbyte)myLocked;
			return base.encode(res);
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];

			res[0] = (sbyte)myConnected;
			res[1] = (sbyte)myLocked;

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
					Connected = buffer[myDataOffset++];
					Locked = buffer[myDataOffset++];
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
			return base.ToString() + ", myConnected=" + (myConnected != 0) + ", myLocked=" + (myLocked != 0) + ")";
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
		//	private readonly SafeStatus outerInstance;

		//	internal MyDisplay(SafeStatus outerInstance, object param)
		//	{
		//		this.outerInstance = outerInstance;
		//		add(new JLabel("Connected"));
		//		add(myConnectedCB = new JCheckBox(""));
		//		myConnectedCB.Enabled = false;

		//		add(new JLabel("Locked"));
		//		add(myLockedCB = new JCheckBox(""));
		//		myLockedCB.Enabled = false;

		//		updateDisplay();
		//	}

		//	internal JCheckBox myConnectedCB;
		//	internal JCheckBox myLockedCB;
		//	internal int myConnectedV = -1;
		//	internal int myLockedV = -1;

		//	public virtual void updateDisplay()
		//	{
		//		if (myConnectedV == -1 || myConnectedV != outerInstance.myConnected)
		//		{
		//			myConnectedV = outerInstance.myConnected;
		//			myConnectedCB.Selected = myConnectedV != 0;
		//		}

		//		if (myLockedV == -1 || myLockedV != outerInstance.myLocked)
		//		{
		//			myLockedV = outerInstance.myLocked;
		//			myLockedCB.Selected = myLockedV != 0;
		//		}
		//	}
		//} // end class MyDisplay
	} // end class SafeStatus

}
