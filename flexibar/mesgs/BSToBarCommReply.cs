using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -           
    /// <summary>                
    /// </summary>
    public class BSToBarCommReply : BigReply
	{
		private const int DATA_SIZE = 4;

		public BSToBarCommReply()
		{
		}

		public BSToBarCommReply(int type) : base(type)
		{
		}

		public BSToBarCommReply(int type, int result) : base(type, result)
		{
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[4 + (tail == null ? 0 : tail.Length)];
			Utils.intToLittleEndian(this.mySeqN, res, 0, 4);
			if (tail != null)
			{
				Array.Copy(tail, 0, res, 4, tail.Length);
			}

			return base.encode(res);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (this.myDataOffset + 4 <= buffer.Length)
			{
				this.mySeqN = Utils.littleEndianToInt(buffer, this.myDataOffset, 4);
				this.myDataOffset += 4;
				return res;
			}
			else
			{
				//throw new MesgTooSmallException();
			}
			return res;
		}
	}

}
