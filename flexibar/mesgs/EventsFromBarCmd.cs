using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;

// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.mesgs
{

	using BarEvent = FlexiBarStub4.flexibar.barevents.BarEvent;
    /// RD - 04/08/2022 -           
    /// <summary>
    /// Command to send events to base station. This is always embedded in an
    /// IPCommCmd.
    /// <br>
    /// <pre>
    /// 		type(1) = EVENTS_FROM_BAR
    ///		result(1)
    ///		size(1)
    ///		data[size] =
    ///			barTime(4:LE)
    ///			nEvents(1)
    ///			event[nEvents]
    /// where
    /// event =
    ///		eventSize(1) = number of bytes that follow (in this event).
    ///		eventID(3:LE)
    ///		eventTime(4:LE)
    ///		gipN(1)
    ///		gipAddress(1)
    ///		eventType(1)
    ///		eventParams(eventSize - 10)
    /// 
    /// In the above: xxx(n) means that xxx comprises n bytes;
    /// xxx[n] is an array of n xxx's; LE means little-endian; BE means big-endian.
    /// </pre>
    /// </summary>
    public class EventsFromBarCmd : SmallCmd<EventsFromBarReply>
	{
		public EventsFromBarCmd() : base(MesgTypes.EVENTS_FROM_BAR)
		{
			clearEvents();
		}

		public EventsFromBarCmd(int barTime) : this()
		{
			myBarTime = barTime;
		}

		// The size of the data part of the EventsFromBarCmd: barTime and nEvents.
		private static readonly int DATA_SIZE = Limits.SIZEOF_LONG + Limits.SIZEOF_BYTE;

		// This is the size of the complete header of the IPCommCmd before the events of
		// the EventsFromBarCmd. It comprises (type, result, size, barID) of the IPCommCmd
		// + (type,result,size,barTime,nEvents) of the EventsFromBarCmd.
		public static readonly int EVENTS_FROM_BAR_HEADER_SIZE = Limits.SIZEOF_SMALL_MESG_HDR + Limits.BAR_ID_SIZE + Limits.SIZEOF_SMALL_MESG_HDR + DATA_SIZE;

		private bool myDirectConnected;
		private bool myMisconfigured;
		private int myBarTime;
		private int myNEvents;
		private int myEventDataSize;
		public List<BarEvent> myEvents = new List<BarEvent>();		// Changed private to public to display data in udpipadapter RD 30/06/2022
		private int myEncodedSize;

		public bool isDirectConnected()
		{
			return myDirectConnected;
		}

		public void setDirectConnected(bool directConnected)
		{
			myDirectConnected = directConnected;
		}

		public bool isMisconfigured()
		{
			return myMisconfigured;
		}

		public void setMisconfigured(bool misconfigured)
		{
			myMisconfigured = misconfigured;
		}


		public virtual void clearEvents()
		{
			myNEvents = myEventDataSize = 0;
			myEvents.Clear();
			myEncodedSize = EVENTS_FROM_BAR_HEADER_SIZE;
		}

		/// <summary>
		/// Add an event to this EventsFromBarCmd if the complete message size with this event added would
		/// be <= the given max size. </summary>
		/// <param name="event"> the event to add. </param>
		/// <param name="maxSize"> the maximum allowed encoded size of the entire command. </param>
		/// <returns> true if it was added. </returns>
		public virtual bool addEvent(BarEvent @event)
		{
			bool res = false;
			int eventSize = @event.encode().Length;
			if (eventMayBeAdded(eventSize))
			{
				myEvents.Add(@event);
				myEncodedSize += eventSize;
				myEventDataSize += eventSize;
				myNEvents++;
				res = true;
			}
			return res;
		}

		public virtual bool eventMayBeAdded(int eventSize)
		{
			bool res = (myEncodedSize + eventSize <= Limits.MAX_BASE_STATION_MESG_SIZE);
			if (res == false)
			{
				int i = 1;
			}
			return res;
		}

		public int getEncodedSize()
		{
			return myEncodedSize;
		}

		public int getBarTime()
		{
			return myBarTime;
		}

		public void setBarTime(int barTime)
		{
			myBarTime = barTime;
		}

		public int getNEvents()
		{
			return myNEvents;
		}

		public void setNEvents(int nEvents)
		{
			myNEvents = nEvents;
		}

		public List<BarEvent> getEvents()
		{
			return myEvents;
		}

		public override sbyte[] encode()
		{
			sbyte[] res = null;

			if (MesgResults.isOK(myResult))
			{
				res = new sbyte[DATA_SIZE + myEventDataSize];
				int offset = 0;

				Utils.intToLittleEndian(myBarTime, res, offset, Limits.SIZEOF_LONG);
				offset += Limits.SIZEOF_LONG;

				res[offset++] = (sbyte) myNEvents;

				foreach (BarEvent @event in myEvents)
				{
					sbyte[] eventBytes = @event.encode();
					Array.Copy(eventBytes, 0, res, offset, eventBytes.Length);
					offset += eventBytes.Length;
				}
			}
			res = base.encode(res);
			res[1] |= (sbyte)(myDirectConnected ? MesgResults.DIRECT_CONNECTED_MASK : 0);
			res[1] |= (sbyte)(myMisconfigured ? MesgResults.MISCONFIGURED_MASK : 0);
			return res;
		}

		public override sbyte[] encode(sbyte[] data)
		{
			return new sbyte[0];
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				myDirectConnected = (buffer[offset + 1] & MesgResults.DIRECT_CONNECTED_MASK) != 0;
				myMisconfigured = (buffer[offset + 1] & MesgResults.MISCONFIGURED_MASK) != 0;

				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myBarTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_LONG);
					myDataOffset += Limits.SIZEOF_LONG;
					int nEvents = buffer[myDataOffset++];

					if (nEvents > 0)
					{
						while (nEvents > 0 && myDataOffset < buffer.Length)
						{
							int eventSize = buffer[myDataOffset];
							BarEvent @event = BarEvent.decodeEvent(buffer,myDataOffset);
							// NB I assume here that this object (EventsFromBarCmd) will be
							// be decoded in the base station, which can handle messages
							// of size Limits.MAX_BASE_STATION_MESG_SIZE.
							if(@event != null)
								addEvent(@event);
							nEvents--;
							myDataOffset += eventSize + 1;
						}
					}
					else
					{
						//throw new MesgTooSmallException();
					}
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
			int nEvents = myEvents.Count;
			string eventDetail;
			if (nEvents > 0)
			{
				eventDetail = nEvents + " events starting with ID=" + myEvents[0].getEventId();
			}
			else
			{
				eventDetail = "no events";
			}
			return base.ToString() + ", " + eventDetail;
		}

		public override bool isSame(Mesg other)
		{
			bool res = base.isSame(other) && getNEvents() == ((EventsFromBarCmd)other).getNEvents();

			if (res)
			{
				for (int i = 0; i < myEvents.Count; i++)
				{
					BarEvent be = myEvents[i];
					if (!be.isSame(((EventsFromBarCmd)other).getEvents()[i]))
					{
						res = false;
						break;
					}
				}
			}
			return res;
		}
	} // end class EventsFromBarCmd


}