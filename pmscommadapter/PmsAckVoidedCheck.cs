using System;

namespace FlexiBarStub4.flexibar.pmscommadapter
{

    /// RD - 9/9/2022 -  
    /// <summary>
    /// Base Station <-- PMS 
    /// This message is sent to the basestation from the PMS adapter when a void notification for a 
    /// sale has been sent to the
    /// PMS and an acknowledgement has been received in return. The basestation will then modify the status of the
    /// sale to 'void' from its previous state, so we won't send the same void again. 
    /// <br> </summary>
    /// <param name="myCheckId">: The ID of the McsCheck in the database, so that we can change its status. </param>
    /// <param name="myVoidCheckID">: The id of the McsVoidCheck. These are consecutive. We track this number so that
    /// we don't doublepost the same void check.  
    

    public class PmsAckVoidedCheck : PmsMesg, PmsWebMesg
	{

		//private static Logger LOGGER = Logger.getLogger(typeof(PmsAckVoidedCheck));
		protected internal int myCheckId;
		protected internal int myVoidCheckId;

		internal PmsAckVoidedCheck(int pCheckId, int pVoidCheckId)
		{
			myCheckId = pCheckId;
			myVoidCheckId = pVoidCheckId;
		}

		/// <seealso cref= com.minibar.flexibar.framework.PmsSale#getSaleNumber() </seealso>
		public virtual int CheckId
		{
			get
			{
				return myCheckId;
			}
		}

		public virtual int VoidCheckId
		{
			get
			{
				return myVoidCheckId;
			}
		}

		/// <returns> this subclass of PmsMesg if the given bytes are a valid PMS message,
		/// or null if not. The bytes do NOT include the framing and BCC characters (which
		/// have already been checked for validity). </returns>
		internal static PmsAckVoidedCheck decode(sbyte[] data, int offset, int size)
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
			return "PmsAckVoidedCheck: " + " checkId=" + (new int?(myCheckId)).ToString() + " voidCheckid=" + (new int?(myVoidCheckId)).ToString();
		}

		// Encodes the class in a format suitable for use with HTTP. 



	}
}