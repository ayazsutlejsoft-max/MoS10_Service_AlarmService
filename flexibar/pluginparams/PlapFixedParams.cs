//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class PlapFixedParams : FixedParams
	{
		public PlapFixedParams() : base(PluginTypes.PLAP)
		{
		}

		public PlapFixedParams(int version) : base(PluginTypes.PLAP, version)
		{
		}

		public PlapFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}
		
	} // end class PlapFixedParams

}