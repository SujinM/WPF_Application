using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gui.git.PLCContracts
{
    public class PLCSymbolChangedEventArgs : EventArgs
    {
        public string SymbolNmae { get; private set; }
        public object NewValue { get; private set; }
        public long TimeStamp { get; private set; }
        public PLCSymbolChangedEventArgs(string symbolName,object newValue,long timeStamp)
        {
            SymbolNmae = symbolName;
            NewValue = newValue;
            TimeStamp = timeStamp;
        }
    }

    public delegate void PLCSymbolChangedEventHandler(object sender, PLCSymbolChangedEventArgs e);


    public class PLCStateChangedEventArgs : EventArgs
    {
        public _PLCConnectionState State { get; private set; }
        public PLCStateChangedEventArgs(_PLCConnectionState state)
        {
            State = state;
        }
    }

    public delegate void PLCStateChangedEventHandler(object sender, PLCStateChangedEventArgs e);


    public class CommandStateChangedEventArgs : EventArgs
    {
        public int UserInfo { get; private set; }
        public CommandStateChangedEventArgs(int userInfo)
        {
            UserInfo = userInfo;
        }
    }

    public delegate void CommandStateChangedEventHandler(object sender, CommandStateChangedEventArgs e);
}
