// Version update - Build 1.24
using FlexiBarStub4.barcommadapter;
using FlexiBarStub4.flexibar.pluginparams;

namespace FlexiBarStub4.flexibar.pmscommadapter
{

    /// RD - 9/9/2022 -  
    /// <summary>
    ///  Configuration information describing interface with property management system 
    ///  over a serial link.     
    /// 
    /// </summary>

    public class PmsConfig : MinibarConfig
	 {
		//private static Logger LOGGER = Logger.getLogger(typeof(PmsConfig));

		// Supported protocols:  MCS -- built for MCS systems.
		// HDX -- System 7 Half-duplex mode (System 7 was developed for the original Robobar) 
		// FDX -- System 7 Full duplex mode.
		public enum Protocol
		{
			MCS,
			HDX,
			FDX,
			ONQ
		}

		private long myId;

		private string myName = "PMS";



		private Protocol protocol = Protocol.MCS;

		/// <summary>
		/// Valid only in case of <code>FDX</code> and <code>HDX</code> protocol.
		/// </summary>
		private bool myNoRestartMsgAtUpdate = true;

		/// <summary>
		/// Valid only in case of <code>FDX</code> and <code>HDX</code> protocol.
		/// Else it must be <code>8</code>.
		/// </summary>
		private int myRoomIDSize = 8;

		private bool mySendSalesDuringUpdate = false;



		/// <summary>
		/// Valid only in case of <code>MCS</code> protocol.
		/// </summary>
		private long myRecTime = 2000;

		private long myAckTime = 2000;

        private long myNakTime = 2000;


        // all times are in milliseconds
        private long myLinkDownTime = 120000;

		private long myRestartTime = 60000;

		private long myUpdateTime = 180000;

		 private int myAdapterPollingInterval = 0;

		 private int myWebPollingInterval = 1000;

		 private int myHttpTimeout = 60000;


		/// <summary>
		/// For Hibernate only.
		/// </summary>
		public PmsConfig()
		{
		}

		/// <summary>
		/// For MinibarConfig convert logic from the Devices page in the Deciveconfiguration.jsp page
		/// </summary>
		public PmsConfig(long id, PortConfig portConfig, string adapterType)
		{
			myId = id;
			//portconfig stuff
			// debug for PMS comm issues
			long portConfigId = -1;
			if (portConfig != null)
			{
				portConfigId = portConfig.Id;
			}
			PortConfig = portConfig;
			//LOGGER.debug("Just entered PmsConfig constructor, here are some params... portConfig.getId() (-1 means that the PortConfig param was null): " + portConfigId + ", adapter type: " + adapterType);
			// end debug
		}

		/// <param name="name"> </param>
		/// <param name="protocol"> </param>
		/// <param name="noRestartMsgAtUpdate"> </param>
		/// <param name="roomIDSize"> </param>
		/// <param name="sendSalesDuringUpdate"> </param>
		/// <param name="linkDownTime"> </param>
		/// <param name="restartTime"> </param>
		/// <param name="updateTime"> </param>
		/// <param name="ackTime"> </param>
		/// <param name="nakTime"> </param>
		/// <param name="recTime"> </param>
		/// <param name="adapterType"> </param>
		public PmsConfig(string name, Protocol protocol, bool noRestartMsgAtUpdate, int roomIDSize, bool sendSalesDuringUpdate, long linkDownTime, long restartTime, long updateTime, long ackTime, long nakTime, long recTime, PortConfig portConfig, int commPort, string adapterType, int adapterPollingInterval, int pHttpTimeout)
		{
			// debug for PMS comm issues
			long portConfigId = -1;
			if (portConfig != null)
			{
				portConfigId = portConfig.Id;
			}
			//LOGGER.debug("Just entered PmsConfig constructor, here are some params.. protocol: " + protocol.name() + ", noRestartMsgAtUpdate: " + noRestartMsgAtUpdate + ", sendSalesDuringUpdate: " + sendSalesDuringUpdate + ", adapterPollingInterval: " + adapterPollingInterval + ", pHttpTimeout: " + pHttpTimeout + ", portConfig.getId() (-1 means that the PortConfig param was null): " + portConfigId);
			// end debug

			Name = name;
			setProtocol(protocol);
			myNoRestartMsgAtUpdate = noRestartMsgAtUpdate;
			myRoomIDSize = roomIDSize;
			mySendSalesDuringUpdate = sendSalesDuringUpdate;


			PortConfig = portConfig;

			myAdapterPollingInterval = adapterPollingInterval;

			myHttpTimeout = pHttpTimeout;
		}
		/// <returns> the name </returns>
		public virtual string Name
		{
			get
			{
				return myName;
			}
			set
			{
				if (!string.ReferenceEquals(value, null))
				{
					myName = value;
				}
			}
		}
        public virtual string DataTrnsmType
        {
            get
            {
                //return System.Configuration.ConfigurationManager.AppSettings["PROTOTYP"].ToString();
				// KRTK - 10/05/2023
				// Returning protocol type depending on the value set in PmsDevice table

				if(PmsStartupIntf.cfgPmsDev.Dev_Type == 1)
				{
					return "TCP";
				}
				else
				{
					return "SER";
				}
            }
			
        }
        /// <returns> the noRestartMsgAtUpdate </returns>
        public virtual bool NoRestartMsgAtUpdate
		{
			get
			{
				return myNoRestartMsgAtUpdate;
			}
			set
			{
				myNoRestartMsgAtUpdate = value;
			}
		}
		/// <returns> the protocol </returns>
		public virtual Protocol getProtocol()
		{
			//LOGGER.debug("Inside getProtocol, about to return this Protocol: " + protocol.name());
			return protocol;
		}
		/// <param name="myProtocol">
		///            the protocol to set </param>
		public virtual void setProtocol(Protocol myProtocol)
		{
			if (protocol != null)
			{
				protocol = myProtocol;
	//            LOGGER.debug("Inside setProtocol method, and just set protocol to: " + myProtocol.name());
			}
			else
			{ // debug only, remove this else block after PMS issue have been resolved
				//LOGGER.debug("Inside setProtocol method, but could NOT set protocol because the protocol passed in was null");
			}
		}
		/// <returns> the recTime </returns>
		public virtual long RecTime
		{
			get
			{
				return myRecTime;
			}
			set
			{
				myRecTime = value;
			}
		}
		public virtual long AckTime
		{
			get
			{
				return myAckTime;
			}
			set
			{
				this.myAckTime = value;
			}
		}
		public virtual long NakTime
		{
			get
			{
				return myNakTime;
			}
			set
			{
				this.myNakTime = value;
			}
		}


