using System;

/// 
namespace FlexiBarStub4.flexibar.pmscommadapter.pmsmonitor
{
    /// RD - 9/9/2022 -  
    /// <summary>   
    /// 
    /// </summary>

    
    public class PmsCommDataCooked : PmsCommData
	{

		protected internal DateTime myTime;

		protected internal string myMessage;

		/// <param name="time"> </param>
		/// <param name="message"> </param>
		public PmsCommDataCooked(DateTime time, string message)
		{
			myTime = time;
			myMessage = message;
		}

		/// <returns> Returns the myMessage. </returns>
		public virtual string Message
		{
			get
			{
				return myMessage;
			}
		}

		/// <returns> Returns the myTime. </returns>
		public virtual DateTime Time
		{
			get
			{
				return myTime;
			}
		}
		/// <seealso cref= java.lang.Object#toString() </seealso>
		public override string ToString()
		{
			return "PmsCommDataCooked: Time=" + Time + ", Message=" + Message;
		}
	}

}