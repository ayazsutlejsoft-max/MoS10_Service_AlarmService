using FlexiBarStub4.flexibar.bartools.util;
using FlexiBarStub4.flexibar.mesgs;
using System;

//--------------------------------------------------

//--------------------------------------------------

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>
    public class IrShelfFixedParams : FixedParams
	{
		public IrShelfFixedParams() : base(PluginTypes.IR_SHELF)
		{
		}

		public IrShelfFixedParams(int version) : base(PluginTypes.IR_SHELF, version)
		{
		}

		public IrShelfFixedParams(int depth, int width) : this()
		{
			myDepth = depth;
			myWidth = width;
		}

		public IrShelfFixedParams(int version, int depth, int width) : this(version, depth, width, 0)
		{
			myDepth = depth;
			myWidth = width;
		}

		public IrShelfFixedParams(int version, int depth, int width, int inactiveDflt) : this(version)
		{
			myDepth = depth;
			myWidth = width;
			myInactiveDflt = inactiveDflt;
		}

		public IrShelfFixedParams(int size, int version, int depth, int width, int inactiveDflt) : this(version, depth, width, inactiveDflt)
		{
			mySize = size;
		}

		private int myDepth;
		private int myWidth;
		private int myInactiveDflt;
		private const int DATA_SIZE = 4;

		public override void setParam(string name, string value)
		{
			base.setParam(name, value);

			try
			{
				if (name.Equals("depth"))
				{
					myDepth = (sbyte)(Convert.ToInt32(value));
				}
				else
				{
					if (name.Equals("width"))
					{
						myWidth = (sbyte)(Convert.ToInt32(value));
					}
					else
					{
						if (name.Equals("inactiveDefaults"))
						{
							try
							{
								myInactiveDflt = BinHex.parseInt(value);
							}
							catch (System.FormatException)
							{
								throw new Exception("Invalid inactiveDefaults parameter value '" + value + "'");
							}
						}
					}
				}
			}
			catch (System.FormatException)
			{
				throw new Exception("IRShelfFixedParams: bad integer parameter:" + " name=" + name + " value=" + value);
			}
		}

		public virtual int Depth
		{
			get
			{
				return myDepth;
			}
			set
			{
				myDepth = value;
			}
		}


		public virtual int Width
		{
			get
			{
				return myWidth;
			}
			set
			{
				myWidth = value;
			}
		}


		public virtual int InactiveDflt
		{
			get
			{
				return myInactiveDflt;
			}
			set
			{
				myInactiveDflt = value;
			}
		}


		public override bool hasProductSensors()
		{
			return true;
		}

		public override int numberOfProductSensors()
		{
			return myWidth * myDepth;
		}

		/// <summary>
		/// Return the encoding of this.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;

			res[offset++] = (sbyte)myDepth;
			res[offset++] = (sbyte)myWidth;
			Utils.intToBigEndian(myInactiveDflt, res, offset, 2);

			return base.encode(res);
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
					myDepth = Utils.byteToInt(buffer[myDataOffset++]);
					myWidth = Utils.byteToInt(buffer[myDataOffset++]);
					myInactiveDflt = Utils.bigEndianToInt(buffer, myDataOffset, 2);
					myDataOffset += 2;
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
			return base.ToString() + " depth=" + myDepth + " width=" + myWidth + " inactiveDefaults=" + BinHex.toBin(myInactiveDflt, myDepth * myWidth);
		}

		public override string Descriptor
		{
			get
			{
				return base.Descriptor + " depth=" + myDepth + " width=" + myWidth;
			}
		}

		public override string ShortDescriptor
		{
			get
			{
				return base.ShortDescriptor + "(" + myDepth + "x" + myWidth + ")";
			}
		}

		/// <returns> true if this and that have the same fixed parameters. </returns>
		public override bool Equals(FixedParams that)
		{
			return (that is IrShelfFixedParams) && base.Equals(that) && myDepth == ((IrShelfFixedParams)that).Depth && myWidth == ((IrShelfFixedParams)that).Width && myInactiveDflt == ((IrShelfFixedParams)that).InactiveDflt;
		}	

		public override bool isSame(FixedParams other)
		{
			return base.isSame(other) && myDepth == ((IrShelfFixedParams)other).Depth && myWidth == ((IrShelfFixedParams)other).Width && myInactiveDflt == ((IrShelfFixedParams)other).InactiveDflt;
		}
	} // end class IrShelfFixedParams


}