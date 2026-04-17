// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{

	/// RD - 31/07/2022 -           
    /// <summary>
    /// Data sent by power plugin to the datastore plugin.
    /// </summary>
    public class PowerEventData : EventData
	{
		public PowerEventData()
		{
		}

        public override BarEvent getEvent()
        {
            return new PowerEvent(this);
        }

        private int mySubCode;
        public int getSubCode()
        {
            return mySubCode;
        }

        public void setSubCode(int subCode)
        {
            mySubCode = subCode;
        }

    } // end class PowerEventData

}