using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using TwinCAT.Ads;

namespace centrotherm.SSC.PLCCONNECT
{
    [ServiceContract]
    public interface IClientService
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

        string NetID {  get; }

        int Port { get; }

        IChannelService CreateChannel(string symbolName, bool notification);
        IChannelService CreateChannel(string symbolName, bool notification, int cycleTime);
        IChannelService GetChannel(string symbolName);

    }
}
