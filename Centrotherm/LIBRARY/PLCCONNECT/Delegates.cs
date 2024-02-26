using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace centrotherm.SSC.PLCCONNECT
{
    public delegate void ConnectionHandler(object sender, PLCStateChangedEventArgs e);
    public class PLCStateChangedEventArgs : EventArgs
    {
        public PLCState State { get; private set; }
        public PLCStateChangedEventArgs(PLCState state)
        {
            State = state;
        }
    }
}
