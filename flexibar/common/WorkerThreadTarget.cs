using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.common
{
    /// RD - 31/07/2022 -           
    /// <summary>                
    /// </summary>
    public interface IWorkerThreadTarget
    {
        public void execute<T>(T param);
    }
}
