using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlexiBarStub4.flexibar.bartools.util;
namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class PLCommStatus : HostCommStatus
	{
		public PLCommStatus() : base(PluginTypes.POWER_LINE_COMM)
		{
		}

		private int myMode; // BYTE
		private int myParamsValid; // BYTE
		private int myFaultReason; // BYTE
		private int[] myNeuronID = new int[] { 0, 0, 0, 0, 0, 0 }; // 6*BYTE
		private int mySWVersion; // BYTE
		private int myNFlashWrites; // WORD
		private static readonly int DATA_SIZE = (Limits.NEURON_ID_SIZE + 4) * Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD;

		public const int AWAITING_PARAMS_MODE = 0;
		public const int INIT_MODE = 1;
		public const int AWAITING_ACTIVE_MODE = 2;
		public const int ACTIVE_MODE = 3;
		public const int FAULTY_MODE = 4;

		// TODO Fault reasons
		public const int FR_NO_FAULT = 0;
		public const int FR_PLC_INIT = 1;

		private static readonly string[] modeNames = new string[] { "AWAITING_PARAMS", "INITIALIZING", "AWAITING_ACTIVE", "ACTIVE", "FAULTY" };

		public virtual string modeName(int mode)
		{
			string res = "???";
			if (0 <= mode && mode < modeNames.Length)
			{
				res = modeNames[mode];
			}
			return res;
		}

		private static readonly string[] faultNames = new string[] { "NO_FAULT", "PLC_INIT_FAULT" };

		public static string faultName(int fault)
		{
			string res = "???";
			if (0 <= fault && fault < faultNames.Length)
			{
				res = faultNames[fault];
			}
			return res;
		}

		public virtual void reset()
		{
			base.reset();
			setDefaults();
		}

		public virtual Status Status
		{
			set
			{
				base.Status = value;

				if (value is PLCommStatus)
				{
					PLCommStatus s = (PLCommStatus)value;
					Mode = s.Mode;
					ParamsValid = s.ParamsValid;
					FaultReason = s.FaultReason;
					NeuronID = s.NeuronID;
					SWVersion = s.SWVersion;
					NFlashWrites = s.NFlashWrites;
					updateDisplay();
					fireStatusChange();
				}
			}
		}

		public virtual void setDefaults()
		{
			Mode = AWAITING_PARAMS_MODE;
			ParamsValid = 0;
			FaultReason = FR_NO_FAULT;
			NeuronID = new int[Limits.NEURON_ID_SIZE];
			SWVersion = 0;
			NFlashWrites = 0;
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
				fireStatusChange();
			}
		}


		public virtual int ParamsValid
		{
			get
			{
				return myParamsValid;
			}
			set
			{
				myParamsValid = value;
				updateDisplay();
				fireStatusChange();
			}
		}


		public virtual int[] NeuronID
		{
			get
			{
				return myNeuronID;
			}
			set
			{
				myNeuronID = value;
				updateDisplay();
				fireStatusChange();
			}
		}


		public virtual int SWVersion
		{
			get
			{
				return mySWVersion;
			}
			set
			{
				mySWVersion = value;
				updateDisplay();
				fireStatusChange();
			}
		}


		public virtual int FaultReason
		{
			get
			{
				return myFaultReason;
			}
			set
			{
				myFaultReason = value;
				updateDisplay();
				fireStatusChange();
			}
		}


		public virtual int NFlashWrites
		{
			get
			{
				return myNFlashWrites;
			}
			set
			{
				myNFlashWrites = value;
			}
		}

		public static String convertNeuronIDFromIntToString(int[] address)
		{
			StringBuilder mac = new StringBuilder();
			int maxIndex = address.Length - 1;
			for (int i = 0; i < address.Length; i++)
			{
				int b = address[i];
				mac.Append(b.ToString("X"));
				if (i < maxIndex)
				{
					mac.Append(':');
				}
			}
			return mac.ToString();
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;

			res[offset++] = (sbyte)myMode;
			res[offset++] = (sbyte)myParamsValid;
			res[offset++] = (sbyte)myFaultReason;
			for (int i = 0; i < Limits.NEURON_ID_SIZE; i++)
			{
				Utils.intToBigEndian(myNeuronID[i], res, offset++, Limits.SIZEOF_BYTE);
			}
			res[offset++] = (sbyte)mySWVersion;
			Utils.intToBigEndian(myNFlashWrites, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			return base.encode(res);
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;

			res[offset++] = (sbyte)myMode;
			res[offset++] = (sbyte)myParamsValid;
			res[offset++] = (sbyte)myFaultReason;
			for (int i = 0; i < Limits.NEURON_ID_SIZE; i++)
			{
				Utils.intToBigEndian(myNeuronID[i], res, offset++, Limits.SIZEOF_BYTE);
			}
			res[offset++] = (sbyte)mySWVersion;
			Utils.intToBigEndian(myNFlashWrites, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			if (tail != null)
			{
				Array.Copy(tail, 0, res, offset, tail.Length);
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
					myMode = Utils.byteToInt(buffer[myDataOffset++]);
					myParamsValid = Utils.byteToInt(buffer[myDataOffset++]);
					myFaultReason = Utils.byteToInt(buffer[myDataOffset++]);
					for (int i = 0; i < Limits.NEURON_ID_SIZE; i++)
					{
						myNeuronID[i] = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
						myDataOffset += Limits.SIZEOF_BYTE;
					}
					mySWVersion = Utils.byteToInt(buffer[myDataOffset++]);
					myNFlashWrites = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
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
			string res = base.ToString() + ", mode=" + modeName(myMode) + ", paramsValid=" + (myParamsValid != 0) + ", faultReason=" + faultName(myFaultReason) + ")";

			string s = "";
			if (myNeuronID != null)
			{
				for (int i = 0; i < Limits.NEURON_ID_SIZE; i++)
				{
					s += (i == 0 ? "" : ":") + BinHex.showHexByte(myNeuronID[i]);
				}
				res += ", macAddress=" + s;
			}

			res += ", swVersion=" + mySWVersion;

			return res;
		}

		public virtual bool isSame(Status other)
		{
			return base.isSame(other) && myMode == ((PLCommStatus)other).Mode && myParamsValid == ((PLCommStatus)other).ParamsValid && myFaultReason == ((PLCommStatus)other).FaultReason && Array.Equals(myNeuronID, ((PLCommStatus)other).NeuronID) && mySWVersion == ((PLCommStatus)other).SWVersion;
		}

		//private JPanel myViewer;
		//protected internal MyDisplay myPLCommViewer;

		//public virtual void updateDisplay()
		//{
		//	if (myViewer != null)
		//	{
		//		myPLCommViewer.updateDisplay();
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
		//		myViewer.add(new JLabel("PLComm plugin"));
		//		myViewer.add(myPLCommViewer = new MyDisplay(this));
		//	}
		//	return myViewer;
		//}

		//protected internal class MyDisplay : BorderedFormPanel
		//{
		//	private readonly PLCommStatus outerInstance;

		//	internal MyDisplay(PLCommStatus outerInstance)
		//	{
		//		this.outerInstance = outerInstance;
		//		add(new JLabel("Mode"));
		//		add(myModeTF = new JTextField(16));
		//		myModeTF.Editable = false;

		//		add(new JLabel("Params valid"));
		//		add(myParamsValidCB = new JCheckBox(""));
		//		myParamsValidCB.Enabled = false;

		//		add(new JLabel("Fault reason"));
		//		add(myFaultReasonTF = new JTextField(16));
		//		myFaultReasonTF.Editable = false;

		//		add(new JLabel("Neuron ID"));
		//		add(myNeuronIDTF = new JTextField(16));
		//		myNeuronIDTF.Editable = false;

		//		add(new JLabel("SW version"));
		//		add(mySWVersionTF = new JTextField(16));
		//		mySWVersionTF.Editable = false;

		//		add(new JLabel("Flash writes"));
		//		add(myNFlashWritesTF = new JTextField(16));
		//		myNFlashWritesTF.Editable = false;

		//		updateDisplay();
		//	}

		//	internal JTextField myModeTF;
		//	internal JCheckBox myParamsValidCB;
		//	internal JTextField myFaultReasonTF;
		//	internal JTextField myNeuronIDTF;
		//	internal JTextField mySWVersionTF;
		//	internal JTextField myNFlashWritesTF;

		//	public virtual void updateDisplay()
		//	{
		//		myModeTF.Text = outerInstance.modeName(outerInstance.myMode);
		//		myParamsValidCB.Selected = outerInstance.myParamsValid != 0;
		//		myFaultReasonTF.Text = faultName(outerInstance.myFaultReason);

		//		string s = "";
		//		if (outerInstance.myNeuronID != null)
		//		{
		//			for (int i = 0; i < Limits.NEURON_ID_SIZE; i++)
		//			{
		//				s += (i == 0 ? "" : ":") + BinHex.showHexByte(outerInstance.myNeuronID[i]);
		//			}
		//			myNeuronIDTF.Text = s;
		//		}

		//		mySWVersionTF.Text = "" + outerInstance.mySWVersion;
		//		myNFlashWritesTF.Text = "" + outerInstance.myNFlashWrites;
		//	}
		//} // end class MyDisplay

	} // end class PLCommStatus

}
