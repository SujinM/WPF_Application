using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_TESTING_APP.Models.PLC.Services
{
    public class Delegates
    {
        public delegate void PLCStateChangedEventHandler(object sender, PLCStateChangedEventArgs e);
        public class PLCStateChangedEventArgs : EventArgs
        {
            public PLCState State { get; private set; }
            public PLCStateChangedEventArgs(PLCState state)
            {
                State = state;
            }
        }

        public delegate void PLCSymbolChangedEventHandler(object sender, PLCSymbolChangedEventArgs e);

        public class PLCSymbolChangedEventArgs : EventArgs
        {
            public string SymbolName { get; private set; }
            public object NewValue { get; private set; }
            public long TimeStamp { get; private set; }

            public PLCSymbolChangedEventArgs(string symbolName, object newValue, long timeStamp)
            {
                SymbolName = symbolName;
                NewValue = newValue;
                TimeStamp = timeStamp;
            }
        }
    }
}
