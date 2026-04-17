using FlexiBarStub4.flexibar.mesgs;

//--------------------------------------------------

//--------------------------------------------------

namespace FlexiBarStub4.flexibar.pluginparams
{

    /// RD - 12/08/2022        
    /// <summary>
    /// SettableParams for Door plugin.
    /// </summary>
    public class DoorSettableParams : SettableParams
    {
        public DoorSettableParams() : base(PluginTypes.DOOR)
        {
            setDefaults();
        }

        public DoorSettableParams(int version) : base(PluginTypes.DOOR, version)
        {
            setDefaults();
        }

        public DoorSettableParams(int doorCloseDelay, int maxLockingTime, int maxUnlockingTime, int extraLockingTime, int extraUnlockingTime, int lockOnMainsFailTime, int lockOnCommFailTime, int unlockOnOpen, int interiorLightLevel, int exteriorLightLevel) : base(PluginTypes.DOOR)
        {
            DoorCloseDelay = doorCloseDelay;
            MaxLockingTime = maxLockingTime;
            MaxUnlockingTime = maxUnlockingTime;
            ExtraLockingTime = extraLockingTime;
            ExtraUnlockingTime = extraUnlockingTime;
            LockOnMainsFailTime = lockOnMainsFailTime;
            LockOnMainsFailTime = lockOnMainsFailTime;
            setUnlockOnOpen(unlockOnOpen);
            InteriorLightLevel = interiorLightLevel;
            ExteriorLightLevel = exteriorLightLevel;
        }

        public static bool Interesting
        {
            get
            {
                return true;
            }
        }

        private int myDoorCloseDelay;
        private int myMaxLockingTime;
        private int myMaxUnlockingTime;
        private int myExtraLockingTime;
        private int myExtraUnlockingTime;
        private int myLockOnMainsFailTime;
        private int myLockOnCommFailTime;
        private int myUnlockOnOpen;
        private int myInteriorLightLevel;
        private int myExteriorLightLevel;
        private static readonly int DATA_SIZE = 10 * Limits.SIZEOF_BYTE;

        public override void setDefaults()
        {
            DoorCloseDelay = 10; // = 1s
            MaxLockingTime = 10; // = 1s
            MaxUnlockingTime = 10; // = 1s
            ExtraLockingTime = 0;
            ExtraUnlockingTime = 0;
            LockOnMainsFailTime = 0;
            LockOnCommFailTime = 0;
            setUnlockOnOpen(0);
            InteriorLightLevel = 10;
            ExteriorLightLevel = 10;
        }

