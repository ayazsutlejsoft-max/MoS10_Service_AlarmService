using FlexiBarStub4.flexibar.bartools.util;
using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;

//--------------------------------------------------

//--------------------------------------------------

namespace FlexiBarStub4.flexibar.pluginparams
{

    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class DoorFixedParams : FixedParams
	{
		public DoorFixedParams() : base(PluginTypes.DOOR)
		{
			setDefaults();
		}

		public DoorFixedParams(int version) : base(PluginTypes.DOOR, version)
		{
			setDefaults();
		}

		public DoorFixedParams(bool hasLock, bool hasLights, int lockType) : base(PluginTypes.DOOR)
		{
			myHasLock = hasLock;
			myHasLights = hasLights;
			myLockType = lockType;
		}

		public DoorFixedParams(int version, bool hasLock, bool hasLights, int lockType) : this(version)
		{
			myHasLock = hasLock;
			myHasLights = hasLights;
			myLockType = lockType;
		}

		public DoorFixedParams(int size, int version, bool hasLock, bool hasLights, int lockType) : this(version, hasLock, hasLights, lockType)
		{
			mySize = size;
		}

		private bool myHasLock;
		private bool myHasLights;
		private int myLockType;
		private static readonly int DATA_SIZE = 3 * Limits.SIZEOF_BYTE;

		// Lock types.
		public const int NO_LOCK = 0;
		public const int RC_SERVO_LOCK = 1;
		private static IntToStringMap lockTypeMap = new IntToStringMap();

		static DoorFixedParams()
		{
			lockTypeMap.add(NO_LOCK,"NoLock");
			lockTypeMap.add(RC_SERVO_LOCK,"RCServo");
		}

		public static string lockTypeName(int value)
		{
			return lockTypeMap.getString(value);
		}

		public static bool isValidLockType(int value)
		{
			return lockTypeMap.isValid(value);
		}

		public static int lockTypeValue(string name)
		{
			int res = lockTypeMap.getValue(name);
			return res;
		}

		public override bool Equals(object obj)
		{
			return base.Equals(obj) && obj is DoorFixedParams && myHasLock == ((DoorFixedParams)obj).hasLock() && myHasLights == ((DoorFixedParams)obj).hasLights() && myLockType == ((DoorFixedParams)obj).LockType;
		}

		public virtual void setDefaults()
		{
			myHasLock = true;
			myHasLights = true;
			myLockType = RC_SERVO_LOCK;
		}

		public override void setParam(string name, string value)
		{
			base.setParam(name,value);

			try
			{
				if (name.Equals("hasLock"))
				{
					myHasLock = bool.Parse(value);
				}
				else
				{
				if (name.Equals("hasLights"))
				{
					myHasLights = bool.Parse(value);
				}
				else
				{
				if (name.Equals("lockType"))
				{
					myLockType = lockTypeValue(value);
					if (myLockType == NO_LOCK)
					{
						myHasLock = false;
					}
				}
				}
				}
				if (myLockType == NO_LOCK)
				{
					myHasLock = false;
				}
			}
			catch (System.FormatException)
			{
				throw new Exception("DoorFixedParams: bad integer parameter:" + " name=" + name + " value=" + value);
			}
		}

		public override IDictionary<string, string> Params
		{
			get
			{
				IDictionary<string, string> res = base.Params;
				res["hasLock"] = "" + myHasLock;
				res["hasLights"] = "" + myHasLights;
				res["lockType"] = lockTypeName(myLockType);
				return res;
			}
		}

		public virtual bool hasLock()
		{
			return myHasLock;
		}

		public virtual bool HasLock
		{
			set
			{
				myHasLock = value;
			}
		}

		public virtual bool hasLights()
		{
			return myHasLights;
		}

		public virtual bool HasLights
		{
			set
			{
				myHasLights = value;
			}
		}

		public virtual int LockType
		{
			get
			{
				return myLockType;
			}
			set
			{
				myLockType = value;
			}
		}


		/// <summary>
		/// Return the encoding of this.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;

			res[offset++] = (sbyte)(myHasLock ? 1 : 0);
			res[offset++] = (sbyte)(myHasLights ? 1 : 0);
			res[offset++] = (sbyte) myLockType;

			return base.encode(res);
		}

		/// <summary>
		/// Attempt to decode the given message to this. </summary>
		/// <param name="buffer"> the array of bytes containing the message. </param>
		/// <param name="offset"> the index where the message starts. </param> </returns>
		/// <returns> result code (<seealso cref= MesgResults). </seealso>
		/// <exception cref="UndecodableFlexibarMesgException">  </exception>
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myHasLock = buffer[myDataOffset++] != 0;
					myHasLights = buffer[myDataOffset++] != 0;
					myLockType = (int) buffer[myDataOffset++];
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
			return base.ToString() + " hasLock=" + myHasLock + ", hasLights=" + myHasLights + ", lockType=" + lockTypeName(myLockType);
		}

		public override string Descriptor
		{
			get
			{
				return base.Descriptor + " hasLock=" + myHasLock + " hasLights=" + myHasLights + " lockType=" + lockTypeName(myLockType);
			}
		}

        public static int SIZEOF_BYTE { get; private set; }

        /// <returns> true if this and that have the same fixed parameters. </returns>
        public override bool Equals(FixedParams that)
		{
			return (that is DoorFixedParams) && base.Equals(that) && myHasLock == ((DoorFixedParams)that).hasLock() && myHasLights == ((DoorFixedParams)that).hasLights() && myLockType == ((DoorFixedParams)that).LockType;
		}
	
		public override int GetHashCode()
		{
			// Just to make sure we're consistent with custom equals
			return 1;
		}

		public override bool isSame(FixedParams other)
		{
			return base.isSame(other) && myHasLock == ((DoorFixedParams)other).hasLock() && myHasLights == ((DoorFixedParams)other).hasLights() && myLockType == ((DoorFixedParams)other).LockType;
		}
	} // end class DoorFixedParams


}