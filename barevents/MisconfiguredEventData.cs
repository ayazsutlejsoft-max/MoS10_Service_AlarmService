// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -               
    /// <summary>
    /// Data sent by config plugin to the datastore plugin.
    /// </summary>
    public class MisconfiguredEventData : EventData
	{
		public MisconfiguredEventData(int configStatus, int isMisconfigured)
		{
			myConfigStatus = configStatus;
			myIsMisconfigured = isMisconfigured;
		}

		private int myConfigStatus;
		private int myIsMisconfigured;

        public override BarEvent getEvent()
        {
            return new MisconfiguredEvent(this);
        }

        public int getConfigStatus()
        {
            return myConfigStatus;
        }

        public void setConfigStatus(int configStatus)
        {
            myConfigStatus = configStatus;
        }

        public int getIsMisconfigured()
        {
            return myIsMisconfigured;
        }

        public void setIsMisconfigured(int isMisconfigured)
        {
            myIsMisconfigured = isMisconfigured;
        }

    } // end class ConfigEventData

}