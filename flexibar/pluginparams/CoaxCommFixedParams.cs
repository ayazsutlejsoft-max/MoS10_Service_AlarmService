//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class CoaxCommFixedParams : FixedParams
	{
		public CoaxCommFixedParams() : base(PluginTypes.COAX_COMM)
		{
		}

		public CoaxCommFixedParams(int version) : base(PluginTypes.COAX_COMM, version)
		{
		}

		public CoaxCommFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}

		
	} // end class CoaxCommFixedParams

}