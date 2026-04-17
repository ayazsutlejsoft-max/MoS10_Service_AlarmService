using FlexiBarStub4.utility;
using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class PLCommExtendedStatus : PLCommStatus
	{
		public PLCommExtendedStatus() : base()
		{
			setDefaults();
		}

		private int myPlapIPAddress;
		private int myPlapPortNumber;
		private int[] myPlapNeuronID;
		private static readonly int DATA_SIZE = Limits.IP_ADDRESS_SIZE + Limits.MAC_ADDRESS_SIZE + Limits.SIZEOF_WORD;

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

				if (value is PLCommExtendedStatus)
				{
					PLCommExtendedStatus s = (PLCommExtendedStatus)value;
					PlapIPAddress = s.PlapIPAddress;
					PlapPortNumber = s.PlapPortNumber;
					PlapNeuronID = s.PlapNeuronID;
					//updateDisplay();
					//fireStatusChange();
				}
			}
		}

		public virtual void setDefaults()
		{
			base.setDefaults();
			PlapIPAddress = 0;
			PlapPortNumber = 0;
			PlapNeuronID = new int[Limits.MAC_ADDRESS_SIZE];
		}

		public virtual int PlapIPAddress
		{
			get
			{
				return myPlapIPAddress;
			}
			set
			{
				myPlapIPAddress = value;
			}
		}


		public virtual int PlapPortNumber
		{
			get
			{
				return myPlapPortNumber;
			}
			set
			{
				myPlapPortNumber = value;
			}
		}


		public virtual int[] PlapNeuronID
		{
			get
			{
				return myPlapNeuronID;
			}
			set
			{
				myPlapNeuronID = value;
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian(myPlapIPAddress, res, offset++, Limits.IP_ADDRESS_SIZE);
			offset += Limits.IP_ADDRESS_SIZE;
			Utils.intToBigEndian(myPlapPortNumber, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			for (int i = 0; i < Limits.MAC_ADDRESS_SIZE; i++)
			{
				Utils.intToBigEndian(myPlapNeuronID[i], res, offset++, Limits.SIZEOF_BYTE);
			}
			return base.encode(res);
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;
			Utils.intToBigEndian(myPlapIPAddress, res, offset++, Limits.IP_ADDRESS_SIZE);
			offset += Limits.IP_ADDRESS_SIZE;
			Utils.intToBigEndian(myPlapPortNumber, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			for (int i = 0; i < Limits.MAC_ADDRESS_SIZE; i++)
			{
				Utils.intToBigEndian(myPlapNeuronID[i], res, offset++, Limits.SIZEOF_BYTE);
			}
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
					myPlapIPAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.IP_ADDRESS_SIZE);
					myDataOffset += Limits.IP_ADDRESS_SIZE;
					myPlapPortNumber = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
					for (int i = 0; i < Limits.MAC_ADDRESS_SIZE; i++)
					{
						myPlapNeuronID[i] = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
						myDataOffset += Limits.SIZEOF_BYTE;
					}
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
			return base.ToString() + ", plapIPAddress=" + Formats.ipAddressToString(myPlapIPAddress) + ", plapPortNumber=" + string.Format("{0:D}", myPlapPortNumber) + ", plapNeuronID=" + Formats.macAddressToString(myPlapNeuronID);
		}

		private bool isSame(int[] a, int[] b)
		{
			bool res = (a.Length == b.Length);
			if (res)
			{
				for (int i = 0; i < a.Length; i++)
				{
					if (a[i] != b[i])
					{
						res = false;
						break;
					}
				}
			}
			return res;
		}

		public virtual bool isSame(Status other)
		{
			return base.isSame(other) && myPlapPortNumber == ((PLCommExtendedStatus)other).PlapPortNumber && myPlapIPAddress == ((PLCommExtendedStatus)other).PlapIPAddress && isSame(myPlapNeuronID, ((PLCommExtendedStatus)other).PlapNeuronID);
		}

		//private JComponent myViewer;
		//protected internal MyDisplay myPLCommExtendedViewer;

		//public virtual void updateDisplay()
		//{
		//	if (myViewer != null)
		//	{
		//		myPLCommExtendedViewer.updateDisplay();
		//		base.updateDisplay();
		//	}
		//}

		//public virtual JComponent getViewer(object param)
		//{
		//	if (myViewer == null)
		//	{
		//		myViewer = base.getViewer(param);
		//		myViewer.add(new JLabel("PLAP"));
		//		myViewer.add(myPLCommExtendedViewer = new MyDisplay(this));
		//	}
		//	return myViewer;
		//}

		//protected internal class MyDisplay : BorderedFormPanel
		//{
		//	private readonly PLCommExtendedStatus outerInstance;

		//	internal MyDisplay(PLCommExtendedStatus outerInstance)
		//	{
		//		this.outerInstance = outerInstance;
		//		add(new JLabel("IP address"));
		//		add(myPlapIPAddressTF = new JTextField(16));
		//		myPlapIPAddressTF.Editable = false;

		//		add(new JLabel("Port number"));
		//		add(myPlapPortNumberTF = new JTextField(16));
		//		myPlapPortNumberTF.Editable = false;

		//		add(new JLabel("Neuron ID"));
		//		add(myPlapNeuronIDTF = new JTextField(16));
		//		myPlapNeuronIDTF.Editable = false;

		//		updateDisplay();
		//	}

		//	//internal JTextField myPlapIPAddressTF;
		//	//internal JTextField myPlapPortNumberTF;
		//	//internal JTextField myPlapNeuronIDTF;

		//	//public virtual void updateDisplay()
		//	//{
		//	//	myPlapIPAddressTF.Text = Formats.ipAddressToString(outerInstance.myPlapIPAddress);
		//	//	myPlapPortNumberTF.Text = "" + outerInstance.myPlapPortNumber;
		//	//	myPlapNeuronIDTF.Text = Formats.macAddressToString(outerInstance.myPlapNeuronID);
		//	//}
		//} // end class MyDisplay

	} // end class PLCommStatus

}
