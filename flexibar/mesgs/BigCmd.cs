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
    public class BigCmd : BigMesg
	{
		public BigCmd() : base()
		{
			myIsReply = false;
		}

		public BigCmd(int type) : base(type)
		{
			myIsReply = false;
		}

		public BigCmd(int type, int result) : base(type, result)
		{
			myIsReply = false;
		}

		public BigCmd(int type, int result, object data) : base(type, result, data)
		{
			myIsReply = false;
		}

		/// <returns> a BigCmd decoded from buffer[offset...]. This will never be
		/// null; it will always be possible to call Mesg::getResult(). Only if that returns
		/// OK, should Mesg::getData() be called. </returns>
		
		//ORIGINAL LINE: public static BigCmd decodeMesg(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public static BigCmd decodeMesg(sbyte[] buffer, int offset)
		{
			BigCmd res = new BigCmd();

			if (res.decode(buffer, offset) == MesgResults.OK)
			{
				if (!res.isReply())
				{
					switch (res.getType())
					{
						case MesgTypes.SEND_TO_BAR:
							((MesgDecoder)(res = new SendToBarCmd())).decode(buffer, offset);
							break;
						//case MesgTypes.SET_TRACING:
						//	((MesgDecoder)(res = new SetTracingCmd())).decode(buffer, offset);
						//	break;
						//default:
						//	throw new BadMesgTypeException();
					}
				}
				else
				{
					//throw new NotACommandException();
				}
			}

			return res;
		}

		public override string ToString()
		{
			return "BigCmd:" + base.ToString();
		}

		/// <summary>
		/// Returns the reply type corresponding to this message<br/> </summary>
		/// <returns> the reply type  </returns>
		/// Commented for now -- RD 06/07/2022
		//public virtual Type ReplyType
		//{
		//	get
		//	{
		
		//		string cmdName = this.GetType().FullName;
		//		//Debug.Assert(cmdName.EndsWith("Cmd", StringComparison.Ordinal), cmdName);
		//		string replyName = cmdName.Substring(0, cmdName.LastIndexOf("Cmd", StringComparison.Ordinal)) + "Reply";
		//		try
		//		{
		//			return (Type)Type.GetType(replyName);
		//		}
		//		//catch (ClassNotFoundException e)
		//		//{
		//		//	throw new Exception("Cannot find class " + replyName, e);
		//		//}
		//		catch(Exception ex)
  //              {

  //              }
		//	}
		//}
	} // end class BigCmd

}
