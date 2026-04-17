// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class DirectConnectedStatusReply : SmallReply
	{
		public DirectConnectedStatusReply() : base(MesgTypes.DIRECT_CONNECTED_STATUS)
		{
		}
		public DirectConnectedStatusReply(int result, int size) : this()
		{
			myResult = result;
			mySize = size;
		}
	} // end class DirectConnectedStatusReply

}