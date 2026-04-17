// ============================================

// ============================================

namespace FlexiBarStub4.flexibar.pluginstatus
{
    using FlexiBarStub4.flexibar.mesgs;


    //using BorderedFormPanel = FlexiBarStub4.flexibar.bartools.gui.BorderedFormPanel;
    using IntToStringMap = FlexiBarStub4.flexibar.bartools.util.IntToStringMap;

    // import com.minibar.flexibar.business.config.HotelConfig;
    // import com.minibar.flexibar.business.config.HotelConfigSystemParams;

   // using Limits = FlexiBarStub4.flexibar.mesgs;
    using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
    //using MesgTooSmallException = FlexiBarStub4.flexibar.mesgs.MesgTooSmallException;
    using PluginTypes = FlexiBarStub4.flexibar.mesgs.PluginTypes;
    using SetLockIntentionCmd = FlexiBarStub4.flexibar.mesgs.SetLockIntentionCmd;
    //using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
    using Utils = FlexiBarStub4.flexibar.mesgs.Utils;

    /// <summary>
    /// This is the status of a generic door.
    /// </summary>
    public class DoorStatus : Status
    {
        public DoorStatus() : base(PluginTypes.DOOR)
        {
            reset();
        }

        public const int UNKNOWN_LOCK_STATE = 0;
        public const int UNLOCKED_LOCK_STATE = 1;
        public const int LOCKED_LOCK_STATE = 2;
        public const int CHANGING_LOCK_STATE = 3;
        public const int FAULTY_LOCK_STATE = 4;

        public static readonly string[] LOCK_STATE_NAMES = new string[] { "UNKNOWN", "UNLOCKED", "LOCKED", "CHANGING", "FAULTY" };

        public const int UNKNOWN_DOOR_STATE = 0;
        public const int OPEN_DOOR_STATE = 1;
        public const int CLOSED_DOOR_STATE = 2;

        public static readonly string[] DOOR_STATE_NAMES = new string[] { "UNKNOWN", "OPEN", "CLOSED" };

        private int myDoorState;
        private int myActualLockState;
        private int[] myIntendedLockState = new int[SetLockIntentionCmd.N_REQUESTORS];
        private int[] myLapseTimeLeft = new int[SetLockIntentionCmd.N_REQUESTORS];
        private int myInteriorLightLevel;
        private int myExteriorLightLevel;
        private int myTemperature = 0; // -127 to 127 Centigrade.
        private static readonly int DATA_SIZE = (4 + SetLockIntentionCmd.N_REQUESTORS) * Limits.SIZEOF_BYTE + SetLockIntentionCmd.N_REQUESTORS * Limits.SIZEOF_WORD;


        public DoorStatus(int pDoorState, int pActualLockState,
                        int pInteriorLightLevel, int pExteriorLightLevel,
                        int[] pIntendedLockState, int[] pLapseTimeLeft, int pVersion,
                        int pTemperature) : base(PluginTypes.DOOR)
        {
            myDoorState = pDoorState;
            myActualLockState = pActualLockState;
            myInteriorLightLevel = pInteriorLightLevel;
            myExteriorLightLevel = pExteriorLightLevel;
            myIntendedLockState = pIntendedLockState;
            myLapseTimeLeft = pLapseTimeLeft;
            myTemperature = pTemperature;
        }

        public override void reset()
        {
            myDoorState = UNKNOWN_DOOR_STATE;
            myActualLockState = UNKNOWN_LOCK_STATE;

            myIntendedLockState[SetLockIntentionCmd.REQ_FROM_BS] = SetLockIntentionCmd.INTENDED_UNLOCKED;
            myIntendedLockState[SetLockIntentionCmd.REQ_FROM_TEST_SET] = myIntendedLockState[SetLockIntentionCmd.REQ_FROM_REFILLER] = myIntendedLockState[SetLockIntentionCmd.REQ_FROM_COMM_FAIL] = myIntendedLockState[SetLockIntentionCmd.REQ_FROM_MAINS_FAIL] = myIntendedLockState[SetLockIntentionCmd.REQ_FROM_POWER_FAIL] = SetLockIntentionCmd.INTENDED_NONE;

            for (int i = 0; i < myLapseTimeLeft.Length; i++)
            {
                myLapseTimeLeft[i] = 0;
            }

            myInteriorLightLevel = 0;
            myExteriorLightLevel = 0;
            myTemperature = 0;
        }

