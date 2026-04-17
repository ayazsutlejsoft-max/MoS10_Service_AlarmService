using System;
using System.Text;


namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   
    /// <summary>
    /// Command between host and IP-based plugin (either direction).
    /// </summary>
    public class IPCommCmd : SmallCmd<SmallReply>
	{
		public IPCommCmd() : base(MesgTypes.IP_COMM_MESG)
		{
		}

		public IPCommCmd(string barID, MesgEncoder mesg) : this()
		{
			myBarID = barID;
			myData = mesg;
		}

		public IPCommCmd(bool directConn, bool miscon, int result, int size, string barID, int seqN, SmallCmd<SmallReply> cmd) : this()
		{
			myMisconfigured = miscon;
			myDirectConnected = directConn;
			myResult = result;
			mySize = size;
			myBarID = barID;
			mySeqN = seqN;
			myData = cmd;
		}

		private static readonly int DATA_SIZE = Limits.BAR_ID_SIZE + Limits.IP_SEQN_SIZE;
		private string myBarID;
		protected internal bool myMisconfigured;
		protected internal bool myDirectConnected;

		public virtual string BarID
		{
			get
			{
				return myBarID;
			}
			set
			{
				myBarID = value;
			}
		}


		public virtual bool Misconfigured
		{
			get
			{
				return myMisconfigured;
			}
			set
			{
				myMisconfigured = value;
			}
		}


		public virtual bool DirectConnected
		{
			get
			{
				return myDirectConnected;
			}
		}

		public override sbyte[] encode()
		{
			return encode(myData != null ? ((MesgEncoder)myData).encode() : new sbyte[0]);
		}

		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;
			sbyte[] id = (string.ReferenceEquals(myBarID, null) ? new sbyte[0] : myBarID.GetBytes());
			int i = 0;
			while (i < Math.Min(id.Length,Limits.BAR_ID_SIZE))
			{
				res[offset++] = id[i++];
			}
			while (i < Limits.BAR_ID_SIZE)
			{
				res[offset++] = (sbyte) 0;
				i++;
			}
			Utils.intToLittleEndian(mySeqN, res, offset, Limits.IP_SEQN_SIZE);

			if (tail != null)
			{
				Array.Copy(tail,0,res,DATA_SIZE,tail.Length);
			}

			res = base.encode(res);
			res[1] = (sbyte)(res[1] | (myMisconfigured ? MesgResults.MISCONFIGURED_MASK : 0) | (myDirectConnected ? MesgResults.DIRECT_CONNECTED_MASK : 0));

			return res;
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				myMisconfigured = ((buffer[offset + 1] & MesgResults.MISCONFIGURED_MASK) != 0);
				myDirectConnected = ((buffer[offset + 1] & MesgResults.DIRECT_CONNECTED_MASK) != 0);

				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					StringBuilder sb = new StringBuilder();
					for (int i = 0; i < Limits.BAR_ID_SIZE; i++)
					{
						if (buffer[myDataOffset + i] == (sbyte) 0)
						{
							break;
						}
						else
						{
							sb.Append((char)buffer[myDataOffset + i]);
						}
					}
					myBarID = sb.ToString();
					myDataOffset += Limits.BAR_ID_SIZE;

					mySeqN = Utils.littleEndianToInt(buffer, myDataOffset, Limits.IP_SEQN_SIZE);
					myDataOffset += Limits.IP_SEQN_SIZE;

					myData = SmallCmd<SmallReply>.decodeMesg(buffer, myDataOffset);
				}
				else
				{
	//				res = myResult = MesgResults.MESG_TOO_SMALL;
					//throw new UndecodableFlexibarMesgException();
				}
			}

			return res;
		}
	
		public override string ToString()
		{
			return base.ToString() + " barID=" + myBarID + " misconfigured=" + myMisconfigured + " directConnected" + myDirectConnected + " data=" + (myData == null ? "null" : myData.ToString());
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && myMisconfigured == ((IPCommCmd)other).Misconfigured && myDirectConnected == ((IPCommCmd)other).DirectConnected && myBarID.Equals(((IPCommCmd)other).BarID) && mySeqN == ((IPCommCmd)other).getSeqN() && (myData == null ? true : ((SmallCmd<SmallReply>)myData).isSame((Mesg)other.getData()));
		}
	} // end class IPCommCmd


}