using System;
using System.Text;

//--------------------------------------------------

//--------------------------------------------------
using FlexiBarStub4.flexibar.mesgs;
namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>

    public class GlobalSettableParams : SettableParams, Limits
	{
		public GlobalSettableParams() : base(PluginTypes.GLOBAL)
		{
			setDefaults();
		}

		public GlobalSettableParams(int version) : base(PluginTypes.GLOBAL, version)
		{
		}

		public GlobalSettableParams(string barID) : base(PluginTypes.GLOBAL)
		{
			BarID = barID;
		}

		public GlobalSettableParams(int size, int version, string barID) : this(version)
		{
			mySize = size;
			BarID = barID;
		}

		private string myBarID;
		private static readonly int DATA_SIZE = Limits.BAR_ID_SIZE;

		public virtual string BarID
		{
			get
			{
				return myBarID;
			}
			set
			{
				if (string.ReferenceEquals(value, null))
				{
					value = "";
				}
				else
				{
				if (value.Length > DATA_SIZE)
				{
					value = value.Substring(0,DATA_SIZE);
				}
				}
    
				myBarID = value;
				updateDisplay();
			}
		}


		public override void setDefaults()
		{
			base.setDefaults();
			BarID = "";
		}

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}

		public override void setParam(string name, string value)
		{
			base.setParam(name, value);
			if (name.Equals("barIdentifier"))
			{
				BarID = value;
			}
		}



		public void setParams(SettableParams @params)
		{
			base.setParams(@params);
			if (@params is GlobalSettableParams)
			{
				GlobalSettableParams p = (GlobalSettableParams)@params;
				BarID = p.BarID;
				fireParameterChange();
			}

		}

		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] data = new sbyte[DATA_SIZE];
			sbyte[] b = null;
			try
			{
				b = myBarID.GetBytes("ISO-8859-1");
			}
			catch (Exception e)
			{
				// TODO Auto-generated catch block
				//console.WriteLine(e.ToString());
				//console.Write(e.StackTrace);
			}
			int i = 0;
			while (i < b.Length)
			{
				data[i] = b[i];
				i++;
			}
			while (i < DATA_SIZE)
			{
				data[i++] = 0;
			}
			return base.encode(data);
		}

		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					StringBuilder sb = new StringBuilder();

					while (sb.Length < DATA_SIZE && myDataOffset < buffer.Length)
					{
						if (buffer[myDataOffset] == 0)
						{
							break;
						}
						sb.Append((char) buffer[myDataOffset++]);
					}
					BarID = sb.ToString();
					mySize += myBarID.Length;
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
			return base.ToString() + ", barIdentifier=" + myBarID;
		}
	} // end class GlobalSettableParams


}