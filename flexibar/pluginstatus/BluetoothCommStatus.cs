using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class BluetoothCommStatus : HostCommStatus
	{
		public BluetoothCommStatus() : base(PluginTypes.BLUETOOTH_COMM)
		{
		}

		public BluetoothCommStatus(int type) : base(type)
		{
		}

		private int myMode;
		private string myBDAddress;
		private string myKCSerialVer;
		public const int BD_ADDRESS_SIZE = 12;
		public const int VERSION_SIZE = 5;
		private const string ourEmptyBDAddress = "            ";
		private const string ourEmptyVersion = "     ";
		private static readonly int DATA_SIZE = Limits.SIZEOF_BYTE + BD_ADDRESS_SIZE + VERSION_SIZE;

		public override string ToString()
		{
			string res = base.ToString() + ", mode=" + getModeName(myMode) + ", bdAddress=" + myBDAddress + ", KCSerialVer=" + myKCSerialVer;

			return res;
		}

		public const int INIT_MODE = 0;
		public const int COMMAND_MODE = 1;
		public const int BYPASS_MODE = 2;
		public const int FAULTY_MODE = 3;
		public const int TESTING_MODE = 4;
		public const int NO_BD_ADDRESS_MODE = 5;

		public static readonly string[] modeNames = new string[] { "INIT", "COMMAND", "BYPASS", "FAULTY", "TESTING", "NO_BD_ADDRESS" };

        public BluetoothCommStatus(int pMode, String pBDAddress, String pKCSerialVer, int pVersion) :  base(PluginTypes.BLUETOOTH_COMM)
        {
           
            myMode = pMode;
            myBDAddress = pBDAddress;
            myKCSerialVer = pKCSerialVer;
            myVersion = pVersion;
        }

        public static string getModeName(int mode)
		{
			string res = "???";
			if (INIT_MODE <= mode && mode <= NO_BD_ADDRESS_MODE)
			{
				res = modeNames[mode];
			}
			return res;
		}

		public virtual void reset()
		{
			base.reset();

			Mode = INIT_MODE;
			BDAddress = ourEmptyBDAddress;
			KCSerialVer = ourEmptyVersion;
		}

		public virtual Status Status
		{
			set
			{
				base.Status = value;

				if (value is BluetoothCommStatus)
				{
					BluetoothCommStatus s = (BluetoothCommStatus)value;
					Mode = s.Mode;
					BDAddress = s.BDAddress;
					KCSerialVer = s.KCSerialVer;
				}
			}
		}

		public virtual void setDefaults()
		{
		}

		public virtual int Mode
		{
			get
			{
				return myMode;
			}
			set
			{
				myMode = value;
				updateDisplay();
			}
		}


		public virtual string BDAddress
		{
			get
			{
				if (string.ReferenceEquals(myBDAddress, null))
				{
					reset();
				}
				return myBDAddress;
			}
			set
			{
				myBDAddress = setLimitedString(value, ourEmptyBDAddress, BD_ADDRESS_SIZE);
				updateDisplay();
			}
		}


		public virtual string KCSerialVer
		{
			get
			{
				if (string.ReferenceEquals(myKCSerialVer, null))
				{
					reset();
				}
				return myKCSerialVer;
			}
			set
			{
				myKCSerialVer = setLimitedString(value, ourEmptyVersion, VERSION_SIZE);
				updateDisplay();
			}
		}


		private string setLimitedString(string inputStr, string defaultStr, int size)
		{
			string res = defaultStr;
			if (string.ReferenceEquals(res, null))
			{
				res = "";
			}
			else
			{
				if (string.ReferenceEquals(inputStr, null))
				{
					res = setLimitedString(defaultStr, defaultStr, size);
				}
				else
				{
					int i = 0;
					res = "";
					while (i < size)
					{
						if (i < inputStr.Length)
						{
							res += inputStr[i];
						}
						else
						{
							res += " ";
						}
						i++;
					}
				}
			}
			return res;
		}

		public override sbyte[] encode()
		{
			if (string.ReferenceEquals(myBDAddress, null) || string.ReferenceEquals(myKCSerialVer, null))
			{
				reset();
			}

			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;

			res[offset++] = (sbyte)myMode;
			Array.Copy(myBDAddress.GetBytes(), 0, res, offset, myBDAddress.Length);
			offset += myBDAddress.Length;
			Array.Copy(myKCSerialVer.GetBytes(), 0, res, offset, myKCSerialVer.Length);
			offset += myKCSerialVer.Length;

			return base.encode(res);
		}

		public override sbyte[] encode(sbyte[] tail)
		{
			if (string.ReferenceEquals(myBDAddress, null) || string.ReferenceEquals(myKCSerialVer, null))
			{
				reset();
			}

			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;

			res[offset++] = (sbyte)myMode;
			Array.Copy(myBDAddress.GetBytes(), 0, res, offset, myBDAddress.Length);
			offset += myBDAddress.Length;
			Array.Copy(myKCSerialVer.GetBytes(), 0, res, offset, myKCSerialVer.Length);
			offset += myKCSerialVer.Length;

			if (tail != null)
			{
				Array.Copy(tail, 0, res, offset, tail.Length);
			}

			return base.encode(res);
		}

		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myMode = Utils.byteToInt(buffer[myDataOffset++]);
					myBDAddress = StringHelper.NewString(buffer, myDataOffset, BD_ADDRESS_SIZE);
					myDataOffset += BD_ADDRESS_SIZE;
					myKCSerialVer = StringHelper.NewString(buffer, myDataOffset, VERSION_SIZE);
					myDataOffset += VERSION_SIZE;
					mySize += DATA_SIZE;
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}

		public override bool isSame(Status other)
		{
			return base.isSame(other) && myMode == ((BluetoothCommStatus)other).Mode && myBDAddress.Equals(((BluetoothCommStatus)other).BDAddress) && myKCSerialVer.Equals(((BluetoothCommStatus)other).KCSerialVer);
		}

		//private JPanel myViewer;
		//private MyDisplay myBluetooothViewer;

		//public virtual void updateDisplay()
		//{
		//	if (myViewer != null)
		//	{
		//		myBluetooothViewer.updateDisplay();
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
		//		myViewer.add(new JLabel("BluetoothComm"));
		//		myViewer.add(myBluetooothViewer = new MyDisplay(this, param));
		//	}
		//	return myViewer;
		//}

		//private class MyDisplay : BorderedFormPanel
		//{
		//	private readonly BluetoothCommStatus outerInstance;

		//	internal MyDisplay(BluetoothCommStatus outerInstance, object param)
		//	{
		//		this.outerInstance = outerInstance;
		//		add(new JLabel("Mode"));
		//		add(myModeTF = new JTextField(BD_ADDRESS_SIZE));
		//		myModeTF.Editable = false;

		//		add(new JLabel("BDAddress"));
		//		add(myBDAddressTF = new JTextField(BD_ADDRESS_SIZE));
		//		myBDAddressTF.Editable = false;

		//		add(new JLabel("KC Serial version"));
		//		add(myKCSerialVerTF = new JTextField(BD_ADDRESS_SIZE));
		//		myKCSerialVerTF.Editable = false;

		//		updateDisplay();
		//	}

		//	internal JTextField myModeTF;
		//	internal JTextField myBDAddressTF;
		//	internal JTextField myKCSerialVerTF;

		//	public virtual void updateDisplay()
		//	{
		//		myModeTF.Text = getModeName(outerInstance.myMode);
		//		myBDAddressTF.Text = outerInstance.myBDAddress;
		//		myKCSerialVerTF.Text = outerInstance.myKCSerialVer;
		//	}
		//} // end class MyDisplay
	} // end class BluetoothCommStatus

}
