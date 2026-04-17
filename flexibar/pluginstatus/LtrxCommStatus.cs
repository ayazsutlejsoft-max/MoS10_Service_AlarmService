using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using FlexiBarStub4.flexibar.bartools.util;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class LtrxCommStatus : HostCommStatus
	{
		public LtrxCommStatus(int type) : base(type)
		{
		}

		private int myMode;
		private int myIPAddress;
		private int[] myMACAddress = new int[] { 0, 0, 0, 0, 0, 0 };
		private int mySWVersion;
		private string myFileName = "??";
		private int myFaultReason;
		private const int MODE_SIZE = 1;
		private const int MAC_ADDRESS_SIZE = 6;
		private const int SW_VERSION_SIZE = 2;
		private const int FILE_NAME_SIZE = 2;
		private const int FAULT_REASON_SIZE = 1;
		private static readonly int DATA_SIZE = (MODE_SIZE + Limits.IP_ADDRESS_SIZE + MAC_ADDRESS_SIZE + SW_VERSION_SIZE + FILE_NAME_SIZE + FAULT_REASON_SIZE) * Limits.SIZEOF_BYTE;

		public const int AWAITING_PARAMS_MODE = 0;
		public const int INIT_MODE = 1;
		public const int AWAITING_ACTIVE_MODE = 2;
		public const int ACTIVE_MODE = 3;
		public const int FAULTY_MODE = 4;

		// Fault reasons
		public const int FR_NO_FAULT = 0;
		public const int FR_NO_YYY_PROMPT = 1; // Timeout while waiting for prompt after yyy.
		public const int FR_NO_ZZZ_PROMPT = 2; // Timeout while waiting for prompt after zzz.
		public const int FR_READ_TIMEOUT1 = 3; // Timeout while waiting for record after read command.
		public const int FR_READ_INVALID_REC = 4; // Record read not valid.
		public const int FR_READ_TIMEOUT2 = 5; // Timeout waiting for prompt after record read.
		public const int FR_WRITE_TIMEOUT = 6; // Timeout waiting for prompt after record write.
		public const int FR_MAC_TIMEOUT = 7; // Timeout waiting for MAC after zzz reset.
		public const int FR_IP_TIMEOUT = 8; // Timeout waiting for IP after zzz reset.
		public const int FR_ACTIVE_TIMEOUT = 9; // Timeout waiting for active mode after reset.
		public const int FR_N_REASONS = 10;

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

		private static readonly string[] faultNames = new string[] { "NO_FAULT", "NO_YYY_PROMPT", "NO_ZZZ_PROMPT", "READ_TIMEOUT1", "READ_INVALID_REC", "READ_TIMEOUT2", "WRITE_TIMEOUT", "MAC_TIMEOUT", "IP_TIMEOUT", "ACTIVE_TIMEOUT" };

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

				if (value is LtrxCommStatus)
				{
					LtrxCommStatus s = (LtrxCommStatus)value;
					Mode = s.Mode;
					IPAddress = s.IPAddress;
					MACAddress = s.MACAddress;
					SWVersion = s.SWVersion;
					FileName = s.FileName;
					FaultReason = s.FaultReason;
					updateDisplay();
					fireStatusChange();
				}
			}
		}
		public virtual void setDefaults()
		{
			Mode = AWAITING_PARAMS_MODE;
			IPAddress = 0;
			MACAddress = new int[MAC_ADDRESS_SIZE];
			SWVersion = 0;
			FileName = StringHelper.NewString(new sbyte[] { (sbyte)0, (sbyte)0 });
			FaultReason = FR_NO_FAULT;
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

		public virtual int IPAddress
		{
			get
			{
				return myIPAddress;
			}
			set
			{
				myIPAddress = value;
				updateDisplay();
				fireStatusChange();
			}
		}
		public virtual string FileName
		{
			get
			{
				return myFileName;
			}
			set
			{
				myFileName = value;
				updateDisplay();
				fireStatusChange();
			}
		}
		public virtual int[] MACAddress
		{
			get
			{
				return myMACAddress;
			}
			set
			{
				myMACAddress = value;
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

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;

			res[offset++] = (sbyte)myMode;
			Utils.intToBigEndian(myIPAddress, res, offset, Limits.IP_ADDRESS_SIZE);
			offset += Limits.IP_ADDRESS_SIZE;
			for (int i = 0; i < MAC_ADDRESS_SIZE; i++)
			{
				Utils.intToBigEndian(myMACAddress[i], res, offset++, Limits.SIZEOF_BYTE);
			}
			Utils.intToLittleEndian(mySWVersion, res, offset, SW_VERSION_SIZE);
			offset += SW_VERSION_SIZE;
			Array.Copy(myFileName.GetBytes(), 0, res, offset, FILE_NAME_SIZE);
			offset += FILE_NAME_SIZE;
			res[offset++] = (sbyte)myFaultReason;
			return base.encode(res);
		}
		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;

			res[offset++] = (sbyte)myMode;
			Utils.intToBigEndian(myIPAddress, res, offset, Limits.IP_ADDRESS_SIZE);
			offset += Limits.IP_ADDRESS_SIZE;
			for (int i = 0; i < MAC_ADDRESS_SIZE; i++)
			{
				Utils.intToBigEndian(myMACAddress[i], res, offset++, Limits.SIZEOF_BYTE);
			}
			Utils.intToLittleEndian(mySWVersion, res, offset, SW_VERSION_SIZE);
			offset += SW_VERSION_SIZE;
			Array.Copy(myFileName.GetBytes(), 0, res, offset, FILE_NAME_SIZE);
			offset += FILE_NAME_SIZE;
			res[offset++] = (sbyte)myFaultReason;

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
					myIPAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.IP_ADDRESS_SIZE);
					myDataOffset += Limits.IP_ADDRESS_SIZE;
					for (int i = 0; i < MAC_ADDRESS_SIZE; i++)
					{
						myMACAddress[i] = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
						myDataOffset += Limits.SIZEOF_BYTE;
					}
					mySWVersion = Utils.littleEndianToInt(buffer, myDataOffset, SW_VERSION_SIZE);
					myDataOffset += SW_VERSION_SIZE;
					if (buffer[myDataOffset] != 0 && buffer[myDataOffset + 1] != 0)
					{
						myFileName = StringHelper.NewString(buffer, myDataOffset, FILE_NAME_SIZE);
					}
					myDataOffset += FILE_NAME_SIZE;
					myFaultReason = Utils.byteToInt(buffer[myDataOffset++]);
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
			string res = base.ToString() + ", mode=" + modeName(myMode);

			sbyte[] ipAddressBytes = new sbyte[Limits.IP_ADDRESS_SIZE];
			Utils.intToBigEndian(myIPAddress, ipAddressBytes, 0, Limits.IP_ADDRESS_SIZE);
			try
			{
				//res += ", ipAddress=" + IPEndPoint.getByAddress(ipAddressBytes).ToString().Substring(1);
				//commented for now need to make changes to address this 12/07/2022
			}
			catch (Exception)
			{
				res += ", ipAddress=???.???.???.???";
			}

			string s = "";
			if (myMACAddress != null)
			{
				for (int i = 0; i < MAC_ADDRESS_SIZE; i++)
				{
					s += (i == 0 ? "" : ":") + BinHex.showHexByte(myMACAddress[i]);
				}
				res += ", macAddress=" + s;
			}

			s = FlexiBarStub4.flexibar.bartools.util.BinHex.showHexByte((mySWVersion >> 8) & 0x00ff);
			s += ".";
			s += BinHex.showHexByte(mySWVersion);
			res += ", swVersion=" + s;

			res += ", fileName=" + (string.ReferenceEquals(myFileName, null) ? "??" : myFileName);

			res += ", faultReason=" + faultName(myFaultReason) + ")";

			return res;
		}

		public virtual bool isSame(Status other)
		{
			return base.isSame(other) && myMode == ((LtrxCommStatus)other).Mode && myIPAddress == ((LtrxCommStatus)other).IPAddress && Array.Equals(myMACAddress, ((LtrxCommStatus)other).MACAddress) && mySWVersion == ((LtrxCommStatus)other).SWVersion && myFileName.Equals(((LtrxCommStatus)other).FileName) && myFaultReason == ((LtrxCommStatus)other).FaultReason;
		}

		//private JPanel myViewer;
		//protected internal MyDisplay myLtrxViewer;

		//public virtual void updateDisplay()
		//{
		//	if (myViewer != null)
		//	{
		//		myLtrxViewer.updateDisplay();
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
		//		myViewer.add(new JLabel("IPComm"));
		//		myViewer.add(myLtrxViewer = new MyDisplay(this));
		//	}
		//	return myViewer;
		//}

		//protected internal class MyDisplay : BorderedFormPanel
		//{
		//	private readonly LtrxCommStatus outerInstance;

		//	internal MyDisplay(LtrxCommStatus outerInstance)
		//	{
		//		this.outerInstance = outerInstance;
		//		add(new JLabel("Mode"));
		//		add(myModeTF = new JTextField(16));
		//		myModeTF.Editable = false;

		//		add(new JLabel("IP address"));
		//		add(myIPAddressTF = new JTextField(16));
		//		myIPAddressTF.Editable = false;

		//		add(new JLabel("MAC address"));
		//		add(myMACAddressTF = new JTextField(16));
		//		myMACAddressTF.Editable = false;

		//		add(new JLabel("SW version"));
		//		add(mySWVersionTF = new JTextField(16));
		//		mySWVersionTF.Editable = false;

		//		add(new JLabel("TFTP file"));
		//		add(myFileNameTF = new JTextField(16));
		//		myFileNameTF.Editable = false;

		//		add(new JLabel("Fault reason"));
		//		add(myFaultReasonTF = new JTextField(16));
		//		myFaultReasonTF.Editable = false;

		//		updateDisplay();
		//	}

		//	internal JTextField myModeTF;
		//	internal JTextField myIPAddressTF;
		//	internal JTextField myMACAddressTF;
		//	internal JTextField mySWVersionTF;
		//	internal JTextField myFileNameTF;
		//	internal JTextField myFaultReasonTF;

		//	public virtual void updateDisplay()
		//	{
		//		myModeTF.Text = outerInstance.modeName(outerInstance.myMode);

		//		sbyte[] ipAddressBytes = new sbyte[Limits.IP_ADDRESS_SIZE];
		//		Utils.intToBigEndian(outerInstance.myIPAddress, ipAddressBytes, 0, Limits.IP_ADDRESS_SIZE);
		//		try
		//		{
		//			myIPAddressTF.Text = InetAddress.getByAddress(ipAddressBytes).ToString().Substring(1);
		//		}
		//		catch (Exception)
		//		{
		//			// TODO: handle exception
		//		}

		//		string s = "";
		//		if (outerInstance.myMACAddress != null)
		//		{
		//			for (int i = 0; i < MAC_ADDRESS_SIZE; i++)
		//			{
		//				s += (i == 0 ? "" : ":") + BinHex.showHexByte(outerInstance.myMACAddress[i]);
		//			}
		//			myMACAddressTF.Text = s;
		//		}

		//		s = BinHex.showHexByte((outerInstance.mySWVersion >> 8) & 0x00ff);
		//		s += ".";
		//		s += BinHex.showHexByte(outerInstance.mySWVersion);
		//		mySWVersionTF.Text = s;

		//		myFileNameTF.Text = string.ReferenceEquals(outerInstance.myFileName, null) ? "??" : outerInstance.myFileName;

		//		myFaultReasonTF.Text = faultName(outerInstance.myFaultReason);
		//	}
		//} // end class MyDisplay

	} // end class LtrxCommStatus

}

