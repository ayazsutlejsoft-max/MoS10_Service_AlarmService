// Version update - Build 1.24
using FlexiBarStub4.DataOperations;
using FlexiBarStub4.utility;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;
using System;
using System.Collections.Generic;


namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// Base Station <-- PMS 
    /// This message is sent to the basestation from the PMS adapter when a sale has been sent to the
    /// PMS and an acknowledgement has been received in return. The basestation then modifies the 
    /// status of the check from intransit to posted. 
    /// </summary>

    public class PmsAckPostedCheck : PmsMesg, PmsWebMesg
	{

		//private static Logger LOGGER = Logger.getLogger(typeof(PmsAckPostedCheck));
		protected internal int myCheckId;


		internal PmsAckPostedCheck(int pCheckId)
		{
			myCheckId = pCheckId;
		}

		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getSaleNumber() </seealso>
		public virtual int CheckId
		{
			get
			{
				return myCheckId;
			}
		}

		/// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
		/// or null if not. The bytes do NOT include the framing and BCC characters (which
		/// have already been checked for validity). </returns>
		internal static PmsAckPostedCheck decode(sbyte[] data, int offset, int size)
		{
			return null; // pro tem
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
			return "PmsAckPostedCheck: " + " checkId=" + (new int?(myCheckId)).ToString();
		}

		public static PmsWebMesg handleMessage(string checkId)
		{
            //RD Commented 10/022/2022
            //LOGGER.debug("[PMSDEBUG - PMSACKPOSTEDCHECK - HANDLEMESSAGE]PmsAckPostedCheck :: handleMessage - Now changing sale " + checkId + " to posted.");
            //IList<McsCheck> checkList = null;
            //checkList = McsCheck.queryById(checkId);
            //IList<Sale> saleList = null;
            //foreach (McsCheck currentCheck in checkList)
            //{
            //	currentCheck.CheckStatus = McsCheck.STATUS_POSTED;
            //	currentCheck.DateStatusChanged = DateTime.Now;
            //	currentCheck.DatePostedPms = DateTime.Now;
            //	currentCheck.update();
            //	LOGGER.debug("[PMSDEBUG - PMSACKPOSTEDCHECK - HANDLEMESSAGE] McsCheck ID: " + checkId + " is now " + currentCheck.CheckStatus + " - " + currentCheck.DatePostedPms);
            //}
            //saleList = Sale.queryByMcsCheck(checkId);
            //foreach (Sale currentSale in saleList)
            //{
            //	currentSale.Status = Sale.STATUS_POSTED;
            //	currentSale.update();
            //	LOGGER.debug("[PMSDEBUG - PMSACKPOSTEDCHECK - HANDLEMESSAGE] Sale ID: " + checkId + " is now " + currentSale.Status);
            //}
            PMSDBConnector pmsdbcon = new();
            Sale sl = new();
            Comretvalues cmrt = new();

            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + int.Parse(checkId) + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());

            sl.SaleId = int.Parse(checkId);
			sl.Sale_PmsStatus = 1;
            cmrt=pmsdbcon.Updtonsndgsldt(sl);
			Device.saleCollectionFrPms.TryRemove(sl.SaleId, out Sale value);

            Helper.WriteToFileAsync(DateTime.Now.ToLocalTime() + " --- " + int.Parse(checkId) + " Comm Err Desc " + cmrt.Comm_ErrorDesc + " --- ", System.Configuration.ConfigurationManager.AppSettings["DataTracePath"].ToString());

            PmsNullResponseToWebMessageQuery nullMsg = new PmsNullResponseToWebMessageQuery();
			return nullMsg;
		}

	}
}