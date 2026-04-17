// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -           
    /// <summary>            
    /// Data sent by safe plugin to the datastore plugin.
    /// </summary>
    public class SafeEventData : EventData
	{
		public SafeEventData()
		{
		}

		public SafeEventData(int subCode)
		{
			mySubCode = subCode;
		}

		private int mySubCode;

        public override BarEvent getEvent()
        {
            return new SafeEvent(this);
        }

        public int getSubCode()
        {
            return mySubCode;
        }

        public void setSubCode(int subCode)
        {
            mySubCode = subCode;
        }


    } // end class SafeEventData

}