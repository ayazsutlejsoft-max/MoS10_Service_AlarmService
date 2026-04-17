// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022      

    /// <summary>
    /// Message with 1-sbyte size field.
    /// </summary>
    public class SmallMesg : FlexiBarStub4.flexibar.mesgs.Mesg
	{
		public SmallMesg()
		{
		}

		public SmallMesg(int type) : base(type)
		{
		}

		public SmallMesg(int type, int result) : base(type, result)
		{
		}

		public SmallMesg(int type, int result, object data) : base(type, result, data)
		{
		}

		public override  int getSizeSize()
		{
			return 1;
		}
		

	} // end class SmallMesg


}