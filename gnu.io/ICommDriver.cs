using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.gnu.io
{
	public interface ICommDriver
	{
		CommPort getCommPort(string var1, int var2);

		void initialize();
	}

}
