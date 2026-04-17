using System;

//--------------------------------------------------
// Copyright (c) Minibar Systems 2006
//--------------------------------------------------

namespace FlexiBarStub4.flexibar.pluginparams
{

	//using Logger = org.apache.log4j.Logger;
	//using Document = org.w3c.dom.Document;
	//using Element = org.w3c.dom.Element;

	//using BorderedFormPanel = com.minibar.flexibar.bartools.gui.BorderedFormPanel;
	//using IntNameMapping = com.minibar.flexibar.bartools.gui.IntNameMapping;
	//using IntNameMappingException = com.minibar.flexibar.bartools.gui.IntNameMappingException;
	//using BinHex = com.minibar.flexibar.bartools.util.BinHex;
	//using Fatal = com.minibar.flexibar.bartools.util.Fatal;
	//using Limits = com.minibar.flexibar.mesgs.Limits;
	//using MesgResults = com.minibar.flexibar.mesgs.MesgResults;
	//using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
	//using PluginTypes = com.minibar.flexibar.mesgs.PluginTypes;
	//using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;
	//using Utils = com.minibar.flexibar.mesgs.Utils;

	public class TpCommSettableParams : HostCommSettableParams
	{
		public TpCommSettableParams() : base(PluginTypes.TP_COMM)
		{
//JAVA TO C# CONVERTER WARNING: The .NET Type.FullName property will not always yield results identical to the Java Class.getName method:
			myLogger = Logger.getLogger(this.GetType().FullName);
		}

		public TpCommSettableParams(int version) : base(PluginTypes.TP_COMM, version)
		{
//JAVA TO C# CONVERTER WARNING: The .NET Type.FullName property will not always yield results identical to the Java Class.getName method:
			myLogger = Logger.getLogger(this.GetType().FullName);
		}

		public static bool Interesting
		{
			get
			{
				return true;
			}
		}

		protected internal const int DATA_SIZE = 4;

		public override bool AddressRequired
		{
			get
			{
				return true;
			}
		}

		public override bool CommFailNeeded
		{
			get
			{
				return true;
			}
		}

		public override void setDefaults()
		{
			base.setDefaults();
			BarAddress = 0;
			HostCommTimeout = 100;
			HostCommFailTime = 0;
		}

		public override SettableParams Params
		{
			set
			{
				base.Params = value;
				if (value is TpCommSettableParams)
				{
					TpCommSettableParams p = (TpCommSettableParams) value;
					myBarAddress = p.BarAddress;
					myHostCommTimeout = p.HostCommTimeout;
					myHostCommFailTime = p.HostCommFailTime;
					fireParameterChange();
					updateDisplay();
				}
			}
		}

		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[DATA_SIZE];
			int offset = 0;
			Utils.intToBigEndian(myBarAddress, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myHostCommTimeout, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myHostCommFailTime, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			return base.encode(res);
		}

		/// <summary>
		/// Return the encoding of this preceded by the encoding of the superclass.
		/// </summary>
		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			int offset = 0;
			Utils.intToBigEndian(myBarAddress, res, offset, Limits.SIZEOF_WORD);
			offset += Limits.SIZEOF_WORD;
			Utils.intToLittleEndian(myHostCommTimeout, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;
			Utils.intToLittleEndian(myHostCommFailTime, res, offset, Limits.SIZEOF_BYTE);
			offset += Limits.SIZEOF_BYTE;

			if (tail != null && tail.Length > 0)
			{
				Array.Copy(tail,0,res,offset,tail.Length);
			}
			return base.encode(res);
		}

//JAVA TO C# CONVERTER WARNING: Method 'throws' clauses are not available in C#:
//ORIGINAL LINE: public int decode(byte[] buffer, int offset) throws com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException
		public override int decode(sbyte[] buffer, int offset)
		{
			int res = base.decode(buffer, offset);

			if (MesgResults.isOK(res))
			{
				if (myDataOffset + DATA_SIZE <= buffer.Length)
				{
					myBarAddress = Utils.bigEndianToInt(buffer, myDataOffset, Limits.SIZEOF_WORD);
					myDataOffset += Limits.SIZEOF_WORD;
					myHostCommTimeout = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					myHostCommFailTime = Utils.littleEndianToInt(buffer, myDataOffset, Limits.SIZEOF_BYTE);
					myDataOffset += Limits.SIZEOF_BYTE;
					mySize += DATA_SIZE;
				}
				else
				{
					throw new MesgTooSmallException();
				}
			}
			return res;
		}

