using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Net;

namespace FlexiBarStub4.flexibar.pluginparams
{


    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public abstract class LtrxCommSettableParams : SettableParams
	{
		public LtrxCommSettableParams(int type) : base(type)
		{
			setDefaults();
		}

		public LtrxCommSettableParams(int type, int version) : base(type,version)
		{
			setDefaults();
		}

		public LtrxCommSettableParams(int type, int size, int version, int hostCommTimeout, int hostCommFailTime, int eventPollTime, int hostIPAddress, int hostPort, int registerPeriod) : this(type,size,version,hostCommTimeout,hostCommFailTime, eventPollTime,hostIPAddress,hostPort,registerPeriod,0,0,0,0)
		{
		}

		public LtrxCommSettableParams(int type, int size, int version, int hostCommTimeout, int hostCommFailTime, int eventPollTime, int hostIPAddress, int hostPort, int registerPeriod, int pluginIPAddress, int hostNBits, int gatewayIPAddress, int securityEnables) : base(type,version)
		{
			mySize = size;
			myHostCommTimeout = hostCommTimeout;
			myHostCommFailTime = hostCommFailTime;
			myEventPollTime = eventPollTime;
			myHostIPAddress = hostIPAddress;
			myHostPort = hostPort;
			myRegisterPeriod = registerPeriod;
			myPluginIPAddress = pluginIPAddress;
			myHostNBits = hostNBits;
			myGatewayIPAddress = gatewayIPAddress;
			mySecurityEnables = securityEnables;
		}

		// For all versions
		private int myHostCommTimeout;
		private int myHostCommFailTime;
		private int myEventPollTime;
		private int myHostIPAddress;
		private int myHostPort;
		private int myRegisterPeriod;
		private static readonly int DATA_SIZE1 = 4 * Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD + 1 * Limits.SIZEOF_LONG;
		private const int EVENT_POLL_TIME = 10;
		private const int REGISTER_PERIOD = 10;

		// For versions >= 9
		private int myPluginIPAddress;
		private int myHostNBits;
		private int myGatewayIPAddress;
		private int mySecurityEnables;
		private static readonly int DATA_SIZE2 = DATA_SIZE1 + 2 * Limits.SIZEOF_BYTE + 2 * Limits.SIZEOF_LONG;

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}

		public virtual bool CommFailNeeded
		{
			get
			{
				return true;
			}
		}

		public override void setDefaults()
		{
			base.setDefaults();
			HostCommTimeout = 10; // Unit = 0.1s; that is, 1s
			HostCommFailTime = 0;
			EventPollTime = EVENT_POLL_TIME;
			HostIPAddress = 0;
			HostPort = 0;
			RegisterPeriod = REGISTER_PERIOD;
			PluginIPAddress = 0;
			HostNBits = 0;
			GatewayIPAddress = 0;
			SecurityEnables = 0;
			fireParameterChange();
			updateDisplay();
		}

		public void setParams(SettableParams @Params)	
		{
			
				base.setParams(@Params);
				if (@Params is LtrxCommSettableParams)
				{
					LtrxCommSettableParams p = (LtrxCommSettableParams)@Params;
					myHostCommTimeout = p.HostCommTimeout;
					myHostCommFailTime = p.HostCommFailTime;
					myEventPollTime = p.EventPollTime;
					myHostIPAddress = p.HostIPAddress;
					myHostPort = p.HostPort;
					myRegisterPeriod = p.RegisterPeriod;
					myPluginIPAddress = p.PluginIPAddress;
					myHostNBits = p.HostNBits;
					myGatewayIPAddress = p.GatewayIPAddress;
					mySecurityEnables = p.SecurityEnables;
					fireParameterChange();
					updateDisplay();
				}
			
		}

		public virtual int HostCommTimeout
		{
			get
			{
				return myHostCommTimeout;
			}
			set
			{
				myHostCommTimeout = value;
			}
		}


		public virtual int HostCommFailTime
		{
			get
			{
				return myHostCommFailTime;
			}
			set
			{
				myHostCommFailTime = value;
			}
		}


