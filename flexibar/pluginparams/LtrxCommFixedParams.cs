namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>
    public abstract class LtrxCommFixedParams : FixedParams
	{
		public LtrxCommFixedParams(int type) : base(type)
		{
		}

		public LtrxCommFixedParams(int type, int version) : base(type,version)
		{
		}

		public LtrxCommFixedParams(int type, int size, int version) : base(type,version)
		{
			mySize = size;
		}
	}

}