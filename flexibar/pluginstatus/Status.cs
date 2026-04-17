using FlexiBarStub4.flexibar.mesgs;
using System.Threading.Tasks;

//--------------------------------------------------

//--------------------------------------------------

namespace FlexiBarStub4.flexibar.pluginstatus
{


    //using Logger = org.apache.log4j.Logger;

    //	using InvalidPluginTypeException = com.minibar.flexibar.mesgs.InvalidPluginTypeException;
    using Mesg = FlexiBarStub4.flexibar.mesgs.Mesg;
    using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
    //using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
    using PluginTypes = FlexiBarStub4.flexibar.mesgs.PluginTypes;
    //using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
    using Utils = FlexiBarStub4.flexibar.mesgs.Utils;

    /// <summary>
    /// Superclass of all XStatus.
    /// </summary>
    public abstract class Status : IStatus
    {
        public Status(int type)
        {
            myType = type;
        }

        //	protected internal Logger myLogger;
        protected internal int myType;
        protected internal int myVersion = 1;
        protected internal int myDataOffset;
        protected internal int mySize;
        private const int DATA_SIZE = 2;
        //private JComponent myDefaultViewer;
        private IList<IStatusChangeListener> myChangeListeners;

        public virtual void addChangeListener(IStatusChangeListener listener)
        {
            lock (this)
            {
                if (myChangeListeners == null)
                {
                    myChangeListeners = new List<IStatusChangeListener>();
                }
                myChangeListeners.Add(listener);
            }
        }

        public virtual void removeChangeListener(IStatusChangeListener listener)
        {
            lock (this)
            {
                if (myChangeListeners != null)
                {
                    myChangeListeners.Remove(listener);
                    if (myChangeListeners.Count == 0)
                    {
                        myChangeListeners = null;
                    }
                }
            }
        }

        protected internal virtual void fireStatusChange()
        {
            lock (this)
            {
                if (myChangeListeners != null)
                {
                    foreach (IStatusChangeListener listener in myChangeListeners)
                    {
                        listener.statusHasChanged();
                    }
                }
            }
        }
        /// <summary>
        /// Subclasses may override this if necessary.
        /// </summary>
        public virtual void setValue(string name, string value)
        {

        }

        /// <summary>
        /// Subclasses override this to enable setting of the status from a received message. </summary>
        /// <param name="status"> the values of the status to be set. </param>

        //ORIGINAL LINE: public void setStatus(Status status) throws ClassCastException
        public virtual void setStatus(Status status)
        {
            myType = status.Type;
            myVersion = status.Version;
        }

        /// <summary>
        /// Subclasses should override this to set the default values.
        /// </summary>
        public virtual void setDefaults()
        {
        }

        /// <summary>
        /// Subclasses should override this to perform their reset.
        /// </summary>
        public virtual void reset()
        {
        }

