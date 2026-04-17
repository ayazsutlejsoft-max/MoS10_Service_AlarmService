using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.util
{
	public class MakeParam
	{
		public MakeParam(string name, object val)
		{
			this.name = name;
			this.val = val;
		}
		public string name;
		public object val;
	}
}
