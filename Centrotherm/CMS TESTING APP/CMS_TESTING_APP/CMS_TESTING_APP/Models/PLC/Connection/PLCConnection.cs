using CMS_TESTING_APP.Models.PLC.Services;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMS_TESTING_APP.Models.PLC.Services.Delegates;
using TwinCAT.Ads;

namespace CMS_TESTING_APP.Models.PLC.Connection
{
    internal class PLCConnection : IDisposable
    {

        #region Private Fields
        private static ILog _log = LogManager.GetLogger(typeof(PLCConnection));

        private string _netID;
        private int _port;
        private int _cycleTime;

        private TcAdsClient _adsClient;

        private PLCState _state = PLCState.Undefined;

        private SortedDictionary<string, PLCChannel> _channels = new SortedDictionary<string, PLCChannel>();

        private bool _disposed = false;

        #endregion

        #region Properties

        public TcAdsSymbolInfoLoader SymbolLoader { get; private set; }

        public PLCState State
        {
            get
            {
                return _state;
            }
        }

        public int ChannelCount
        {
            get
            {
                return _channels.Count;
            }
        }
        #endregion

        #region Events

        public delegate void PLCStateChangedDelegate(PLCState state);
        public event PLCStateChangedDelegate PLCStateChanged = null;
        private void OnPLCStateChanged(PLCState state)
        {
            if (PLCStateChanged != null)
            {
                PLCStateChanged(state);
            }
        }

        public event PLCSymbolChangedEventHandler PLCSymbolChanged = null;
        private void OnPLCSymbolChanged(string symbol, object newValue, long timeStamp)
        {
            if (PLCSymbolChanged != null)
            {
                PLCSymbolChanged(this, new PLCSymbolChangedEventArgs(symbol, newValue, timeStamp));
            }
        }

        #endregion

        #region Constructor and Public Methods

