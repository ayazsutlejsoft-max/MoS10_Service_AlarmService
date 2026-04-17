using FlexiBarStub4.flexibar.bartools.util;
using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginparams
{
	public class IrShelfSettableParams : SettableParams
	{
		private int myT0;
		private int myT1;
		private int myPgaPower1;
		private int myPgaPower2;
		private int myCmpPower;
		private int mySensitivity;
		private int myInactive;
		private decimal myGainAmp1Low;
		private decimal myGainAmp1High;
		private decimal myGainAmp2Low;
		private decimal myGainAmp2High;
		private decimal myCmpThresholdLow;
		private decimal myCmpThresholdHigh;
		private int myDebounceScans;
		private int myVendTimeout;
		private int myOccludeTime;
		private int myInitialRefillRequired;
		private const int DATA_SIZE = 19;
		//private MyDisplay myViewer;
		//private MyDisplay myEditor;

		public IrShelfSettableParams() : base(12)
		{		
			//this.myLogger = Logger.getLogger(this.GetType().FullName);
			this.setDefaults();
		}

		public IrShelfSettableParams(int version) : base(12, version)
		{		
			//this.myLogger = Logger.getLogger(this.GetType().FullName);
			this.setDefaults();
		}

		public IrShelfSettableParams(int T0, int T1, int Pga1Power, int Pga2Power, int CmpPower, int Sensitivity, int Inactive, decimal GainAmp1Low, decimal GainAmp1High, decimal GainAmp2Low, decimal GainAmp2High, decimal CmpThresholdLow, decimal CmpThresholdHigh, int DebounceScans, int VendTimeout, int OccludeTime, int InitialRefillRequired) : this()
		{
			this.myT0 = T0;
			this.myT1 = T1;
			this.myPgaPower1 = Pga1Power;
			this.myPgaPower2 = Pga2Power;
			this.myCmpPower = CmpPower;
			this.mySensitivity = Sensitivity;
			this.myInactive = Inactive;
			this.myGainAmp1Low = GainAmp1Low;
			this.myGainAmp1High = GainAmp1High;
			this.myGainAmp2Low = GainAmp2Low;
			this.myGainAmp2High = GainAmp2High;
			this.myCmpThresholdLow = CmpThresholdLow;
			this.myCmpThresholdHigh = CmpThresholdHigh;
			this.myDebounceScans = DebounceScans;
			this.myVendTimeout = VendTimeout;
			this.myOccludeTime = OccludeTime;
			this.myInitialRefillRequired = InitialRefillRequired;
		}

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}

		public override void setDefaults()
		{
			this.T0 = 3;
			this.T1 = 20;
			this.PgaPower1 = 2;
			this.PgaPower2 = 2;
			this.CmpPower = 2;
			this.Sensitivity = 0;
			this.GainAmp1Low = 7;
			this.GainAmp1High = 3;
			this.GainAmp2Low = 6;
			this.GainAmp2High = 3;
			this.CmpThresholdLow = 7;
			this.CmpThresholdHigh = 7;
			this.DebounceScans = 2;
			this.VendTimeout = 1;
			this.OccludeTime = 20;
			this.InitialRefillRequired = 0;
			this.updateDisplay();
		}

		public virtual int T0
		{
			get
			{
				return this.myT0;
			}
			set
			{
				this.myT0 = value;
			}
		}


		public virtual int T1
		{
			get
			{
				return this.myT1;
			}
			set
			{
				this.myT1 = value;
			}
		}


		public virtual int PgaPower1
		{
			get
			{
				return this.myPgaPower1;
			}
			set
			{
				this.myPgaPower1 = value;
			}
		}


		public virtual int PgaPower2
		{
			get
			{
				return this.myPgaPower2;
			}
			set
			{
				this.myPgaPower2 = value;
			}
		}


		public virtual int CmpPower
		{
			get
			{
				return this.myCmpPower;
			}
			set
			{
				this.myCmpPower = value;
			}
		}


		public virtual int Sensitivity
		{
			get
			{
				return this.mySensitivity;
			}
			set
			{
				this.mySensitivity = value;
			}
		}


		public virtual int Inactive
		{
			get
			{
				return this.myInactive;
			}
			set
			{
				this.myInactive = value;
			}
		}


		public virtual decimal GainAmp1Low
		{
			get
			{
				return this.myGainAmp1Low;
			}
			set
			{
				this.myGainAmp1Low = value;
			}
		}


		public virtual decimal GainAmp1High
		{
			get
			{
				return this.myGainAmp1High;
			}
			set
			{
				this.myGainAmp1High = value;
			}
		}


		public virtual decimal GainAmp2Low
		{
			get
			{
				return this.myGainAmp2Low;
			}
			set
			{
				this.myGainAmp2Low = value;
			}
		}


		public virtual decimal GainAmp2High
		{
			get
			{
				return this.myGainAmp2High;
			}
			set
			{
				this.myGainAmp2High = value;
			}
		}


		public virtual decimal CmpThresholdLow
		{
			get
			{
				return this.myCmpThresholdLow;
			}
			set
			{
				this.myCmpThresholdLow = value;
			}
		}


		public virtual decimal CmpThresholdHigh
		{
			get
			{
				return this.myCmpThresholdHigh;
			}
			set
			{
				this.myCmpThresholdHigh = value;
			}
		}


		public virtual int DebounceScans
		{
			get
			{
				return this.myDebounceScans;
			}
			set
			{
				this.myDebounceScans = value;
			}
		}


		public virtual int VendTimeout
		{
			get
			{
				return this.myVendTimeout;
			}
			set
			{
				this.myVendTimeout = value;
				this.fireParameterChange();
				this.updateDisplay();
			}
		}


		public virtual int OccludeTime
		{
			get
			{
				return this.myOccludeTime;
			}
			set
			{
				this.myOccludeTime = value;
			}
		}


		public virtual int InitialRefillRequired
		{
			get
			{
				return this.myInitialRefillRequired;
			}
			set
			{
				this.myInitialRefillRequired = value;
			}
		}


		public override void setParams(SettableParams @params)
		{
			base.Params = @params;
			if (@params is IrShelfSettableParams)
			{
				IrShelfSettableParams p = (IrShelfSettableParams)@params;
				this.myT0 = p.T0;
				this.myT1 = p.T1;
				this.myPgaPower1 = p.PgaPower1;
				this.myPgaPower2 = p.PgaPower2;
				this.myCmpPower = p.CmpPower;
				this.mySensitivity = p.Sensitivity;
				this.myInactive = p.Inactive;
				this.myGainAmp1Low = p.GainAmp1Low;
				this.myGainAmp1High = p.GainAmp1High;
				this.myGainAmp2Low = p.GainAmp2Low;
				this.myGainAmp2High = p.GainAmp2High;
				this.myCmpThresholdLow = p.CmpThresholdLow;
				this.myCmpThresholdHigh = p.CmpThresholdHigh;
				this.myDebounceScans = p.DebounceScans;
				this.myVendTimeout = p.VendTimeout;
				this.myOccludeTime = p.OccludeTime;
				this.myInitialRefillRequired = p.InitialRefillRequired;
				this.fireParameterChange();
				this.updateDisplay();
			}

		}

		public override sbyte[] encode()
		{
			sbyte[] data = new sbyte[19];
			int offset = 0;
			data[offset++] = (sbyte)this.myT0;
			data[offset++] = (sbyte)this.myT1;
			data[offset++] = (sbyte)this.myPgaPower1;
			data[offset++] = (sbyte)this.myPgaPower2;
			data[offset++] = (sbyte)this.myCmpPower;
			Utils.intToBigEndian(this.mySensitivity, data, offset, 2);
			offset += 2;
			Utils.intToBigEndian(this.myInactive, data, offset, 2);
			offset += 2;
			data[offset++] = (sbyte)this.myGainAmp1Low;
			data[offset++] = (sbyte)this.myGainAmp1High;
			data[offset++] = (sbyte)this.myGainAmp2Low;
			data[offset++] = (sbyte)this.myGainAmp2High;
			data[offset++] = (sbyte)this.myCmpThresholdLow;
			data[offset++] = (sbyte)this.myCmpThresholdHigh;
			data[offset++] = (sbyte)this.myDebounceScans;
			data[offset++] = (sbyte)this.myVendTimeout;
			data[offset++] = (sbyte)this.myOccludeTime;
			data[offset++] = (sbyte)this.myInitialRefillRequired;
			return base.encode(data);
		}

		
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);
			if (MesgResults.isOK(res))
			{
				if (this.myDataOffset + 19 > buffer.Length)
				{
					//throw new MesgTooSmallException();
				}

				this.T0 = buffer[this.myDataOffset++];
				this.T1 = buffer[this.myDataOffset++];
				this.PgaPower1 = buffer[this.myDataOffset++];
				this.PgaPower2 = buffer[this.myDataOffset++];
				this.CmpPower = buffer[this.myDataOffset++];
				int sensitivity = Utils.bigEndianToInt(buffer, this.myDataOffset, 2);
				this.Sensitivity = sensitivity;
				this.myDataOffset += 2;
				int inactivity = Utils.bigEndianToInt(buffer, this.myDataOffset, 2);
				this.Inactive = inactivity;
				this.myDataOffset += 2;
				this.GainAmp1Low = buffer[this.myDataOffset++];
				this.GainAmp1High = buffer[this.myDataOffset++];
				this.GainAmp2Low = buffer[this.myDataOffset++];
				this.GainAmp2High = buffer[this.myDataOffset++];
				this.CmpThresholdLow = buffer[this.myDataOffset++];
				this.CmpThresholdHigh = buffer[this.myDataOffset++];
				this.DebounceScans = buffer[this.myDataOffset++];
				this.VendTimeout = buffer[this.myDataOffset++];
				this.OccludeTime = buffer[this.myDataOffset++];
				this.InitialRefillRequired = buffer[this.myDataOffset++];
				this.mySize += 19;
				this.updateDisplay();
			}

			return res;
		}		
		public override void setParam(string name, string value)
		{
			base.setParam(name, value);
			this.setParamFromModel(name, value);
		}
					
		public void setParamFromModel(string name, string value)
		{
			base.setParam(name, value);
			object obj = null; //commented for now RD 21/07/2022
							   //// ModelParamMap.getWorkingValue(this.myType, name, value);
			if (obj != null)
			{
				int val = ((int)obj);
				if (name.Equals("T0"))
				{
					this.myT0 = val;
				}
				else if (name.Equals("T1"))
				{
					this.myT1 = val;
				}
				else if (name.Equals("pgaPower1"))
				{
					this.myPgaPower1 = val;
				}
				else if (name.Equals("pgaPower2"))
				{
					this.myPgaPower2 = val;
				}
				else if (name.Equals("cmpPower"))
				{
					this.myCmpPower = val;
				}
				else if (name.Equals("sensitivity"))
				{
					this.mySensitivity = val;
				}
				else if (name.Equals("inactiveSensors"))
				{
					this.myInactive = val;
				}
				else if (name.Equals("gainAmp1Low"))
				{
					this.myGainAmp1Low = val;
				}
				else if (name.Equals("gainAmp1High"))
				{
					this.myGainAmp1High = val;
				}
				else if (name.Equals("gainAmp2Low"))
				{
					this.myGainAmp2Low = val;
				}
				else if (name.Equals("gainAmp2High"))
				{
					this.myGainAmp2High = val;
				}
				else if (name.Equals("cmpThresholdLow"))
				{
					this.myCmpThresholdLow = val;
				}
				else if (name.Equals("cmpThresholdHigh"))
				{
					this.myCmpThresholdHigh = val;
				}
				else if (name.Equals("debounceScans"))
				{
					this.myDebounceScans = val;
				}
				else if (name.Equals("vendTime"))
				{
					this.myVendTimeout = val;
				}
				else if (name.Equals("occludeTime"))
				{
					this.myOccludeTime = val;
				}
				else if (name.Equals("initialRefillRequired"))
				{
					this.myInitialRefillRequired = val;
				}
			}

			this.fireParameterChange();
		}

		public override IDictionary<string, string> getParams()
		{
			IDictionary<string, string> res = base.getParams();
			if (res == null)
			{
				res = new Dictionary<string, string>();
			}

			((System.Collections.IDictionary)res)["T0"] = "" + this.myT0;
			((System.Collections.IDictionary)res)["T1"] = "" + this.myT1;
			((System.Collections.IDictionary)res)["pgaPower1"] = "" + this.myPgaPower1;
			((System.Collections.IDictionary)res)["pgaPower2"] = "" + this.myPgaPower2;
			((System.Collections.IDictionary)res)["cmpPower"] = "" + this.myCmpPower;
			((System.Collections.IDictionary)res)["sensitivity"] = BinHex.shortToBin(this.mySensitivity);
			((System.Collections.IDictionary)res)["inactiveSensors"] = BinHex.shortToBin(this.myInactive);
			((System.Collections.IDictionary)res)["gainAmp1Low"] = "" + this.myGainAmp1Low;
			((System.Collections.IDictionary)res)["gainAmp1High"] = "" + this.myGainAmp1High;
			((System.Collections.IDictionary)res)["gainAmp2Low"] = "" + this.myGainAmp2Low;
			((System.Collections.IDictionary)res)["gainAmp2High"] = "" + this.myGainAmp2High;
			((System.Collections.IDictionary)res)["cmpThresholdLow"] = "" + this.myCmpThresholdLow;
			((System.Collections.IDictionary)res)["cmpThresholdHigh"] = "" + this.myCmpThresholdHigh;
			((System.Collections.IDictionary)res)["debounceScans"] = "" + this.myDebounceScans;
			((System.Collections.IDictionary)res)["vendTime"] = "" + this.myVendTimeout;
			((System.Collections.IDictionary)res)["occludeTime"] = "" + this.myOccludeTime;
			((System.Collections.IDictionary)res)["initialRefillRequired"] = "" + this.myInitialRefillRequired;
			return res;
		}

		public override string ToString()
		{
			return base.ToString() + ": T0=" + this.myT0 + ",T1=" + this.myT1 + ",pgaPower1=" + this.myPgaPower1 + ",pgaPower2=" + this.myPgaPower2 + ",cmpPower=" + this.myCmpPower + ",sensitivity=" + this.mySensitivity + ",inactiveSensors=" + this.myInactive + ",gainAmp1Low=" + this.myGainAmp1Low + ",gainAmp1High=" + this.myGainAmp1High + ",gainAmp2Low=" + this.myGainAmp2Low + ",gainAmp2High=" + this.myGainAmp2High + ",cmpThresholdLow=" + this.myCmpThresholdLow + ",cmpThresholdHigh=" + this.myCmpThresholdHigh + ",debounceScans=" + this.myDebounceScans + ",vendTimeout=" + this.myVendTimeout + ",occludeTime=" + this.myOccludeTime + ",initialRefillRequired=" + this.myInitialRefillRequired;
		}

		public override bool isSame(SettableParams other)
		{
			return base.isSame(other) && this.myT0 == ((IrShelfSettableParams)other).T0 && this.myT1 == ((IrShelfSettableParams)other).T1 && this.myPgaPower1 == ((IrShelfSettableParams)other).PgaPower1 && this.myPgaPower2 == ((IrShelfSettableParams)other).PgaPower2 && this.myCmpPower == ((IrShelfSettableParams)other).CmpPower && this.mySensitivity == ((IrShelfSettableParams)other).Sensitivity && this.myInactive == ((IrShelfSettableParams)other).Inactive && this.myGainAmp1Low == ((IrShelfSettableParams)other).GainAmp1Low && this.myGainAmp1High == ((IrShelfSettableParams)other).GainAmp1High && this.myGainAmp2Low == ((IrShelfSettableParams)other).GainAmp2Low && this.myGainAmp2High == ((IrShelfSettableParams)other).GainAmp2High && this.myCmpThresholdLow == ((IrShelfSettableParams)other).CmpThresholdLow && this.myCmpThresholdHigh == ((IrShelfSettableParams)other).CmpThresholdHigh && this.myDebounceScans == ((IrShelfSettableParams)other).DebounceScans && this.myVendTimeout == ((IrShelfSettableParams)other).VendTimeout && this.myOccludeTime == ((IrShelfSettableParams)other).OccludeTime && this.myInitialRefillRequired == ((IrShelfSettableParams)other).InitialRefillRequired;
		}
		
	}
}
