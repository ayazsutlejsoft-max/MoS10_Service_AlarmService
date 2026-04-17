using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class CoaxCommStatus : HostCommStatus
	{
		public CoaxCommStatus() : base(PluginTypes.COAX_COMM)
		{
			//myLogger = Logger.getLogger(this.GetType().FullName);
		}

		private int mySignalStrength;
		private static int DATA_SIZE = 1 * Limits.SIZEOF_BYTE;
		public CoaxCommStatus(int pMessageCount, int pCrcErrorCount, int pGipTimeoutCount, int pSignalStrength, int pVersion) : base(PluginTypes.COAX_COMM)
		{
			myMessageCount = pMessageCount;
			myCrcErrorCount = pCrcErrorCount;
			myGipTimeoutCount = pGipTimeoutCount;
			mySignalStrength = pSignalStrength;
			myVersion = pVersion;
		}

		public virtual int SignalStrength
		{
			get
			{
				return mySignalStrength;
			}
			set
			{
				mySignalStrength = value;
				updateDisplay();
			}
		}


		public virtual void setDefaults()
		{
			SignalStrength = 0;
		}

		public virtual Status Status
		{
			set
			{
				base.Status = value;
				if (value is CoaxCommStatus)
				{
					CoaxCommStatus s = (CoaxCommStatus)value;

					SignalStrength = s.SignalStrength;
				}
			}
		}

		public virtual sbyte[] encode()
		{
			sbyte[] res = new sbyte[] { (sbyte)mySignalStrength };
			return base.encode(res);
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			res[0] = (sbyte)mySignalStrength;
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
					mySignalStrength = (((int)buffer[myDataOffset++]) & 0x00ff);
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
			string res = base.ToString();
			return res;
		}

		public virtual bool isSame(Status other)
		{
			return base.isSame(other) && mySignalStrength == ((CoaxCommStatus)other).SignalStrength;
		}

		//private JPanel myViewer;
		//private MyDisplay myCoaxCommViewer;

		//public virtual void updateDisplay()
		//{
		//	if (myViewer != null)
		//	{
		//		myCoaxCommViewer.updateDisplay();
		//		base.updateDisplay();
		//	}
		//}

		//public virtual JComponent getViewer(object param)
		//{
		//	if (myViewer == null)
		//	{
		//		myViewer = new BorderedFormPanel();
		//		myViewer.add(new JLabel("HostComm"));
		//		myViewer.add(base.getViewer(param));
		//		myViewer.add(new JLabel("CoaxComm"));
		//		myViewer.add(myCoaxCommViewer = new MyDisplay(this, param));
		//	}
		//	return myViewer;
		//}

		//private class MyDisplay : BorderedFormPanel
		//{
		//	private readonly CoaxCommStatus outerInstance;

		//	internal MyDisplay(CoaxCommStatus outerInstance, object param)
		//	{
		//		this.outerInstance = outerInstance;
		//		add(new JLabel("Signal strength"));
		//		add(mySignalStrengthTF = new JTextField(5));
		//		mySignalStrengthTF.Editable = false;

		//		updateDisplay();
		//	}

		//	internal JTextField mySignalStrengthTF;

		//	public virtual void updateDisplay()
		//	{
		//		mySignalStrengthTF.Text = "" + outerInstance.mySignalStrength;
		//	}
		//} // end class MyDisplay
	} // end class CoaxCommStatus

}
