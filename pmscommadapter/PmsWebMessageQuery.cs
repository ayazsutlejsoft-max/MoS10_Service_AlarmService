using System;
using System.Collections.Generic;


namespace FlexiBarStub4.flexibar.pmscommadapter
{

    /// RD - 9/9/2022 -  
    /// <summary>
    /// Serial adapter queries web application. 
    /// </summary>

    public class PmsWebMessageQuery : PmsMesg, PmsWebMesg
	{
		//private static Logger ourLogger = Logger.getLogger(typeof(PmsWebMessageQuery));
		internal string rawMessage = "";
		internal long myTransactionNumber;
		internal long myVoidNumber;
		internal bool myIsOffline;


		internal PmsWebMessageQuery(long pTransactionNumber, long pVoidNumber, string pRawMessage, bool pIsOffline)
		{
			myTransactionNumber = pTransactionNumber;
			rawMessage = pRawMessage;
			myIsOffline = pIsOffline;
			myVoidNumber = pVoidNumber;
		}

		internal PmsWebMessageQuery(long pTransactionNumber, string pRawMessage, bool pIsOffline)
		{
			myTransactionNumber = pTransactionNumber;
			rawMessage = pRawMessage;
			myIsOffline = pIsOffline;
			myVoidNumber = 0;
		}

		/// 
		/// <summary>
		/// Placeholder method to fulfill requirements of extending abstract class PmsMesg. 
		/// </summary>


		public override int encode(sbyte[] buffer)
		{
			return 0;
		}
		public override string ToString()
		{
			return "PmsWebMessageQuery: " + "myTransactionNumber = " + myTransactionNumber + " myVoidNumber " + myVoidNumber + " rawMessage " + rawMessage + " myIsOffline=" + (new bool?(myIsOffline)).ToString();
		}

        // Encodes the class in a format suitable for use with HTTP. 

        //Commented by RD 10/09/2022 to be revived later
        //      public static PmsMesg handleMessage(Hotel theHotel, bool restartPending, string isOfflineString, string rawMessage, string stringTransactionNumber, string stringVoidNumber)
        //{
        //          //Commented by RD 10/09/2022 to be revived later
        //          //		if (string.ReferenceEquals(isOfflineString, null))
        //          //		{
        //          //			isOfflineString = "true";
        //          //		}
        //          //		Hotel hotel = Hotel.Hotel;
        //          //		hotel.StaticPmsIsOffline = new bool?(isOfflineString);
        //          //		hotel.update();
        //          //		long? storedMessageCount2 = RawPmsMessage.returnCount();
        //          //		if (storedMessageCount2 > RawPmsMessage.maxQueueSize())
        //          //		{
        //          //			RawPmsMessage.deleteAllObjects();
        //          //		}
        //          //		RawPmsMessage newRawMsg = new RawPmsMessage(rawMessage);
        //          //		try
        //          //		{
        //          //			newRawMsg.save();
        //          //		}
        //          //		catch (org.hibernate.exception.DataException e)
        //          //		{
        //          //			ourLogger.error("Data Exception while storing raw PMS message: " + rawMessage + ": Exception " + e);
        //          //		}

        //          //		if (!rawMessage.Equals("false", StringComparison.OrdinalIgnoreCase))
        //          //		{
        //          //			ourLogger.debug("PMS raw : " + rawMessage);
        //          //		}

        //          //		// if a restart is pending, respond with a restart message. 
        //          //		if (restartPending)
        //          //		{
        //          //			restartPending = false;
        //          McsPmsRestartMesg restartMsg = new McsPmsRestartMesg();
        //	return restartMsg;
        //	//		}

        //	//		long transactionNumber = long.Parse(stringTransactionNumber);

        //	//		long voidNumber = long.Parse(stringVoidNumber);

        //	//		// First , find the last transaction number sent by this hotel to the PMS. 
        //	//		// increment the hotel's transaction counter on the assumption that, if the PMS is requesting
        //	//		// transaction # X, it has already processed transaction X-1. This assumes that the value is greater
        //	//		// than the current value of transaction counter. If it isn't, just leave it alone. Then do the same
        //	//		// with voids. 
        //	//		string transactionType = theHotel.PmsTransactionType;
        //	//		if (!theHotel.SystemType.Equals("MCS"))
        //	//		{ //Smartcube
        //	//			transactionType = "Individual Sale"; //this is a safe guard; it is STANDARD that if the systemType is SmartCube : this will ALWAYS process checks as Individual Sales
        //	//		}

