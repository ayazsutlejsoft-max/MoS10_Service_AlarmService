// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 31/07/2022 -           
    /// <summary>                
    /// </summary>
    public class AcknowledgeEventsReply : SmallReply
	{
		public AcknowledgeEventsReply() : base(MesgTypes.ACKNOWLEDGE_EVENTS)
		{
		}

		public AcknowledgeEventsReply(int result, int size) : this()
		{
			myResult = result;
			mySize = size;
		}

	} // end class AcknowledgeEventsReply

}