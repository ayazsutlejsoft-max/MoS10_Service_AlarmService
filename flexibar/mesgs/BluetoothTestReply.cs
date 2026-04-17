namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 31/07/2022 -           
    /// <summary>                
    /// </summary>
    public class BluetoothTestReply : SmallReply
	{
		public BluetoothTestReply() : base(MesgTypes.BLUETOOTH_TEST)
		{
		}

		public const int LAST_RESULT_OK = 0;
		public const int LAST_RESULT_ERR = 1;

		private int myLastResult;

		public virtual int LastResult
		{
			get
			{
				return myLastResult;
			}
			set
			{
				myLastResult = value;
			}
		}


		public override sbyte[] encode()
		{
			return base.encode(new sbyte[] {(sbyte) myLastResult});
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (myDataOffset < buffer.Length)
			{
				myLastResult = Utils.littleEndianToInt(buffer, myDataOffset++, 1);
			}
			return res;
		}

		public override string ToString()
		{
			return base.ToString() + " lastResult=" + (myLastResult == LAST_RESULT_OK ? "OK" : "Error");
		}

		public override bool isSame(Mesg other)
		{
			return base.isSame(other) && myLastResult == ((BluetoothTestReply)other).LastResult;
		}
	} // end class BluetoothTestReply

}