        //	//		HotelPostedTransactionCounter aCounter = HotelPostedTransactionCounter.Instance;
        //	//		if ((transactionNumber - 1) > aCounter.PostedTransactionCounter.longValue())
        //	//		{
        //	//			aCounter.PostedTransactionCounter = new long?(transactionNumber - 1);
        //	//			aCounter.update();
        //	//		}
        //	//		if ((voidNumber - 1) > aCounter.PostedVoidTransactionCounter.longValue())
        //	//		{
        //	//			aCounter.PostedVoidTransactionCounter = new long?(voidNumber - 1);
        //	//			aCounter.update();
        //	//		}
        //	//		IList<McsCheck> currentCheckList = McsCheck.queryById(stringTransactionNumber);
        //	////		ourLogger.error ("currentCheckList size = " + currentCheckList.size());
        //	//		if (currentCheckList.Count > 0)
        //	//		{
        //	//			ourLogger.error("Found next saleId " + stringTransactionNumber);
        //	//			McsCheck currentCheck = currentCheckList[0];
        //	//			ourLogger.error("checking complimentary " + currentCheck.CheckStatus);
        //	//			if (currentCheck.CheckStatus.Equals(McsCheck.STATUS_COMPLIMENTARY))
        //	//			{
        //	//				//if it is, update the transaction counter
        //	//				ourLogger.error("updated transaction to" + (aCounter.PostedTransactionCounter + 1));
        //	//				aCounter.PostedTransactionCounter = new long?(aCounter.PostedTransactionCounter + 1);
        //	//				aCounter.update();
        //	//				//send back the transaction counter, like it would on start up
        //	//				PmsUpdateSaleCounterMesg responseMsg = new PmsUpdateSaleCounterMesg(aCounter.PostedTransactionCounter.intValue(), aCounter.PostedVoidTransactionCounter.intValue());
        //	//				return responseMsg;
        //	//			}
        //	//		}
        //	//		if (transactionType.Equals("Individual Sale"))
        //	//		{
        //	////			ourLogger.debug("Transaction Type is Individual Sale");
        //	//			// Retrieve the sale which has the requested transaction id and return it. If it doesn't
        //	//			// exist, return NullMessageResponse. 
        //	//			IList<Sale> saleList = Sale.queryByTransactionIdOrGreater(stringTransactionNumber);
        //	//			Sale returnedSale = null;
        //	//			if (saleList.Count > 0)
        //	//			{
        //	//				returnedSale = saleList[0];
        //	//			}

        //	//			// Also see if we have a voided sale with a void_intransit state that needs to be sent.
        //	//			Sale voidSale = null;
        //	//			IList<VoidMcsCheck> voidMcsCheckList = VoidMcsCheck.queryByIdOrGreater(stringVoidNumber);
        //	//			foreach (VoidMcsCheck currentVoidCheck in voidMcsCheckList)
        //	//			{
        //	//				if (voidSale == null)
        //	//				{
        //	//					IList<Sale> voidList = Sale.queryVoidInTransitByTransactionIdOrGreater(currentVoidCheck.CheckNumber.ToString());
        //	//					if (voidList.Count > 0)
        //	//					{
        //	//						Sale potentialVoid = voidList[0];
        //	//						if (potentialVoid.Status.Equals(Sale.STATUS_VOID_IN_TRANSIT))
        //	//						{
        //	//							voidSale = voidList[0];
        //	//						}
        //	//					}
        //	//				}
        //	//			}

        //	//			if (returnedSale == null)
        //	//			{
        //	//				// there must be a void sale and the corresponding transaction must be fully posted,
        //	//				// not just in transit.  
        //	//				if (voidSale != null)
        //	//				{
        //	//					return transmitIndividualSaleVoidToPms(voidSale);
        //	//				}
        //	//				// sale with this check id hasn't occurred yet, or the sale is pending, or the 
        //	//				// product isn't in the database.

