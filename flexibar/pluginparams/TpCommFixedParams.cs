//--------------------------------------------------
// Copyright (c) Minibar Systems 2006
//--------------------------------------------------

namespace FlexiBarStub4.flexibar.pluginparams
{
	//using PluginTypes = com.minibar.flexibar.mesgs.PluginTypes;

	public class TpCommFixedParams : FixedParams
	{
		public TpCommFixedParams() : base(PluginTypes.TP_COMM)
		{
		}

		public TpCommFixedParams(int version) : base(PluginTypes.TP_COMM, version)
		{
		}

		public TpCommFixedParams(int size, int version) : this(version)
		{
			mySize = size;
		}
	} // end class TpCommFixedParams


}