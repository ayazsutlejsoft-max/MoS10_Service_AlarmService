

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022       
    /// <summary>
    /// SettableParams for Refill plugin.
    /// <br>
    /// RefillSettableParams
    /// </summary>
    public class RefillSettableParams : SettableParams
	{
		public RefillSettableParams() : base(PluginTypes.REFILL)
		{
		}

		public RefillSettableParams(int version) : base(PluginTypes.REFILL, version)
		{
		}

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}
	} // end class RefillSettableParams

}