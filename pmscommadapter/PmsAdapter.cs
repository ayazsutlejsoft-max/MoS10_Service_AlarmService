using FlexiBarStub4.barcommadapter;
using System.IO.Ports;
using static FlexiBarStub4.flexibar.pmscommadapter.PmsConfig;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
	public interface PmsAdapter : Adapter<PmsMesg,PmsConfig>
    {
		Protocol Mode { set; get; }
        SerialPort SrlPrtCnfg { set; get; }

        PmsCommQueue PmsComQue { set; get; }
    }

}