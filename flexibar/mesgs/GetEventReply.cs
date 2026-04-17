using FlexiBarStub4.flexibar.barevents;
using System;

// ============================================

// ============================================
namespace FlexiBarStub4.flexibar.mesgs
{

    /// RD - 04/08/2022 - 
    /// <summary>
    /// Superclass of GetFirstEventReply and GetNextEventReply.
    /// </summary>
    public class GetEventReply : SmallReply
	{
		public GetEventReply(int type) : base(type)
		{
		}

		public GetEventReply(int type, int nextSize, BarEvent @event) : base(type)
		{
			myNextSize = nextSize;
			myEvent = @event;
		}

		public GetEventReply(int result, int size, int type, int nextSize, BarEvent @event) : this(type, nextSize, @event)
		{
			myResult = result;
			mySize = size;
		}

		protected internal int myNextSize;
		protected internal BarEvent myEvent;

		public virtual int NextSize
		{
			get
			{
				return myNextSize;
			}
			set
			{
				myNextSize = value;
			}
		}


		public virtual BarEvent Event
		{
			get
			{
				return myEvent;
			}
			set
			{
				myEvent = value;
			}
		}


		public override sbyte[] encode()
		{
			if (MesgResults.isOK(myResult))
			{
				sbyte[] eventBytes = myEvent != null ? myEvent.encode() : new sbyte[0];
				sbyte[] res = new sbyte[1 + eventBytes.Length];
				res[0] = (sbyte) myNextSize;
				Array.Copy(eventBytes, 0, res, 1, eventBytes.Length);
				return base.encode(res);
			}
			else
			{
				return base.encode(null);
			}
		}


//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + 1 <= buffer.Length)
				{
					myNextSize = Utils.byteToInt(buffer[myDataOffset++]);
					myEvent = BarEvent.decodeEvent(buffer, myDataOffset);
				}
				else
				{
					//throw new MesgTooSmallException();
				}
			}

			return res;
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && myNextSize == ((GetEventReply)other).NextSize && (myEvent == null ? true : myEvent.isSame(((GetEventReply)other).Event));
		}
	} // end class GetEventReply


}