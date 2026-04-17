

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   
    /// <summary>	
    /// </summary>

    public interface Limits
	{

		// The practical limit determined by the main module hardware.
		public const int MIN_GIP_NUMBER = 1;
		public const int MAX_GIP_NUMBER = 7;
		public const int MIN_PLUGIN_ADDRESS = 1;
		public const int MAX_PLUGIN_ADDRESS = 16;
		public const int SIZEOF_BIG_MESG_HDR = 4;
		public const int SIZEOF_SMALL_MESG_HDR = 3;
		public const int SIZEOF_GIP_MESG_HDR = 3;
		public const int MAX_BASE_STATION_MESG_SIZE = 255;
		public const int MAX_GIP_MESG_SIZE = 32;
		public static readonly int MAX_GIP_MESG_DATA_SIZE = MAX_GIP_MESG_SIZE - SIZEOF_SMALL_MESG_HDR;
		public const int MAX_BAR_MESG_SIZE = 48;
		public static readonly int IP_SEQN_SIZE = Limits.SIZEOF_LONG;
		public const int MAX_BAR_ADDRESS = 0x0000ffff;
		public const int RECORD_NAME_SIZE = 16;
		public const int MAX_RECORD_SIZE = 4096;
		public const int SIZEOF_BYTE = 1;
		public const int SIZEOF_WORD = 2;
		public const int SIZEOF_TRIPLE = 3;
		public const int SIZEOF_LONG = 4;
		public const int SIZEOF_FLOAT = 4;
		public const int RAM_DATA_SIZE = 16;
		public const int BANKED_RAM_DATA_SIZE = 16;
		public const int BANKED_RAM_BANK_SIZE = 256;
		public const int FLASH_DATA_SIZE = 16;
		public const int FLASH_PAGE_SIZE = 64;
		public const int MODEL_NAME_SIZE = 16;
		public const int BAR_ID_SIZE = 16;
		public const int MAX_TRIPLE_VALUE = 33554431;
		public const int IP_ADDRESS_SIZE = 4;
		public const int MAC_ADDRESS_SIZE = 6;
		public const int NEURON_ID_SIZE = 6;

	} // end interface Limits




}