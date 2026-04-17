

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// Objects implementing this interface represent the actual state of the PMS interface.
    /// </summary>
    public interface PmsStatus
	{
		/// <summary>
		/// Trying to restart the communication with the PMS.
		/// </summary>

		/// <summary>
		/// Receiving updates from the PMS (and optionally sending sales to the PMS).
		/// </summary>

		/// <summary>
		/// Running normally - sending sales (and optionally results) and receiving
		/// checkin/out, lock/unlock, price code messages from the PMS.
		/// </summary>

		/// <summary>
		/// Running but not trying to communicate with the PMS. Sales go to an object whose
		/// task is to present sales to a user and print them when requested.
		/// </summary>

		/// <summary>
		/// Paused.
		/// </summary>

		/// <summary>
		/// Terminated.
		/// </summary>

		/// <returns> the current state, one of the values above. </returns>
		int State {get;}




		/// <returns> true if the PmsControl is paused. If so, communication with the
		/// PMS continues normally, but sales are not sent and incoming commands are
		/// not actioned. </returns>
		bool Paused {get;}

		/// <returns> true if the 'send results' feature is true for the current session. </returns>
		bool sendResultsIsEnabled();


	}

	public static class PmsStatus_Fields
	{
		public const int PMS_INITIALIZING = 1;
		public const int PMS_UPDATING = 2;
		public const int PMS_RUNNING = 3;
		public const int PMS_OFFLINE = 4;
		public const int PMS_PAUSED = 5;
		public const int PMS_SHUTDOWN = 6;
	}
}