        //	//				// determine if there is a pending check in the 
        //	//				// database. Get the check with the earliest timestamp and a 
        //	//				// "pending" status. 
        //	//				McsCheck aCheck = McsCheck.EarliestPendingCheck;
        //	//				if (aCheck != null)
        //	//				{
        //	//					GregorianCalendar aCalendar = new GregorianCalendar();
        //	//					aCalendar.Time = aCheck.DateOfSale;
        //	//					aCalendar.add(DateTime.SECOND, theHotel.PmsTimeDelay.intValue());
        //	//					DateTime gracePeriodExpires = aCalendar.Time;
        //	//					DateTime timeNow = DateTime.Now;
        //	//					if (timeNow > gracePeriodExpires || (!theHotel.IsPmsTimeDelayEnabled))
        //	//					{
        //	//					// The grace period has expired or we aren't using a grace period. Therefore 
        //	//					// assign a transaction number to all sales associated with this check.
        //	//					// This will ensure the loop above posts them in future messages. 
        //	//					// Also, change the various attributes of this check to reflect the fact that
        //	//					// it has been posted. 
        //	//					// Note that there is only one sale per check in the individual
        //	//					// sale method. 
        //	//						IList<Sale> checkSaleList = Sale.queryByMcsCheckNoVoids(aCheck.Id.ToString());
        //	//						foreach (Sale currentSale in checkSaleList)
        //	//						{
        //	//							currentSale.TransactionId = aCheck.Id;
        //	//							currentSale.Status = Sale.STATUS_IN_TRANSIT;
        //	//							currentSale.update();
        //	//							Event myEvent2 = new Event("transactionInTransit", currentSale.RoomNumber, "PMS", "NONE", "NONE", "Transaction now in transit " + currentSale.TransactionId, DateTime.Now);
        //	//							myEvent2.save();

        //	//						}

        //	//						aCheck.CheckStatus = McsCheck.STATUS_IN_TRANSIT;
        //	//						aCheck.DateStatusChanged = DateTime.Now;
        //	//						aCheck.DatePostedPms = DateTime.Now;
        //	//						aCheck.update();
        //	//					}
        //	//				}
        //	//				// Do the same for the next void_pending check to make it possible to send a void. 
        //	//				NextVoidPendingToVoidInTransit = transactionType;
        //	//				// regardless of whether a pending check and it's sales were marked for posting or not,
        //	//				// no transaction will be returned as a result of THIS specific call, so the null message 
        //	//				// will be returned. 

        //	//				PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();


        //	//				return nullMsg;
        //	//			}
        //	//			else
        //	//			{
        //	//				// Transaction is a sale which we have already attempted to post, which will be sent back to the database. 
        //	//				Event myEvent = new Event("sendtransactiontoPMS", returnedSale.RoomNumber, "PMS", "NONE", "NONE", "Sending transaction " + stringTransactionNumber, DateTime.Now);
        //	//				myEvent.save();
        //	//				DateTime currentTime = DateTime.Now;
        //	//				int productPhoneId = 0;
        //	//				try
        //	//				{
        //	//					productPhoneId = int.Parse(returnedSale.ProductPhoneId.Trim());
        //	//				}
        //	//				catch (System.FormatException)
        //	//				{
        //	//				}
        //	//				catch (System.NullReferenceException)
        //	//				{
        //	//				}
        //	//				ourLogger.debug("Creating McsPmsSaleMesg for Room " + returnedSale.RoomNumber + ". Price: " + returnedSale.SalePrice + " Tax: " + Convert.ToDouble(returnedSale.TaxField) + " Service Charge: " + returnedSale.ServiceCharge);
        //	//				McsPmsSaleMesg testSaleMsg = new McsPmsSaleMesg(false, false, returnedSale.RoomNumber, returnedSale.RoomAccountNumber, returnedSale.SaleTimeStamp.Time, currentTime.Ticks, productPhoneId, returnedSale.ProductName, returnedSale.LineTotal, returnedSale.SalePrice, returnedSale.TransactionId.intValue(), int.Parse(returnedSale.ItemNumber.Trim()), returnedSale.TransactionId.intValue(), Convert.ToDouble(returnedSale.TaxField), returnedSale.ServiceCharge);
        //	//					return testSaleMsg;
        //	//			}
        //	//		} // If transaction type is "Individual Sale"
        //	//			if (transactionType.Equals("Total Check"))
        //	//			{
        //	//				// Retrieve the check which has the requested id and return it.
        //	//				// If the check exists but is void, increment the check id to request on the pm
        //	//				// adapter.  
        //	//				// Otherwise, if the check doesn't exist, or if it DOES exist and has not yet been assigned a transaction id,
        //	//				// see if a pending check is available and if so, if it meets the criteria to be 
        //	//				// posted. If it does, assign it a transaction id so it will be transmitted to the 
        //	//				// adapter on the next pass. Regardless of whether this is done or not, return NullMessageResponse. 
        //	//				// If it will be sent ,it will be transmitted on the next pass through. 

