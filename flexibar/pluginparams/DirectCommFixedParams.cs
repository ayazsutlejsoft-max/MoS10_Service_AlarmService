//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.pluginparams;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class DirectCommFixedParams : FixedParams
	{
		public DirectCommFixedParams() : base(PluginTypes.DIRECT_COMM)
		{
		}

		public DirectCommFixedParams(int version) : base(PluginTypes.DIRECT_COMM, version)
		{
		}

		public DirectCommFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}
		
	} // end class DirectCommFixedParams

}