// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 26/07/2022 -       
    /// <summary>
    /// Data sent by Bluetooth plugin to the datastore plugin.
    /// </summary>
    /// 
    public class BluetoothFaultEventData : EventData
	{
		public BluetoothFaultEventData()
		{
		}

		public BluetoothFaultEventData(int subCode)
		{
			mySubCode = subCode;
		}

		private int mySubCode;

        public override BarEvent getEvent()
        {
            return new BluetoothFaultEvent(this);
        }

        public virtual int SubCode
		{
			get
			{
				return mySubCode;
			}
			set
			{
				mySubCode = value;
			}
		}


	} // end class BluetoothFaultEventData

}