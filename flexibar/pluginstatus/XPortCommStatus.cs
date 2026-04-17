using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
	public class XPortCommStatus : LtrxCommStatus
	{
		public XPortCommStatus() : base(PluginTypes.XPORT_COMM)
		{
		}

		public XPortCommStatus(int type) : base(type)
		{
		}

		public override string ToString()
		{
			return base.ToString() + ")";
		}

	} // end class XPortCommStatus

}
