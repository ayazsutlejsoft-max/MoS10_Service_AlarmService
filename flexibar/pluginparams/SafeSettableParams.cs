//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022           

    /// <summary>
    /// SettableParams for Safe plugin.
    /// <br>
    /// SafeSettableParams
    /// </summary>
    public class SafeSettableParams : SettableParams
	{
		public SafeSettableParams() : base(PluginTypes.SAFE)
		{
		}

		public SafeSettableParams(int version) : base(PluginTypes.SAFE, version)
		{
		}

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}
	} // end class SafeSettableParams

}