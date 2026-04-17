

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>
    /// This represents the reply to a message of type SEND_TO_PHYSICAL, from bar to bar comm module.
    /// </summary>
    public class SendToPhysicalReply : HostToBarReply
	{
		public SendToPhysicalReply() : base(MesgTypes.SEND_TO_PHYSICAL)
		{
		}

		public SendToPhysicalReply(int result, MesgEncoder data) : this()
		{
			myResult = result;
			myData = data;
		}

		public SendToPhysicalReply(bool directConn, bool miscon, int result, int size, int barAddress, SmallReply data) : this()
		{
			myMisconfigured = miscon;
			myDirectConnected = directConn;
			myResult = result;
			mySize = size;
			myBarAddress = barAddress;
			myData = data;
		}

		public override sbyte[] encode()
		{
			return base.encode(myData == null ? null : ((MesgEncoder)myData).encode());
		}

		/// <summary>
		/// Attempt to decode the given message to a SendToPhysicalReply. </summary>
		/// <param name="buffer"> the array of sbytes containing the message. </param>
		/// <param name="offset"> the index where the message starts. </param> </returns>
		/// <returns> the result of the decoding (<seealso cref= mesg.MesgResults). </seealso>
		/// <exception cref="UndecodableFlexibarMesgException">  </exception>

//ORIGINAL LINE: public int decode(sbyte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset < buffer.Length)
				{
					myData = SmallReply.decodeMesg(buffer, myDataOffset);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		} // end decode()

		public override string ToString()
		{
			return base.ToString() + " data=" + (myData == null ? "none" : myData.ToString());
		}

		public override string traceString()
		{
			return MesgTypes.mesgTypeName(getType()) + "[" + "result=" + MesgResults.mesgResultName(myResult) + " barAddress=" + base.BarAddress + " misconfigured=" + myMisconfigured + " directConnected=" + myDirectConnected + Mesg.traceString(myData) + "]";
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && myBarAddress == ((SendToPhysicalReply)other).BarAddress && myMisconfigured == ((SendToPhysicalReply)other).Misconfigured && myDirectConnected == ((SendToPhysicalReply)other).DirectConnected && (myData == null ? true : ((Mesg)myData).isSame((Mesg) other.getData()));
		}
	}


}