        public override void setStatus(Status status)
        {
            if (status is DoorStatus)
            {
                DoorStatus s = (DoorStatus)status;
                DoorState = s.DoorState;
                ActualLockState = s.ActualLockState;
                IntendedLockState = s.IntendedLockState;
                LapseTimeLeft = s.LapseTimeLeft;
                InteriorLightLevel = s.InteriorLightLevel;
                ExteriorLightLevel = s.ExteriorLightLevel;
                Temperature = s.Temperature;
            }
        }

        public virtual int DoorState
        {
            get
            {
                return myDoorState;
            }
            set
            {
                myDoorState = value;
                updateDisplay();
            }
        }


        public virtual int ActualLockState
        {
            get
            {
                return myActualLockState;
            }
            set
            {
                myActualLockState = value;
                updateDisplay();
            }
        }


        public virtual int[] IntendedLockState
        {
            get
            {
                return myIntendedLockState;
            }
            set
            {
                myIntendedLockState = value;
                updateDisplay();
            }
        }


        public virtual int[] LapseTimeLeft
        {
            get
            {
                return myLapseTimeLeft;
            }
            set
            {
                myLapseTimeLeft = value;
                updateDisplay();
            }
        }


        public virtual int InteriorLightLevel
        {
            get
            {
                return myInteriorLightLevel;
            }
            set
            {
                myInteriorLightLevel = value;
                updateDisplay();
            }
        }


        public virtual int ExteriorLightLevel
        {
            get
            {
                return myExteriorLightLevel;
            }
            set
            {
                myExteriorLightLevel = value;
                updateDisplay();
            }
        }


        public virtual int Temperature
        {
            get
            {
                return myTemperature;
            }
            set
            {
                myTemperature = value;
                updateDisplay();
            }
        }

        public virtual void setIntendedLockState(int requestor, int intendedLockState, int timeout)
        {
            if (SetLockIntentionCmd.isValidIntention(intendedLockState) && SetLockIntentionCmd.isValidRequestor(requestor))
            {
                myIntendedLockState[requestor] = intendedLockState;
                myLapseTimeLeft[requestor] = timeout;
            }
            updateDisplay();
        }

        public virtual bool decrementLapseTime(int requestor)
        {
            bool res = false;
            if (0 <= requestor && requestor < myIntendedLockState.Length)
            {
                if (myIntendedLockState[requestor] != SetLockIntentionCmd.INTENDED_NONE && myLapseTimeLeft[requestor] > 0)
                {
                    res = --myLapseTimeLeft[requestor] == 0;
                    if (res)
                    {
                        myIntendedLockState[requestor] = SetLockIntentionCmd.INTENDED_NONE;
                    }
                    updateDisplay();
                }
            }
            return res;
        }


        public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[DATA_SIZE];
            int offset = 0;
            res[offset++] = (sbyte)myDoorState;
            res[offset++] = (sbyte)myActualLockState;
            for (int i = 0; i < myIntendedLockState.Length; i++)
            {
                res[offset++] = (sbyte)myIntendedLockState[i];
            }
            for (int i = 0; i < myIntendedLockState.Length; i++)
            {
                Utils.intToBigEndian(myLapseTimeLeft[i], res, offset, Limits.SIZEOF_WORD);
                offset += Limits.SIZEOF_WORD;
            }
            res[offset++] = (sbyte)myInteriorLightLevel;
            res[offset++] = (sbyte)myExteriorLightLevel;
            //res[offset++] = (sbyte)myTemperature;

            return base.encode(res);
        }

