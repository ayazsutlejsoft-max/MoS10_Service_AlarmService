using System;
using System.Text;



namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>
    /// This command request to a LMX9830-based Bluetooth plugin set its BDAddress to the specified value.
    /// </summary>
    public class SetBluetoothAddressCmd : SmallCmd<SetBluetoothAddressReply>
	{
		public SetBluetoothAddressCmd() : base(MesgTypes.SET_BLUETOOTH_ADDRESS)
		{
		}

		public SetBluetoothAddressCmd(string bdAddress) : this()
		{
			BDAddress = bdAddress;
		}

		private const int LMX_BD_ADDRESS_SIZE = 6;
		private const int DATA_SIZE = LMX_BD_ADDRESS_SIZE;
		private string myBDAddress;

		public virtual string BDAddress
		{
			get
			{
				return myBDAddress;
			}
			set
			{
				int i = 0;
				StringBuilder sb = new StringBuilder();
				while (i < value.Length)
				{
					sb.Append(value[i++]);
				}
				while (i++ < LMX_BD_ADDRESS_SIZE * 2)
				{
					sb.Append('0');
				}
				myBDAddress = sb.ToString();
			}
		}


		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0, v;
			for (int i = 0; i < LMX_BD_ADDRESS_SIZE * 2; i += 2)
			{
				try
				{
					string s = "0x00" + myBDAddress.Substring(i, 2);					
					v =(Char)(Convert.ToInt32(s));
					res[offset++] = unchecked((sbyte)(v & 0x00ff));
				}
				catch (System.FormatException e)
				{
					//console.WriteLine(e.ToString());
					//console.Write(e.StackTrace);
				}
			}
			return base.encode(res);
		}


//ORIGINAL LINE: @Override public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					StringBuilder sb = new StringBuilder();
					for (int i = 0; i < DATA_SIZE; i++)
					{
						sb.Append(string.Format("{0:X2}", buffer[myDataOffset + i]));
					}
					myBDAddress = sb.ToString();
					myDataOffset += DATA_SIZE;
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}

	} // end class SetBluetoothAddressCmd

}