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
    public class BSToBarCommCmd : BigCmd
	{
		public BSToBarCommCmd()
		{
		}

		public BSToBarCommCmd(int type) : base(type)
		{
		}

		public BSToBarCommCmd(int type, int result) : base(type, result)
		{
		}

		private const int DATA_SIZE = 4;

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];

			Utils.intToLittleEndian(mySeqN, res, 0, DATA_SIZE);

			if (tail != null)
			{
				Array.Copy(tail, 0, res, DATA_SIZE, tail.Length);
			}

			return base.encode(res);
		}

		/// <summary>
		/// Attempt to decode the given message to a BSToBarCommCmd.
		/// Complete messages are never of this class; only sub-classes are complete, so
		/// don't try to decode the data[] part of the message (that will be done by the
		/// sub-classes). </summary>
		/// <param name="buffer"> the array of bytes containing the message. </param>
		/// <param name="offset"> the index where the message starts. </param> </returns>
		/// <returns> the result of the decoding (<seealso cref= mesg.MesgResults). </seealso>
		/// <exception cref="UndecodableFlexibarMesgException">  </exception>
		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					mySeqN = Utils.littleEndianToInt(buffer, myDataOffset, DATA_SIZE);
					myDataOffset += DATA_SIZE;
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		} // end decode()

	}
}
