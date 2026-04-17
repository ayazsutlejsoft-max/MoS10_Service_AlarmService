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
    public class BigMesg : Mesg
	{
		public BigMesg()
		{
		}

		public BigMesg(int type) : base(type)
		{
		}

		public BigMesg(int type, int result) : base(type, result)
		{
		}

		public BigMesg(int type, int result, object data) : base(type, result, data)
		{
		}
		public override int getSizeSize()
		{
			return 2;
		}
		protected internal virtual int decodeResult(int result)
		{
			return (sbyte)(result & MesgResults.RESULT_MASK);
		}
	} // end class BigMesg

}
