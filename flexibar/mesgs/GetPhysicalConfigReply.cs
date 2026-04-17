using FlexiBarStub4.flexibar.pluginparams;
using System;
using System.Collections.Generic;


namespace FlexiBarStub4.flexibar.mesgs
{


    /// RD - 07/08/2022  
	/// <summary>	
	/// </summary>
    public class GetPhysicalConfigReply : SmallReply
	{
		private bool InstanceFieldsInitialized = false;

		private void InitializeInstanceFields()
		{
			Mesg msg = null;
			//myTotalSize = HeaderSize + DATA_SIZE; Previous code RD 16/08/22
			myTotalSize = 2 + msg.getSizeSize() + DATA_SIZE;
		}

		public GetPhysicalConfigReply() : base(MesgTypes.GET_PHYSICAL_CONFIG)
		{
			if (!InstanceFieldsInitialized)
			{
				InitializeInstanceFields();
				InstanceFieldsInitialized = true;
			}
		}

		public GetPhysicalConfigReply(int startPluginN) : base(MesgTypes.GET_PHYSICAL_CONFIG)
		{
			if (!InstanceFieldsInitialized)
			{
				InitializeInstanceFields();
				InstanceFieldsInitialized = true;
			}
			myStartPluginN = startPluginN;
		}

		public GetPhysicalConfigReply(int result, int size, int startPluginN, FixedParams[] @params) : this(startPluginN)
		{
			if (!InstanceFieldsInitialized)
			{
				InitializeInstanceFields();
				InstanceFieldsInitialized = true;
			}
			mySize = size;
			foreach (FixedParams fp in @params)
			{
				addUnit(fp, Limits.MAX_GIP_MESG_SIZE - SmallReply.HEADER_SIZE);
			}
		}

		private int myStartPluginN;
		private const int DATA_SIZE = 2; // startPluginN and nPlugins.

		// This is a list of FixedParams.
		private IList<FixedParams> myPhysicalUnits = new List<FixedParams>();

		private int myTotalSize;

		/// <summary>
		/// Add a unit if the encoded size of the message with this unit added would
		/// be <= the given max size. </summary>
		/// <param name="unit"> the unit to add. </param>
		/// <param name="maxSize"> the maximum allowed encoded size. </param>
		/// <returns> true if it was added. </returns>
		public virtual bool addUnit(FixedParams unit, int maxSize)
		{
			bool res = false;
			sbyte[] encodedBytes = unit.encode();
			if (myTotalSize + encodedBytes.Length <= maxSize)
			{
				myPhysicalUnits.Add(unit);
				myTotalSize += encodedBytes.Length;
				res = true;
			}
			return res;
		}

		public virtual int StartPluginN
		{
			get
			{
				return myStartPluginN;
			}
			set
			{
				myStartPluginN = value;
			}
		}


		public virtual IList<FixedParams> PhysicalUnits
		{
			get
			{
				return myPhysicalUnits;
			}
			set
			{
				myPhysicalUnits = value;
			}
		}


		public override sbyte[] encode()
		{
			// Encode each physical unit, putting the results into a list of byte arrays;
			// accumulate the total size of all the encoded units.
			int size = 0;
			System.Collections.IList unitBytes = new List<object>();
			for (System.Collections.IEnumerator i = myPhysicalUnits.GetEnumerator(); i.MoveNext();)
			{
				sbyte[] b = ((FixedParams)i.Current).encode();
				size += b.Length;
				unitBytes.Add(b);
			}

			// Make the result encoding.
			sbyte[] res = new sbyte[DATA_SIZE + size];
			res[0] = (sbyte) myStartPluginN; // startPlugin
			res[1] = (sbyte) unitBytes.Count; // nPlugins

			int offset = 2;
			for (System.Collections.IEnumerator i = unitBytes.GetEnumerator(); i.MoveNext();)
			{
				sbyte[] b = (sbyte[])i.Current;
				Array.Copy(b, 0, res, offset, b.Length);
				offset += b.Length;
			}

			return base.encode(res);
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			int nPlugins = 0;

			if (MesgResults.isOK(res))
			{
				myTotalSize = myTotalSize;// HeaderSize;

				if (myDataOffset + 2 <= buffer.Length)
				{
					myStartPluginN = Utils.byteToInt(buffer[myDataOffset++]);
					myTotalSize++;
					nPlugins = Utils.byteToInt(buffer[myDataOffset++]);
					myTotalSize++;

					while (nPlugins > 0 && myDataOffset < buffer.Length)
					{
						if (myDataOffset < buffer.Length)
						{
							FixedParams fp = FixedParams.decodeMesg(buffer, myDataOffset);
							myPhysicalUnits.Add(fp);
							myTotalSize += fp.Size;
							myDataOffset += fp.Size;
							nPlugins--;
						}
						else
						{
							//throw new MesgTooSmallException();
						}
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
			string s = base.ToString() + " startPluginN=" + myStartPluginN + "\n";
			for (System.Collections.IEnumerator i = PhysicalUnits.GetEnumerator(); i.MoveNext();)
			{
				s += ((FixedParams) i.Current).ToString() + "\n";
			}
			return s;
		}

		public override bool isSame(Mesg other)
		{
			bool res = base.isSame(other);
			if (res)
			{
				if (myPhysicalUnits != null && ((GetPhysicalConfigReply)other).PhysicalUnits != null && myPhysicalUnits.Count == ((GetPhysicalConfigReply)other).PhysicalUnits.Count)
				{
					for (int i = 0; i < myPhysicalUnits.Count; i++)
					{
						if (!myPhysicalUnits[i].isSame(((GetPhysicalConfigReply)other).PhysicalUnits[i]))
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
	} // end class GetPhysicalConfigReply

}