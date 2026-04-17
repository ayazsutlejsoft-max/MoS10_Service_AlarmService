// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary>
    /// Interface of objects that have the ability to encode messages.
    /// That is - to convert from object to sbyte array of message.
    /// </summary>
    public interface MesgEncoder
	{
		/// <summary>
		/// Return the encoding of the header defined by the object where this method is,
		/// followed by the encoding of the object's data (another MesgEncoder).
		/// </summary>
		sbyte[] encode();

		/// <summary>
		/// Return the encoding of the header defined by the object where this method is,
		/// followed by the given data.
		/// </summary>
		sbyte[] encode(sbyte[] data);
	}


}