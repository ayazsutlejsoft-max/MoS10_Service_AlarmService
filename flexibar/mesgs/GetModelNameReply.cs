using System.Text;



namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 
    /// <summary>    
    /// </summary>
    public class GetModelNameReply : SmallReply
    {
        public GetModelNameReply() : base(MesgTypes.GET_MODEL_NAME)
        {
        }

        public GetModelNameReply(string modelName) : base(MesgTypes.GET_MODEL_NAME)
        {
            myModelName = modelName;
        }

        public GetModelNameReply(int result, int size, string modelName) : this(modelName)
        {
            myResult = result;
            mySize = size;
        }

        private string myModelName;

        public virtual string ModelName
        {
            get
            {
                return myModelName;
            }
            set
            {
                myModelName = value;
            }
        }



        public override sbyte[] encode()
        {
            return base.encode(!string.ReferenceEquals(myModelName, null) ? myModelName.GetBytes() : new sbyte[0]);
        }

        
        //ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);
            if (MesgResults.isOK(res))
            {
                if (myDataOffset == buffer.Length)
                {
                    myModelName = null;
                }
                else
                {
                    if (myDataOffset + mySize <= buffer.Length)
                    {
                        myModelName = StringHelper.NewString(buffer, myDataOffset, mySize);
                        myDataOffset += mySize;
                    }
                    else
                    {
                        //throw new MesgTooSmallException();
                    }
                }
            }
            return res;
        }

        public override string ToString()
        {
            StringBuilder b = new StringBuilder();
            b.Append(base.ToString()).Append(" model name=").Append(myModelName);
            return b.ToString();
        }

        public override bool isSame(Mesg other)
        {
            return base.isSame(other) && myModelName.Equals(((GetModelNameReply)other).ModelName);
        }
    } // end class GetModelNameReply

}