        //	//				IList<McsCheck> checkList = McsCheck.queryById(stringTransactionNumber);
        //	//				McsCheck returnedCheck = null;
        //	//				foreach (McsCheck currentCheck in checkList)
        //	//				{ // there should be only one.
        //	//					returnedCheck = currentCheck;
        //	//				}

        //	//				McsCheck voidCheck = null;
        //	//				IList<VoidMcsCheck> voidMcsCheckList = VoidMcsCheck.queryByIdOrGreater(stringVoidNumber);
        //	//				foreach (VoidMcsCheck currentVoidCheck in voidMcsCheckList)
        //	//				{
        //	//					if (voidCheck == null)
        //	//					{
        //	//						voidCheck = McsCheck.queryVoidInTransitByIdOrGreater(currentVoidCheck.Id.ToString());
        //	//					}
        //	//				}

        //	////				McsCheck voidCheck = McsCheck.queryVoidInTransitByIdOrGreater(stringVoidNumber); 

        //	//				bool processVoid = false;
        //	//				bool processPending = false;
        //	//				if (returnedCheck == null)
        //	//				{
        //	////					ourLogger.debug("returned check is null. process pending check if any.");
        //	//					if (voidCheck != null)
        //	//					{
        //	//						processVoid = true;
        //	//					}
        //	//					else
        //	//					{
        //	//						processPending = true;
        //	//					}
        //	//				}
        //	//				else if (returnedCheck.TransactionId == null)
        //	//				{
        //	//					ourLogger.error("transaction id is null. Process pending check if any");
        //	//					processPending = true;
        //	//				}
        //	//				else if ((!(returnedCheck.Id.Equals(returnedCheck.TransactionId))) && (!returnedCheck.CheckStatus.Equals(McsCheck.STATUS_VOID)))
        //	//				{
        //	//					ourLogger.debug("Transaction exists , is not equal to check and not void. Process pending check if any.");
        //	//					processPending = true;
        //	//				}
        //	//				if (processVoid)
        //	//				{
        //	//					return transmitTotalCheckVoidToPms(voidCheck);
        //	//				}
        //	//				else if (processPending)
        //	//				{
        //	//					McsCheck aCheck = McsCheck.EarliestPendingCheck;
        //	//					if (aCheck != null)
        //	//					{
        //	//						GregorianCalendar aCalendar = new GregorianCalendar();
        //	//						aCalendar.Time = aCheck.DateOfSale;
        //	//						aCalendar.add(DateTime.SECOND, theHotel.PmsTimeDelay.intValue());
        //	//						DateTime gracePeriodExpires = aCalendar.Time;
        //	//						DateTime timeNow = DateTime.Now;
        //	//						if (timeNow > gracePeriodExpires || (!theHotel.IsPmsTimeDelayEnabled))
        //	//						{
        //	//						// if the grace period is up or waiting period is not enabled, assign the next 
        //	//						// transaction id to the earliest pending check.  Mark this check and it's 
        //	//						// constituent sales 'posted', as they will now be transmitted to the PMS on the next
        //	//						// loop. 
        //	//							IList<Sale> saleList = Sale.queryByMcsCheckNoVoids(aCheck.Id.ToString());
        //	//							foreach (Sale currentSale in saleList)
        //	//							{
        //	//								currentSale.Status = Sale.STATUS_IN_TRANSIT;
        //	//								currentSale.update();
        //	//							}
        //	//							aCheck.TransactionId = aCheck.Id;
        //	//							Event myEvent2 = new Event("transactionInTransit", aCheck.RoomNumber, "PMS", "NONE", "NONE", "Transaction now in transit " + aCheck.Id, DateTime.Now);
        //	//							myEvent2.save();
        //	//							aCheck.CheckStatus = McsCheck.STATUS_IN_TRANSIT;
        //	//							aCheck.DateStatusChanged = DateTime.Now;
        //	//							aCheck.DatePostedPms = DateTime.Now;
        //	//							aCheck.update();
        //	//							ourLogger.debug("McsCheck: " + aCheck.TransactionId + " now STATUS_IN_TRANSIT");
        //	//						}

        //	//					}
        //	//					// Do the same for the next void_pending check to make it possible to send a void. 
        //	//					NextVoidPendingToVoidInTransit = transactionType;
        //	//					PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();

