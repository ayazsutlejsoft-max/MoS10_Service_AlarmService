
namespace FlexiBarStub4.flexibar.mesgs
{
    using Status = FlexiBarStub4.flexibar.pluginstatus.Status;

    /// RD - 07/08/2022   
	/// <summary>	
	/// </summary>
    public class GetStatusReply : SmallReply
    {
        public GetStatusReply() : base(MesgTypes.GET_STATUS)
        {
        }

        public GetStatusReply(int result, Status status) : this()
        {
            myResult = result;
            myData = status;
            mySize = status.encode().Length;
        }


        public override int decode(sbyte[] buffer, int offset)
        {
            int res = base.decode(buffer, offset);

            if (MesgResults.isOK(res))
            {
                Status.decodeMesg(this, buffer, myDataOffset);
                res = myResult;
            }

            return res;
        }
        public override bool isSame(Mesg other)
        {
            return base.isSame(other) && (myData == null ? true : (((Status)myData).isSame((Status)other.getData())));
        }
        /* RD 22/04/2023 Code written for load testing -- to be commented in production release*/
        public override string ToString()
        {
            return base.ToString() + " data=" + (myData == null ? "none" : myData.ToString());
        }

    } // end class GetStatusReply


}