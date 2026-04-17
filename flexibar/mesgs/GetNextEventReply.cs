
using FlexiBarStub4.flexibar.barevents;
namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 
    /// <summary>
    /// Get Next Event Reply from plugin.    
    /// </summary>
    public class GetNextEventReply : GetEventReply
	{
		public GetNextEventReply() : base(MesgTypes.GET_NEXT_EVENT)
		{
		}

		public GetNextEventReply(int nextSize, BarEvent @event) : base(MesgTypes.GET_NEXT_EVENT, nextSize, @event)
		{
		}

		public GetNextEventReply(int size, int result, int nextSize, BarEvent @event) : this(nextSize,@event)
		{
			myResult = result;
			mySize = size;
		}
	} // end class GetNextEventReply


}