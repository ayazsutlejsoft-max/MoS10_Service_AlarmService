namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// Represents a PmsStatus object. Setter methods are not public, so it is read
    /// only from other packages.
    /// </summary>

    public class McsPmsStatus : PmsStatus
	{
		protected internal int myState;

		protected internal PmsSale myLastSaleSent;

		protected internal PmsSale myLastVoidSent;

		protected internal long myLastreceived;


		/// <summary>
		/// Creates McsPmsStatus with initial state PMS_SHUTDOWN.
		/// </summary>
		public McsPmsStatus()
		{
			myState = PmsStatus_Fields.PMS_SHUTDOWN;
		}

		/// 
		public virtual PmsSale LastVoidSent
		{
			get
			{
				return myLastVoidSent;
			}
		}

		/// 
		public virtual PmsSale LastSaleSent
		{
			get
			{
				return myLastSaleSent;
			}
		}
        /// <summary>
        /// Sets the state if the given value is valid. Also raise event if state
        /// changed, and logs it to PmsMonitor
        /// </summary>
        /// <param name="newState"> </param>
        /// <seealso cref= PmsCommMonitor#cookedMonitor(String) </seealso>
        public  virtual int State
		{
			set
			{
				if (myState == value)
				{
					return;
				}
				myState = value;
				switch (myState)
				{
					case PmsStatus_Fields.PMS_INITIALIZING:
						break;
					case PmsStatus_Fields.PMS_RUNNING:
						break;
					case PmsStatus_Fields.PMS_SHUTDOWN:
						break;
					case PmsStatus_Fields.PMS_UPDATING:
						break;
					case PmsStatus_Fields.PMS_OFFLINE:
					case PmsStatus_Fields.PMS_PAUSED:
					default:
				break;
				}
			}
			get
			{
				return myState;
			}
		}

		/// <returns> the name of current state. </returns>
		public virtual string StateName
		{
			get
			{
				switch (myState)
				{
					case PmsStatus_Fields.PMS_INITIALIZING:
						return "INITIALIZING";
					case PmsStatus_Fields.PMS_UPDATING:
						return "UPDATING";
					case PmsStatus_Fields.PMS_RUNNING:
						return "RUNNING";
					case PmsStatus_Fields.PMS_OFFLINE:
						return "OFFLINE";
					case PmsStatus_Fields.PMS_PAUSED:
						return "PAUSED";
					case PmsStatus_Fields.PMS_SHUTDOWN:
						return "SHUTDOWN";
					default:
						return "NONE";
				}
			}
		}

        // PmsStatus Interface
       

        /// <seealso cref= com.minibar.flexibar.framework.PmsStatus#isPaused() </seealso>
        public virtual bool Paused
		{
			get
			{
				return (myState == PmsStatus_Fields.PMS_PAUSED);
			}
		}

		/// <seealso cref= com.minibar.flexibar.framework.PmsStatus#sendResultsIsEnabled() </seealso>
		public virtual bool sendResultsIsEnabled()
		{
			return false;
		}

		/// <summary>
		/// Sets myLastSaleSent.
		/// </summary>
		/// <param name="sale"> </param>
		protected internal virtual PmsSale SaleSent
		{
			set
			{
				myLastSaleSent = value;
			}
		}

		/// <summary>
		/// Sets myLastVoidSaleSent.
		/// </summary>
		/// <param name="pVoid"> </param>

		protected internal virtual PmsSale VoidSent
		{
			set
			{
				myLastVoidSent = value;
			}
		}

		/// <summary>
		/// Sets the Lastreceived to now.
		/// </summary>
		protected internal virtual void setReceived()
		{
			myLastreceived = DateTime.Now.Ticks;
		}
	}
}