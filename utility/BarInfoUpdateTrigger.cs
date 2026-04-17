using FlexiBarStub4.DataOperations;
using S5NTP.ErrorPublisher;
using System.Configuration;
using System.Data;
using System.Globalization;

namespace FlexiBarStub4.utility
{
    public static class BarInfoUpdateTrigger
    {
        private static Timer stateTimer;
        public static async Task taskUpdateBarInfo()
        {
            await Task.Factory.StartNew(() => {  runUpdateBarInfo(); }, TaskCreationOptions.LongRunning);
        }

        private static void runUpdateBarInfo()
        {

            var autoEvent = new AutoResetEvent(false);
            stateTimer = new Timer(CheckStatus, autoEvent, 0, 20000);
            autoEvent.WaitOne();
        }

        private static void CheckStatus(Object stateInfo)
        {
            AutoResetEvent autoEvent = (AutoResetEvent)stateInfo;
            Device.updateAllMyBars();
        }
    }
}
