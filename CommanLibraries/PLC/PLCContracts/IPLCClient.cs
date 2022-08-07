using System;
using System.Collections.Generic;
using System.ServiceModel;
using TwinCAT.Ads;

namespace gui.git.PLCContracts
{
    [ServiceContract]
    public interface IPLCClient
    {
        event PLCSymbolChangedEventHandler PLCSymbolChanged;
        event PLCStateChangedEventHandler PLCStateChanged;

        _PLCConnectionState State
        {
            [OperationContract]
            get;
        }

        TcAdsSymbolInfoLoader SymbolLoader
        {
            get;
        }

        string NetID
        {
            get;
        }

        int Port
        {
            get;
        }

        /// <summary>
        /// Create new PLC channel with default cycle time.
        /// </summary>
        /// <param name="symbolName">ADS symbol name</param>
        /// <param name="withNotification">If the notification event should be registerd imediately</param>
        /// <returns>The newly created channel or NULL if the symbol was not found</returns>
        IPLCChannel CreatePLCChannel(string symbolName, bool withNotification);

        /// <summary>
        /// Create new PLC Channel
        /// </summary>
        /// <param name="symbolNmae">ADS Symbol Name.</param>
        /// <param name="withNotification">If the notification event should be registerd immediately</param>
        /// <param name="cycleTime">The notification cycle time in millisecond for this channel</param>
        /// <returns>The newly created channel or NULL if symbol was not found</returns>
        IPLCChannel CreatePLCChannel(string symbolNmae, bool withNotification, int cycleTime);

        /// <summary>
        /// Return an existing PLC Channel
        /// </summary>
        /// <param name="symbolName">THe ADS symbol Name</param>
        /// <returns>The existing channel or NULL if the channel does not already exist</returns>
        IPLCChannel GetPLCChannel(string symbolName);

        /// <summary>
        /// Returns an existing PLC Channel
        /// </summary>
        /// <param name="symbolName">The ADS symbol name</param>
        /// <param name="cycleTime">The notification cycle time</param>
        /// <returns>The existing channel or NULL if the channel does not already exists</returns>
        IPLCChannel GetPLCChannel(string symbolName, int cycleTime);

        /// <summary>
        /// Returns a list with symbols name of all registerd PLC channels.
        /// </summary>
        /// <returns></returns>
        List<string> GetAllRegisteredPLCSymbols();

        /// <summary>
        /// Opens a connection to the PLC
        /// </summary>
        /// <param name="waitTimeout">Wait time in seconds</param>
        /// <returns></returns>
        bool Startup(uint waitTimeout = 0);

        void RecreateInerface();

        void RefreshInterface();

        void Dispose();
    }
}
