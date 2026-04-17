using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.gnu.io
{
	public class CommPortIdentifier
	{
		public const int PORT_SERIAL = 1;
		public const int PORT_PARALLEL = 2;
		public const int PORT_I2C = 3;
		public const int PORT_RS485 = 4;
		public const int PORT_RAW = 5;
		private string PortName;
		private bool Available = true;
		private string Owner;
		private CommPort commport;
		private ICommDriver RXTXDriver;
		internal static CommPortIdentifier CommPortIndex;
		internal CommPortIdentifier next;
		//JAVA TO C# CONVERTER NOTE: Fields cannot have the same name as methods:
		private int PortType_Conflict;
		private const bool debug = false;
		internal static object Sync = new object();
		internal List<object> ownershipListener;
		private bool HideOwnerEvents;

		internal CommPortIdentifier(string var1, CommPort var2, int var3, ICommDriver var4)
		{
			this.PortName = var1;
			this.commport = var2;
			this.PortType_Conflict = var3;
			this.next = null;
			this.RXTXDriver = var4;
		}

		public static void addPortName(string var0, int var1, ICommDriver var2)
		{
			AddIdentifierToList(new CommPortIdentifier(var0, (CommPort)null, var1, var2));
		}

		private static void AddIdentifierToList(CommPortIdentifier var0)
		{
			lock (Sync)
			{
				if (CommPortIndex == null)
				{
					CommPortIndex = var0;
				}
				else
				{
					CommPortIdentifier var2;
					for (var2 = CommPortIndex; var2.next != null; var2 = var2.next)
					{
					}

					var2.next = var0;
				}

			}
		}

		public virtual void addPortOwnershipListener(CommPortOwnershipListener var1)
		{
			if (this.ownershipListener == null)
			{
				this.ownershipListener = new List<object>();
			}

			if (!this.ownershipListener.Contains(var1))
			{
				this.ownershipListener.Add(var1);
			}

		}

		public virtual string CurrentOwner
		{
			get
			{
				return this.Owner;
			}
		}

		public virtual string Name
		{
			get
			{
				return this.PortName;
			}
		}

		
		//ORIGINAL LINE: public static CommPortIdentifier getPortIdentifier(String var0) throws NoSuchPortException
		public static CommPortIdentifier getPortIdentifier(string var0)
		{
			CommPortIdentifier var1 = null;
			lock (Sync)
			{
				for (var1 = CommPortIndex; var1 != null && !var1.PortName.Equals(var0);
				var1 = var1.next)
				{
				}

				if (var1 == null)
				{
					getPortIdentifiers();

					for (var1 = CommPortIndex; var1 != null && !var1.PortName.Equals(var0); var1 = var1.next)
					{
					}
				}
			}

			if (var1 != null)
			{
				
			}
			else
			{
				//throw new NoSuchPortException();
			}
			return var1;
		}

		
		//ORIGINAL LINE: public static CommPortIdentifier getPortIdentifier(CommPort var0) throws NoSuchPortException
		public static CommPortIdentifier getPortIdentifier(CommPort var0)
		{
			CommPortIdentifier var1 = null;
			lock (Sync)
			{
				var1 = CommPortIndex;

				while (true)
				{
					if (var1 == null || var1.commport == var0)
					{
						break;
					}

					var1 = var1.next;
				}
			}

			if (var1 != null)
			{
				
			}
			else
			{
				//throw new NoSuchPortException();
			}
			return var1;
		}

		public static System.Collections.IEnumerator getPortIdentifiers()
		{
				lock (Sync)
				{
                    System.Collections.Hashtable var1 = new Hashtable();

					for (CommPortIdentifier var2 = CommPortIndex; var2 != null; var2 = var2.next)
					{
						var1[var2.PortName] = var2;
					}

					CommPortIndex = null;

					try
					{
						ICommDriver var3 = (ICommDriver)System.Activator.CreateInstance(Type.GetType("gnu.io.RXTXCommDriver"));
						var3.initialize();
						CommPortIdentifier var4 = CommPortIndex;

						for (CommPortIdentifier var5 = null; var4 != null; var4 = var4.next)
						{
							CommPortIdentifier var6 = (CommPortIdentifier)var1[var4.PortName];
							if (var6 != null && var6.PortType_Conflict == var4.PortType_Conflict)
							{
								var6.RXTXDriver = var4.RXTXDriver;
								var6.next = var4.next;
								if (var5 == null)
								{
									CommPortIndex = var6;
								}
								else
								{
									var5.next = var6;
								}

								var5 = var6;
							}
							else
							{
								var5 = var4;
							}
						}
					}
					catch (Exception var8)
					{
						//Console.Error.WriteLine(var8 + " thrown while loading " + "gnu.io.RXTXCommDriver");
						//System.err.flush();
					}
				}

				return new CommPortEnumerator();
			
		}

		public virtual int PortType
		{
			get
			{
				return this.PortType_Conflict;
			}
		}

		public virtual bool CurrentlyOwned
		{
			get
			{
				lock (this)
				{
					return !this.Available;
				}
			}
		}

		
		//ORIGINAL LINE: public synchronized CommPort open(java.io.FileDescriptor var1) throws UnsupportedCommOperationException
		//public virtual CommPort open(FileDescriptor var1)
		//{
		//	lock (this)
		//	{
		//		//throw new UnsupportedCommOperationException();
		//	}
		//}

		//JAVA TO C# CONVERTER TODO TASK: Replace 'unknown' with the appropriate dll name:
	//	[DllImport("unknown")]
		private extern String native_psmisc_report_owner(string var1);

		
		//ORIGINAL LINE: public CommPort open(String var1, int var2) throws PortInUseException
		public virtual CommPort open(string var1, int var2)
		{
			bool var3;
			CommPort var28=null;
			lock (this)
			{
				var3 = this.Available;
				if (var3)
				{
					this.Available = false;
					this.Owner = var1;
				}
			}

			if (!var3)
			{
				long var4 = DateTime.Now.Ticks + (long)var2;
				this.fireOwnershipEvent(3);
				lock (this)
				{
					long var6;
					while (!this.Available && (var6 = DateTime.Now.Ticks) < var4)
					{
						try
						{
							Monitor.Wait(this, TimeSpan.FromMilliseconds(var4 - var6));
						}
						catch (Exception ex)
						{
							Thread.CurrentThread.Interrupt();
							break;
						}
					}

					var3 = this.Available;
					if (var3)
					{
						this.Available = false;
						this.Owner = var1;
					}
				}
			}

			if (!var3)
			{
				//throw new PortInUseException(this.CurrentOwner);
			}
			else
			{
				bool var21 = false;

				try
				{
					var21 = true;
					if (this.commport == null)
					{
						this.commport = this.RXTXDriver.getCommPort(this.PortName, this.PortType_Conflict);
					}

					if (this.commport == null)
					{
						//throw new PortInUseException(this.native_psmisc_report_owner(this.PortName));
					}

					this.fireOwnershipEvent(1);
					var28 = this.commport;
					var21 = false;
				}
				finally
				{
					if (var21)
					{
						if (this.commport == null)
						{
							lock (this)
							{
								this.Available = true;
								this.Owner = null;
							}
						}

					}
				}

				if (this.commport == null)
				{
					lock (this)
					{
						this.Available = true;
						this.Owner = null;
					}
				}

				
			}
			return var28;
		}

		public virtual void removePortOwnershipListener(CommPortOwnershipListener var1)
		{
			if (this.ownershipListener != null)
			{
				this.ownershipListener.Remove(var1);
			}

		}

		internal virtual void internalClosePort()
		{
			lock (this)
			{
				this.Owner = null;
				this.Available = true;
				this.commport = null;
				Monitor.PulseAll(this);
			}

			this.fireOwnershipEvent(2);
		}

		internal virtual void fireOwnershipEvent(int var1)
		{
			if (this.ownershipListener != null)
			{
				System.Collections.IEnumerator var3 = this.ownershipListener.GetEnumerator();

				while (var3.MoveNext())
				{
					CommPortOwnershipListener var2 = (CommPortOwnershipListener)var3.Current;
					var2.ownershipChange(var1);
				}
			}

		}

		static CommPortIdentifier()
		{
			try
			{
				ICommDriver var0 = (ICommDriver)System.Activator.CreateInstance(Type.GetType("gnu.io.RXTXCommDriver"));
				var0.initialize();
			}
			catch (Exception var1)
			{
				Console.Error.WriteLine(var1 + " thrown while loading " + "gnu.io.RXTXCommDriver");
			}			

			
		}
	}

}
