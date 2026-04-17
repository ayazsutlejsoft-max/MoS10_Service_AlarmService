// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -               
    /// <summary>
    /// Data sent by refill plugin to the datastore plugin.    
    /// </summary>
    public class RefillEventData : EventData
	{
		public RefillEventData()
		{
		}

		public RefillEventData(int subCode)
		{
			mySubCode = subCode;
		}

		private int mySubCode;

        public override BarEvent getEvent()
        {
            return new RefillEvent(this);
        }

        public int getSubCode()
        {
            return mySubCode;
        }

        public void setSubCode(int subCode)
        {
            mySubCode = subCode;
        }


    } // end class RefillEventData

}