using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class WiPortCommStatus : LtrxCommStatus
	{
		public WiPortCommStatus() : base(PluginTypes.WIPORT_COMM)
		{
		}

		public WiPortCommStatus(int type) : base(type)
		{
		}

		private int myParamsValid;
		private static readonly int DATA_SIZE = Limits.SIZEOF_BYTE;

		//private JCheckBox myParamsValidCB;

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
			}
		}


		public virtual Status Status
		{
			set
			{
				if (value is WiPortCommStatus)
				{
					WiPortCommStatus s = (WiPortCommStatus)value;
					myParamsValid = s.ParamsValid;
				}
				base.Status = value;
			}
		}

		public override sbyte[] encode()
		{
			return base.encode(new sbyte[] { (sbyte)myParamsValid });
		}

		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myParamsValid = Utils.byteToInt(buffer[myDataOffset++]);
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
			return base.ToString() + ", paramsValid=" + (myParamsValid != 0) + ")";
		}

		public virtual bool isSame(Status other)
		{
			return base.isSame(other) && myParamsValid == ((WiPortCommStatus)other).ParamsValid;
		}

		//public virtual void updateDisplay()
		//{
		//	base.updateDisplay();
		//	if (myParamsValidCB != null)
		//	{
		//		myParamsValidCB.Selected = myParamsValid != 0;
		//	}
		//}

		//public virtual JComponent getViewer(object param)
		//{
		//	JComponent res = base.getViewer(param);
		//	if (myLtrxViewer != null && myParamsValidCB == null)
		//	{
		//		myLtrxViewer.add(new JLabel("Stored Wifi params valid"));
		//		myLtrxViewer.add(myParamsValidCB = new JCheckBox(""));
		//		myParamsValidCB.Enabled = false;
		//	}
		//	return res;
		//}
	} // end class WiPortCommStatus

}
