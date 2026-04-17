
namespace FlexiBarStub4.flexibar.mesgs
{

    /// RD - 07/08/2022        
    /// <summary>    
    //
    /// </summary>
    public class RewindEventSpoolerCmd : SmallCmd<RewindEventSpoolerReply>
	{
		public RewindEventSpoolerCmd() : base(MesgTypes.REWIND_EVENT_SPOOLER)
		{
		}

	} // end class RewindEventSpoolerCmd


}