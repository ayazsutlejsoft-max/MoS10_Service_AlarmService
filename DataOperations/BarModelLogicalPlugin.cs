using FlexiBarStub4.utility;
using NTPS5.BsnsOps.BarEventsOps;
using NTPS5.BsnsOps.Model;
using NTPS5.BsnsOps.Model.Events;

namespace FlexiBarStub4.DataOperations
{
    public class BarMdlLogcalPlugin
    {
        private BarOps barOps;
        private BarModelLogicalPlugin aLgclPlugin;
        public BarModelLogicalPlugin getLogicalPluginInfoForBar(string pBarid, int GipN, int GipA)
        {
            barOps = new(Helper.getConfig());
            aLgclPlugin = barOps.GetLogicalPluginInfoFrBarId(pBarid, GipN, GipA);

            return aLgclPlugin;
        }

        public List<BarModelLogicalPlugin> GetIrShlfPluginInfo(string pBarID)
        {
            List<BarModelLogicalPlugin> rlstIrShlf = new();
            barOps = new(Helper.getConfig());
            try
            {
                List<BarModelLogicalPlugin> allList = barOps.GetAllLogicalPluginInfoFrBarId(pBarID);
                if (allList.Count > 0)
                {
                    rlstIrShlf = allList.Where(w => w.BarLogPlgn_PluginType == "irShelfPlugin").ToList();
                }
            }
            catch(Exception ex)
            {
                rlstIrShlf = new List<BarModelLogicalPlugin>();
            }
            return rlstIrShlf;
        }

        // returns an int array of the form [x,y] where x is in range 0..width-1 and and y is in range
        // 0..depth-1
        public int[] getSensorXY(int pSensorN, BarModelLogicalPlugin pIrShlfObj)
        {
            int[] result = new int[] { -1, -1 };
            int width = Convert.ToInt32(pIrShlfObj.BarLogPgn_Width);
            int depth = Convert.ToInt32(pIrShlfObj.BarLogPgn_Depth);
            if (pSensorN <= 0 || pSensorN > width * depth)
            {
                return result;
            }
            int x = (pSensorN - 1) / depth;
            int y = depth - (pSensorN - 1) % depth - 1;
            result[0] = x;
            result[1] = y;
            return result;
        }
    }
}
