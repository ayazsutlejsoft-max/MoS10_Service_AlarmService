//--------------------------------------------------

//--------------------------------------------------
using FlexiBarStub4.flexibar.mesgs;
namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class DataStoreSettableParams : SettableParams
	{
		public DataStoreSettableParams() : base(PluginTypes.DATASTORE)
		{
		}

		public DataStoreSettableParams(int version) : base(PluginTypes.DATASTORE, version)
		{
		}

		public DataStoreSettableParams(int size, int version) : base(PluginTypes.DATASTORE, version)
		{
			mySize = size;
		}

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}
	} // end class DataStoreSettableParams

}