using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.pluginparams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
    public class TestStatus : Status
    {
        public TestStatus() : base(PluginTypes.TEST)
        {
        }

        private int myStOne;
        private int myStTwo;
        private int myStThree;
        private int myStFour;
        private const int DATA_SIZE = 4;

        public virtual void reset()
        {
            myStOne = 1;
            myStTwo = 2;
            myStThree = 3;
            myStFour = 4;
            updateDisplay();
        }

        public virtual int StOne
        {
            get
            {
                return myStOne;
            }
            set
            {
                myStOne = value;
                updateDisplay();
            }
        }


        public virtual int StTwo
        {
            get
            {
                return myStTwo;
            }
            set
            {
                myStTwo = value;
                updateDisplay();
            }
        }


        public virtual int StThree
        {
            get
            {
                return myStThree;
            }
            set
            {
                myStThree = value;
                updateDisplay();
            }
        }


        public virtual int StFour
        {
            get
            {
                return myStFour;
            }
            set
            {
                myStFour = value;
                updateDisplay();
            }
        }


        public virtual sbyte[] encode()
        {
            sbyte[] res = new sbyte[DATA_SIZE];
            int offset = 0;
            Utils.intToLittleEndian(myStOne, res, offset++, 1);
            Utils.intToLittleEndian(myStTwo, res, offset++, 1);
            Utils.intToLittleEndian(myStThree, res, offset++, 1);
            Utils.intToLittleEndian(myStFour, res, offset++, 1);
            return base.encode(res);
        }

        public virtual sbyte[] encode(sbyte[] tail)
        {
            sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
            int offset = 0;

            Utils.intToLittleEndian(myStOne, res, offset++, 1);
            Utils.intToLittleEndian(myStTwo, res, offset++, 1);
            Utils.intToLittleEndian(myStThree, res, offset++, 1);
            Utils.intToLittleEndian(myStFour, res, offset++, 1);

            if (tail != null)
            {
                Array.Copy(tail, 0, res, DATA_SIZE, tail.Length);
            }

            return base.encode(res);
        }

        //JAVA TO C# CONVERTER WARNING: Method 'throws' clauses are not available in C#:
        //ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
        public virtual int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                if (myDataOffset + DATA_SIZE <= buffer.Length)
                {
                    myStOne = Utils.littleEndianToInt(buffer, myDataOffset, 1);
                    myDataOffset += 1;
                    myStTwo = Utils.littleEndianToInt(buffer, myDataOffset, 1);
                    myDataOffset += 1;
                    myStThree = Utils.littleEndianToInt(buffer, myDataOffset, 1);
                    myDataOffset += 1;
                    myStFour = Utils.littleEndianToInt(buffer, myDataOffset, 1);
                    myDataOffset += 1;
                    mySize += DATA_SIZE;
                    updateDisplay();
                }
                else
                {
                    //throw new MesgTooSmallException();
                }
            }

            return res;
        }

        public virtual Status Status
        {
            set
            {
                if (value is TestStatus)
                {
                    TestStatus s = (TestStatus)value;
                    StOne = s.StOne;
                    StTwo = s.StTwo;
                    StThree = s.StThree;
                    StFour = s.StFour;
                }
            }
        }

        public override string ToString()
        {
            return base.ToString() + ", stOne=" + myStOne + ", stTwo=" + myStTwo + ", stThree=" + myStThree + ", stFour=" + myStFour + ")";
        }
    }
}
