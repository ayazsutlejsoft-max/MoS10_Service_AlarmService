using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;

//--------------------------------------------------

//--------------------------------------------------

namespace FlexiBarStub4.flexibar.pluginparams
{


    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>
    public class PowerSettableParams : SettableParams
	{
		public PowerSettableParams() : base(PluginTypes.POWER)
		{
		}

		public PowerSettableParams(int version) : base(PluginTypes.POWER, version)
		{
		}

		public PowerSettableParams(int size, int version, int batteryThreshold, int shutdownDelay) : this(version)
		{
			mySize = size;
			myBatteryThreshold = batteryThreshold;
			myShutdownDelay = shutdownDelay;
		}

		private int myBatteryThreshold;
		private int myShutdownDelay;
		private static readonly int DATA_SIZE = 2 * Limits.SIZEOF_BYTE;

		public override void setDefaults()
		{
			base.setDefaults();
			BatteryThreshold = 100;
			ShutdownDelay = 0;
		}

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}

		public override void setParams(SettableParams @params)
		{
			base.setParams(@params);
			if (@params is PowerSettableParams)
			{
				PowerSettableParams p = (PowerSettableParams) @params;
				myBatteryThreshold = p.BatteryThreshold;
				myShutdownDelay = p.ShutdownDelay;
				fireParameterChange();
				updateDisplay();
			}
		}

		public override void setParam(string name, string value)
		{
			base.setParam(name, value);

			int val = Utils.intFromString(value);
			if (name.Equals("batteryThreshold"))
			{
				myBatteryThreshold = val;
			}
			else
			{
			if (name.Equals("shutdownDelay"))
			{
				myShutdownDelay = val;
			}
			}
		}

		public override IDictionary<string, string> getParams()
		{
			IDictionary<string, string> res = base.getParams();
			if (res == null)
			{
				res = new Dictionary<string, string>();
			}
			res["batteryThreshold"] = "" + myBatteryThreshold;
			res["shutdownDelay"] = "" + myShutdownDelay;
			return res;
		}

		public virtual int BatteryThreshold
		{
			get
			{
				return myBatteryThreshold;
			}
			set
			{
				myBatteryThreshold = value;
				updateDisplay();
			}
		}


		public virtual int ShutdownDelay
		{
			get
			{
				return myShutdownDelay;
			}
			set
			{
				myShutdownDelay = value;
				updateDisplay();
			}
		}


		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] data = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian(myBatteryThreshold, data, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToBigEndian(myShutdownDelay, data, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			return base.encode(data);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myBatteryThreshold = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myShutdownDelay = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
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

		public override string ToString()
		{
			return base.ToString() + " batteryThreshold=" + myBatteryThreshold + ", shutdownDelay=" + myShutdownDelay;
		}

		public override bool isSame(SettableParams other)
		{
			return base.isSame(other) && myBatteryThreshold == ((PowerSettableParams)other).BatteryThreshold && myShutdownDelay == ((PowerSettableParams)other).ShutdownDelay;
		}
	} // end class PowerSettableParams

}