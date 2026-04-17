using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.gnu.io
{
	public interface CommPortOwnershipListener //: EventListener
	{

		void ownershipChange(int var1);
	}

	public static class CommPortOwnershipListener_Fields
	{
		public const int PORT_OWNED = 1;
		public const int PORT_UNOWNED = 2;
		public const int PORT_OWNERSHIP_REQUESTED = 3;
	}

}
