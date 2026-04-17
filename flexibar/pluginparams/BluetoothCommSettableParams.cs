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
    public class BluetoothCommSettableParams : HostCommSettableParams
	{
		public BluetoothCommSettableParams() : base(PluginTypes.BLUETOOTH_COMM)
		{
		}

		public BluetoothCommSettableParams(int version) : base(PluginTypes.BLUETOOTH_COMM, version)
		{
		}

		protected internal const int DATA_SIZE = 1;

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}

		public override void setDefaults()
		{
			base.setDefaults();
			HostCommTimeout = 200;
		}



		public void setParams(SettableParams @params)
		{
			base.setParams(@params);
			if (@params is BluetoothCommSettableParams)
			{
				BluetoothCommSettableParams p = (BluetoothCommSettableParams)@params;
				myHostCommTimeout = p.HostCommTimeout;
				fireParameterChange();
				//updateDisplay();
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
					myHostCommTimeout = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					mySize += DATA_SIZE;
				}
				else
				{
				//	throw new MesgTooSmallException();
				}
			}
			return res;
		}


		public override bool isSame(SettableParams other)
		{
			return base.isSame(other) && myHostCommTimeout == ((BluetoothCommSettableParams)other).HostCommTimeout;
		}

	} // end class BluetoothCommSettableParams

}