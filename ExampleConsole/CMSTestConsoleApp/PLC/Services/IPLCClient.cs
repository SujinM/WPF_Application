using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ServiceModel;
using TwinCAT.Ads;
using System.Threading.Tasks;
using System.Runtime.Remoting.Channels;

namespace CMSTestConsoleApp.PLC.Services
{
    [ServiceContract]
    public interface IPLCClient
    {
        event PLCSymbolChangedEventHandler PLCSymbolChanged;
        event PLCStateChangedEventHandler PLCStateChanged;

        PLCState State
        {
            [OperationContract]
            get;
        }

        TcAdsSymbolInfoLoader SymbolLoader
        {
            get;
        }

        string NetID { get; }
        int Port { get; }

        IPLCChannel CreateChannel(string symbolName, bool notification);
        IPLCChannel CreateChannel(string symbolName, bool notification, int cycleTime);
        IPLCChannel GetChannel(string symbolName);
        IPLCChannel GetChannel(string symbolName, int cycleTime);

        List<string> GetAllRegisteredPLCSymbols();
        bool Startup(uint waitTimeout = 0);
        void RecreateInterface();
        void RefreshInterface();
        void Dispose();
    }
}