        public virtual int Type
        {
            get
            {
                return myType;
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
            set
            {
                myDataOffset = value;
            }
        }


        public virtual int Size
        {
            get
            {
                return mySize;
            }
        }

        // RD Comment 08/06/2022    Status IStatus.Status { set => throw new NotImplementedException(); }

        public virtual sbyte[] encode()
        {
            sbyte[] res = new sbyte[DATA_SIZE];
            res[0] = (sbyte)myType;
            res[1] = (sbyte)myVersion;
            return res;
        }

        public virtual sbyte[] encode(sbyte[] tail)
        {
            sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
            res[0] = (sbyte)myType;
            res[1] = (sbyte)myVersion;
            if (tail != null)
            {
                Array.Copy(tail, 0, res, DATA_SIZE, tail.Length);
            }
            return res;
        }


        //ORIGINAL LINE: public int decode(sbyte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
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
                    //	throw new InvalidPluginTypeException();
                }
            }
            else
            {
                //throw new MesgTooSmallException();
            }
            return res;
        }

        /// <summary>
        /// Try to decode a sbyte array as a subclass of Status. If unsuccessful, place an
        /// appropriate error code in mesg.result and set mesg.data to null. </summary>
        /// <param name="mesg"> the Mesg where the Status object should be put. </param>
        /// <param name="buffer"> the sbyte array containing the data to be decoded. </param>
        /// <param name="offset"> the starting index in buffer[]. </param>

        //ORIGINAL LINE: public static void decodeMesg(com.minibar.flexibar.mesgs.Mesg mesg, sbyte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
        /*
		public static void decodeMesg(Mesg mesg, sbyte[] buffer, int offset)
		{
			int res = MesgResults.OK;
			Status status = null;

			if (offset < buffer.Length)
			{
				switch ((int) buffer[offset])
				{
					case PluginTypes.DATASTORE:
						res = (status = new DataStoreStatus()).decode(buffer, offset);
						break;
					case PluginTypes.CONFIG:
						res = (status = new ConfigStatus()).decode(buffer, offset);
						break;
					case PluginTypes.GLOBAL:
						res = (status = new GlobalStatus()).decode(buffer, offset);
						break;
					case PluginTypes.POWER:
						res = (status = new PowerStatus()).decode(buffer, offset);
						break;
					case PluginTypes.REFILL:
						res = (status = new RefillStatus()).decode(buffer, offset);
						break;
					case PluginTypes.SAFE:
						res = (status = new SafeStatus()).decode(buffer, offset);
						break;
					case PluginTypes.DIRECT_COMM:
						res = (status = new DirectCommStatus()).decode(buffer, offset);
						break;
					case PluginTypes.TP_COMM:
						res = (status = new TpCommStatus()).decode(buffer, offset);
						break;
					case PluginTypes.COAX_COMM:
						res = (status = new CoaxCommStatus()).decode(buffer, offset);
						break;
					case PluginTypes.BLUETOOTH_COMM:
						res = (status = new BluetoothCommStatus()).decode(buffer, offset);
						break;
					case PluginTypes.WIPORT_COMM:
						res = (status = new WiPortCommStatus()).decode(buffer, offset);
						break;
					case PluginTypes.XPORT_COMM:
						res = (status = new XPortCommStatus()).decode(buffer, offset);
						break;
					case PluginTypes.POWER_LINE_COMM:
						try
						{
							res = (status = new PLCommExtendedStatus()).decode(buffer, offset);
							if (res != MesgResults.OK)
							{
								res = (status = new PLCommStatus()).decode(buffer, offset);
							}
						}
						catch (Exception)
						{
							res = (status = new PLCommStatus()).decode(buffer, offset);
						}
						break;
					case PluginTypes.DOOR:
						res = (status = new DoorStatus()).decode(buffer, offset);
						break;
					case PluginTypes.IR_SHELF:
						res = (status = new IrShelfStatus()).decode(buffer, offset);
						break;
					case PluginTypes.CHILLER:
						res = (status = new ChillerStatus()).decode(buffer, offset);
						break;
					case PluginTypes.TEST:
						res = (status = new TestStatus()).decode(buffer, offset);
						break;
					case PluginTypes.DUMMY_SHELF:
						res = (status = new DummyShelfStatus()).decode(buffer, offset);
						break;
					case PluginTypes.SAFE_PLACE:
						res = (status = new SafePlaceStatus()).decode(buffer, offset);
						break;
					case PluginTypes.PLAP:
						res = (status = new PlapStatus()).decode(buffer, offset);
						break;
					default:
						throw new InvalidPluginTypeException();
				}

				mesg.Size = status.Size;
				mesg.Result = res;
				mesg.Data = status;
			}
			else
			{
				throw new MesgTooSmallException();
			}
		}
		*/
        public override string ToString()
        {
            return "Status(type=" + PluginTypes.pluginTypeName(myType) + ", version=" + myVersion;
        }

        public virtual bool isSame(Status other)
        {
            return other != null && this.GetType() == other.GetType() && mySize == other.Size;
        }
        /*
		public virtual JComponent getViewer(object param)
		{
			if (myDefaultViewer == null)
			{
				myDefaultViewer = new DefaultViewer(this);
			}
			return myDefaultViewer;
		}
		*/
        public virtual void updateDisplay()
        {
        }

        /**
	* Try to decode a byte array as a subclass of Status. If unsuccessful, place an
	* appropriate error code in mesg.result and set mesg.data to null.
	* @param mesg the Mesg where the Status object should be put.
	* @param buffer the byte array containing the data to be decoded.
	* @param offset the starting index in buffer[].
	*/
        public static void decodeMesg(Mesg mesg, sbyte[] buffer, int offset)
        {

            int res = MesgResults.OK;
            Status status = null;

            try
            {
                if (offset < buffer.Length)
                {
                    switch ((int)buffer[offset])
                    {
                        case PluginTypes.DATASTORE:
                            res = (status = new DataStoreStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.CONFIG:
                            res = (status = new ConfigStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.GLOBAL:
                            res = (status = new GlobalStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.POWER:
                            res = (status = new PowerStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.REFILL:
                            res = (status = new RefillStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.SAFE:
                            res = (status = new SafeStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.DIRECT_COMM:
                            res = (status = new DirectCommStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.TP_COMM:
                            res = (status = new TpCommStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.COAX_COMM:
                            res = (status = new CoaxCommStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.BLUETOOTH_COMM:
                            res = (status = new BluetoothCommStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.WIPORT_COMM:
                            res = (status = new WiPortCommStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.XPORT_COMM:
                            res = (status = new XPortCommStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.POWER_LINE_COMM:
                            try
                            {
                                res = (status = new PLCommExtendedStatus()).decode(buffer, offset);
                                if (res != MesgResults.OK)
                                {
                                    res = (status = new PLCommStatus()).decode(buffer, offset);
                                }
                            }

                            catch (Exception e)
                            {
                                res = (status = new PLCommStatus()).decode(buffer, offset);
                            }
                            break;
                        case PluginTypes.DOOR:
                            res = (status = new DoorStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.IR_SHELF:
                            res = (status = new IrShelfStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.CHILLER:
                            res = (status = new ChillerStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.TEST:
                            res = (status = new TestStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.DUMMY_SHELF:
                            res = (status = new DummyShelfStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.SAFE_PLACE:
                            res = (status = new SafePlaceStatus()).decode(buffer, offset);
                            break;
                        case PluginTypes.PLAP:
                            res = (status = new PlapStatus()).decode(buffer, offset);
                            break;
                        default:
                            throw new Exception();
                    }

                    mesg.setSize(status.Size);
                    mesg.setResult(res);
                    mesg.setData(status);
                }

                else
                {
                    throw new Exception();
                }
            }
            catch(Exception Ex)
            {
                throw new Exception();
            }

            
        }
        /*
private class DefaultViewer : JPanel
{
    private readonly Status outerInstance;

    internal DefaultViewer(Status outerInstance)
    {
        this.outerInstance = outerInstance;
        add(new JLabel("DefaultViewer for " + PluginTypes.pluginTypeName(outerInstance.myType)));
    }
} // end class DefaultViewer
*/
    } // end class Status


}