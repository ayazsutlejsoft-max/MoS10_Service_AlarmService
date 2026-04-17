// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -           
    /// <summary>            
    /// </summary>
    public class ResetEventData : EventData
	{
		public ResetEventData() : base(BarEvent.RESET_EVENT)
		{
		}

        public override BarEvent getEvent()
        {
            return new ResetEvent(this);
        }

    } // end class RefillEventData

}