using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class DataStoreStatus : Status
	{
		private bool InstanceFieldsInitialized = false;

		//private void InitializeInstanceFields()
		//{
		//	myRecordFreeSpace = 0x10000 - myNextRecordOffset;
		//}

		public DataStoreStatus() : base(PluginTypes.DATASTORE)
		{
			
		}

		private int myResetFlag;
		private int myNEvents;
		private int myFirstEventId;
		private int myNextEventId = 1;
		private int myHeadOffset;
		private int myTailOffset;
		private int myCurrentOffset;
		private int myNRecords;
		private int myNextRecordOffset = FlexiBarStub4.flexibar.pluginstatus.StaticRam.RECORD_STORE_START + FlexiBarStub4.flexibar.pluginstatus.StaticRam.RECORD_INDEX_SIZE;
		private int myRecordFreeSpace;
		public static readonly int DATA_SIZE = 2 * Limits.SIZEOF_TRIPLE + 6 * Limits.SIZEOF_WORD + 2 * Limits.SIZEOF_BYTE;
		public const int MAX_EVENT_ID = 16777215;
		public int myDataSize;
		public int myMaxEventId;
		public virtual Status Status
		{
			set
			{
				if (value is DataStoreStatus)
				{
					DataStoreStatus s = (DataStoreStatus)value;

					ResetFlag = s.ResetFlag;
					NEvents = s.NEvents;
					FirstEventId = s.FirstEventId;
					NextEventId = s.NextEventId;
					HeadOffset = s.HeadOffset;
					TailOffset = s.TailOffset;
					CurrentOffset = s.CurrentOffset;
					NRecords = s.NRecords;
					NextRecordOffset = s.NextRecordOffset;
					RecordFreeSpace = s.RecordFreeSpace;
					DataSize = s.myDataSize;
					MaxEventId = s.MaxEventId;
				}
			}
		}
		public virtual int DataSize
		{
			get
			{
				return myDataSize;
			}
			set
			{
				myDataSize = value;
			}
		}

		public virtual int MaxEventId
		{
			get
			{
				return myMaxEventId;
			}
			set
			{
				myMaxEventId = value;
			}
		}

		public virtual int ResetFlag
		{
			get
			{
				return myResetFlag;
			}
			set
			{
				myResetFlag = value;
				updateDisplay();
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
				updateDisplay();
			}
		}


		public virtual int HeadOffset
		{
			get
			{
				return myHeadOffset;
			}
			set
			{
				myHeadOffset = value;
				updateDisplay();
			}
		}


		public virtual int TailOffset
		{
			get
			{
				return myTailOffset;
			}
			set
			{
				myTailOffset = value;
				updateDisplay();
			}
		}


		public virtual int CurrentOffset
		{
			get
			{
				return myCurrentOffset;
			}
			set
			{
				myCurrentOffset = value;
				updateDisplay();
			}
		}


		public virtual int FirstEventId
		{
			get
			{
				return myFirstEventId;
			}
			set
			{
				myFirstEventId = value;
				updateDisplay();
			}
		}


		public virtual int NextEventId
		{
			get
			{
				return myNextEventId;
			}
			set
			{
				myNextEventId = value;
				updateDisplay();
			}
		}


		public virtual int NRecords
		{
			get
			{
				return myNRecords;
			}
			set
			{
				myNRecords = value;
				updateDisplay();
			}
		}


		public virtual void incrementNRecords()
		{
			myNRecords++;
			updateDisplay();
		}

		public virtual int NextRecordOffset
		{
			get
			{
				return myNextRecordOffset;
			}
			set
			{
				myNextRecordOffset = value;
				updateDisplay();
			}
		}


		public virtual void incrementNextRecordOffset(int val)
		{
			myNextRecordOffset += val;
			updateDisplay();
		}

		public virtual int RecordFreeSpace
		{
			get
			{
				return myRecordFreeSpace;
			}
			set
			{
				myRecordFreeSpace = value;
				updateDisplay();
			}
		}

        public object StaticRam { get; private set; }

        public virtual void decrementRecordFreeSpace(int val)
		{
			myRecordFreeSpace -= val;
			updateDisplay();
		}

		public virtual int incrementNextEventId()
		{
			int res = myNextEventId++;
			updateDisplay();
			return res;
		}

		public virtual void reset()
		{
			myResetFlag = 1;
			myNEvents = 0;
			myHeadOffset = 0;
			myTailOffset = 0;
			myCurrentOffset = 0;
			myFirstEventId = 0;
			myNextEventId = 1;
			myNRecords = 0;
			myNextRecordOffset = FlexiBarStub4.flexibar.pluginstatus.StaticRam.RECORD_STORE_START + FlexiBarStub4.flexibar.pluginstatus.StaticRam.RECORD_INDEX_SIZE;
			myRecordFreeSpace = 0x10000 - myNextRecordOffset;
			updateDisplay();
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;

			Utils.intToBigEndian(myResetFlag, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;

			Utils.intToBigEndian(myNEvents, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			Utils.intToLittleEndian(myFirstEventId, res, offset, Limits.SIZEOF_TRIPLE);
			offset += Limits.SIZEOF_TRIPLE;

			Utils.intToLittleEndian(myNextEventId, res, offset, Limits.SIZEOF_TRIPLE);
			offset += Limits.SIZEOF_TRIPLE;

			Utils.intToBigEndian(myHeadOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			Utils.intToBigEndian(myTailOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			Utils.intToBigEndian(myCurrentOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			Utils.intToBigEndian(myNRecords, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;

			Utils.intToBigEndian(myNextRecordOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			Utils.intToBigEndian(myRecordFreeSpace, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			return base.encode(res);
		}

		public virtual sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;

			Utils.intToBigEndian(myResetFlag, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;

			Utils.intToBigEndian(myNEvents, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			Utils.intToLittleEndian(myFirstEventId, res, offset, Limits.SIZEOF_TRIPLE);
			offset += Limits.SIZEOF_TRIPLE;

			Utils.intToLittleEndian(myNextEventId, res, offset, Limits.SIZEOF_TRIPLE);
			offset += Limits.SIZEOF_TRIPLE;

			Utils.intToBigEndian(myHeadOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			Utils.intToBigEndian(myTailOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			Utils.intToBigEndian(myCurrentOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			Utils.intToBigEndian(myNRecords, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;

			Utils.intToBigEndian(myNextRecordOffset, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			Utils.intToBigEndian(myRecordFreeSpace, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;

			if (tail != null)
			{
				Array.Copy(tail, 0, res, DATA_SIZE, tail.Length);
			}

			return base.encode(res);
		}

		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public virtual int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myResetFlag = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;

					myNEvents = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;

					myFirstEventId = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_TRIPLE);
					myDataOffset += Limits.SIZEOF_TRIPLE;

					myNextEventId = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_TRIPLE);
					myDataOffset += Limits.SIZEOF_TRIPLE;

					myHeadOffset = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;

					myTailOffset = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;

					myCurrentOffset = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;

					myNRecords = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;

					myNextRecordOffset = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;

					myRecordFreeSpace = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;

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

		public override string ToString()
		{
			string res = base.ToString() + ", resetFlag=" + myResetFlag + ", nEvents=" + myNEvents + ", firstEventId=" + myFirstEventId + ", nextEventId=" + myNextEventId + ", headOffset=" + myHeadOffset + ", tailOffset=" + myTailOffset + ", currentOffset=" + myCurrentOffset + ", nRecords=" + myNRecords + ", nextRecordOffset=" + myNextRecordOffset + ", recordFreeSpace=" + myRecordFreeSpace + ")";
			return res;
		}

		public virtual bool isSame(Status other)
		{
			return base.isSame(other) && myResetFlag == ((DataStoreStatus)other).ResetFlag && myNEvents == ((DataStoreStatus)other).NEvents && myFirstEventId == ((DataStoreStatus)other).FirstEventId && myNextEventId == ((DataStoreStatus)other).NextEventId && myHeadOffset == ((DataStoreStatus)other).HeadOffset && myTailOffset == ((DataStoreStatus)other).TailOffset && myCurrentOffset == ((DataStoreStatus)other).CurrentOffset && myNRecords == ((DataStoreStatus)other).NRecords && myNextRecordOffset == ((DataStoreStatus)other).NextRecordOffset && myRecordFreeSpace == ((DataStoreStatus)other).RecordFreeSpace;
		}

        

        //private MyDisplay myViewer;

        //public virtual void updateDisplay()
        //{
        //	if (myViewer != null)
        //	{
        //		myViewer.updateDisplay();
        //	}
        //}

        //public virtual JComponent getViewer(object param)
        //{
        //	if (myViewer == null)
        //	{
        //		myViewer = new MyDisplay(this, param);
        //	}
        //	return myViewer;
        //}

        //private class MyDisplay : BorderedFormPanel
        //{
        //	private readonly DataStoreStatus outerInstance;

        //	internal MyDisplay(DataStoreStatus outerInstance, object param)
        //	{
        //		this.outerInstance = outerInstance;
        //		add(new JLabel("Events"));
        //		add(new EventPanel(this));

        //		add(new JLabel("Records"));
        //		add(new RecordPanel(this));

        //		updateDisplay();
        //	}

        //	internal JCheckBox myResetFlagCB;
        //	internal IntNameMapping myNEventsM;
        //	internal IntNameMapping myFirstEventIdM;
        //	internal IntNameMapping myNextEventIdM;
        //	internal IntNameMapping myHeadOffsetM;
        //	internal IntNameMapping myTailOffsetM;
        //	internal IntNameMapping myCurrentOffsetM;
        //	internal IntNameMapping myNRecordsM;
        //	internal IntNameMapping myNextRecordOffsetM;
        //	internal IntNameMapping myRecordFreeSpaceM;

        //	internal int myResetFlagV = -1;
        //	internal int myNEventsV = -1;
        //	internal int myFirstEventIdV = -1;
        //	internal int myNextEventIdV = -1;
        //	internal int myHeadOffsetV = -1;
        //	internal int myTailOffsetV = -1;
        //	internal int myCurrentOffsetV = -1;
        //	internal int myNRecordsV = -1;
        //	internal int myNextRecordOffsetV = -1;
        //	internal int myRecordFreeSpaceV = -1;

        //	public virtual void updateDisplay()
        //	{
        //		try
        //		{
        //			if (myResetFlagV == -1 || myResetFlagV != outerInstance.myResetFlag)
        //			{
        //				myResetFlagV = outerInstance.myResetFlag;
        //				myResetFlagCB.setSelected(myResetFlagV != 0);
        //			}

        //			if (myNEventsV == -1 || myNEventsV != outerInstance.myNEvents)
        //			{
        //				myNEventsV = outerInstance.myNEvents;
        //				myNEventsM.Selected = myNEventsV;
        //			}

        //			if (myFirstEventIdV == -1 || myFirstEventIdV != outerInstance.myFirstEventId)
        //			{
        //				myFirstEventIdV = outerInstance.myFirstEventId;
        //				myFirstEventIdM.Selected = myFirstEventIdV;
        //			}

        //			if (myNextEventIdV == -1 || myNextEventIdV != outerInstance.myNextEventId)
        //			{
        //				myNextEventIdV = outerInstance.myNextEventId;
        //				myNextEventIdM.Selected = myNextEventIdV;
        //			}

        //			if (myHeadOffsetV == -1 || myHeadOffsetV != outerInstance.myHeadOffset)
        //			{
        //				myHeadOffsetV = outerInstance.myHeadOffset;
        //				myHeadOffsetM.setSelectedHex(myHeadOffsetV);
        //			}

        //			if (myTailOffsetV == -1 || myTailOffsetV != outerInstance.myTailOffset)
        //			{
        //				myTailOffsetV = outerInstance.myTailOffset;
        //				myTailOffsetM.setSelectedHex(myTailOffsetV);
        //			}

        //			if (myCurrentOffsetV == -1 || myCurrentOffsetV != outerInstance.myCurrentOffset)
        //			{
        //				myCurrentOffsetV = outerInstance.myCurrentOffset;
        //				myCurrentOffsetM.setSelectedHex(myCurrentOffsetV);
        //			}

        //			if (myNRecordsV == -1 || myNRecordsV != outerInstance.myNRecords)
        //			{
        //				myNRecordsV = outerInstance.myNRecords;
        //				myNRecordsM.Selected = myNRecordsV;
        //			}

        //			if (myNextRecordOffsetV == -1 || myNextRecordOffsetV != outerInstance.myNextRecordOffset)
        //			{
        //				myNextRecordOffsetV = outerInstance.myNextRecordOffset;
        //				myNextRecordOffsetM.setSelectedHex(myNextRecordOffsetV);
        //			}

        //			if (myRecordFreeSpaceV == -1 || myRecordFreeSpaceV != outerInstance.myRecordFreeSpace)
        //			{
        //				myRecordFreeSpaceV = outerInstance.myRecordFreeSpace;
        //				myRecordFreeSpaceM.SelectedHex = myRecordFreeSpaceV;
        //			}
        //		}
        //		catch (IntNameMappingException e)
        //		{
        //			Fatal.fatalError(e);
        //		}
        //	}

        //	private class EventPanel : BorderedFormPanel
        //	{
        //		private readonly DataStoreStatus.MyDisplay outerInstance;

        //		internal EventPanel(DataStoreStatus.MyDisplay outerInstance)
        //		{
        //			this.outerInstance = outerInstance;
        //			try
        //			{
        //				add(new JLabel("Reset flag"));
        //				add(outerInstance.myResetFlagCB = new JCheckBox(""));

        //				add(new JLabel("No. of events"));
        //				add((outerInstance.myNEventsM = new IntNameMapping(0, 65535)).Viewer);

        //				add(new JLabel("First event ID"));
        //				add((outerInstance.myFirstEventIdM = new IntNameMapping(0, MAX_EVENT_ID)).Viewer);

        //				add(new JLabel("Next event ID"));
        //				add((outerInstance.myNextEventIdM = new IntNameMapping(1, MAX_EVENT_ID)).Viewer);

        //				add(new JLabel("Head offset"));
        //				add((outerInstance.myHeadOffsetM = new IntNameMapping(0, 65535)).Viewer);

        //				add(new JLabel("Tail offset"));
        //				add((outerInstance.myTailOffsetM = new IntNameMapping(0, 65535)).Viewer);

        //				add(new JLabel("Current offset"));
        //				add((outerInstance.myCurrentOffsetM = new IntNameMapping(0, 65535)).Viewer);
        //			}
        //			catch (IntNameMappingException e)
        //			{
        //				Fatal.fatalError(e);
        //			}
        //		}
        //	} // end class Eventpanel

        //	private class RecordPanel : BorderedFormPanel
        //	{
        //		private readonly DataStoreStatus.MyDisplay outerInstance;

        //		internal RecordPanel(DataStoreStatus.MyDisplay outerInstance)
        //		{
        //			this.outerInstance = outerInstance;
        //			try
        //			{
        //				add(new JLabel("N records"));
        //				add((outerInstance.myNRecordsM = new IntNameMapping(0, 256)).Viewer);

        //				add(new JLabel("Next record offset"));
        //				add((outerInstance.myNextRecordOffsetM = new IntNameMapping(0, 65535)).Viewer);

        //				add(new JLabel("Record free space"));
        //				add((outerInstance.myRecordFreeSpaceM = new IntNameMapping(0, 65535)).Viewer);

        //			}
        //			catch (IntNameMappingException e)
        //			{
        //				Fatal.fatalError(e);
        //			}
        //		}
        //	} // end class RecordPanel
        //} // end class MyDisplay
    } // 
}
