using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.pluginparams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
    public class ChillerStatus : Status
    {
        public ChillerStatus() : base(PluginTypes.CHILLER)
        {
        }
        public string ToString()
        {
            return base.ToString() + ")";
        }
    }
}
