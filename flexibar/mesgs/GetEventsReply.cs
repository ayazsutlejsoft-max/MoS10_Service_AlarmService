using FlexiBarStub4.flexibar.barevents;
using System;
using System.Collections.Generic;



namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022 - 
    /// <summary>
    /// GetEvents reply from plugin.
    /// <br>
    /// <pre>
    /// GetEventsReply --> HostToBarReply --> SmallReply --> SmallMesg --> Mesg 
    /// 		type(1) = GET_EVENTS
    ///		result(1)
    ///		size(1)
    ///		data[size] =
    ///			barAddress(2:BE)
    ///			moreFollows(1) (= 0/1 ==> no/yes)
    ///			barTime(4:LE)
    ///			nEvents(1)
    ///			event[1]
    ///			...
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
    public class GetEventsReply : HostToBarReply
	{
		public GetEventsReply() : base(MesgTypes.GET_EVENTS)
		{
		}

		public GetEventsReply(int moreFollows, int barTime) : base(MesgTypes.GET_EVENTS)
		{
			myMoreFollows = moreFollows;
			myBarTime = barTime;
		}

		public GetEventsReply(bool directConn, bool miscon, int result, int size, int barAddress, int moreFollows, int barTime, BarEvent[] events) : this()
		{
			myDirectConnected = directConn;
			myMisconfigured = miscon;
			myResult = result;
			mySize = size;
			myBarAddress = barAddress;
			myMoreFollows = moreFollows;
			myBarTime = barTime;

			if (events != null)
			{
				foreach (BarEvent be in events)
				{
					addEvent(be, Limits.MAX_BAR_MESG_SIZE);
				}
			}
		}
		public IList<BarEvent> getEvents()
		{
			return myEvents;
		}
		public GetEventsReply(bool directConn, bool miscon, int result, int size, int barAddress, int moreFollows, int barTime, IList<BarEvent> events) : this()
		{
			myDirectConnected = directConn;
			myMisconfigured = miscon;
			myResult = result;
			mySize = size;
			myBarAddress = barAddress;
			myMoreFollows = moreFollows;
			myBarTime = barTime;
			myEvents = events;
			myNEvents = events.Count;
		}

		// This is the size of the complete header in a HostToBarReply before the data of
		// the GetEventsReply. It comprises:
		// HostToBarReply: type, result, size, barAddress = 5 bytes.
		// Note that the one-off bytes comprising moreFollows, time, nEvents is include via the
		// initial value of myEncodedSize.
		public const int GET_EVENTS_HEADER_SIZE = 5;

		private int myMoreFollows;
		private int myBarTime;
		private int myNEvents;
		private IList<BarEvent>? myEvents = new List<BarEvent>(); // Changed private to public to display data in udpipadapter RD 30/06/2022
		private int myEncodedSize = DATA_SIZE;
		private new const int DATA_SIZE = 6;

		/// <summary>
		/// Add an event to this GetEventsReply if the complete message size with this event added would
		/// be <= the given max size. </summary>
		/// <param name="event"> the event to add. </param>
		/// <param name="maxSize"> the maximum allowed encoded size. </param>
		/// <returns> true if it was added. </returns>
		public virtual bool addEvent(BarEvent @event, int maxSize)
		{
			bool res = false;
			int eventSize = (sbyte) @event.encode().Length;
			if (GET_EVENTS_HEADER_SIZE + myEncodedSize + eventSize <= maxSize)
			{
				myEvents.Add(@event);
				myEncodedSize += eventSize;
				myNEvents++;
				res = true;
			}
			return res;
		}

		public virtual int EncodedSize
		{
			get
			{
				return myEncodedSize;
			}
		}

		public virtual int MoreFollows
		{
			get
			{
				return myMoreFollows;
			}
			set
			{
				myMoreFollows = value;
			}
		}


		public virtual int BarTime
		{
			get
			{
				return myBarTime;
			}
			set
			{
				myBarTime = value;
			}
		}


		public virtual int NEvents
		{
			get
			{
				return myNEvents;
			}
			set
			{
				myNEvents = value;
			}
		}


		public virtual IList<BarEvent>? Events
		{
			get
			{
				return myEvents;
			}
		}

		public override sbyte[] encode()
		{
			sbyte[] res = null;

			if (MesgResults.isOK(myResult))
			{
				res = new sbyte[myEncodedSize];
				int offset = 0;
				res[offset++] = (sbyte) myMoreFollows;

				Utils.intToLittleEndian(myBarTime, res, offset, 4);
				offset += 4;

				res[offset++] = (sbyte) myNEvents;

				foreach (BarEvent @event in myEvents)
				{
					sbyte[] eventBytes = @event.encode();
					Array.Copy(eventBytes, 0, res, offset, eventBytes.Length);
					offset += eventBytes.Length;
				}
			}
			return base.encode(res);
		}

		public override sbyte[] encode(sbyte[] data)
		{
			return new sbyte[0];
		}


//ORIGINAL LINE: @Override public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				bool invalidEventTime = false;
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myMoreFollows = buffer[myDataOffset++];
					myBarTime = Utils.littleEndianToInt(buffer, myDataOffset, 4);
					myDataOffset += 4;
					int nEvents = buffer[myDataOffset++];

					try
					{
						if (nEvents > 0)
						{
							while (nEvents > 0 && myDataOffset < buffer.Length)
							{
								int eventSize = buffer[myDataOffset];
								BarEvent @event = BarEvent.decodeEvent(buffer,myDataOffset);
								// NB I assume here that this object (GetEventsReply) will be
								// be decoded in the BCM or the base station, both of which can handle messages
								// of size Limits.MAX_BAR_MESG_SIZE.
								addEvent(@event, Limits.MAX_BAR_MESG_SIZE);

								nEvents--;
								myDataOffset += eventSize + 1;
								if (@event is InternalEvent && ((InternalEvent) @event).getEventTime() > myBarTime)
								{
									invalidEventTime = true;
								}
							}
						}
						else
						{
						//	throw new MesgTooSmallException();
						}
					}
					catch (System.IndexOutOfRangeException e)
					{
						//ourLogger.error("Buffer too small, size " + buffer.Length + " offset=" + myDataOffset, e);
						//throw new MesgTooSmallException();
					}
				}
				else
				{
					//throw new MesgTooSmallException();
				}
				if (invalidEventTime)
				{
					//ourLogger.error("Invalid event time received: " + this + " , data: " + Formats.byteArrayToString(buffer, offset, buffer.Length - offset));
				}
			}
			return res;
		}

		public override string ToString()
		{
			return base.ToString() + ", moreFollows: " + myMoreFollows + ", events: " + myEvents;
		}

		public override bool isSame(Mesg other)
		{
			bool res = base.isSame(other) && NEvents == ((GetEventsReply)other).NEvents;

			if (res)
			{
				for (int i = 0; i < myEvents.Count; i++)
				{
					BarEvent be = myEvents[i];
					if (!be.isSame(((GetEventsReply)other).Events[i]))
					{
						res = false;
						break;
					}
				}
			}
			return res;
		}
	} // end class GetEventsReply


}