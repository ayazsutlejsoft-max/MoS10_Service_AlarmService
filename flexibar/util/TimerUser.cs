using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.flexibar.util
{
    public interface TimerUser
        {
            /**
            * This is called by Timers when the timer with this timerId expires.
            * @param timerId the identifier of the timer, as given by <code>startTimer()</code>.
            * @param obj the object originally passed to <code>startTimer()</code>.
            */
            public void timerExpired(int timerId, Object obj);
        }
}
