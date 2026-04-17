using System;

namespace FlexiBarStub4.flexibar.barevents
{

	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
    //using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
    /// RD - 31/07/2022 -           
    /// <summary>
    /// Location report from the HHU    
    /// </summary>
    public class LocationReportEvent : ExternalEvent
	{
		public LocationReportEvent() : base(BarEvent.LOCATION_REPORT_EVENT)
		{
		}

		private int myShelf; // 1 byte
		private int myLocationOffset; // 1 byte
		private sbyte[] myLocationData; // eventSize - DATA_SIZE - 1+1 bytes

		public int getShelfLogicalID()
		{
			return myShelf;
		}

		public int getOffset()
		{
			return myLocationOffset;
		}

		public sbyte[] getData()
		{
			return myLocationData;
		}

		
		//ORIGINAL LINE: @Override public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myEventType == BarEvent.LOCATION_REPORT_EVENT)
				{
					try
					{
						myShelf = buffer[myDataOffset++];
						myLocationOffset = buffer[myDataOffset++];
						myLocationData = new sbyte[myEventSize - DATA_SIZE - 1];
						Array.Copy(buffer, myDataOffset, myLocationData, 0, myLocationData.Length);
						myDataOffset += myLocationData.Length;
					}
					catch (System.IndexOutOfRangeException)
					{
						res = MesgResults.MESG_TOO_SMALL;
					}
				}
				else
				{
					res = MesgResults.INVALID_MESG_PARAMETER;
				}
			}
			return res;
		}

		//public override string ToString()
		//{
		//	return base.ToString() + ",shelfId=" + myShelf + ",offset=" + myLocationOffset + ",locations=" + Arrays.toString(myLocationData);
		//}
	}

}