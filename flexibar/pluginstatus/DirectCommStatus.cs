using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class DirectCommStatus : HostCommStatus
	{
		public DirectCommStatus() : base(PluginTypes.DIRECT_COMM)
		{
			
			//myLogger = Logger.getLogger(this.GetType().FullName);
		}

		public override string ToString()
		{
			return base.ToString() + ")";
		}

	} //
}
