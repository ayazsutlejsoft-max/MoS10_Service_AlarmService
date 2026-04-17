using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public abstract class HostCommStatus : Status
	{
		public HostCommStatus(int type) : base(type)
		{
		}

		protected int myMessageCount;
		protected int myCrcErrorCount;
		protected int myGipTimeoutCount;
		protected const int DATA_SIZE = 9;

		public virtual Status Status
		{
			set
			{
				if (value is HostCommStatus)
				{
					HostCommStatus hcs = (HostCommStatus)value;
					MessageCount = hcs.MessageCount;
					CrcErrorCount = hcs.CrcErrorCount;
					GipTimeoutCount = hcs.GipTimeoutCount;
				}
			}
		}

		public virtual void reset()
		{
			base.reset();
			clearStats();
		}

		public virtual void clearStats()
		{
			myMessageCount = myCrcErrorCount = myGipTimeoutCount = 0;
			updateDisplay();
		}

        //internal string encodeHTTP()
        //{
        //    throw new NotImplementedException();
        //}

        public virtual void setDefaults()
		{
			myMessageCount = 0;
			myCrcErrorCount = 0;
			myGipTimeoutCount = 0;
		}

		public virtual int MessageCount
		{
			get
			{
				return myMessageCount;
			}
			set
			{
				myMessageCount = value;
				updateDisplay();
			}
		}


		public virtual int CrcErrorCount
		{
			get
			{
				return myCrcErrorCount;
			}
			set
			{
				myCrcErrorCount = value;
				updateDisplay();
			}
		}


		public virtual int GipTimeoutCount
		{
			get
			{
				return myGipTimeoutCount;
			}
			set
			{
				myGipTimeoutCount = value;
				//updateDisplay();
			}
		}


		public virtual void incrementMessageCount()
		{
			myMessageCount++;
			//updateDisplay();
		}

		public virtual void incrementCrcErrorCount()
		{
			myCrcErrorCount++;
			//updateDisplay();
		}

		public virtual void incrementGipTimeoutCount()
		{
			myGipTimeoutCount++;
			//updateDisplay();
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;

			Utils.intToLittleEndian(myMessageCount, res, offset, Limits.SIZEOF_TRIPLE);
			offset += Limits.SIZEOF_TRIPLE;
			Utils.intToLittleEndian(myCrcErrorCount, res, offset, Limits.SIZEOF_TRIPLE);
			offset += Limits.SIZEOF_TRIPLE;
			Utils.intToLittleEndian(myGipTimeoutCount, res, offset, Limits.SIZEOF_TRIPLE);
			offset += Limits.SIZEOF_TRIPLE;

			return base.encode(res);
		}

		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;

			Utils.intToLittleEndian(myMessageCount, res, offset, Limits.SIZEOF_TRIPLE);
			offset += Limits.SIZEOF_TRIPLE;
			Utils.intToLittleEndian(myCrcErrorCount, res, offset, Limits.SIZEOF_TRIPLE);
			offset += Limits.SIZEOF_TRIPLE;
			Utils.intToLittleEndian(myGipTimeoutCount, res, offset, Limits.SIZEOF_TRIPLE);
			offset += Limits.SIZEOF_TRIPLE;

			if (tail != null)
			{
				Array.Copy(tail, 0, res, offset, tail.Length);
			}

			return base.encode(res);
		}

		
		//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myMessageCount = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_TRIPLE);
					myDataOffset += Limits.SIZEOF_TRIPLE;
					myCrcErrorCount = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_TRIPLE);
					myDataOffset += Limits.SIZEOF_TRIPLE;
					myGipTimeoutCount = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_TRIPLE);
					myDataOffset += Limits.SIZEOF_TRIPLE;
					mySize += DATA_SIZE;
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
			return base.ToString() + ", messageCount=" + myMessageCount + ", crcErrorCount=" + myCrcErrorCount + ", gipTimeoutCount=" + myGipTimeoutCount;

		}

		public override bool isSame(Status other)
		{
			return base.isSame(other) && myMessageCount == ((HostCommStatus)other).MessageCount && myCrcErrorCount == ((HostCommStatus)other).CrcErrorCount && myGipTimeoutCount == ((HostCommStatus)other).GipTimeoutCount;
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
		//	private readonly HostCommStatus outerInstance;

		//	internal MyDisplay(HostCommStatus outerInstance, object param)
		//	{
		//		this.outerInstance = outerInstance;
		//		try
		//		{
		//			add(new JLabel("Message count"));
		//			add((myMessageCountM = new IntNameMapping(0, Limits.MAX_TRIPLE_VALUE)).Viewer);

		//			add(new JLabel("Crc error count"));
		//			add((myCrcErrorCountM = new IntNameMapping(0, Limits.MAX_TRIPLE_VALUE)).Viewer);

		//			add(new JLabel("Gip timeout count"));
		//			add((myGipTimeoutCountM = new IntNameMapping(0, Limits.MAX_TRIPLE_VALUE)).Viewer);
		//		}
		//		catch (IntNameMappingException e)
		//		{
		//			Fatal.fatalError(e);
		//		}

		//		updateDisplay();
		//	}

		//	internal IntNameMapping myMessageCountM;
		//	internal IntNameMapping myCrcErrorCountM;
		//	internal IntNameMapping myGipTimeoutCountM;
		//	internal int myMessageCountV = -1;
		//	internal int myCrcErrorCountV = -1;
		//	internal int myGipTimeoutCountV = -1;

		//	public virtual void updateDisplay()
		//	{
		//		try
		//		{
		//			if (myMessageCountV == -1 || myMessageCountV != outerInstance.myMessageCount)
		//			{
		//				myMessageCountV = outerInstance.myMessageCount;
		//				myMessageCountM.Selected = myMessageCountV;
		//			}

		//			if (myCrcErrorCountV == -1 || myCrcErrorCountV != outerInstance.myCrcErrorCount)
		//			{
		//				myCrcErrorCountV = outerInstance.myCrcErrorCount;
		//				myCrcErrorCountM.Selected = myCrcErrorCountV;
		//			}

		//			if (myGipTimeoutCountV == -1 || myGipTimeoutCountV != outerInstance.myGipTimeoutCount)
		//			{
		//				myGipTimeoutCountV = outerInstance.myGipTimeoutCount;
		//				myGipTimeoutCountM.Selected = myGipTimeoutCountV;
		//			}
		//		}
		//		catch (IntNameMappingException e)
		//		{
		//			Fatal.fatalError(e);
		//		}
		//	}
		//} // end class MyDisplay
	} // end class HostCommStatus

}