		public virtual int EventPollTime
		{
			get
			{
				return myEventPollTime;
			}
			set
			{
				myEventPollTime = value;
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


		public virtual int HostPort
		{
			get
			{
				return myHostPort;
			}
			set
			{
				myHostPort = value;
			}
		}


		public virtual int RegisterPeriod
		{
			get
			{
				return myRegisterPeriod;
			}
			set
			{
				myRegisterPeriod = value;
			}
		}


		public virtual int PluginIPAddress
		{
			get
			{
				return myPluginIPAddress;
			}
			set
			{
				myPluginIPAddress = value;
			}
		}


		public virtual int HostNBits
		{
			get
			{
				return myHostNBits;
			}
			set
			{
				myHostNBits = value;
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


		public virtual int SecurityEnables
		{
			get
			{
				return mySecurityEnables;
			}
			set
			{
				mySecurityEnables = value;
			}
		}


		private int DataSize
		{
			get
			{
				int res = Version < 9 ? DATA_SIZE1 : DATA_SIZE2;
				return res;
			}
		}

		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DataSize];
			int offset = 0;
			Utils.intToLittleEndian(myHostCommTimeout, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myHostCommFailTime, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myEventPollTime, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myHostIPAddress, res, offset, Limits.SIZEOF_LONG);
			offset += Limits.SIZEOF_LONG;
			Utils.intToLittleEndian(myHostPort, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myRegisterPeriod, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;

			if (Version >= 9)
			{
				Utils.intToBigEndian(myPluginIPAddress, res, offset, Limits.SIZEOF_LONG);
				offset += Limits.SIZEOF_LONG;
				Utils.intToLittleEndian(myHostNBits, res, offset, Limits.SIZEOF_BYTE);
				offset += Limits.SIZEOF_BYTE;
				Utils.intToBigEndian(myGatewayIPAddress, res, offset, Limits.SIZEOF_LONG);
				offset += Limits.SIZEOF_LONG;
				Utils.intToLittleEndian(mySecurityEnables, res, offset, Limits.SIZEOF_BYTE);
				offset += Limits.SIZEOF_BYTE;
			}

			return base.encode(res);
		}

		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DataSize + (tail == null ? 0 : tail.Length)];
			int offset = 0;
			Utils.intToLittleEndian(myHostCommTimeout, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myHostCommFailTime, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myEventPollTime, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myHostIPAddress, res, offset, Limits.SIZEOF_LONG);
			offset += Limits.SIZEOF_LONG;
			Utils.intToLittleEndian(myHostPort, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myRegisterPeriod, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;

			if (Version >= 9)
			{
				Utils.intToBigEndian(myPluginIPAddress, res, offset, Limits.SIZEOF_LONG);
				offset += Limits.SIZEOF_LONG;
				Utils.intToLittleEndian(myHostNBits, res, offset, Limits.SIZEOF_BYTE);
				offset += Limits.SIZEOF_BYTE;
				Utils.intToBigEndian(myGatewayIPAddress, res, offset, Limits.SIZEOF_LONG);
				offset += Limits.SIZEOF_LONG;
				Utils.intToLittleEndian(mySecurityEnables, res, offset, Limits.SIZEOF_BYTE);
				offset += Limits.SIZEOF_BYTE;
			}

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
				if (myDataOffset + DataSize <= buffer.Length)
				{
					int i = 0;
					myHostCommTimeout = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myHostCommFailTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myEventPollTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myHostIPAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG);
					myDataOffset += Limits.SIZEOF_LONG;
					myHostPort = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
					myRegisterPeriod = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;

					if (Version >= 9)
					{
						myPluginIPAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG);
						myDataOffset += Limits.SIZEOF_LONG;
						myHostNBits = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
						myDataOffset += Limits.SIZEOF_BYTE;
						myGatewayIPAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG);
						myDataOffset += Limits.SIZEOF_LONG;
						mySecurityEnables = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
						myDataOffset += Limits.SIZEOF_BYTE;
					}

					mySize += DataSize;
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

			if (name.Equals("hostIPAddress"))
			{
				try
				{
					//Ipaddress to be addressed later RD 16/08/2022
				//	IPAddress ina = IPAddress.getByName(value);
					//myHostIPAddress = Utils.bigEndianToInt(ina.Address,0,4);
				}
				catch (Exception e)
				{
					myHostIPAddress = 0;
				}
			}
			else
			{
			if (name.Equals("pluginIPAddress"))
			{
				try
				{
					//InetAddress ina = InetAddress.getByName(value);
					//myPluginIPAddress = Utils.bigEndianToInt(ina.Address,0,4);
				}
				catch (Exception e)
				{
					myPluginIPAddress = 0;
				}
			}
			else
			{
			if (name.Equals("gatewayIPAddress"))
			{
				try
				{
					//InetAddress ina = InetAddress.getByName(value);
					//myGatewayIPAddress = Utils.bigEndianToInt(ina.Address,0,4);
				}
				catch (Exception e)
				{
					myGatewayIPAddress = 0;
				}
			}
			else
			{
				int val = Utils.intFromString(value);

				if (name.Equals("hostCommTimeout"))
				{
					myHostCommTimeout = val;
				}
				else
				{
				if (name.Equals("hostCommFailTime"))
				{
					myHostCommFailTime = val;
				}
				else
				{
				if (name.Equals("eventPollTime"))
				{
					myEventPollTime = val;
				}
				else
				{
				if (name.Equals("hostPort"))
				{
					myHostPort = val;
				}
				else
				{
				if (name.Equals("registerPeriod"))
				{
					myRegisterPeriod = val;
				}
				else
				{
				if (name.Equals("hostNBits"))
				{
					myHostNBits = val;
				}
				else
				{
				if (name.Equals("securityEnables"))
				{
					mySecurityEnables = val;
				}
				}
				}
				}
				}
				}
				}
			}
			}
			}
		}

