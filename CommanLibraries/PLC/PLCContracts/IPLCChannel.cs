using System.ServiceModel;
using TwinCAT.Ads;


namespace gui.git.PLCContracts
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
        void Dispose();

    }
}
