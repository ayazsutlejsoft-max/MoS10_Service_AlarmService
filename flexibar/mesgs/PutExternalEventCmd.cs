// ============================================

// ============================================

using FlexiBarStub4.flexibar.barevents;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022       
    /// <summary> 
    /// </summary>

    public class PutExternalEventCmd : SmallCmd<SmallReply>
	{
		public PutExternalEventCmd() : base(MesgTypes.PUT_EXTERNAL_EVENT)
		{
		}

		public PutExternalEventCmd(EventData eventData) : base(MesgTypes.PUT_EXTERNAL_EVENT)
		{
			myData = eventData;
		}

        public BarEvent getEvent()
        {
            return ((EventData)myData).getEvent();
        }

        public EventData getEventData()
        {
            return (EventData)myData;
        }

        public virtual sbyte[] encode()
		{
			return base.encode(myData == null ? new sbyte[0] : ((MesgEncoder) myData).encode());
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer,offset);

			if (MesgResults.isOK(res))
			{
				if (getType() == MesgTypes.PUT_EXTERNAL_EVENT)
				{
					myData = EventData.decodeEventData(buffer, myDataOffset);
				}
				else
				{
					//throw new InvalidMesgParameterException();
				}
			}

			return res;
		}
	} // end class PutExternalEventCmd


}