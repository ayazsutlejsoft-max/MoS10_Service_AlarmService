using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FlexiBarStub4.flexibar.bartools.util;

namespace FlexiBarStub4.flexibar.mesgs
{
	
		using IntToStringMap = IntToStringMap;
    /// RD - 07/08/2022
    /// <summary>
    /// Message result codes
    /// </summary>
    public class MesgResults
		{
			private MesgResults()
			{
			}

			public static readonly int RESULT_MASK = (sbyte)0x3f;
			public static readonly int DIRECT_CONNECTED_MASK = unchecked((sbyte)0x80);
			public static readonly int MISCONFIGURED_MASK = (sbyte)0x40;

			// *********************** NB *************************
			// These values MUST be in the range 0..63 (see RESULT_MASK above).
			public const int OK = 0;
			public const int SYSTEM_ERROR = 1;
			public const int BAD_MESG_TYPE = 2;
			public const int NOT_IMPLEMENTED_YET = 3;
			public const int INVALID_MESG_PARAMETER = 4;
			public const int INVALID_SETTABLE_PARAMS = 7;
			public const int INVALID_MESG_SIZE = 10;
			public const int MESG_TOO_SMALL = 13;
			public const int BAR_COMM_MODULE_TIMEOUT = 14;
			public const int BAR_COMM_REPLY_TIMEOUT = 20;
			public const int BAR_COMM_REPLY_CRC = 23;
			public const int BAR_COMM_CMD_CRC = 25;
			public const int BAR_COMM_CMD_TIMEOUT = 26;
			public const int INVALID_GIP_ADDRESS = 30;
			public const int INVALID_PLUGIN_NUMBER = 32;
			public const int EVENT_LOG_EOF = 40;
			public const int EVENT_LOG_EOF_RESET = 41;
			public const int OK_RESET = 42;
			public const int INVALID_CURRENT_POINTER = 43;
			public const int EVENT_LOG_EMPTY = 44;
			public const int BAR_COMM_TRACING_IS_ACTIVE = 45;
			public const int GIP_COMM_ERROR = 46;
			public const int RECORD_EXISTS = 47;
			public const int RECORD_NO_SPACE = 48;
			public const int RECORD_NOT_FOUND = 49;
			public const int RECORD_BAD_PARAMETER = 50;
			public const int RECORD_DIFFERENT_SIZE = 51;
			public const int RESET_FLAG_SET = 52;
			public const int DIRECT_IS_CONNECTED = 53;
			public const int BAR_IS_MISCONFIGURED = 54;
			public const int CMD_NOT_ALLOWED = 55;
			public static readonly int N_RESULT_CODES = CMD_NOT_ALLOWED + 1;

			private static IntToStringMap toStringMap = new IntToStringMap();

			static MesgResults()
			{
				// Find string: <public static final int ([A-Z_]+)[^\n]+>
				// Replace string: <toStringMap.add\($1,"$1"\);>
				toStringMap.add(OK, "OK");
				toStringMap.add(BAD_MESG_TYPE, "BAD_MESG_TYPE");
				toStringMap.add(BAR_COMM_CMD_CRC, "BAR_COMM_CMD_CRC");
				toStringMap.add(BAR_COMM_CMD_TIMEOUT, "BAR_COMM_CMD_TIMEOUT");
				toStringMap.add(BAR_COMM_MODULE_TIMEOUT, "BAR_COMM_MODULE_TIMEOUT");
				toStringMap.add(BAR_COMM_REPLY_CRC, "BAR_COMM_REPLY_CRC");
				toStringMap.add(BAR_COMM_REPLY_TIMEOUT, "BAR_COMM_REPLY_TIMEOUT");
				toStringMap.add(BAR_COMM_TRACING_IS_ACTIVE, "BAR_COMM_TRACING_IS_ACTIVE");
				toStringMap.add(EVENT_LOG_EMPTY, "EVENT_LOG_EMPTY");
				toStringMap.add(EVENT_LOG_EOF, "EVENT_LOG_EOF");
				toStringMap.add(EVENT_LOG_EOF_RESET, "EVENT_LOG_EOF_RESET");
				toStringMap.add(GIP_COMM_ERROR, "GIP_COMM_ERROR");
				toStringMap.add(INVALID_CURRENT_POINTER, "INVALID_CURRENT_POINTER");
				toStringMap.add(INVALID_GIP_ADDRESS, "INVALID_GIP_ADDRESS");
				toStringMap.add(INVALID_MESG_PARAMETER, "INVALID_MESG_PARAMETER");
				toStringMap.add(INVALID_MESG_SIZE, "INVALID_MESG_SIZE");
				toStringMap.add(INVALID_PLUGIN_NUMBER, "INVALID_PLUGIN_NUMBER");
				toStringMap.add(INVALID_SETTABLE_PARAMS, "INVALID_SETTABLE_PARAMS");
				toStringMap.add(MESG_TOO_SMALL, "MESG_TOO_SMALL");
				toStringMap.add(NOT_IMPLEMENTED_YET, "NOT_IMPLEMENTED_YET");
				toStringMap.add(OK_RESET, "OK_RESET");
				toStringMap.add(RECORD_BAD_PARAMETER, "RECORD_BAD_PARAMETER");
				toStringMap.add(RECORD_DIFFERENT_SIZE, "RECORD_DIFFERENT_SIZE");
				toStringMap.add(RECORD_EXISTS, "RECORD_EXISTS");
				toStringMap.add(RECORD_NOT_FOUND, "RECORD_NOT_FOUND");
				toStringMap.add(RECORD_NO_SPACE, "RECORD_NO_SPACE");
				toStringMap.add(SYSTEM_ERROR, "SYSTEM_ERROR");
				toStringMap.add(RESET_FLAG_SET, "RESET_FLAG_SET");
				toStringMap.add(DIRECT_IS_CONNECTED, "DIRECT_IS_CONNECTED");
				toStringMap.add(BAR_IS_MISCONFIGURED, "BAR_IS_MISCONFIGURED");
				toStringMap.add(CMD_NOT_ALLOWED, "CMD_NOT_ALLOWED");
			}

			public static string mesgResultName(int value)
			{
				return toStringMap.getString(value & RESULT_MASK);
			}

			public static bool isEqual(int result, int value)
			{
				return (result & RESULT_MASK) == value;
			}

			public static bool isOK(int code)
			{
				int result = code & MesgResults.RESULT_MASK;
				return isEqual(result, OK) || isEqual(result, OK_RESET);
			}

			/// <returns> true if the given result field is an error. </returns>
			public static bool isError(int code)
			{
				int result = code & MesgResults.RESULT_MASK;
				return !(result == MesgResults.OK || result == MesgResults.EVENT_LOG_EOF || result == MesgResults.EVENT_LOG_EOF_RESET || result == MesgResults.OK_RESET || result == MesgResults.EVENT_LOG_EMPTY || result == MesgResults.RESET_FLAG_SET);
			}

			/// <returns> true if the given result field indicates the bar's reset flag is set </returns>
			public static bool isResetFlagSet(int code)
			{
				int result = code & MesgResults.RESULT_MASK;
				return isEqual(result, OK_RESET) || isEqual(result, EVENT_LOG_EOF_RESET) || isEqual(result, RESET_FLAG_SET);
			}
		}

}

