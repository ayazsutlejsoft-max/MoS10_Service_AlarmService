// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -          
    /// <summary>
    /// Superclass of external bar events.
    /// </summary>
    public abstract class ExternalEvent : BarEvent
	{
		private int myEventTime=0;

		public ExternalEvent()
		{
		}

		public ExternalEvent(int eventType) : base(eventType)
		{
		}

		public override sbyte[] encode(sbyte[] tail)
		{
			return base.encode(tail);
		}

        /// <seealso cref= com.minibar.flexibar.barevents.IHandheldEvent#getTimestamp() </seealso>
        public long getTimestamp()
        {
            return (myEventTime & 0xffffffffL) * 1000L;
        }

        public int getEventTime()
        {
            return myEventTime;
        }

        public void setEventTime(int externalTime)
        {
            myEventTime = externalTime;
        }

        /// <seealso cref= com.minibar.flexibar.barevents.BarEvent#toString() </seealso>
        public override string ToString()
		{
			return base.ToString() + " externalTime=" + myEventTime;
		}

		public override bool isSame(BarEvent other)
		{
			return base.isSame(other) && myEventTime == ((ExternalEvent)other).getEventTime();
		}
	} // end class ExternalEvent


}