using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.mesgs
{
    /// RD - 07/08/2022   
    /// <summary>	
    /// </summary>

    public class HelloReply : HostToBarReply
    {
        public HelloReply() : base(MesgTypes.HELLO)
        {
        }
    }
}
