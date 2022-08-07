using gui.git.PLCContracts;

namespace gui.git.PLC
{
    public class PLCFactory
    {
        public static IPLCClient CreatePLCClient(string netID, int port, int cycleTime)
        {
            return new PlcDispatcher(netID, port, cycleTime);
        }
    }
}