        public override sbyte[] encode(sbyte[] tail)
        {
            sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
            int offset = 0;
            res[offset++] = (sbyte)myDoorState;
            res[offset++] = (sbyte)myActualLockState;
            for (int i = 0; i < myIntendedLockState.Length; i++)
            {
                res[offset++] = (sbyte)myIntendedLockState[i];
            }
            for (int i = 0; i < myIntendedLockState.Length; i++)
            {
                Utils.intToBigEndian(myLapseTimeLeft[i], res, offset, Limits.SIZEOF_WORD);
                offset += Limits.SIZEOF_WORD;
            }
            res[offset++] = (sbyte)myInteriorLightLevel;
            res[offset++] = (sbyte)myExteriorLightLevel;
            try
            {
                res[offset++] = (sbyte)myTemperature;
            }
            catch (System.IndexOutOfRangeException)
            {
            }
            if (tail != null)
            {
                Array.Copy(tail, 0, res, DATA_SIZE, tail.Length);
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
                    myDoorState = Utils.byteToInt(buffer[myDataOffset++]);
                    myActualLockState = Utils.byteToInt(buffer[myDataOffset++]);
                    for (int i = 0; i < myIntendedLockState.Length; i++)
                    {
                        myIntendedLockState[i] = Utils.byteToInt(buffer[myDataOffset++]);
                    }
                    for (int i = 0; i < myLapseTimeLeft.Length; i++)
                    {
                        myLapseTimeLeft[i] = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
                        myDataOffset += Limits.SIZEOF_WORD;
                    }
                    myInteriorLightLevel = Utils.byteToInt(buffer[myDataOffset++]);
                    myExteriorLightLevel = Utils.byteToInt(buffer[myDataOffset++]);
                    //				myTemperature = Utils.byteToInt(buffer[myDataOffset++]);
                    // byte to int translates the byte as an unsigned int, but the temperature
                    // is a signed twos complement byte, so we don't need to do the conversion. 
                    try
                    {
                        myTemperature = (int)buffer[myDataOffset++];
                    }
                    catch (System.IndexOutOfRangeException)
                    {
                        myTemperature = 15; // a default number which should be in range for most hotels.
                    }
                    mySize += DATA_SIZE;
                }
                else
                {
                    //throw new MesgTooSmallException();
                }
            }

