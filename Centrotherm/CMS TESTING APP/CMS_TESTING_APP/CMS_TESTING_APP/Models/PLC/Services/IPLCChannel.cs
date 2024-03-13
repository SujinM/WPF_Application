using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMS_TESTING_APP.Models.PLC.Services.Delegates;
using TwinCAT.Ads;
using System.ServiceModel;

namespace CMS_TESTING_APP.Models.PLC.Services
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
