// ============================================

// ============================================

using FlexiBarStub4.flexibar.barevents;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary>
    /// Used ONLY within bar simulation, hence does NOT implement encode() and decode().
    /// </summary>
    public class PutBarEventCmd : SmallCmd<SmallReply>
	{
		public PutBarEventCmd() : base(MesgTypes.PUT_BAR_EVENT)
		{
		}

		public PutBarEventCmd(EventData eventData) : base(MesgTypes.PUT_BAR_EVENT)
		{
			myData = eventData;
		}

        public int getEventType()
        {
            return ((EventData)myData).getEventType();
        }

        public EventData getEventData()
        {
            return (EventData)myData;
        }

        public void setEventData(EventData eventData)
        {
            myData = eventData;
        }

        public BarEvent getEvent()
        {
            return ((EventData)myData).getEvent();
        }

		public virtual sbyte[] encode()
		{
			return base.encode(myData == null ? (new sbyte[0]):(((EventData)myData).encode()));
		}
	} // end class PutBarEventCmd

}