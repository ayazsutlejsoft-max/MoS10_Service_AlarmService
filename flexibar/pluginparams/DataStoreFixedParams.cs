//--------------------------------------------------

//--------------------------------------------------
using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.pluginparams;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class DataStoreFixedParams : FixedParams
	{
		public DataStoreFixedParams() : base(PluginTypes.DATASTORE)
		{
		}

		public DataStoreFixedParams(int version) : base(PluginTypes.DATASTORE, version)
		{
		}

		public DataStoreFixedParams(int size, int version, int maxEventSpace) : this(version)
		{
			mySize = size;
			myMaxEventSpace = maxEventSpace;
		}

		public const int MAX_EVENT_SPACE = 0x00010000;


		// 3-int integer (LSB..MSB)
		private int myMaxEventSpace = MAX_EVENT_SPACE;
		private const int DATA_SIZE = 3;

		public override void setParam(string name, string value)
		{
			base.setParam(name,value);

			if (name.Equals("maxEventSpace"))
			{
				try
				{
					myMaxEventSpace = (Convert.ToInt32(value));
				}
				catch (System.FormatException)
				{
					throw new Exception("DataStoreFixedParams: bad integer parameter:" + " name=" + name + " value=" + value);
				}
			}
		}

		public override IDictionary<string, string> Params
		{
			get
			{
				IDictionary<string, string> res = base.Params;
				res["maxEventSpace"] = "" + myMaxEventSpace;
				return res;
			}
		}

		public virtual int MaxEventSpace
		{
			get
			{
				return myMaxEventSpace;
			}
		}

		public virtual int Depth
		{
			set
			{
				myMaxEventSpace = value;
			}
		}

		/// <summary>
		/// Return the encoding of this.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] data = new sbyte[DATA_SIZE];
			Utils.intToLittleEndian(myMaxEventSpace, data, 0, DATA_SIZE);
			return base.encode(data);
		}

		/// <summary>
		/// Attempt to decode the given message to this. </summary>
		/// <param name="buffer"> the array of bytes containing the message. </param>
		/// <param name="offset"> the index where the message starts. </param> </returns>
		/// <returns> result code (<seealso cref= MesgResults). </seealso>
		/// <exception cref="UndecodableFlexibarMesgException">  </exception>


		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myMaxEventSpace = Utils.littleEndianToInt(buffer, myDataOffset, DATA_SIZE);
					myDataOffset += DATA_SIZE;
					mySize += DATA_SIZE;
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
			return base.ToString() + " maxEventSpace=" + myMaxEventSpace;
		}

		public override string Descriptor
		{
			get
			{
				return base.Descriptor + " maxEventSpace=" + myMaxEventSpace;
			}
		}

		public override string ShortDescriptor
		{
			get
			{
				return base.ShortDescriptor + "(" + myMaxEventSpace + ")";
			}
		}

		/// <returns> true if this and that have the same fixed parameters. </returns>
		public override bool Equals(FixedParams that)
		{
			return base.Equals(that) && myMaxEventSpace == ((DataStoreFixedParams)that).MaxEventSpace;
		}



        public override bool isSame(FixedParams other)
		{
			return base.isSame(other) && myMaxEventSpace == ((DataStoreFixedParams)other).MaxEventSpace;
		}
		
	} // end class DataStoreFixedParams


}