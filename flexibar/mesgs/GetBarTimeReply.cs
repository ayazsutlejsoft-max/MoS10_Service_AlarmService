using System;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 04/08/2022 -  
	/// <summary>	
	/// </summary>
    public class GetBarTimeReply : SmallReply
	{
		public GetBarTimeReply() : base(MesgTypes.GET_BAR_TIME)
		{
		}

		public GetBarTimeReply(int barTime) : base(MesgTypes.GET_BAR_TIME)
		{
			myBarTime = barTime;
		}

		public GetBarTimeReply(int result, int size, int barTime) : this()
		{
			myResult = result;
			mySize = size;
			myBarTime = barTime;
		}

		private int myBarTime;
		private const int DATA_SIZE = 4;

		public virtual int BarTime
		{
			get
			{
				return myBarTime;
			}
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			Utils.intToLittleEndian(myBarTime, res, 0, DATA_SIZE);
			return base.encode(res);
		}

		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];

			Utils.intToLittleEndian(myBarTime, res, 0, DATA_SIZE);

			if (tail != null)
			{
				Array.Copy(tail,0,res,DATA_SIZE,tail.Length);
			}

			return base.encode(res);
		}

		/// <summary>
		/// Attempt to decode the given message to one of these. </summary>
		/// <param name="buffer"> the array of bytes containing the message. </param>
		/// <param name="offset"> the index where the message starts. </param> </returns>
		/// <returns> the result of the decoding (<seealso cref= mesg.MesgResults). </seealso>
		/// <exception cref="UndecodableFlexibarMesgException">  </exception>

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myBarTime = Utils.littleEndianToInt(buffer, myDataOffset, DATA_SIZE);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && myBarTime == ((GetBarTimeReply)other).BarTime;
		}
	} // end class GetBarTimeReply

}