        public PLCConnection(string netID, int port, int cycleTime, uint waitTimeout = 0)
        {
            this._netID = netID;
            this._port = port;
            this._cycleTime = cycleTime;

            if (waitTimeout == 0)
            {
                Connect();
            }
            else
            {
                Connect(waitTimeout);
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        #endregion

        #region Private methods

        private void Connect(uint waitTimeout)
        {
            _adsClient = new TcAdsClient();
            // Needed if the constructor is called from a different thread than the main thread,
            // otherwise no events from the ADS client will come through
            _adsClient.Synchronize = false;

            SubscribeEvents();

            uint cnt = 0;
            while (cnt < waitTimeout)
            {
                try
                {
                    if (!String.IsNullOrEmpty(_netID))
                    {
                        _adsClient.Connect(_netID, _port);
                    }
                    else
                    {
                        _adsClient.Connect(_port);
                    }
                    break;
                }
                catch (Exception ex)
                {
                    AdsErrorException adsEx = ex as AdsErrorException;
                    if (adsEx != null &&
                        (adsEx.ErrorCode == AdsErrorCode.DeviceNotReady ||
                         adsEx.ErrorCode == AdsErrorCode.PortDisabled ||
                         adsEx.ErrorCode == AdsErrorCode.PortNotConnected ||
                         adsEx.ErrorCode == AdsErrorCode.ClientSyncTimeOut))
                    {
                        ++cnt;
                        System.Threading.Thread.Sleep(1000);
                        if (cnt > waitTimeout)
                        {
                            throw new AdsErrorException(string.Format("Wait timed out due to ADS error: {0}", adsEx.Message), adsEx.ErrorCode);
                        }
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        private void Connect()
        {
            _adsClient = new TcAdsClient();
            // Needed if the constructor is called from a different thread than the main thread,
            // otherwise no events from the ADS client will come through
            _adsClient.Synchronize = false;

            SubscribeEvents();

            try
            {
                if (!String.IsNullOrEmpty(_netID))
                {
                    _adsClient.Connect(_netID, _port);
                }
                else
                {
                    _adsClient.Connect(_port);
                }

                SymbolLoader = _adsClient.CreateSymbolInfoLoader();

                StateInfo state = _adsClient.ReadState();
                adsClient_AdsStateChanged(this, new AdsStateChangedEventArgs(state));
            }
            catch (Exception ex)
            {
                // Set state to disconnected
                _state = PLCState.Disconnected;
                OnPLCStateChanged(_state);

                _log.Error("Connect", ex);
            }
        }

        private void SubscribeEvents()
        {
            if (_adsClient != null)
            {
                _adsClient.AdsStateChanged += new AdsStateChangedEventHandler(adsClient_AdsStateChanged);
                _adsClient.AmsRouterNotification += new AmsRouterNotificationEventHandler(adsClient_AmsRouterNotification);
            }
        }

        private void UnsubscribeEvents()
        {
            if (_adsClient != null)
            {
                _adsClient.AdsStateChanged -= new AdsStateChangedEventHandler(adsClient_AdsStateChanged);
                _adsClient.AmsRouterNotification -= new AmsRouterNotificationEventHandler(adsClient_AmsRouterNotification);
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) { return; }

            if (disposing)
            {
                UnsubscribeEvents();

                if (_state == PLCState.Running || _state == PLCState.Stopped)
                {
                    foreach (PLCChannel channel in _channels.Values)
                    {
                        channel.Dispose();
                    }
                    _adsClient = null;
                }
                _disposed = true;
            }
        }

        public PLCChannel CreatePLCChannel(string symbolName, bool withNotification, int cycleTime)
        {
            PLCChannel result = null;
            string key = symbolName + ";" + cycleTime;
            if (_channels.ContainsKey(key))
            {
                return _channels[key];
            }

            if (_state != PLCState.Disconnected)
            {
                try
                {
                    TcAdsSymbolInfo symbol = SymbolLoader.FindSymbol(symbolName);

                    if (symbol != null)
                    {
                        result = new PLCChannel(_adsClient, symbol, cycleTime, withNotification);

                        if (withNotification)
                        {
                            result.PLCSymbolChanged += new PLCSymbolChangedEventHandler(channel_PLCSymbolChanged);
                        }
                        _channels.Add(key, result);
                    }
                    else
                    {
                        _log.ErrorFormat("Unknown PLC symbol: " + symbolName);
                    }
                }
                catch (Exception)
                {
                    _state = PLCState.Disconnected;
                    OnPLCStateChanged(_state);
                    throw;
                }
            }
            return result;
        }

        public void RefreshInterface()
        {
            foreach (PLCChannel channel in _channels.Values)
            {
                channel.Refresh();
            }
        }

        public void RecreateInterface()
        {
            try
            {
                // Create new connection
                Connect();

                // Dispose channel handles & refresh notification events
                foreach (PLCChannel channel in _channels.Values)
                {
                    channel.Dispose();

                    if (channel.WithNotification)
                    {
                        channel.PLCSymbolChanged += new PLCSymbolChangedEventHandler(channel_PLCSymbolChanged);
                        channel.Refresh();
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Error("RecreateInterface", ex);
            }
        }

        #endregion

        #region Event Handler

        private void channel_PLCSymbolChanged(object sender, PLCSymbolChangedEventArgs e)
        {
            OnPLCSymbolChanged(e.SymbolName, e.NewValue, e.TimeStamp);
        }

        private void adsClient_AdsStateChanged(object sender, AdsStateChangedEventArgs e)
        {
            if (e.State.AdsState == AdsState.Run)
            {
                _state = PLCState.Running;
            }
            else if (e.State.AdsState == AdsState.Stop)
            {
                _state = PLCState.Stopped;
            }
            else
            {
                _state = PLCState.Undefined;
            }

            OnPLCStateChanged(_state);
        }

        private void adsClient_AmsRouterNotification(object sender, AmsRouterNotificationEventArgs e)
        {
            if (e.State == AmsRouterState.Stop || e.State == AmsRouterState.Removed)
            {
                _state = PLCState.Disconnected;
            }
            else if (e.State == AmsRouterState.Start && _state == PLCState.Disconnected)
            {
                // Recreate connection after router restart (does not work with TC3 because router notification is missing on restart)
                RecreateInterface();
            }

            OnPLCStateChanged(_state);
        }

        #endregion   

    }
}