		public virtual long LinkDownTime
		{
			get
			{
				return myLinkDownTime;
			}
			set
			{
				this.myLinkDownTime = value;
			}
		}
		public virtual long RestartTime
		{
			get
			{
				return myRestartTime;
			}
			set
			{
				this.myRestartTime = value;
			}
		}
		public virtual long UpdateTime
		{
			get
			{
				return myUpdateTime;
			}
			set
			{
				this.myUpdateTime = value;
			}
		}

		/// <returns> the roomIDSize </returns>
		public virtual int RoomIDSize
		{
			get
			{
				return myRoomIDSize;
			}
			set
			{
				myRoomIDSize = value;
			}
		}
		/// <returns> the sendSalesDuringUpdate </returns>
		public virtual bool SendSalesDuringUpdate
		{
			get
			{
				return mySendSalesDuringUpdate;
			}
			set
			{
				mySendSalesDuringUpdate = value;
			}
		}
		public virtual int AdapterPollingInterval
		{
			get
			{
				return myAdapterPollingInterval;
			}
			set
			{
				myAdapterPollingInterval = value;
			}
		}
		public virtual int WebPollingInterval
		{
			get
			{
				return myWebPollingInterval;
			}
			set
			{
				myWebPollingInterval = value;
			}
		}


		public virtual int HttpTimeout
		{
			get
			{
				return myHttpTimeout;
			}
			set
			{
				myHttpTimeout = value;
			}
		}

        //commented by RD 10/09/2022 to be reviewed later
        //public override string ToString()
        //{
        //	return ReflectionToStringBuilder.reflectionToString(this,ToStringStyle.SHORT_PREFIX_STYLE);
        //      }

        //commented by RD 10/09/2022
        //public virtual void save()
        //{
        //	Session session = HibernateUtil.SessionFactory.openSession();
        //	Transaction transaction = session.beginTransaction();
        //	session.save(this);
        //	transaction.commit();
        //	session.close();
        //}
        //public virtual void update()
        //{
        //	Session session = HibernateUtil.SessionFactory.openSession();
        //	Transaction transaction = session.beginTransaction();
        //	session.update(this);
        //	transaction.commit();
        //	session.close();
        //}

        //commented by RD 10/09/2022
        //public static System.Collections.IList query(string queryString)
        //{
        //	Session session = HibernateUtil.SessionFactory.openSession();
        //	System.Collections.IList result = session.createQuery(queryString).list();
        //	session.close();
        //	return result;
        //}

        //public static System.Collections.IList returnAllObjects()
        //{
        //	return PmsConfig.query("from PmsConfig");
        //}
        //public static System.Collections.IList queryById(string id)
        //{
        //	return PmsConfig.query("from PmsConfig where id ='" + id + "'");
        //}


    }


}