using FlexiBarStub4.flexibar.mesgs;
using System;

namespace FlexiBarStub4.flexibar.pluginparams
{


    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class PLCommSettableParams : SettableParams
	{
		public PLCommSettableParams() : base(PluginTypes.POWER_LINE_COMM)
		{
			setDefaults();
		}

		public PLCommSettableParams(int version) : base(PluginTypes.POWER_LINE_COMM, version)
		{
			setDefaults();
		}

		

		public PLCommSettableParams(PLCommExtendedSettableParams p) : this(p.Version)
		{
			myHostCommTimeout = p.HostCommTimeout;
			myHostCommFailTime = p.HostCommFailTime;
			mySendTimeout = p.SendTimeout;
			myEventPollTime = p.EventPollTime;
			myRegisterPeriod = p.RegisterPeriod;
			myPlapDomainNumber = p.PlapDomainNumber;
			myPlapSubnetNumber = p.PlapSubnetNumber;
			myPlapNodeNumber = p.PlapNodeNumber;
			mySubnetNumber = p.SubnetNumber;
			myNodeNumber = p.NodeNumber;
			myCenelecEnable = p.CenelecEnable;
		}

		private int myHostCommTimeout; // Unit = 0.1s
		private int myHostCommFailTime; // Unit = 1min
		private int mySendTimeout; // Unit = 0.1s
		private int myEventPollTime; // Unit = 1s
		private int myRegisterPeriod; // Unit = 10min
		private int myPlapDomainNumber;
		private int myPlapSubnetNumber;
		private int myPlapNodeNumber;
		private int mySubnetNumber;
		private int myNodeNumber;
		private int myCenelecEnable;

		private static string[] varNames = new string[] {"HostCommTimeout", "HostCommFailTime", "SendTimeout", "EventPollTime", "RegisterPeriod", "PlapDomainNumber", "PlapSubnetNumber", "PlapNodeNumber", "SubnetNumber", "NodeNumber", "CenelecEnable"};

		// All of the data fields are single bytes.
		private static readonly int DATA_SIZE = 11 * Limits.SIZEOF_BYTE;

		// Default values.
		private const int HOST_COMM_FAIL_TIME = 60;
		private const int SEND_TIMEOUT = 100;
		private const int EVENT_POLL_TIME = 60;
		private const int REGISTER_PERIOD = 144;
		private const int PLAP_DOMAIN = 0;
		private const int PLAP_SUBNET_NUMBER = 0;
		private const int PLAP_NODE_NUMBER = 0;
		private const int SUBNET_NUMBER = 0;
		private const int NODE_NUMBER = 0;
		private const int CENELEC_ENABLE = 0;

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
			HostCommTimeout = HostCommSettableParams.HOST_COMM_TIMEOUT;
			HostCommFailTime = HOST_COMM_FAIL_TIME;
			SendTimeout = SEND_TIMEOUT;
			EventPollTime = EVENT_POLL_TIME;
			RegisterPeriod = REGISTER_PERIOD;
			PlapDomainNumber = PLAP_DOMAIN;
			PlapSubnetNumber = PLAP_SUBNET_NUMBER;
			PlapNodeNumber = PLAP_NODE_NUMBER;
			SubnetNumber = SUBNET_NUMBER;
			NodeNumber = NODE_NUMBER;
			CenelecEnable = CENELEC_ENABLE;
			fireParameterChange();
			updateDisplay();
		}
		public void setParams(SettableParams @params)
		{
			base.setParams(@params);
			if (@params is PLCommSettableParams)
			{
				PLCommSettableParams p = (PLCommSettableParams)@params;
				myHostCommTimeout = p.HostCommTimeout;
				myHostCommFailTime = p.HostCommFailTime;
				mySendTimeout = p.SendTimeout;
				myEventPollTime = p.EventPollTime;
				myRegisterPeriod = p.RegisterPeriod;
				myPlapDomainNumber = p.PlapDomainNumber;
				myPlapSubnetNumber = p.PlapSubnetNumber;
				myPlapNodeNumber = p.PlapNodeNumber;
				mySubnetNumber = p.SubnetNumber;
				myNodeNumber = p.NodeNumber;
				myCenelecEnable = p.CenelecEnable;
				fireParameterChange();
				//updateDisplay();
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


		public virtual int SendTimeout
		{
			get
			{
				return mySendTimeout;
			}
			set
			{
				mySendTimeout = value;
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


		public virtual int PlapDomainNumber
		{
			get
			{
				return myPlapDomainNumber;
			}
			set
			{
				myPlapDomainNumber = value;
			}
		}


		public virtual int PlapSubnetNumber
		{
			get
			{
				return myPlapSubnetNumber;
			}
			set
			{
				myPlapSubnetNumber = value;
			}
		}


		public virtual int PlapNodeNumber
		{
			get
			{
				return myPlapNodeNumber;
			}
			set
			{
				myPlapNodeNumber = value;
			}
		}


		public virtual int SubnetNumber
		{
			get
			{
				return mySubnetNumber;
			}
			set
			{
				mySubnetNumber = value;
			}
		}


		public virtual int NodeNumber
		{
			get
			{
				return myNodeNumber;
			}
			set
			{
				myNodeNumber = value;
			}
		}


		public virtual int CenelecEnable
		{
			get
			{
				return myCenelecEnable;
			}
			set
			{
				myCenelecEnable = value;
			}
		}


		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToLittleEndian(myHostCommTimeout, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myHostCommFailTime, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(mySendTimeout, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myEventPollTime, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myRegisterPeriod, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myPlapDomainNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myPlapSubnetNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myPlapNodeNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(mySubnetNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myNodeNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myCenelecEnable, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			return base.encode(res);
		}

		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;
			Utils.intToLittleEndian(myHostCommTimeout, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myHostCommFailTime, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(mySendTimeout, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myEventPollTime, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myRegisterPeriod, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myPlapDomainNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myPlapSubnetNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myPlapNodeNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(mySubnetNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myNodeNumber, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myCenelecEnable, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;

			if (tail != null && tail.Length > 0)
			{
				Array.Copy(tail,0,res,offset,tail.Length);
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
					myHostCommTimeout = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myHostCommFailTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					mySendTimeout = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myEventPollTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myRegisterPeriod = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myPlapDomainNumber = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myPlapSubnetNumber = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myPlapNodeNumber = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					mySubnetNumber = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myNodeNumber = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myCenelecEnable = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;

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
			string varName = "my" + name.Substring(0,1).ToUpper() + name.Substring(1);
			try
			{
				System.Reflection.FieldInfo f = this.GetType().GetField(varName);
				if (f != null)
				{
					//f.setInt(this, Utils.intFromString(value));
					f.SetValue(this, Utils.intFromString(value));
				}
			}
			catch (Exception)
			{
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
	} // class PLCommSettableParams

}