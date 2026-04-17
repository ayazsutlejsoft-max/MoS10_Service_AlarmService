using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/* Need to relook into this RD 13/07/2022*/
namespace FlexiBarStub4.gnu.io
{
	class CommPortEnumerator : System.Collections.IEnumerator
	{
		private CommPortIdentifier index=null;
		private const bool debug = false;
		int position = -1;

        public object Current => throw new NotImplementedException();

        public virtual object MoveNext()
		{
			lock (CommPortIdentifier.Sync)
			{
				if (this.index != null)
				{
					this.index = this.index.next;
				}
				else
				{
					this.index = CommPortIdentifier.CommPortIndex;
				}

				return this.index;
			}
		}

		public virtual bool hasMoreElements()
		{
			lock (CommPortIdentifier.Sync)
			{
				if (this.index != null)
				{
					return this.index.next != null;
				}
				else
				{
					return CommPortIdentifier.CommPortIndex != null;
				}
			}
		}

        bool IEnumerator.MoveNext()
        {
			throw new NotImplementedException();
		}

        public void Reset()
        {
            //throw new NotImplementedException();
        }
    }

}
