// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
    /// RD - 31/07/2022 -           
    /// <summary>            
    /// </summary>
    public class RefillEndEventData : ExternalEventData
	{
		public RefillEndEventData() : base(BarEvent.REFILL_END_EVENT)
		{
		}

        public override ExternalEvent getEvent()
        {
            return new RefillEndEvent(this);
        }

        public override sbyte[] encode()
		{
			return base.encode(null);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType != BarEvent.REFILL_END_EVENT)
				{
					res = MesgResults.INVALID_MESG_PARAMETER;
				}
			}

			return res;
		}
	} // end class RefillEndEventData

}