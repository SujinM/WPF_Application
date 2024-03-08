using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;
using TwinCAT.Ads;

namespace CMSTestConsoleApp.PLC.Services
{
    [ServiceContract]
    public interface IPLCChannel
    {
        event PLCSymbolChangedEventHandler PLCSymbolChanged;

        TcAdsSymbolInfo Symbol { get; }

        object Value
        {
            [OperationContract]
            get;
        }

        [OperationContract]
        object Read();

        [OperationContract]
        bool Write(object v);

        [OperationContract]
        void Refresh();

        [OperationContract]
        void Close();
    }
}
