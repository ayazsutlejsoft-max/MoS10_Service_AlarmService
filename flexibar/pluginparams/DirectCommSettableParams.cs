using FlexiBarStub4.flexibar.mesgs;
using System;

//--------------------------------------------------

//--------------------------------------------------

namespace FlexiBarStub4.flexibar.pluginparams
{

    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class DirectCommSettableParams : HostCommSettableParams
	{
		public DirectCommSettableParams() : base(PluginTypes.DIRECT_COMM)
		{
			setDefaults();
		}

		public DirectCommSettableParams(int version) : base(PluginTypes.DIRECT_COMM, version)
		{
			setDefaults();
		}

		public DirectCommSettableParams(int size, int version, int hostCommTimeout, int directConnectTime) : this(version)
		{
			mySize = size;
			myHostCommTimeout = hostCommTimeout;
			myDirectConnectTime = directConnectTime;
		}

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}

		private int myDirectConnectTime;
		private const int DATA_SIZE = 2;

		public virtual int DirectConnectTime
		{
			get
			{
				return myDirectConnectTime;
			}
			set
			{
				myDirectConnectTime = value;
				fireParameterChange();
				updateDisplay();
			}
		}


		public override void setDefaults()
		{
			base.setDefaults();
			HostCommTimeout = 200;
			DirectConnectTime = 30;
		}



		public void setParams(SettableParams @params)
		{
			base.setParams (@params);
			if (@params is DirectCommSettableParams) {
				DirectCommSettableParams p = (DirectCommSettableParams) @params;
				this.myHostCommTimeout = p.HostCommTimeout;
				this.myDirectConnectTime = p.DirectConnectTime;
				this.fireParameterChange();
				this.updateDisplay();
			}

		}

		public override void setParam(string name, string value)
		{
			base.setParam(name, value);

			if (name.Equals("directConnectTime"))
			{
				myDirectConnectTime = (Convert.ToInt32(value));
				fireParameterChange();
			}
		}

		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] data = new sbyte[DATA_SIZE];

			data[0] = (sbyte) myHostCommTimeout;
			data[1] = (sbyte) myDirectConnectTime;

			return base.encode(data);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myHostCommTimeout = Utils.byteToInt(buffer[myDataOffset++]);
					myDirectConnectTime = Utils.byteToInt(buffer[myDataOffset++]);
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
			return base.ToString() + ", directConnectTime=" + myDirectConnectTime;
		}

		public override bool isSame(SettableParams other)
		{
			return base.isSame(other) && myHostCommTimeout == ((DirectCommSettableParams)other).HostCommTimeout && myDirectConnectTime == ((DirectCommSettableParams)other).DirectConnectTime;
		}
	} // end class DirectCommSettableParams


}