        public override void setParam(string name, string value)
        {
            base.setParam(name, value);

            int val = Utils.intFromString(value);

            if (name.Equals("doorCloseDelay"))
            {
                myDoorCloseDelay = val;
            }
            else
            {
                if (name.Equals("maxLockingTime"))
                {
                    myMaxLockingTime = val;
                }
                else
                {
                    if (name.Equals("maxUnlockingTime"))
                    {
                        myMaxUnlockingTime = val;
                    }
                    else
                    {
                        if (name.Equals("lockOnCommFailTime"))
                        {
                            myLockOnCommFailTime = val;
                        }
                        else
                        {
                            if (name.Equals("lockOnMainsFailTime"))
                            {
                                myLockOnMainsFailTime = val;
                            }
                            else
                            {
                                if (name.Equals("interiorLightLevel"))
                                {
                                    myInteriorLightLevel = val;
                                }
                                else
                                {
                                    if (name.Equals("exteriorLightLevel"))
                                    {
                                        myExteriorLightLevel = val;
                                    }
                                    else
                                    {
                                        if (name.Equals("extraLockingTime"))
                                        {
                                            myExtraLockingTime = val;
                                        }
                                        else
                                        {
                                            if (name.Equals("extraUnlockingTime"))
                                            {
                                                myExtraUnlockingTime = val;
                                            }
                                            else
                                            {
                                                if (name.Equals("unlockOnOpen"))
                                                {
                                                    myUnlockOnOpen = val;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            fireParameterChange();
        }

        public override void setParams(SettableParams @params)
        {
            base.setParams(@params);
            if (@params is DoorSettableParams)
            {
                DoorSettableParams p = (DoorSettableParams)@params;
                myDoorCloseDelay = p.DoorCloseDelay;
                myMaxLockingTime = p.MaxLockingTime;
                myMaxUnlockingTime = p.MaxUnlockingTime;
                myExtraLockingTime = p.ExtraLockingTime;
                myExtraUnlockingTime = p.ExtraUnlockingTime;
                myLockOnMainsFailTime = p.LockOnMainsFailTime;
                myLockOnCommFailTime = p.LockOnCommFailTime;
                myUnlockOnOpen = p.getUnlockOnOpen();
                myInteriorLightLevel = p.InteriorLightLevel;
                myExteriorLightLevel = p.ExteriorLightLevel;
                fireParameterChange();
                updateDisplay();
            }
        }

        public override IDictionary<string, string> getParams()
        {
            IDictionary<string, string> res = base.getParams();
            if (res == null)
            {
                res = new Dictionary<string, string>();
            }
            res["doorCloseDelay"] = "" + myDoorCloseDelay;
            res["maxLockingTime"] = "" + myMaxLockingTime;
            res["maxUnlockingTime"] = "" + myMaxUnlockingTime;
            res["lockOnCommFailTime"] = "" + myLockOnMainsFailTime;
            res["lockOnMainsFailTime"] = "" + myLockOnCommFailTime;
            res["interiorLightLevel"] = "" + myInteriorLightLevel;
            res["exteriorLightLevel"] = "" + myExteriorLightLevel;
            res["extraLockingTime"] = "" + myExtraLockingTime;
            res["extraUnlockingTime"] = "" + myExtraUnlockingTime;
            res["unlockOnOpen"] = "" + myUnlockOnOpen;
            return res;
        }

        public virtual int DoorCloseDelay
        {
            get
            {
                return myDoorCloseDelay;
            }
            set
            {
                myDoorCloseDelay = value;
                updateDisplay();
            }
        }


        public virtual int MaxLockingTime
        {
            get
            {
                return myMaxLockingTime;
            }
            set
            {
                myMaxLockingTime = value;
                updateDisplay();
            }
        }


        public virtual int MaxUnlockingTime
        {
            get
            {
                return myMaxUnlockingTime;
            }
            set
            {
                myMaxUnlockingTime = value;
                updateDisplay();
            }
        }


        public virtual int ExtraLockingTime
        {
            get
            {
                return myExtraLockingTime;
            }
            set
            {
                myExtraLockingTime = value;
                updateDisplay();
            }
        }


        public virtual int ExtraUnlockingTime
        {
            get
            {
                return myExtraUnlockingTime;
            }
            set
            {
                myExtraUnlockingTime = value;
                updateDisplay();
            }
        }


        public virtual int LockOnMainsFailTime
        {
            get
            {
                return myLockOnMainsFailTime;
            }
            set
            {
                myLockOnMainsFailTime = value;
                updateDisplay();
            }
        }


        public virtual int LockOnCommFailTime
        {
            get
            {
                return myLockOnCommFailTime;
            }
            set
            {
                myLockOnCommFailTime = value;
                updateDisplay();
            }
        }


        public virtual bool UnlockOnOpen
        {
            get
            {
                return myUnlockOnOpen != 0;
            }
        }

        public virtual void setUnlockOnOpen(bool unlockOnOpen)
        {
            myUnlockOnOpen = unlockOnOpen ? 1 : 0;
            updateDisplay();
        }

        public virtual int getUnlockOnOpen()
        {
            return myUnlockOnOpen;
        }

        public virtual void setUnlockOnOpen(int unlockOnOpen)
        {
            myUnlockOnOpen = unlockOnOpen;
            updateDisplay();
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


        public override sbyte[] encode()
        {
            sbyte[] res = new sbyte[DATA_SIZE];
            int offset = 0;

            res[offset++] = (sbyte)myDoorCloseDelay;
            res[offset++] = (sbyte)myMaxLockingTime;
            res[offset++] = (sbyte)myMaxUnlockingTime;
            res[offset++] = (sbyte)myExtraLockingTime;
            res[offset++] = (sbyte)myExtraUnlockingTime;
            res[offset++] = (sbyte)myLockOnMainsFailTime;
            res[offset++] = (sbyte)myLockOnCommFailTime;
            res[offset++] = (sbyte)myUnlockOnOpen;
            res[offset++] = (sbyte)myInteriorLightLevel;
            res[offset++] = (sbyte)myExteriorLightLevel;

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
                    DoorCloseDelay = buffer[myDataOffset++];
                    MaxLockingTime = buffer[myDataOffset++];
                    MaxUnlockingTime = buffer[myDataOffset++];
                    ExtraLockingTime = buffer[myDataOffset++];
                    ExtraUnlockingTime = buffer[myDataOffset++];
                    LockOnMainsFailTime = buffer[myDataOffset++];
                    LockOnCommFailTime = buffer[myDataOffset++];
                    setUnlockOnOpen(buffer[myDataOffset++]);
                    InteriorLightLevel = buffer[myDataOffset++];
                    ExteriorLightLevel = buffer[myDataOffset++];

                    mySize += DATA_SIZE;
                }
                else
                {
                    //	throw new MesgTooSmallException();
                }
            }

            return res;
        }

        public override bool isSame(SettableParams other)
        {
            return base.isSame(other) && DoorCloseDelay == ((DoorSettableParams)other).DoorCloseDelay && MaxLockingTime == ((DoorSettableParams)other).MaxLockingTime && MaxUnlockingTime == ((DoorSettableParams)other).MaxUnlockingTime && ExtraLockingTime == ((DoorSettableParams)other).ExtraLockingTime && ExtraUnlockingTime == ((DoorSettableParams)other).ExtraUnlockingTime && LockOnMainsFailTime == ((DoorSettableParams)other).LockOnMainsFailTime && LockOnCommFailTime == ((DoorSettableParams)other).LockOnCommFailTime && getUnlockOnOpen() == ((DoorSettableParams)other).getUnlockOnOpen() && InteriorLightLevel == ((DoorSettableParams)other).InteriorLightLevel && ExteriorLightLevel == ((DoorSettableParams)other).ExteriorLightLevel;
        }

        public override string ToString()
        {
            return base.ToString() + ", doorCloseDelay=" + myDoorCloseDelay + ", maxLockingTime=" + myMaxLockingTime + ", maxUnlockingTime=" + myMaxUnlockingTime + ", extraLockingTime=" + myExtraLockingTime + ", extraUnlockingTime=" + myExtraUnlockingTime + ", lockOnMainsFailTime=" + myLockOnMainsFailTime + ", lockOnCommFailTime=" + myLockOnCommFailTime + ", unlockOnOpen=" + (myUnlockOnOpen != 0) + ", interiorLightLevel=" + myInteriorLightLevel + ", exteriorLightLevel=" + myExteriorLightLevel;
        }
    } // end class DoorSettableParams


}