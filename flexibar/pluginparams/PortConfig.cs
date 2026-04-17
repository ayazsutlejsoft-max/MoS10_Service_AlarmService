using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginparams
{
    /// RD - 12/08/2022        
    /// <summary>    
    //
    /// </summary>
    public class PortConfig 
	{
		private long myId;


		/// <returns> the id </returns>
		public virtual long Id
		{
			get
			{
				return myId;
			}
			set
			{
				myId = value;
			}
		}

	}

}
