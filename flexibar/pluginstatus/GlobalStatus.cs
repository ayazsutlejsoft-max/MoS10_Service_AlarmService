using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class GlobalStatus : Status
	{
		public GlobalStatus() : base(PluginTypes.GLOBAL)
		{
			//myLogger = Logger.getLogger(this.GetType().FullName);
		}

		private const int DATA_SIZE = 1;
		public const int COMM_IS_DOWN = 0;
		public const int COMM_IS_UP = 1;
		private int myHostCommIsUp = COMM_IS_UP;

        public GlobalStatus(int pHostCommIsUp, int pVersion) : base(PluginTypes.GLOBAL)
        {
            myVersion = pVersion;
            myHostCommIsUp = pHostCommIsUp;
        }

        public virtual Status Status
		{
			set
			{
				if (value is GlobalStatus)
				{
					GlobalStatus s = (GlobalStatus)value;
					HostCommIsUp = s.HostCommIsUp;
				}
			}
		}

		public virtual int HostCommIsUp
		{
			get
			{
				return myHostCommIsUp;
			}
			set
			{
				myHostCommIsUp = value;
				updateDisplay();
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			res[0] = (sbyte)myHostCommIsUp;
			return base.encode(res);
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];

			res[0] = (sbyte)myHostCommIsUp;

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
					myHostCommIsUp = (int)buffer[myDataOffset++];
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
			return base.ToString() + ", hostCommIsUp=" + (myHostCommIsUp != 0) + ")";
		}

		public virtual bool isSame(Status other)
		{
			return base.isSame(other) && myHostCommIsUp == ((GlobalStatus)other).HostCommIsUp;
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
		//	private readonly GlobalStatus outerInstance;

		//	internal MyDisplay(GlobalStatus outerInstance, object param)
		//	{
		//		this.outerInstance = outerInstance;
		//		add(new JLabel("Host comm status"));
		//		add(myHostCommIsUpTF = new JTextField(5));
		//		myHostCommIsUpTF.Editable = false;

		//		updateDisplay();
		//	}

		//	internal JTextField myHostCommIsUpTF;

		//	public virtual void updateDisplay()
		//	{
		//		myHostCommIsUpTF.Text = outerInstance.myHostCommIsUp == 0 ? "DOWN" : "UP";
		//	}
		//} // end class MyDisplay
	} // end class GlobalStatus

}
