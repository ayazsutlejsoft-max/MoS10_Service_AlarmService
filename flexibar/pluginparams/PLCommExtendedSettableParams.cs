using FlexiBarStub4.flexibar.mesgs;
using System;

namespace FlexiBarStub4.flexibar.pluginparams
{


    /// RD - 12/08/2022        

    /// <summary>
    /// The extended settable params for the PLComm plugin are needed because of the way that the base station sees
    /// this plugin. Namely, it seems to be like an IPComm type of plugin.
    /// To provide for this, the base station will use this extended settable params for such plugins.
    /// The GET_PARAMS and SET_PARAMS commands sent to the plugin will be changed by the PLAP through which they pass:
    /// <pre>
    /// 1. GET_PARAMS - the PLAP adds the extended data to the PLCommSettableParams, using its own GatewayIP, HostBits,
    ///                 HostIP and HOstPort values.
    /// 2. SET_PARAMS - the PLAP extracts and applies the extended values, then passes on PLCommSettableParams to the plugin. 
    /// </pre> 
    
    /// 
    /// </summary>
    public class PLCommExtendedSettableParams : PLCommSettableParams
	{
		public PLCommExtendedSettableParams() : base()
		{
			setDefaults();
		}

		public PLCommExtendedSettableParams(int version) : base(version)
		{
			setDefaults();
		}

		private int myNHostBits;
		private int myGatewayIPAddress;
		private int myHostIPAddress;
		private int myHostPortNumber;
		private static readonly int DATA_SIZE = 2 * Limits.IP_ADDRESS_SIZE + Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD;

		private static string[] varNames = new string[] {"NHostBits", "GatewayIPAddress", "HostIPAddress", "HostPortNumber"};

		// Default values.
		private const int HOST_N_BITS = 0;
		private const int GATEWAY_IP_ADDRESS = 0;
		private const int HOST_IP_ADDRESS = 0;
		private const int HOST_PORT_NUMBER = 0;

		public override void setDefaults()
		{
			base.setDefaults();
			NHostBits = HOST_N_BITS;
			GatewayIPAddress = GATEWAY_IP_ADDRESS;
			HostIPAddress = HOST_IP_ADDRESS;
			HostPortNumber = HOST_PORT_NUMBER;
			fireParameterChange();
			updateDisplay();
		}

		public void setParams(SettableParams @params)
		{
			base.setParams(@params);
			if (@params is PLCommExtendedSettableParams)
				{
					PLCommExtendedSettableParams p = (PLCommExtendedSettableParams) @params;
					myNHostBits = p.NHostBits;
					myGatewayIPAddress = p.GatewayIPAddress;
					myHostIPAddress = p.HostIPAddress;
					myHostPortNumber = p.HostPortNumber;
					fireParameterChange();
					updateDisplay();
				}
			}
		

		public virtual int NHostBits
		{
			get
			{
				return myNHostBits;
			}
			set
			{
				myNHostBits = value;
			}
		}


		public virtual int GatewayIPAddress
		{
			get
			{
				return myGatewayIPAddress;
			}
			set
			{
				myGatewayIPAddress = value;
			}
		}


		public virtual int HostIPAddress
		{
			get
			{
				return myHostIPAddress;
			}
			set
			{
				myHostIPAddress = value;
			}
		}


		public virtual int HostPortNumber
		{
			get
			{
				return myHostPortNumber;
			}
			set
			{
				myHostPortNumber = value;
			}
		}


		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToLittleEndian(myNHostBits, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myGatewayIPAddress, res, offset, Limits.IP_ADDRESS_SIZE);
			offset += Limits.IP_ADDRESS_SIZE;
			Utils.intToBigEndian(myHostIPAddress, res, offset, Limits.IP_ADDRESS_SIZE);
			offset += Limits.IP_ADDRESS_SIZE;
			Utils.intToBigEndian(myHostPortNumber, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			return base.encode(res);
		}

		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;
			Utils.intToLittleEndian(myNHostBits, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myGatewayIPAddress, res, offset, Limits.IP_ADDRESS_SIZE);
			offset += Limits.IP_ADDRESS_SIZE;
			Utils.intToBigEndian(myHostIPAddress, res, offset, Limits.IP_ADDRESS_SIZE);
			offset += Limits.IP_ADDRESS_SIZE;
			Utils.intToBigEndian(myHostPortNumber, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			if (tail != null && tail.Length > 0)
			{
				Array.Copy(tail,0,res,offset,tail.Length);
			}
			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myNHostBits = Utils.byteToInt(buffer[myDataOffset++]);
					myGatewayIPAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.IP_ADDRESS_SIZE);
					myDataOffset += Limits.IP_ADDRESS_SIZE;
					myHostIPAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.IP_ADDRESS_SIZE);
					myDataOffset += Limits.IP_ADDRESS_SIZE;
					myHostPortNumber = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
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

		public override void setParam(string name, string value)
		{
			base.setParam(name, value);

			int val = Utils.intFromString(value);
			foreach (string varName in varNames)
			{
				try
				{
					System.Reflection.FieldInfo f = this.GetType().GetField("my" + varName);
					if (f != null)
					{
						f.SetValue(this, val);
					}
				}
				catch (Exception)
				{
				}
			}
		}


		public override string ToString()
		{
			string res = base.ToString();
			foreach (string varName in varNames)
			{
				try
				{
					System.Reflection.FieldInfo f = this.GetType().GetField("my" + varName);
					if (f != null)
					{
						string varName1 = varName.Substring(0,1).ToLower() + varName.Substring(1);
						res += ", " + varName1 + "=" + f.GetValue(this);
					}
				}
				catch (Exception)
				{
				}
			}
			return res;
		}

		public override bool isSame(SettableParams other)
		{
			bool res = base.isSame(other);
			if (res)
			{
				foreach (string varName in varNames)
				{
					try
					{
						System.Reflection.FieldInfo f1 = this.GetType().GetField("my" + varName);
						System.Reflection.FieldInfo f2 = other.GetType().GetField("my" + varName);
						if (f1.GetValue(this) != f2.GetValue(other))
						{
							res = false;
							break;
						}
					}
					catch (Exception)
					{
						res = false;
						break;
					}
				}
			}
			return res;
		}
	} // class PLCommExtendedSettableParams

}