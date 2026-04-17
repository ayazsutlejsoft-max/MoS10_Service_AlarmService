using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.pluginparams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
    public class PlapStatus : Status
    {
        public PlapStatus() : base(PluginTypes.PLAP)
        {
        }

        public const int MAC_ADDRESS_SIZE = 6;

        private int myMode; // BYTE
        private int myFaultReason; // BYTE
        private int[] myMacAddress = new int[] { 0, 0, 0, 0, 0, 0 }; // MAC_ADDRESS_SIZE x BYTE
        private int myNPacketsFromBS; // TRIPLE
        private int myNPacketsToBS; // TRIPLE
        private int myNMesgsToPLC; // TRIPLE
        private int myNMesgsFromPLC; // TRIPLE
        private int myNBadPackets; // TRIPLE
        private int myNOverfullPackets; // TRIPLE
        private int myNIncompletePackets; // TRIPLE
        private int myNDiscardedPackets; // TRIPLE
        private int myNFlashErases; // WORD
        private int[] myPlcMacAddress = new int[] { 0, 0, 0, 0, 0, 0 }; // MAC_ADDRESS_SIZE x BYTE
        private int myPlcVersion; // BYTE

        private static readonly int DATA_SIZE = 8 * Limits.SIZEOF_TRIPLE + (2 * MAC_ADDRESS_SIZE + 3) * Limits.SIZEOF_BYTE + Limits.SIZEOF_WORD;

        public const int INITIALIZING_MODE = 0;
        public const int AWAITING_DHCP_ADDRESS_MODE = 1;
        public const int DHCP_ADDRESS_MODE = 2;
        public const int DEFAULT_ADDRESS_MODE = 3;
        public const int CONFIGURED_ADDRESS_MODE = 4;
        public const int FAULTY_MODE = 5;

        // Fault reasons
        public const int FR_NO_FAULT = 0;
        public const int FR_NO_MAC = 1;
        public const int FR_PLC_INIT = 2;
        public const int FR_N_REASONS = 3;

        private static readonly string[] modeNames = new string[] { "INITIALIZING", "AWAITING_DHCP_ADDRESS", "DHCP_ADDRESS", "DEFAULT_ADDRESS", "CONFIGURED_ADDRESS", "FAULTY" };

        public virtual string modeName(int mode)
        {
            string res = "???";
            if (0 <= mode && mode < modeNames.Length)
            {
                res = modeNames[mode];
            }
            return res;
        }

        private static readonly string[] faultReasons = new string[] { "No fault", "No MAC address", "Failed to init PLC" };

        public static string faultReason(int fault)
        {
            string res = "???";
            if (0 <= fault && fault < faultReasons.Length)
            {
                res = faultReasons[fault];
            }
            return res;
        }

        public virtual void reset()
        {
            base.reset();
            setDefaults();
        }

        public virtual int Mode
        {
            get
            {
                return myMode;
            }
            set
            {
                myMode = value;
                updateDisplay();
                fireStatusChange();
            }
        }


        public virtual int PlcVersion
        {
            get
            {
                return myPlcVersion;
            }
            set
            {
                myPlcVersion = value;
                updateDisplay();
                fireStatusChange();
            }
        }


    }
}
