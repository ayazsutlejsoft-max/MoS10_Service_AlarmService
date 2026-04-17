// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -       
    /// <summary>
    /// Data sent by config plugin to the datastore plugin.        
    /// </summary>
    public class ConfigEventData : EventData
	{
		public ConfigEventData(int configType)
		{
			myConfigType = configType;
		}

		private int myConfigType;

        public override BarEvent getEvent()
        {
            return new ConfigEvent(this);
        }

        public int getConfigType()
        {
            return myConfigType;
        }

        public void setConfigStatus(int configType)
        {
            myConfigType = configType;
        }

    } // end class ConfigEventData

}