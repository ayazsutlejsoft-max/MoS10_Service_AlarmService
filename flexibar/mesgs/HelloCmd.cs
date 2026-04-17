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

    public class HelloCmd : HostToBarCmd<HostToBarReply>
    {
        protected internal int myBarAddress;
        private string myBarID;
        public HelloCmd() : base(MesgTypes.HELLO)
        {
        }

        public HelloCmd(string barID, MesgEncoder mesg) : this()
        {
            myBarID = barID;
            myData = mesg;
        }
        public virtual string BarID
        {
            get
            {
                return myBarID;
            }
            set
            {
                myBarID = value;
            }
        }

    }
}
