using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class TpCommStatus : HostCommStatus
	{
		public TpCommStatus() : base(PluginTypes.TP_COMM)
		{
			//JAVA TO C# CONVERTER WARNING: The .NET Type.FullName property will not always yield results identical to the Java Class.getName method:
			//myLogger = Logger.getLogger(this.GetType().FullName);
		}
		public override string ToString()
		{
			return base.ToString() + ")";
		}

	}
}
