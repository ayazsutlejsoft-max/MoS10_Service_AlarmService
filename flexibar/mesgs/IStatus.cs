namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   
    /// <summary>	
    /// </summary>

    public interface IStatus : MesgCodec//, Viewable

	{
		//Status Status {set;}
		void setDefaults();
		void reset();
		int Type {get;}
		int Version {get;}
		void setValue(string name, string value);
	} // end interface IStatus

}