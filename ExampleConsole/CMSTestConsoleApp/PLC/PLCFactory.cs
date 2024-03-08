using CMSTestConsoleApp.PLC.Connection;
using CMSTestConsoleApp.PLC.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMSTestConsoleApp.PLC
{
    public class PLCFactory
    {
        public static IPLCClient CreatePLCClient(string netID, int port, int cycleTime)
        {
            return new PLCDispatcher(netID, port, cycleTime);
        }
    }
}
