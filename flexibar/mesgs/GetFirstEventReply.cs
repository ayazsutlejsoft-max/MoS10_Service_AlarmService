// ============================================

// ============================================

using FlexiBarStub4.flexibar.barevents;

namespace FlexiBarStub4.flexibar.mesgs
{

    /// RD - 07/08/2022 - 
    /// <summary>
    /// Get first event reply from plugin.
    /// </summary>
    public class GetFirstEventReply : GetEventReply
	{
		public GetFirstEventReply() : base(MesgTypes.GET_FIRST_EVENT)
		{
		}

		public GetFirstEventReply(int nextSize, BarEvent @event) : base(MesgTypes.GET_FIRST_EVENT, nextSize, @event)
		{
		}

		public GetFirstEventReply(int result, int size, int nextSize, BarEvent @event) : this(nextSize,@event)
		{
			myResult = result;
			mySize = size;
		}
	} // end class GetFirstEventReply


}