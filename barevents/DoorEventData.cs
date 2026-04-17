// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.barevents
{
    /// RD - 31/07/2022 -       
    /// /// <summary>	
    /// </summary>
    public class DoorEventData : EventData
	{
		public DoorEventData(int subCode, int lockState, int requestor)
		{
			mySubCode = subCode;
			myLockState = lockState;
			myRequestor = requestor;
		}

		private int mySubCode;
		private int myLockState;
		private int myRequestor;

        public override BarEvent getEvent()
        {
            return new DoorEvent(this);
        }

        public int getSubCode()
        {
            return mySubCode;
        }

        public void setSubCode(int subCode)
        {
            mySubCode = subCode;
        }

        public int getLockState()
        {
            return myLockState;
        }

        public void setLockState(int lockState)
        {
            myLockState = lockState;
        }

        public int getRequestor()
        {
            return myRequestor;
        }

        public void setRequestor(int requestor)
        {
            myRequestor = requestor;
        }

    } // end class DoorEventData

}