//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{

    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>
    public class BluetoothCommFixedParams : FixedParams
	{
		public BluetoothCommFixedParams() : base(13)
		{
		}

		public BluetoothCommFixedParams(int version) : base(13, version)
		{
		}

		public BluetoothCommFixedParams(int size, int version) : this(version)
		{
			this.mySize = size;
		}

    }


}