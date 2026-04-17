using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 31/07/2022 -           
    /// <summary>                
    /// </summary>
    public class BigReply : BigMesg
	{
		public BigReply() : base()
		{
			myIsReply = true;
		}

		public BigReply(int type) : base(type)
		{
			myIsReply = true;
		}

		public BigReply(int type, int result) : base(type, result)
		{
			myIsReply = false;
		}

		public BigReply(int type, int result, object data) : base(type, result, data)
		{
			myIsReply = false;
		}

		/// <returns> a BigReply decoded from buffer[offset...]. </returns>
		
		//ORIGINAL LINE: public static BigReply decodeMesg(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public static BigReply decodeMesg(sbyte[] buffer, int offset)
		{
			BigReply bigReply = new BigReply();
			int res = bigReply.decode(buffer, offset);
			if (bigReply.isReply())
			{
				if (res == MesgResults.OK || res == MesgResults.BAR_COMM_CMD_CRC || res == MesgResults.BAR_COMM_REPLY_CRC || res == MesgResults.BAR_COMM_REPLY_TIMEOUT)
				{
					switch (bigReply.getType())
					{
						case MesgTypes.SEND_TO_BAR:
							((MesgDecoder)(bigReply = new SendToBarReply())).decode(buffer, offset);
							break;
						//case MesgTypes.SET_TRACING:
						//	((MesgDecoder)(bigReply = new SetTracingReply())).decode(buffer, offset);
						//	break;
						//default:
						//	throw new BadMesgTypeException();
					}
				}
			}
			else
			{
				//throw new NotAReplyException();
			}
			return bigReply;
		}

		public override string ToString()
		{
			return "BigReply:" + base.ToString();
		}
	} // end class BigReply

}
