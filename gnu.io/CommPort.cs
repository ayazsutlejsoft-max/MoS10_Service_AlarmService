using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.gnu.io
{
	public abstract class CommPort
	{
		protected internal string name;
		private const bool debug = false;

		public CommPort()
		{
		}

		
		//ORIGINAL LINE: public abstract void enableReceiveFraming(int var1) throws UnsupportedCommOperationException;
		public abstract void enableReceiveFraming(int var1);

		public abstract void disableReceiveFraming();

		public abstract bool ReceiveFramingEnabled { get; }

		public abstract int ReceiveFramingByte { get; }

		public abstract void disableReceiveTimeout();

		
		//ORIGINAL LINE: public abstract void enableReceiveTimeout(int var1) throws UnsupportedCommOperationException;
		public abstract void enableReceiveTimeout(int var1);

		public abstract bool ReceiveTimeoutEnabled { get; }

		public abstract int ReceiveTimeout { get; }

		
		//ORIGINAL LINE: public abstract void enableReceiveThreshold(int var1) throws UnsupportedCommOperationException;
		public abstract void enableReceiveThreshold(int var1);

		public abstract void disableReceiveThreshold();

		public abstract int ReceiveThreshold { get; }

		public abstract bool ReceiveThresholdEnabled { get; }

		public abstract int InputBufferSize { set; get; }


		public abstract int OutputBufferSize { set; get; }


		public virtual void close()
		{
			try
			{
				CommPortIdentifier var1 = CommPortIdentifier.getPortIdentifier(this);
				if (var1 != null)
				{
					CommPortIdentifier.getPortIdentifier(this).internalClosePort();
				}
			}
			catch (Exception ex)
			{
			}

		}

		
		public abstract Stream InputStream { get; }

		
		public abstract Stream OutputStream { get; }

		public virtual string Name
		{
			get
			{
				return this.name;
			}
		}

		public override string ToString()
		{
			return this.name;
		}
	}

}