            return res;
        }

        private static IntToStringMap doorStateMap = new IntToStringMap();
        private static IntToStringMap lockStateMap = new IntToStringMap();

        static DoorStatus()
        {
            // Find string: <public static final int ([A-Z_]+)[^\n]+>
            // Replace string: <toStringMap.add\($1,"$1"\);>
            doorStateMap.add(UNKNOWN_DOOR_STATE, "UNKNOWN");
            doorStateMap.add(OPEN_DOOR_STATE, "OPEN");
            doorStateMap.add(CLOSED_DOOR_STATE, "CLOSED");

            lockStateMap.add(UNKNOWN_LOCK_STATE, "UNKNOWN");
            lockStateMap.add(LOCKED_LOCK_STATE, "LOCKED");
            lockStateMap.add(UNLOCKED_LOCK_STATE, "UNLOCKED");
            lockStateMap.add(CHANGING_LOCK_STATE, "CHANGING");
            lockStateMap.add(FAULTY_LOCK_STATE, "FAULTY");
        }

        public static string doorStateName(int value)
        {
            return doorStateMap.getString(value);
        }

        public static string lockStateName(int value)
        {
            return lockStateMap.getString(value);
        }

        public override string ToString()
        {
            string res = base.ToString() + ", doorState=" + doorStateName(myDoorState) + ", actualLockState=" + lockStateName(myActualLockState);

            res += ", intendedLockStates[";
            for (int i = 0; i <= SetLockIntentionCmd.REQ_FROM_POWER_FAIL; i++)
            {
                res += toStringHelper1(i);
            }
            res += "]";

            res += ", myLapseTimeLeft[";
            for (int i = 0; i <= SetLockIntentionCmd.REQ_FROM_POWER_FAIL; i++)
            {
                res += toStringHelper2(i);
            }
            res += "]";

            res += ", interiorLightLevel=" + myInteriorLightLevel;
            res += ", exteriorLightLevel=" + myExteriorLightLevel;
            res += ", temperature=" + myTemperature;
            return res;
        }

        private string toStringHelper1(int requestorN)
        {
            if (myIntendedLockState[requestorN] != SetLockIntentionCmd.INTENDED_NONE)
            {
                return SetLockIntentionCmd.requestorName(requestorN) + "=" + SetLockIntentionCmd.intentionName(myIntendedLockState[requestorN]) + " ";
            }
            return "";
        }

        private string toStringHelper2(int requestorN)
        {
            if (myLapseTimeLeft[requestorN] > 0)
            {
                return SetLockIntentionCmd.requestorName(requestorN) + "=" + myLapseTimeLeft[requestorN];
            }
            return "";
        }

        public override bool isSame(Status other)
        {
            return base.isSame(other) && myDoorState == ((DoorStatus)other).DoorState && myActualLockState == ((DoorStatus)other).ActualLockState && myInteriorLightLevel == ((DoorStatus)other).InteriorLightLevel && myExteriorLightLevel == ((DoorStatus)other).ExteriorLightLevel && myTemperature == ((DoorStatus)other).Temperature &&
                myIntendedLockState.SequenceEqual(((DoorStatus)other).IntendedLockState)
                && myLapseTimeLeft.SequenceEqual(((DoorStatus)other).LapseTimeLeft);
        }

        //private MyDisplay myViewer;

        //public override void updateDisplay()
        //{
        //	if (myViewer != null)
        //	{
        //		myViewer.updateDisplay();
        //	}
        //}

        //public override JComponent getViewer(object param)
        //{
        //	if (myViewer == null)
        //	{
        //		myViewer = new MyDisplay(this, param);
        //	}
        //	return myViewer;
        //}

        //private class MyDisplay : BorderedFormPanel
        //{
        //	internal bool InstanceFieldsInitialized = false;

        //	internal virtual void InitializeInstanceFields()
        //	{
        //		myIntendedLockStateTF = new JTextField[outerInstance.myIntendedLockState.Length];
        //		myLapseTimeLeftTF = new JTextField[outerInstance.myLapseTimeLeft.Length];
        //		myIntendedLockStateV = new int[outerInstance.myIntendedLockState.Length];
        //		myLapseTimeLeftV = new int[outerInstance.myLapseTimeLeft.Length];
        //	}

        //	private readonly DoorStatus outerInstance;

        //	internal MyDisplay(DoorStatus outerInstance, object param)
        //	{
        //		this.outerInstance = outerInstance;

        //		if (!InstanceFieldsInitialized)
        //		{
        //			InitializeInstanceFields();
        //			InstanceFieldsInitialized = true;
        //		}
        //		add(new JLabel("Door state"));
        //		add(myDoorStateTF = new JTextField(16));
        //		myDoorStateTF.Editable = false;

        //		add(new JLabel("Actual lock state"));
        //		add(myActualLockStateTF = new JTextField(16));
        //		myActualLockStateTF.Editable = false;

        //		add(new JLabel("Intended lock state"));
        //		BorderedFormPanel p = new BorderedFormPanel();
        //		for (int i = 0; i < outerInstance.myIntendedLockState.Length; i++)
        //		{
        //			myIntendedLockStateV[i] = -1;
        //			p.add(new JLabel(SetLockIntentionCmd.requestorName(i)));
        //			p.add(myIntendedLockStateTF[i] = new JTextField(16));
        //			myIntendedLockStateTF[i].Editable = false;
        //		}
        //		add(p);

        //		add(new JLabel("Lapse time left"));
        //		p = new BorderedFormPanel();
        //		for (int i = 0; i < outerInstance.myLapseTimeLeft.Length; i++)
        //		{
        //			myLapseTimeLeftV[i] = -1;
        //			p.add(new JLabel(SetLockIntentionCmd.requestorName(i)));
        //			p.add(myLapseTimeLeftTF[i] = new JTextField(16));
        //			myLapseTimeLeftTF[i].Editable = false;
        //		}
        //		add(p);

        //		add(new JLabel("Interior light level"));
        //		add(myInteriorLightLevelTF = new JTextField(16));
        //		myInteriorLightLevelTF.Editable = false;

        //		add(new JLabel("Exterior light level"));
        //		add(myExteriorLightLevelTF = new JTextField(16));
        //		myExteriorLightLevelTF.Editable = false;

        //		add(new JLabel("Temperature"));
        //		add(myTemperatureTF = new JTextField(16));
        //		myTemperatureTF.Editable = false;


        //		updateDisplay();
        //	}

        //	internal JTextField myDoorStateTF;
        //	internal JTextField myActualLockStateTF;
        //	internal JTextField[] myIntendedLockStateTF;
        //	internal JTextField[] myLapseTimeLeftTF;
        //	internal JTextField myInteriorLightLevelTF;
        //	internal JTextField myExteriorLightLevelTF;
        //	internal JTextField myTemperatureTF;

        //	internal int myDoorStateV = -1;
        //	internal int myActualLockStateV = -1;
        //	internal int[] myIntendedLockStateV;
        //	internal int[] myLapseTimeLeftV;
        //	internal int myInteriorLightLevelV = -1;
        //	internal int myExteriorLightLevelV = -1;
        //	internal int myTemperatureV = -1;

        //	public virtual void updateDisplay()
        //	{
        //		if (myDoorStateV == -1 || myDoorStateV != outerInstance.myDoorState)
        //		{
        //			myDoorStateV = outerInstance.myDoorState;
        //			myDoorStateTF.Text = doorStateName(outerInstance.myDoorState);
        //		}

        //		if (myActualLockStateV == -1 || myActualLockStateV != outerInstance.myActualLockState)
        //		{
        //			myActualLockStateV = outerInstance.myActualLockState;
        //			myActualLockStateTF.Text = lockStateName(outerInstance.myActualLockState);
        //		}

        //		for (int i = 0; i < outerInstance.myIntendedLockState.Length; i++)
        //		{
        //			if (myIntendedLockStateV[i] == -1 || myIntendedLockStateV[i] != outerInstance.myIntendedLockState[i])
        //			{
        //				myIntendedLockStateV[i] = outerInstance.myIntendedLockState[i];
        //				myIntendedLockStateTF[i].Text = SetLockIntentionCmd.intentionName(outerInstance.myIntendedLockState[i]);
        //			}
        //		}

        //		for (int i = 0; i < outerInstance.myLapseTimeLeft.Length; i++)
        //		{
        //			if (myLapseTimeLeftV[i] == -1 || myLapseTimeLeftV[i] != outerInstance.myLapseTimeLeft[i])
        //			{
        //				myLapseTimeLeftV[i] = outerInstance.myLapseTimeLeft[i];
        //				myLapseTimeLeftTF[i].Text = "" + outerInstance.myLapseTimeLeft[i];
        //			}
        //		}

        //		if (myInteriorLightLevelV == -1 || myInteriorLightLevelV != outerInstance.myInteriorLightLevel)
        //		{
        //			myInteriorLightLevelV = outerInstance.myInteriorLightLevel;
        //			myInteriorLightLevelTF.Text = "" + outerInstance.myInteriorLightLevel;
        //		}

        //		if (myExteriorLightLevelV == -1 || myExteriorLightLevelV != outerInstance.myExteriorLightLevel)
        //		{
        //			myExteriorLightLevelV = outerInstance.myExteriorLightLevel;
        //			myExteriorLightLevelTF.Text = "" + outerInstance.myExteriorLightLevel;
        //		}

        //		if (myTemperatureV == -1 || myTemperatureV != outerInstance.myTemperature)
        //		{
        //			myTemperatureV = outerInstance.myTemperature;
        //			myTemperatureTF.Text = "" + outerInstance.myTemperature;
        //		}
        //	}
        //} // end class MyDisplay
    } // end class DoorStatus

}