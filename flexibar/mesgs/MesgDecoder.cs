// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary>
    /// Interface of objects that have the ability to decode messages.
    /// That is - to convert from sbyte array of message to object.
    /// </summary>
    public interface MesgDecoder
	{
		/// <summary>
		/// Attempt to decode the given message. </summary>
		/// <param name="buffer"> the array of sbytes containing the message. </param>
		/// <param name="offset"> the index where the message starts. </param> </returns>
		/// <returns> result of the decoding (<seealso cref= mesgs.MesgResults). </seealso>
		/// <exception cref="UndecodableFlexibarMesgException"> if the sbytes provided do not comprise a well-formed Mesg </exception>

//ORIGINAL LINE: int decode(sbyte[] buffer, int offset) throws UndecodableFlexibarMesgException;
		int decode(sbyte[] buffer, int offset);
	}


}