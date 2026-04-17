//--------------------------------------------------

//--------------------------------------------------

using FlexiBarStub4.flexibar.mesgs;

namespace FlexiBarStub4.flexibar.pluginparams
{

    /// RD - 12/08/2022        
    /// <summary>
    /// Superclass of all XFixedParams.
    /// </summary>
    public abstract class FixedParams : MesgCodec//, Viewable
	{
		public FixedParams(int type)
		{
			myType = type;
		}

		public FixedParams(int type, int version)
		{
			myType = type;
			myVersion = version;
		}

		//protected internal Logger myLogger;
		protected internal int myType;
		protected internal int myVersion = 1;
		protected internal int myDataOffset;
		protected internal int mySize;
		private const int DATA_SIZE = 2;

		public virtual int Type
		{
			get
			{
				return myType;
			}
			set
			{
				myType = value;
			}
		}


        public virtual int Version
        {
            get
            {
                return myVersion;
            }
            set
            {
                myVersion = value;
                //updateDisplay();
            }
        }


        public virtual bool hasProductSensors()
		{
			return false;
		}

		public virtual int numberOfProductSensors()
		{
			return 0;
		}

		public virtual int DataOffset
		{
			get
			{
				return myDataOffset;
			}
		}

		public virtual int Size
		{
			get
			{
				return mySize;
			}
		}

		public override bool Equals(object obj)
		{
			return obj is FixedParams && myType == ((FixedParams)obj).Type;
		}

        public virtual void setParam(string name, string value)
        {
            if (name.Equals("version"))
            {
                Version = (Convert.ToInt32(value));
            }
        }

        public virtual IDictionary<string, string> Params
		{
			get
			{
				IDictionary<string, string> res = new Dictionary<string, string>();
				res["type"] = PluginTypes.pluginTypeName(myType);
				res["version"] = "" + myVersion;
				return res;
			}
		}

		/// <summary>
		/// Return the encoding of the header defined by the object where this method is,
		/// followed by the encoding of the object's data (another MesgEncoder).
		/// </summary>
		public virtual sbyte[] encode()
		{
			return new sbyte[] {(sbyte) myType, (sbyte) myVersion};
		}

		/// <summary>
		/// Return the encoding of the header defined by the object where this method is,
		/// followed by the given data.
		/// </summary>
		/// <summary>
		/// Return the encoding of the header defined by the object where this method is,
		/// followed by the given tail.
		/// </summary>
		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];

			res[0] = (sbyte) myType;
			res[1] = (sbyte) myVersion;

			if (tail != null)
			{
				//Array.Copy(tail, 0, res, myDataOffset, tail.Length);
				Array.Copy(tail,0,res,DATA_SIZE,tail.Length);
			}
			return res;
		}

		/// <summary>
		/// Attempt to decode the given message to this. </summary>
		/// <param name="buffer"> the array of bytes containing the message. </param>
		/// <param name="offset"> the index where the message starts. </param> </returns>
		/// <returns> result code (<seealso cref= MesgResults). </seealso>

		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = MesgResults.OK;
			myDataOffset = offset;
			mySize = 0;

			if (myDataOffset + DATA_SIZE <= buffer.Length)
			{
				int type = Utils.byteToInt(buffer[myDataOffset++]);
				if (type == myType)
				{
					Version = Utils.byteToInt(buffer[myDataOffset++]);
					mySize = DATA_SIZE;
				}
				else
				{
					//throw new InvalidPluginTypeException();
				}
			}
			else
			{
			//	throw new MesgTooSmallException();
			}
			return res;
		}


        /// <summary>
        /// Try to decode a byte array as a subclass of FixedParams. </summary>
        /// <param name="buffer"> the byte array containing the data to be decoded. </param>
        /// <param name="offset"> the starting index in buffer[]. </param>
        /// <returns> the decoded FixedParams </returns>
        /// <exception cref="UndecodableFlexibarMesgException">  </exception>
        
        public static FixedParams decodeMesg(sbyte[] buffer, int offset)
		{
			FixedParams fixedParams = null;

			if (offset < buffer.Length)
			{
				switch ((int) buffer[offset])
				{
					case PluginTypes.DATASTORE:
						(fixedParams = new DataStoreFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.CONFIG:
						(fixedParams = new ConfigFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.GLOBAL:
						(fixedParams = new GlobalFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.POWER:
						(fixedParams = new PowerFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.REFILL:
						(fixedParams = new RefillFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.SAFE:
						(fixedParams = new SafeFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.DIRECT_COMM:
						(fixedParams = new DirectCommFixedParams()).decode(buffer, offset);
						break;
					//case PluginTypes.TP_COMM:
					//	(fixedParams = new TpCommFixedParams()).decode(buffer, offset);
					//	break;
					case PluginTypes.COAX_COMM:
						(fixedParams = new CoaxCommFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.BLUETOOTH_COMM:
						(fixedParams = new BluetoothCommFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.XPORT_COMM:
						(fixedParams = new XPortCommFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.LM3S_COMM:
						(fixedParams = new LM3SCommFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.WIPORT_COMM:
						(fixedParams = new WiPortCommFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.POWER_LINE_COMM:
						(fixedParams = new PLCommFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.DOOR:
						(fixedParams = new DoorFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.CHILLER:
						(fixedParams = new ChillerFixedParams()).decode(buffer, offset);
						break;
					case PluginTypes.SAFE_PLACE:
						(fixedParams = new SafePlaceFixedParams()).decode(buffer, offset);
						break;
                    case PluginTypes.IR_SHELF:
                        (fixedParams = new IrShelfFixedParams()).decode(buffer, offset);
                        break;
                    case PluginTypes.PLAP:
						(fixedParams = new PlapFixedParams()).decode(buffer, offset);
						break;
					//case PluginTypes.TEST:
					//	(fixedParams = new TestFixedParams()).decode(buffer, offset);
					//	break;
					default:
						throw new Exception();
				}
			}
			else
			{
				//throw new MesgTooSmallException();
			}
			return fixedParams;
		}

		public override string ToString()
		{
			return "FixedParams(type=" + PluginTypes.pluginTypeName(myType) + ",version=" + myVersion + ")";
		}

		/// <returns> true if this and that have the same fixed parameters. </returns>
		public virtual bool Equals(FixedParams that)
		{
			return that != null && myType == that.Type && myVersion == that.Version;
		}

		public virtual string Descriptor
		{
			get
			{
				return PluginTypes.pluginTypeName(myType) + " version=" + myVersion;
			}
		}

		public virtual string ShortDescriptor
		{
			get
			{
				return PluginTypes.pluginTypeName(myType);
			}
		}

		/// <summary>
		/// Sub-classes should override this if they have any elements apart from
		/// type and version to decode from XML representation.
		/// </summary>

		public virtual bool isSame(FixedParams other)
		{
			return myType == other.Type && myVersion == other.Version && mySize == other.Size;
		}
	} // end class FixedParams


}