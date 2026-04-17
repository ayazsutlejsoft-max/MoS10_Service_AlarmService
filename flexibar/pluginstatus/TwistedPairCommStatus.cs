using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class TwistedPairCommStatus : HostCommStatus
	{

		private static int DATA_SIZE = 1 * Limits.SIZEOF_BYTE;

		//private static Logger ourLogger = Logger.getLogger(typeof(CoaxCommStatus));

		public TwistedPairCommStatus() : base(PluginTypes.TP_COMM)
		{
		}

		public TwistedPairCommStatus(int pMessageCount, int pCrcErrorCount, int pGipTimeoutCount, int pVersion) : base(PluginTypes.TP_COMM)
		{
			myMessageCount = pMessageCount;
			myCrcErrorCount = pCrcErrorCount;
			myGipTimeoutCount = pGipTimeoutCount;
			myVersion = pVersion;
		}

		//public virtual string encodeHTTP()
		//{
		//	string result = "";
		//	result += base.encodeHTTP();
		//	return result;
		//}

		public static TwistedPairCommStatus decodeHTTP(string msg)
		{

			TwistedPairCommStatus result = null;
			HostCommStatus superResult = null;
			//superResult = HostCommStatus.decodeHTTP(msg); not required
			//to be removed - -RD 12/07/2022

			if (superResult == null)
			{
				return null;
			}

			int pMessageCount = superResult.MessageCount;
			int pCrcErrorCount = superResult.CrcErrorCount;
			int pGipTimeoutCount = superResult.GipTimeoutCount;

			if (pMessageCount != null && pCrcErrorCount != null && pGipTimeoutCount != null)
			{
				result = new TwistedPairCommStatus(pMessageCount, pCrcErrorCount, pGipTimeoutCount, superResult.Version);
			}
			return result;
		}

	}


}
