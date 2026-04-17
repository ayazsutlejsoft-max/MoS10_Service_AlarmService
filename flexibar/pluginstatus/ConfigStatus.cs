using FlexiBarStub4.flexibar.mesgs;
using System;

//--------------------------------------------------

//--------------------------------------------------

namespace FlexiBarStub4.flexibar.pluginstatus
{

	//using Logger = org.apache.log4j.Logger;

	//using BorderedFormPanel = com.minibar.flexibar.bartools.gui.BorderedFormPanel;
	//using Limits = FlexiBarStub4.flexibar.mesgs.Limits;
	using MesgResults = FlexiBarStub4.flexibar.mesgs.MesgResults;
	//using MesgTooSmallException = com.minibar.flexibar.mesgs.MesgTooSmallException;
	using PluginTypes = FlexiBarStub4.flexibar.mesgs.PluginTypes;
	//using UndecodableFlexibarMesgException = com.minibar.flexibar.mesgs.UndecodableFlexibarMesgException;

	public class ConfigStatus : Status
	{
		public ConfigStatus() : base(PluginTypes.CONFIG)
		{
			//myLogger = Logger.getLogger(this.GetType().FullName);
		}

		public ConfigStatus(int savedConfigStatus, int misconfigured) : this()
		{
			mySavedConfigStatus = savedConfigStatus;
			myMisconfigured = misconfigured;
		}

		private int mySavedConfigStatus = NOT_CONFIGURED;
		private int myMisconfigured = 1;
		private static int DATA_SIZE = 2 * Limits.SIZEOF_BYTE;
		public const int NOT_CONFIGURED = 0;
		public const int CONFIGURED_BAD = 1;
		public const int CONFIGURED_OK = 2;

		private static readonly string[] CONF_TEXT = new string[] {"NOT_CONFIGURED", "CONFIGURED_BAD", "CONFIGURED_OK"};

		public static string configStatusName(int status)
		{
			string res = "???";
			if (NOT_CONFIGURED <= status && status <= CONFIGURED_OK)
			{
				res = CONF_TEXT[status];
			}
			return res;
		}
		public ConfigStatus(int savedConfigStatus, int misconfigured, int version) : base(PluginTypes.CONFIG)
		{
			mySavedConfigStatus = savedConfigStatus;
			myMisconfigured = misconfigured;
			myVersion = version;
		}

		public virtual int SavedConfigStatus
		{
			get
			{
				return mySavedConfigStatus;
			}
			set
			{
				mySavedConfigStatus = value;
				//updateDisplay();
			}
		}


		public virtual bool Misconfigured
		{
			get
			{
				return myMisconfigured != 0;
			}
		}

		public virtual void setMisconfigured(bool misconfigured)
		{
			myMisconfigured = misconfigured ? 1 : 0;
			updateDisplay();
		}

		public virtual int getMisconfigured()
		{
			return myMisconfigured;
		}

		public override void setDefaults()
		{
			SavedConfigStatus = NOT_CONFIGURED;
			setMisconfigured(true);
		}

		public void setStatus(Status status)
		{
			if (status is ConfigStatus)
			{
				ConfigStatus s = (ConfigStatus)status;
    
				SavedConfigStatus = s.SavedConfigStatus;
				setMisconfigured(s.Misconfigured);
			}
		}

		public override sbyte[] encode()
		{
			sbyte[] res = new sbyte[] {(sbyte) mySavedConfigStatus, (sbyte) myMisconfigured};
			return base.encode(res);
		}

		public override sbyte[] encode(sbyte[] tail)
		{
			sbyte[] res = new sbyte[DATA_SIZE + (tail == null ? 0 : tail.Length)];
			res[0] = (sbyte) mySavedConfigStatus;
			res[1] = (sbyte) myMisconfigured;
			if (tail != null)
			{
				Array.Copy(tail,0,res,DATA_SIZE,tail.Length);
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
					mySavedConfigStatus = (int) buffer[myDataOffset++];
					myMisconfigured = (int) buffer[myDataOffset++];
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
			return base.ToString() + ", savedConfigStatus=" + configStatusName(mySavedConfigStatus) + ", misconfigured=" + (myMisconfigured != 0) + ")";
		}

		public override bool isSame(Status other)
		{
			return base.isSame(other) && mySavedConfigStatus == ((ConfigStatus)other).SavedConfigStatus && myMisconfigured == ((ConfigStatus)other).getMisconfigured();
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
		//	private readonly ConfigStatus outerInstance;

		//	internal MyDisplay(ConfigStatus outerInstance, object param)
		//	{
		//		this.outerInstance = outerInstance;
		//		add(new JLabel("Saved config status"));
		//		add(mySavedConfigStatusTF = new JTextField("",16));
		//		mySavedConfigStatusTF.Editable = false;

		//		add(new JLabel("Misconfigured"));
		//		add(myMisconfiguredCB = new JCheckBox(""));
		//		myMisconfiguredCB.Enabled = false;

		//		updateDisplay();
		//	}

		//	internal JTextField mySavedConfigStatusTF;
		//	internal JCheckBox myMisconfiguredCB;

		//	public virtual void updateDisplay()
		//	{
		//		mySavedConfigStatusTF.Text = ConfigStatus.configStatusName(outerInstance.mySavedConfigStatus);
		//		myMisconfiguredCB.Selected = outerInstance.Misconfigured;
		//	}
		//} // end class MyDisplay
	} // end class ConfigStatus

}