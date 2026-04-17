using FlexiBarStub4.flexibar.mesgs;
using FlexiBarStub4.flexibar.pluginparams;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.pluginstatus
{
    public class SafePlaceStatus : Status
    {
        public SafePlaceStatus() : base(PluginTypes.SAFE_PLACE)
        {
            // TODO Auto-generated constructor stub
        }
        public override string ToString()
        {
            return base.ToString() + ")";
        }
    }
}