		public override string ToString()
		{
			string res = base.ToString() + ", hostCommTimeout=" + myHostCommTimeout + ", hostCommFailTime=" + myHostCommFailTime + ", eventPollTime=" + myEventPollTime;
			try
			{
				sbyte[] temp = new sbyte[4];
				Utils.intToBigEndian(myHostIPAddress, temp, 0, 4);
				res += ", host=(" + /*InetAddress.getByAddress(temp).ToString() + */ "," + myHostPort + ")";

				res += ", registerPeriod=" + myRegisterPeriod;

				if (Version >= 9)
				{
					Utils.intToBigEndian(myPluginIPAddress, temp, 0, 4);
					res += ", pluginIP=()";// + InetAddress.getByAddress(temp).ToString();

					res += ", hostNBits=" + myHostNBits;

					Utils.intToBigEndian(myGatewayIPAddress, temp, 0, 4);
					res += ", gatewayIP=()";//+ InetAddress.getByAddress(temp).ToString();

					res += ", securityEnables=" + mySecurityEnables;
				}
			}
			catch (Exception)
			{
				// TODO: handle exception
			}

			return res;
		}

		public override bool isSame(SettableParams other)
		{
			bool res = base.isSame(other) && myHostCommTimeout == ((LtrxCommSettableParams) other).HostCommTimeout && myHostCommFailTime == ((LtrxCommSettableParams) other).HostCommFailTime && myEventPollTime == ((LtrxCommSettableParams) other).EventPollTime && myHostIPAddress == ((LtrxCommSettableParams) other).HostIPAddress && myHostPort == ((LtrxCommSettableParams) other).HostPort && myRegisterPeriod == ((LtrxCommSettableParams) other).RegisterPeriod;

			if (Version >= 9)
			{
				res = res && myPluginIPAddress == ((LtrxCommSettableParams) other).PluginIPAddress && myHostNBits == ((LtrxCommSettableParams) other).HostNBits && myGatewayIPAddress == ((LtrxCommSettableParams) other).GatewayIPAddress && mySecurityEnables == ((LtrxCommSettableParams) other).SecurityEnables;
			}

			return res;
		}

	
	} // class LtrxCommSettableParams

}