		public override SettableParams fromXML(Element el)
		{
			try
			{
				myBarAddress = BinHex.parseInt(el.getAttribute("barAddress"));
				myHostCommTimeout = BinHex.parseInt(el.getAttribute("hostCommTimeout"));
				myHostCommFailTime = BinHex.parseInt(el.getAttribute("hostCommFailTime"));
			}
			catch (System.FormatException e)
			{
				Fatal.fatalError(e,"TpCommSettableParams: invalid integer in XML");
				Environment.Exit(0);
			}
			return this;
		}

		public override Element toXML(Document doc, string tagName)
		{
			Element res = base.toXML(doc, tagName);
			res.setAttribute("barAddress", "" + myBarAddress);
			res.setAttribute("hostCommTimeout", "" + myHostCommTimeout);
			res.setAttribute("hostCommFailTime", "" + myHostCommFailTime);
			return res;
		}

		private MyDisplay myViewer;
		private MyDisplay myEditor;

		public override void updateDisplay()
		{
			if (myViewer != null)
			{
				myViewer.updateDisplay();
			}
			if (myEditor != null)
			{
				myEditor.updateDisplay();
			}
		}

		public override void updateValues()
		{
			if (myEditor != null)
			{
				myEditor.updateValues();
			}
		}

		public override JComponent getViewer(object param)
		{
			if (myViewer == null)
			{
				myViewer = new MyDisplay(this, param, false);
			}
			return myViewer;
		}

		public override JComponent getEditor(object param)
		{
			if (myEditor == null)
			{
				myEditor = new MyDisplay(this, param, true);
			}
			return myEditor;
		}

		private class MyDisplay : BorderedFormPanel
		{
			private readonly TpCommSettableParams outerInstance;

			internal MyDisplay(TpCommSettableParams outerInstance, object param, bool isEditor)
			{
				this.outerInstance = outerInstance;
				try
				{
					if (isEditor)
					{
						add(new JLabel("Bar address"));
						add((myBarAddressM = new IntNameMapping(0,65535)).Chooser);

						add(new JLabel("Host comm timeout (ms)"));
						add((myHostCommTimeoutM = new IntNameMapping(0,255)).Chooser);

						add(new JLabel("Host comm fail time (mins)"));
						add((myHostCommFailTimeM = new IntNameMapping(0,255)).Chooser);
					}
					else
					{
						add(new JLabel("Bar address"));
						add((myBarAddressM = new IntNameMapping(0,65535)).Viewer);

						add(new JLabel("Host comm timeout (ms)"));
						add((myHostCommTimeoutM = new IntNameMapping(0,255)).Viewer);

						add(new JLabel("Host comm fail time (mins)"));
						add((myHostCommFailTimeM = new IntNameMapping(0,255)).Viewer);
					}
				}
				catch (IntNameMappingException e)
				{
					Fatal.fatalError(e);
				}

				updateDisplay();
			}

			internal IntNameMapping myBarAddressM;
			internal IntNameMapping myHostCommTimeoutM;
			internal IntNameMapping myHostCommFailTimeM;

			internal virtual void updateDisplay()
			{
				try
				{
					myBarAddressM.Selected = outerInstance.myBarAddress & 0x0000ffff;
					myHostCommTimeoutM.Selected = outerInstance.myHostCommTimeout & 0x000000ff;
					myHostCommFailTimeM.Selected = outerInstance.myHostCommFailTime & 0x000000ff;
				}
				catch (IntNameMappingException e)
				{
					Fatal.fatalError(e);
				}
			}

			internal virtual void updateValues()
			{
				try
				{
					outerInstance.myBarAddress = myBarAddressM.Selected;
					outerInstance.myHostCommTimeout = myHostCommTimeoutM.Selected;
					outerInstance.myHostCommFailTime = myHostCommFailTimeM.Selected;
				}
				catch (IntNameMappingException e)
				{
					Fatal.fatalError(e);
				}
			}
		} // end class MyDisplay
	} // end class TpCommSettableParams


}