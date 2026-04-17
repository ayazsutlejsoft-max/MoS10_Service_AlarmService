using System;


namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   

    /// <summary>
    /// Message from bar comm module to bar (direct or host comm plugin), or vice versa.
    /// </summary>
    public class HostToBarCmd<HostToBarReply> : SmallCmd<SmallReply>
	{
		public HostToBarCmd()
		{
		}

		public HostToBarCmd(int type) : base(type)
		{
			
		}

		public HostToBarCmd(int type, int barAddress) : base(type)
		{
			myBarAddress = barAddress;
		}

		protected internal int myBarAddress;
		public const int DATA_SIZE = 2;

		public virtual int BarAddress
		{
			get
			{
				return myBarAddress;
			}
			set
			{
				myBarAddress = value;
			}
		}


		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			Utils.intToBigEndian(myBarAddress, res, 0, DATA_SIZE);
			if (tail != null)
			{
				Array.Copy(tail,0,res,DATA_SIZE,tail.Length);
			}

			return base.encode(res);
		}

		/// <summary>
		/// Attempt to decode the given message to a HostToBarCmd. </summary>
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
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myBarAddress = Utils.bigEndianToInt(buffer, myDataOffset, DATA_SIZE);
					myDataOffset += DATA_SIZE;
				}
				else
				{
				//	throw new MesgTooSmallException();
				}
			}

			return res;
		}

		public override string ToString()
		{
			return base.ToString() + " barAddress=" + myBarAddress;
		}
	} // end class HostToBarCmd


}