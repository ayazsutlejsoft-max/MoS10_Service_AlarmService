using System.Collections.Generic;
using System.Text;

/// RD - 07/08/2022 

/// <summary>
/// </summary>
/// 

// ============================================
// To be removed later=========================
// This Class may have some code missing, need
// recheck based on data decoded for reply.
// ============================================
namespace FlexiBarStub4.flexibar.mesgs
{

	public class GetLogicalConfigReply : SmallReply
	{
		private bool InstanceFieldsInitialized = false;

		private void InitializeInstanceFields()
		{
			Mesg msg = null;
			//myTotalSize = HeaderSize + DATA_SIZE; Previous code RD 15/06/22
			myTotalSize = 2 + msg.getSizeSize() + DATA_SIZE;

		}

		public GetLogicalConfigReply() : base(MesgTypes.GET_LOGICAL_CONFIG)
		{
			if (!InstanceFieldsInitialized)
			{
				InitializeInstanceFields();
				InstanceFieldsInitialized = true;
			}
		}

		public GetLogicalConfigReply(int startUnitN) : base(MesgTypes.GET_LOGICAL_CONFIG)
		{
			if (!InstanceFieldsInitialized)
			{
				InitializeInstanceFields();
				InstanceFieldsInitialized = true;
			}
			myStartUnitN = startUnitN;
		}

		public GetLogicalConfigReply(int size, int result, int startUnitN, int[] pluginNumbers) : this(startUnitN)
		{
			if (!InstanceFieldsInitialized)
			{
				InitializeInstanceFields();
				InstanceFieldsInitialized = true;
			}
			myResult = result;
			mySize = size;
			foreach (int pn in pluginNumbers)
			{
				addUnit(pn, Limits.MAX_GIP_MESG_SIZE - Limits.SIZEOF_GIP_MESG_HDR);
			}
		}

		private int myStartUnitN;
		private const int DATA_SIZE = 1;
		private IList<int> myPluginNumbers = new List<int>();
		private int myTotalSize;

		/// <summary>
		/// Add a unit if the encoded size of the message with this unit added would
		/// be <= the given max size. </summary>
		/// <param name="pluginN"> the unit to add. </param>
		/// <param name="maxSize"> the maximum allowed encoded size. </param>
		/// <returns> true if it was added. </returns>
		public virtual bool addUnit(int pluginN, int maxSize)
		{
			bool res = false;
			if (myTotalSize + 1 <= maxSize)
			{
				myPluginNumbers.Add(pluginN);
				myTotalSize++;
				res = true;
			}
			return res;
		}

		public virtual int StartUnitN
		{
			get
			{
				return myStartUnitN;
			}
			set
			{
				myStartUnitN = value;
			}
		}


		public virtual int[] PluginNumbers
		{
			get
			{
				int[] res = new int[myPluginNumbers.Count];
				for (int i = 0; i < res.Length; i++)
				{
					res[i] = myPluginNumbers[i];
				}
				return res;
			}
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE + myPluginNumbers.Count()];// .Value.size()];
			int offset = 0;
			res[offset++] = (sbyte) myStartUnitN;
			int[] pin = PluginNumbers;
			for (int i = 0; i < pin.Length; i++)
			{
				res[offset++] = (sbyte) pin[i];
			}
			return base.encode(res);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (mySize > 0 && myDataOffset + mySize <= buffer.Length)
				{
					myStartUnitN = Utils.byteToInt(buffer[myDataOffset++]);
					myPluginNumbers.Clear();
					for (int i = 0; i < mySize - 1; i++)
					{
						myPluginNumbers.Add(Utils.byteToInt(buffer[myDataOffset++]));
					}
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}
			return res;
		}

		public override string ToString()
		{
			int unit = StartUnitN;
			StringBuilder b = new StringBuilder();
			b.Append(base.ToString()).Append(" starting logical unit=").Append(unit).Append(" {");
			foreach (int plugin in myPluginNumbers)
			{
				b.Append('u').Append(unit).Append("->").Append('p').Append(plugin).Append(", ");
				unit++;
			}
			b.Append('}');
			return b.ToString();
		}

		public override bool isSame(Mesg other)
		{
			bool res = base.isSame(other) && StartUnitN == ((GetLogicalConfigReply)other).StartUnitN;
			if (res)
			{
				int[] myPns = PluginNumbers;
				int[] otherPns = ((GetLogicalConfigReply)other).PluginNumbers;
				if (myPns.Length == otherPns.Length)
				{
					for (int i = 0; i < myPns.Length; i++)
					{
						if (myPns[i] != otherPns[i])
						{
							res = false;
							break;
						}
					}
				}
				else
				{
					res = false;
				}
			}
			return res;
		}
	} // end class GetLogicalConfigReply


}