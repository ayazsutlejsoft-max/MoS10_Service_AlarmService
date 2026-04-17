using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.utility;
using NTPS5.BsnsOps.Model;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   
    /// <summary>
    /// Return the encoding of the header defined by the object where this method is,
    /// followed by the encoding of the object's data (another MesgEncoder).
    /// </summary>

    public abstract class Mesg : MesgCodec, Traceable, Sendable
    {

        public Mesg()
        {
            mySeqN = nextSeqN();

            //SMR
            // myCommandQueue = new Queue<dynamic>();
        }

        public Mesg(int type) : this()
        {
            myType = type;
            myResult = MesgResults.OK;
        }

        public Mesg(int type, int result) : this()
        {
            myType = type;
            myResult = result;
        }

        public Mesg(int type, int result, object data) : this()
        {
            myType = type;
            myResult = result;
            myData = data;
        }


        protected internal virtual void debug(string s)
        {
            //ourLogger.debug("seqN=" + mySeqN + ": " + s);
        }

        // Sequence number of a message is always > 0.
        private static int ourSeqN = 0;
        public static int nextSeqN()
        {
            lock (typeof(Mesg))
            {
                int res = ++ourSeqN;
                return res > 0 ? res : (ourSeqN = 1);
            }
        }


        private int myType;
        protected internal int myResult;
        protected internal int mySize;
        protected internal object myData;
        protected internal int myDataOffset;
        protected internal bool myIsReply;
        protected internal int mySeqN;

        //SMR
        protected internal static BlockingCollection<BarCommandInProcess_SS> myOutgoingMessageQueue = new BlockingCollection<BarCommandInProcess_SS>();
        protected internal static ConcurrentDictionary<string, List<BarCommandInProcess_SS>> myOutstandingBarCommandTable = new ConcurrentDictionary<string, List<BarCommandInProcess_SS>>();

        // protected internal static ConcurrentDictionary<string, List<BarCommandInProcess_SS>> myOutstandingBarCommandTable  => new ConcurrentDictionary<string, List<BarCommandInProcess_SS>>(StringComparer.InvariantCultureIgnoreCase);

        public int getSeqN()
        {
            return mySeqN;
        }
        public void setSeqN(int seqN)
        {
            mySeqN = seqN;
        }

        //SMR
        public static BlockingCollection<BarCommandInProcess_SS> getQueue()
        {
            return myOutgoingMessageQueue;
        }

        //SMR
        public static void setQueue(BarCommandInProcess_SS obj)
        {
            lock (typeof(Mesg))
            {
                BarCommandInProcess_SS res = obj;
                myOutgoingMessageQueue.Add(res);
            }
        }

        public static List<BarCommandInProcess_SS> getDictTbl(string pBarID)
        {
            return myOutstandingBarCommandTable.GetValueOrDefault(pBarID);
        }

        //SMR
        public static void setDictTbl(string barID, List<BarCommandInProcess_SS> obj)
        {
            lock (typeof(Mesg))
            {
                dynamic res = obj;
                myOutstandingBarCommandTable[barID] = res;
            }
        }

        public int getType()
        {
            return myType;
        }

        public void setType(int type)
        {
            myType = type;
        }


        public int getResult()
        {
            return myResult;
        }

        public void setResult(int result)
        {
            myResult = result;
        }
        public int getSize()
        {
            return mySize;
        }

        public void setSize(int size)
        {
            mySize = size;
        }


        public object getData()
        {
            return myData;
        }

        public void setData(object data)
        {
            myData = data;
        }


        public int getDataOffset()
        {
            return myDataOffset;
        }

        public void setDataOffset(int offset)
        {
            myDataOffset = offset;
        }

        public bool isReply()
        {
            return myIsReply;
        }

        public void setIsReply(bool isReply)
        {
            myIsReply = isReply;
        }

        public virtual bool IsReply
        {
            set
            {
                myIsReply = value;
            }
        }

        public virtual void setReply(int result, Mesg data)
        {
            myResult = result;
            myData = data;
        }

        public virtual int getHeaderSize
        {
            get
            {
                return 2 + getSizeSize();
            }
        }

        public abstract int getSizeSize();
        public int SizeSize { get; }

        protected internal virtual int encodeResult()
        {
            return (sbyte)myResult;
        }

        public virtual int decodeResult(int result)
        {
            return (sbyte)(result & MesgResults.RESULT_MASK);
        }

        /// <summary>
        /// Return the encoding of the header defined by the object where this method is,
        /// followed by the encoding of the object's data (another MesgEncoder).
        /// </summary>
        public virtual sbyte[] encode()
        {
            sbyte[] tail = null;

            if (myData != null)
            {
                if (myData is MesgEncoder)
                {
                    tail = ((MesgEncoder)myData).encode();
                }
                else
                {
                    if (myData is sbyte[])
                    {
                        tail = (sbyte[])myData;
                    }
                }
            }

            return encode(tail);
        }

        /// <summary>
        /// Return the encoding of the header defined by the object where this method is,
        /// followed by the given data.
        /// </summary>
        public virtual sbyte[] encode(sbyte[] tail)
        {
            int size = (tail == null ? 0 : tail.Length);
            sbyte[] res = new sbyte[getHeaderSize + size];

            res[0] = (sbyte)(myType | (myIsReply ? MesgTypes.REPLY_INDICATION_MASK : 0));
            res[1] = (sbyte)encodeResult();
            Utils.intToLittleEndian(mySize = size, res, 2, getSizeSize());
            myDataOffset = 2 + getSizeSize();

            if (tail != null)
            {
                Array.Copy(tail, 0, res, myDataOffset, tail.Length);
            }

            return res;
        }

        /// <summary>
        /// Attempt to decode the given message. </summary>
        /// <param name="buffer"> the array of sbytes containing the message. </param>
        /// <param name="offset"> the index where the message starts. </param> </returns>
        /// <returns> the result of the decoding (<seealso cref= mesg.MesgResults). </seealso>

        //ORIGINAL LINE: public int decode(sbyte[] buffer, int offset) throws UndecodableFlexibarMesgException
        public virtual int decode(sbyte[] buffer, int offset)
        {
            myDataOffset = offset;
            myData = null;

            if (myDataOffset + getHeaderSize <= buffer.Length)
            {
                myIsReply = (buffer[myDataOffset] & MesgTypes.REPLY_INDICATION_MASK) != 0;
                myType = (sbyte)(buffer[myDataOffset++] & ~MesgTypes.REPLY_INDICATION_MASK);
                myResult = decodeResult(buffer[myDataOffset++]);
                mySize = Utils.littleEndianToInt(buffer, myDataOffset, getSizeSize());
                myDataOffset += getSizeSize();

                if (myDataOffset + mySize != buffer.Length)
                {
                    throw new InvalidMesgSizeException();
                }
            }
            else
            {
                throw new MesgTooSmallException();
            }

            return myResult;
        }

        public override string ToString()
        {
            return " type=" + MesgTypes.mesgTypeName(myType) + " isReply=" + myIsReply + " result=" + MesgResults.mesgResultName(myResult) + " size=" + mySize + " seqN=" + mySeqN;
        }

        public virtual string traceString()
        {
            return ToString();
        }

        public static string traceString(object obj)
        {
            return ((obj != null && obj is Traceable) ? (" " + ((Traceable)obj).traceString()) : "");
        }

        public virtual bool isSame(Mesg other)
        {
            return this.GetType() == other.GetType() && myType == other.getType() && myResult == other.getResult() && mySize == other.getSize() && isReply() == other.isReply();
        }


    }
}