        //	//					return nullMsg;
        //	//				}
        //	//				else if (returnedCheck.CheckStatus.Equals(McsCheck.STATUS_VOID) || returnedCheck.CheckStatus.Equals(McsCheck.STATUS_VOID_PENDING) || returnedCheck.CheckStatus.Equals(McsCheck.STATUS_VOID_IN_TRANSIT))
        //	//				{
        //	//					int newTransactionNumber = int.Parse(stringTransactionNumber.Trim());
        //	//					ourLogger.debug("transaction counter incremented from " + stringTransactionNumber + " to " + newTransactionNumber);
        //	//					PmsUpdateSaleCounterMesg incrementMsg = new PmsUpdateSaleCounterMesg(newTransactionNumber);
        //	//					return incrementMsg;
        //	//				}
        //	//				else if (returnedCheck.Id.Equals(returnedCheck.TransactionId))
        //	//				{
        //	//					ourLogger.debug("Sending check message " + stringTransactionNumber + " for Room " + returnedCheck.RoomNumber);
        //	//					DateTime currentTime = DateTime.Now;
        //	//					returnedCheck.DatePostedPms = currentTime;
        //	//					returnedCheck.update();
        //	//					Event myEvent = new Event("sendtransactiontoPMS", returnedCheck.RoomNumber, "PMS", "NONE", "NONE", "Sending transaction " + stringTransactionNumber, DateTime.Now);
        //	//					myEvent.save();
        //	//					McsPmsSaleMesg testSaleMsg = new McsPmsSaleMesg(false, false, returnedCheck.RoomNumber, returnedCheck.RoomAccountNumber, returnedCheck.DateOfSale.Time, currentTime.Ticks, int.Parse("0"), "Minibar Sales", returnedCheck.GrandTotal, returnedCheck.SubTotal, int.Parse(stringTransactionNumber.Trim()), int.Parse("0"), int.Parse(stringTransactionNumber.Trim()), returnedCheck.Taxes, returnedCheck.ServiceCharge); // First is supposed to be item number, inapplicable to lump check.


        //	//					return testSaleMsg;

        //	//				}
        //	//				else
        //	//				{
        //	//					ourLogger.debug("Check found but it is neither void nor does it have a transaction number. Returning null response");
        //	//					PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();


        //	//					return nullMsg;
        //	//				}
        //	//			}
        //	//			else
        //	//			{
        //	//				ourLogger.error("Unrecognized transaction type " + transactionType + "; no sale sent to PMS");
        //	//				return null;
        //	//			}
        //}
        ///// 
        /// <summary>
        /// Send a  void_intransit sale message to the PMS in order to cancel the sale. This one 
        /// sends an entire check as a lump sum. </summary>
        /// <param name="pVoidCheck"> : Sale. The thing we are voiding. </param>

        //Commented by RD 10/09/2022 to be revived later
        //public static PmsMesg transmitTotalCheckVoidToPms(McsCheck pVoidCheck)
        //{
        //Commented by RD 10/09/2022 to be revived later
        //Event myEvent = new Event("sendvoidtransactiontoPMS", pVoidCheck.RoomNumber, "PMS", "NONE", "NONE", "Sending transaction " + pVoidCheck.Id, DateTime.Now);
        //myEvent.save();

        //// Find the corresponding void check. 
        //VoidMcsCheck aVoidMcsCheck = null;
        //IList<VoidMcsCheck> voidList = VoidMcsCheck.queryByCheckNumber(pVoidCheck.Id.ToString());
        //foreach (VoidMcsCheck currentVoidCheck in voidList)
        //{
        //	aVoidMcsCheck = currentVoidCheck;
        //}
        //int voidId = -10;
        //try
        //{
        //	voidId = aVoidMcsCheck.Id.intValue();
        //}
        //catch (System.NullReferenceException)
        //{
        //}
        //          McsPmsSaleMesg voidSaleMsg = new McsPmsSaleMesg(true, false, pVoidCheck.RoomNumber, pVoidCheck.RoomAccountNumber, pVoidCheck.DateOfSale.Time, (DateTime.Now).Ticks, int.Parse("0"), "Minibar Sales", pVoidCheck.GrandTotal, pVoidCheck.SubTotal, pVoidCheck.Id.intValue(), int.Parse("0"), voidId, pVoidCheck.Taxes, pVoidCheck.ServiceCharge); // First is supposed to be item number, inapplicable to lump check.


