using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using static CMS_TESTING_APP.Models.PLC.Services.Delegates;
using TwinCAT.Ads;

namespace CMS_TESTING_APP.Models.PLC.Services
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
