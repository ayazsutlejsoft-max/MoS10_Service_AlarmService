using System;
using System.Collections.Generic;

//--------------------------------------------------

//--------------------------------------------------

namespace FlexiBarStub4.flexibar.pluginparams

{
    /// RD - 12/08/2022        
    /// <summary>
    /// Superclass of SettableParams for all host comm plugins.
    /// </summary>
    public abstract class HostCommSettableParams : SettableParams
	{
		public HostCommSettableParams(int type) : base(type)
		{
		}

		public HostCommSettableParams(int type, int version) : base(type, version)
		{
		}

		public const int HOST_COMM_TIMEOUT = 200;

		protected internal int myBarAddress;
		protected internal int myHostCommTimeout;
		protected internal int myHostCommFailTime;

		public virtual int BarAddress
		{
			get
			{
				return myBarAddress;
			}
			set
			{
				myBarAddress = value;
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
				fireParameterChange();
				updateDisplay();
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
				fireParameterChange();
				updateDisplay();
			}
		}


		public virtual bool AddressRequired
		{
			get
			{
				return false;
			}
		}

		public virtual bool CommFailNeeded
		{
			get
			{
				return false;
			}
		}

		public override void setParam(string name, string value)
		{
			base.setParam(name, value);

			if (name.Equals("barAddress"))
			{
				myBarAddress = (Convert.ToInt32(value));
			}
			else
			{
			if (name.Equals("hostCommTimeout"))
			{
				myHostCommTimeout = (Convert.ToInt32(value));
			}
			else
			{
			if (name.Equals("hostCommFailTime"))
			{
				myHostCommFailTime = (Convert.ToInt32(value));
			}
			}
			}
			fireParameterChange();
		}

		public override IDictionary<string, string> getParams()
		{
			
				IDictionary<string, string> res = base.getParams();
				if (res == null)
				{
					res = new Dictionary<string, string>();
				}
				res["barAddress"] = "" + myBarAddress;
				res["hostCommTimeout"] = "" + myHostCommTimeout;
				res["hostCommFailTime"] = "" + myHostCommFailTime;
				return res;
			
		}

		public override string ToString()
		{
			return base.ToString() + " barAddress=" + myBarAddress + ", hostCommTimeout=" + myHostCommTimeout + ", hostCommFailTime=" + myHostCommFailTime;
		}

		public override bool isSame(SettableParams other)
		{
			return base.isSame(other) && myBarAddress == ((HostCommSettableParams)other).BarAddress && myHostCommTimeout == ((HostCommSettableParams)other).HostCommTimeout && myHostCommFailTime == ((HostCommSettableParams)other).HostCommFailTime;
		}
	} // end class HostCommSettableParams


}