        //	return voidSaleMsg;

        //}
        /// <summary>
        /// Scan the list for the next void_pending transaction and flip it to void_intransit so it will be 
        /// sent to the PMS. </summary>
        /// <param name="pTypeOfTransaction"> - "Individual Sale" or "Total Check". Indicates whether we send individual
        /// 		sales to the PMS or the entire check as a single entry. Used in event accounting in the method. </param>

        //Commented by RD 10/09/2022 to be revived later
        //public static string NextVoidPendingToVoidInTransit
        //{
        //	set
        //	{
        ////		ourLogger.debug("PmsWebMessageQuery - setNextVoidPendingToVoidInTransit: "+value);
        //		McsCheck aCheck = McsCheck.EarliestVoidPendingCheck;
        //		if (aCheck != null)
        //		{
        //			IList<Sale> checkSaleList = Sale.queryByMcsCheck(aCheck.Id.ToString());
        //			foreach (Sale currentSale in checkSaleList)
        //			{
        //				currentSale.TransactionId = aCheck.Id;
        //				currentSale.Status = Sale.STATUS_VOID_IN_TRANSIT;
        //				currentSale.update();
        //				if (value.Equals("Individual Sale"))
        //				{
        //					Event myEvent = new Event("transactionInVoidTransit", currentSale.RoomNumber, "PMS", "NONE", "NONE", "Transaction now in transit " + currentSale.TransactionId, DateTime.Now);
        //					myEvent.save();
        //				}
        //			}

        //			aCheck.CheckStatus = McsCheck.STATUS_VOID_IN_TRANSIT;
        //			aCheck.DateStatusChanged = DateTime.Now;
        //			if (value.Equals("Total Check"))
        //			{
        //				Event myEvent = new Event("transactionInVoidTransit", aCheck.RoomNumber, "PMS", "NONE", "NONE", "Transaction now in transit " + aCheck.Id, DateTime.Now);
        //				myEvent.save();
        //			}
        //			aCheck.update();
        //		}
        //	}
        //}
        /// 
        /// <summary>
        /// Send an individual void_intransit sale message to the PMS in order to cancel the sale. </summary>
        /// <param name="pVoidSale"> : Sale. The thing we are voiding. </param>

        //public static PmsMesg transmitIndividualSaleVoidToPms(Sale pVoidSale)
        //{

        //  // Find the corresponding void check. 
        //	VoidMcsCheck aVoidMcsCheck = null;
        //	IList<VoidMcsCheck> voidList = VoidMcsCheck.queryByCheckNumber(pVoidSale.McsCheck.ToString());
        //	foreach (VoidMcsCheck currentVoidCheck in voidList)
        //	{
        //		aVoidMcsCheck = currentVoidCheck;
        //	}
        //	int voidId = -10;
        //	try
        //	{
        //		voidId = aVoidMcsCheck.Id.intValue();
        //	}
        //	catch (System.NullReferenceException)
        //	{
        //	}

        //	McsPmsSaleMesg voidSaleMsg = new McsPmsSaleMesg(true, false, pVoidSale.RoomNumber, pVoidSale.RoomAccountNumber, pVoidSale.SaleTimeStamp.Time, (DateTime.Now).Ticks, int.Parse(pVoidSale.ProductPhoneId.Trim()), pVoidSale.ProductName, pVoidSale.LineTotal, pVoidSale.SalePrice, pVoidSale.TransactionId.intValue(), int.Parse(pVoidSale.ItemNumber.Trim()), voidId, Convert.ToDouble(pVoidSale.TaxField), pVoidSale.ServiceCharge);


        //	Event myEvent = new Event("sendvoidtransactiontoPMS", pVoidSale.RoomNumber, "PMS", "NONE", "NONE", "Sending transaction " + pVoidSale.TransactionId, DateTime.Now);
        //	myEvent.save();
        //	return voidSaleMsg;
        //}


        public virtual long VoidNumber
		{
			get
			{
				return myVoidNumber;
			}
			set
			{
				myVoidNumber = value;
			}
		}

		public virtual string RawMessage
		{
			get
			{
				return rawMessage;
			}
			set
			{
				rawMessage = value;
			}
		}


		public virtual bool IsOffline
		{
			get
			{
				return myIsOffline;
			}
			set
			{
				myIsOffline = value;
			}
		}

	}
}