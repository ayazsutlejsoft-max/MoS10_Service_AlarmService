using System;

//--------------------------------------------------
// Copyright (c) Minibar Systems 2006
//--------------------------------------------------

namespace FlexiBarStub4.flexibar.mesgs
{

	//using Document = org.w3c.dom.Document;
	//using Element = org.w3c.dom.Element;

	//using Fatal = com.minibar.flexibar.bartools.util.Fatal;
	//using MesgResults = com.minibar.flexibar.mesgs.MesgResults;
	//using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
	//using PluginTypes = com.minibar.flexibar.mesgs.PluginTypes;
	//using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
	//using Utils = com.minibar.flexibar.mesgs.Utils;

	public class TestFixedParams : FixedParams
	{
		public TestFixedParams() : base(PluginTypes.TEST)
		{
		}

		public TestFixedParams(int version) : base(PluginTypes.TEST, version)
		{
		}

		public TestFixedParams(int fpOne, int fpTwo) : base(PluginTypes.TEST)
		{
			FpOne = fpOne;
			FpTwo = fpTwo;
		}

		public TestFixedParams(int size, int version, int fpOne, int fpTwo) : this(version)
		{
			FpOne = fpOne;
			FpTwo = fpTwo;
			mySize = size;
		}

		private int myFpOne;
		private int myFpTwo;
		private const int DATA_SIZE = 2;

		public override void setParam(string name, string value)
		{
			base.setParam(name,value);

			try
			{
				if (name.Equals("fpOne"))
				{
					myFpOne = (sbyte) (Convert.ToInt32(value));
				}
				else
				{
				if (name.Equals("fpTwo"))
				{
					myFpTwo = (sbyte) (Convert.ToInt32(value));
				}
				}
			}
			catch (System.FormatException)
			{
				throw new Exception("TestFixedParams: bad integer parameter:" + " name=" + name + " value=" + value);
			}
		}

		public virtual int FpOne
		{
			get
			{
				return myFpOne;
			}
			set
			{
				myFpOne = value;
			}
		}


		public virtual int FpTwo
		{
			get
			{
				return myFpTwo;
			}
			set
			{
				myFpTwo = value;
			}
		}


		/// <summary>
		/// Return the encoding of this.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;

			res[offset++] = (sbyte) myFpOne;
			res[offset++] = (sbyte) myFpTwo;

			return base.encode(res);
		}

		/// <summary>
		/// Attempt to decode the given message to this. </summary>
		/// <param name="buffer"> the array of bytes containing the message. </param>
		/// <param name="offset"> the index where the message starts. </param> </returns>
		/// <returns> result code (<seealso cref= MesgResults). </seealso>
		/// <exception cref="UndecodableFlexibarMesgException">  </exception>
//JAVA TO C# CONVERTER WARNING: Method 'throws' clauses are not available in C#:
//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myFpOne = Utils.byteToInt(buffer[myDataOffset++]);
					myFpTwo = Utils.byteToInt(buffer[myDataOffset++]);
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
			return base.ToString() + " fpOne=" + myFpOne + " fpTwo=" + myFpTwo;
		}

		public override string Descriptor
		{
			get
			{
				return base.Descriptor + " one=" + myFpOne + " two=" + myFpTwo;
			}
		}

		/// <returns> true if this and that have the same fixed parameters. </returns>
		public override bool Equals(FixedParams that)
		{
			return base.Equals(that) && myFpOne == ((TestFixedParams)that).FpOne && myFpTwo == ((TestFixedParams)that).FpTwo;
		}

		public override FixedParams fromXML(Element el)
		{
			try
			{
				myFpOne = (sbyte) (new int?(el.getAttribute("fpOne")));
				myFpTwo = (sbyte) (new int?(el.getAttribute("fpTwo")));
			}
			catch (System.FormatException e)
			{
				Fatal.fatalError(e,"TestFixedParams: invalid integer in XML");
			}
			return this;
		}

		public override Element toXML(Document doc, string tagName)
		{
			Element res = base.toXML(doc, tagName);
			res.setAttribute("fpOne", "" + myFpOne);
			res.setAttribute("fpTwo", "" + myFpTwo);
			return res;
		}

		public override JComponent getViewer(object param)
		{
			JComponent view = base.getViewer(param);

			view.add(new JLabel("FpOne"));
			JTextField tf = new JTextField("" + myFpOne, 5);
			tf.Editable = false;
			view.add(tf);

			view.add(new JLabel("FpTwo"));
			tf = new JTextField("" + myFpTwo, 5);
			tf.Editable = false;
			view.add(tf);

			return view;
		}

		public override bool isSame(FixedParams other)
		{
			return base.isSame(other) && myFpOne == ((TestFixedParams)other).FpOne && myFpTwo == ((TestFixedParams)other).FpTwo;
		}
	} // end class TestFixedParams


}