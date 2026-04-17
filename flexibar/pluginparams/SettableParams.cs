using System;
using System.Collections.Generic;


using FlexiBarStub4.flexibar.mesgs;
namespace FlexiBarStub4.flexibar.pluginparams
{

    /// RD - 12/08/2022        

    /// <summary>
    /// Superclass of all XSettableParams.
    /// </summary>
    public abstract class SettableParams : MesgCodec//, Viewable
	{
		public SettableParams(int type)
		{
			myType = type;
			setDefaults();
		}

		public SettableParams(int type, int version)
		{
			myType = type;
			myVersion = version;
			setDefaults();
		}

		//protected internal Logger myLogger;
		protected internal int myType;
		protected internal int myVersion = 1;
		protected internal int myDataOffset;
		protected internal int mySize;
		private IList<ParameterChangeListener> myChangeListeners = new List<ParameterChangeListener>();
		private const int DATA_SIZE = 2;

		public virtual void addChangeListener(ParameterChangeListener listener)
		{
			myChangeListeners.Add(listener);
		}

		public virtual void removeChangeListener(ParameterChangeListener listener)
		{
			myChangeListeners.Remove(listener);
		}

		protected internal virtual void fireParameterChange()
		{
			foreach (ParameterChangeListener listener in myChangeListeners)
			{
				listener.parameterChanged(this);
			}
		}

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
			}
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

        public SettableParams Params { get; internal set; }

        
        //ORIGINAL LINE: public void setParam(String name, String value) throws NumberFormatException
        public virtual void setParam(string name, string value)
		{
			if (name.Equals("version"))
			{
				myVersion = (sbyte)((Convert.ToInt32(value)));
			}
		}

		public virtual IDictionary<string, string> getParams()
		{
			return null;
		}

		/// <summary>
		/// Subclasses override this if they have any settable parameters. </summary>
		/// <param name="params"> subclass of SettableParams containing the actual settable parameters for the
		/// plugin. </param>
		public virtual void setParams(SettableParams @params)
		{
		}

		/// <summary>
		/// Subclasses should override this to set the default values.
		/// </summary>
		public virtual void setDefaults()
		{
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
					myVersion = Utils.byteToInt(buffer[myDataOffset++]);
					mySize = DATA_SIZE;
				}
				else
				{
					//throw new InvalidPluginTypeException();
				}
			}
			else
			{
				//throw new MesgTooSmallException();
			}
			return res;
		}

		/// <summary>
		/// Try to decode a byte array as a subclass of SettableParams. </summary>
		/// <param name="buffer"> the byte array containing the data to be decoded. </param>
		/// <param name="offset"> the starting index in buffer[]. </param>
		/// <returns> the decoded SettableParams </returns>
		/// <exception cref="UndecodableFlexibarMesgException"> </exception>

		public static SettableParams decodeMesg(sbyte[] buffer, int offset)
		{
			SettableParams settableParams = null;

			if (offset < buffer.Length)
			{
				switch ((int) buffer[offset])
				{
					case PluginTypes.DATASTORE:
						(settableParams = new DataStoreSettableParams()).decode(buffer, offset);
						break;
					case PluginTypes.CONFIG:
						(settableParams = new ConfigSettableParams()).decode(buffer, offset);
						break;
					case PluginTypes.GLOBAL:
						(settableParams = new GlobalSettableParams()).decode(buffer, offset);
						break;
					case PluginTypes.POWER:
						(settableParams = new PowerSettableParams()).decode(buffer, offset);
						break;
					case PluginTypes.REFILL:
						(settableParams = new RefillSettableParams()).decode(buffer, offset);
						break;
					case PluginTypes.SAFE:
						(settableParams = new SafeSettableParams()).decode(buffer, offset);
						break;
					case PluginTypes.DIRECT_COMM:
						(settableParams = new DirectCommSettableParams()).decode(buffer, offset);
						break;
					//case PluginTypes.TP_COMM:
					//	(settableParams = new TpCommSettableParams()).decode(buffer, offset);
					//	break;
					//case PluginTypes.COAX_COMM:
					//	(settableParams = new CoaxCommSettableParams()).decode(buffer, offset);
					//	break;
					case PluginTypes.BLUETOOTH_COMM:
						(settableParams = new BluetoothCommSettableParams()).decode(buffer, offset);
						break;
					case PluginTypes.XPORT_COMM:
						(settableParams = new XPortCommSettableParams()).decode(buffer, offset);
						break;
					//case PluginTypes.LM3S_COMM:
					//	(settableParams = new LM3SCommSettableParams()).decode(buffer, offset);
					//	break;
					case PluginTypes.POWER_LINE_COMM:
						try
						{
							if ((settableParams = new PLCommExtendedSettableParams()).decode(buffer, offset) != MesgResults.OK)
							{
								(settableParams = new PLCommSettableParams()).decode(buffer, offset);
							}
						}
						catch (Exception)
						{
							(settableParams = new PLCommSettableParams()).decode(buffer, offset);
						}
						break;
					case PluginTypes.WIPORT_COMM:
						(settableParams = new WiPortCommSettableParams()).decode(buffer, offset);
						break;
					case PluginTypes.DOOR:
						(settableParams = new DoorSettableParams()).decode(buffer, offset);
						break;
					//case PluginTypes.CHILLER:
					//	(settableParams = new ChillerSettableParams()).decode(buffer, offset);
					//	break;
					//case PluginTypes.SAFE_PLACE:
					//	(settableParams = new SafePlaceSettableParams()).decode(buffer, offset);
					//	break;
					case PluginTypes.IR_SHELF:
						(settableParams = new IrShelfSettableParams()).decode(buffer, offset);
						break;
					//case PluginTypes.PLAP:
					//	(settableParams = new PlapSettableParams()).decode(buffer, offset);
					//	break;
					//case PluginTypes.TEST:
					//	(settableParams = new TestSettableParams()).decode(buffer, offset);
					//	break;
					//default:
					//	throw new InvalidPluginTypeException();
				}
			}
			else
			{
				//throw new MesgTooSmallException();
			}
			return settableParams;
		}

		public virtual void updateDisplay()
		{
		}

	
		public virtual void updateValues()
		{
		}

		public override string ToString()
		{
			return "SettableParams(type=" + PluginTypes.pluginTypeName(myType) + ",version=" + myVersion + ")";
		}

		public virtual bool isSame(SettableParams other)
		{
			return myType == other.Type && myVersion == other.Version;
		}
	} // end class SettableParams


}