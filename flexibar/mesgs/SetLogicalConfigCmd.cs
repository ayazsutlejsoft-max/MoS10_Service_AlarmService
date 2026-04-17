using System.Collections.Generic;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class SetLogicalConfigCmd : SmallCmd<SmallReply>
	{
		Mesg xw;
		public SetLogicalConfigCmd() : base(MesgTypes.SET_LOGICAL_CONFIG)
		{
		}

		public SetLogicalConfigCmd(int startUnitN) : base(MesgTypes.SET_LOGICAL_CONFIG)
		{
			myStartUnitN = startUnitN;
		}

		private int myStartUnitN;
		private const int DATA_SIZE = 1; // startUnitN

		// This is a list of Integer(pluginN).
		private IList<int> myLogicalUnits = new List<int>();

		//private int myTotalSize = HeaderSize + DATA_SIZE;
		//getHeaderSize cannot be accessed at the decleration leve
		//so its done at the method level. RD 14/06/2022
		private int myTotalSize =  DATA_SIZE;
		private int getSzSz = 0;
		
		/// <summary>
		/// Add a unit if the encoded size of the message with this unit added would
		/// be <= the given max size. </summary>
		/// <param name="pluginN"> the unit to add. </param>
		/// <param name="maxSize"> the maximum allowed encoded size. </param>
		/// <returns> true if it was added. </returns>
		public virtual bool addUnit(int pluginN, int maxSize)
		{
			bool res = false;	
			
			if (getSzSz == 0)
			{
				gtmsgsizesize();
			}
		
			if (myTotalSize + 1 <= maxSize)
			{
			
				myLogicalUnits.Add(pluginN);
				myTotalSize++;
				res = true;
			}
			return res;
		}

		public virtual int NUnits
		{
			get
			{
				return myLogicalUnits.Count;
			}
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


		public virtual int[] LogicalUnits
		{
			get
			{
				int[] res = new int[myLogicalUnits.Count];
				for (int i = 0; i < myLogicalUnits.Count; i++)
				{
					res[i] = ((int)myLogicalUnits[i]);
				}
				return res;
			}
		}

		public virtual sbyte[] encode()
		{
			//sbyte[] res = new sbyte[DATA_SIZE + myLogicalUnits.Count.Value.size()];
			sbyte[] res = new sbyte[DATA_SIZE + myLogicalUnits.Count()]; 
			res[0] = (sbyte) myStartUnitN;
			for (int i = 0; i < myLogicalUnits.Count; i++)
			{
				res[1 + i] = (sbyte)((int) myLogicalUnits[i]);
			}
			return base.encode(res);
		}

		public virtual int decode(sbyte[] buffer, int offset)
		{		
			int res = base.decode(buffer, offset);
			if (getSzSz == 0)
			{
				gtmsgsizesize();
			}
			if (MesgResults.isOK(res))
			{
				if (myDataOffset + mySize <= buffer.Length)
				{
					myStartUnitN = Utils.byteToInt(buffer[myDataOffset++]);
					while (myDataOffset < buffer.Length)
					{
						//myLogicalUnits.Add(new int(Utils.byteToInt(buffer[myDataOffset++])));
						myLogicalUnits.Add(Utils.byteToInt(buffer[myDataOffset++]));
						myTotalSize++;
					}
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}
		private void gtmsgsizesize()
        {
			Mesg msg = null;		
			getSzSz = msg.getSizeSize();
			myTotalSize = myTotalSize + getSzSz;	

		}
		public override string ToString()
		{
			return base.ToString() + " startUnitN=" + myStartUnitN;
		}
	} // end class SetLogicalConfigCmd

}