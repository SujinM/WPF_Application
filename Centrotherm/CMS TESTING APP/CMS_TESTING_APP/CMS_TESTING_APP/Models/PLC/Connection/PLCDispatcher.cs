using CMS_TESTING_APP.Models.PLC.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CMS_TESTING_APP.Models.PLC.Services.Delegates;
using TwinCAT.Ads;

namespace CMS_TESTING_APP.Models.PLC.Connection
{
    internal class PLCDispatcher : IPLCClient, IDisposable
    {

        #region Private Fields

        private string _netID;
        private int _port;
        private int _cycleTime;

        private SortedDictionary<string, PLCChannel> _channelsByName = new SortedDictionary<string, PLCChannel>();
        private SortedDictionary<string, PLCChannel> _channelsByNameAndCycleTime = new SortedDictionary<string, PLCChannel>();

        private List<PLCConnection> _connections = new List<PLCConnection>();
        private PLCConnection _latestConnection;

        #endregion

        #region Properties

        public TcAdsSymbolInfoLoader SymbolLoader
        {
            get
            {
                PLCConnection connection = _connections.FirstOrDefault();
                return connection == null ? null : connection.SymbolLoader;
            }
        }

        public PLCState State
        {
            get
            {
                PLCConnection connection = _connections.FirstOrDefault();
                return connection == null ? PLCState.Undefined : connection.State;
            }
        }

        public string NetID
        {
            get
            {
                return _netID;
            }
        }

        public int Port
        {
            get
            {
                return _port;
            }
        }


        #endregion

        #region Events
        public event PLCSymbolChangedEventHandler PLCSymbolChanged;
        private void OnPLCSymbolChanged(string symbolName, object newValue, long timeStamp)
        {
            if (PLCSymbolChanged != null)
            {
                PLCSymbolChanged(this, new PLCSymbolChangedEventArgs(symbolName, newValue, timeStamp));
            }
        }

        public event PLCStateChangedEventHandler PLCStateChanged;
        private void OnPLCStateChanged(PLCState state)
        {
            if (PLCStateChanged != null)
            {
                PLCStateChanged(this, new PLCStateChangedEventArgs(state));
            }
        }
        #endregion

        #region Constructor and Public Methods

        public PLCDispatcher(string netID, int port, int cycleTime)
        {
            this._netID = netID;
            this._port = port;
            this._cycleTime = cycleTime;
        }
        public IPLCChannel CreateChannel(string symbolName, bool notification)
        {
            PLCChannel result = null;

            symbolName = symbolName.ToUpperInvariant();

            if (_channelsByName.ContainsKey(symbolName))
            {
                return _channelsByName[symbolName];
            }

            if (_latestConnection.ChannelCount == 559)
            {
                _latestConnection = new PLCConnection(this._netID, this._port, this._cycleTime);
                _connections.Add(_latestConnection);
                _latestConnection.PLCSymbolChanged += new PLCSymbolChangedEventHandler(PLCConnection_PLCSymbolChanged);
            }

            result = _latestConnection.CreatePLCChannel(symbolName, notification, _cycleTime);

            if (result != null)
            {
                _channelsByName.Add(symbolName, result);
            }
            return result;
        }

        public IPLCChannel CreateChannel(string symbolName, bool notification, int cycleTime)
        {
            PLCChannel result = null;

            symbolName = symbolName.ToUpperInvariant();

            string key = symbolName + ";" + cycleTime;

            if (_channelsByNameAndCycleTime.ContainsKey(key))
            {
                return (_channelsByNameAndCycleTime[key]);
            }

            if (_latestConnection.ChannelCount == 599)
            {
                _latestConnection = new PLCConnection(this._netID, this._port, this._cycleTime);
                _connections.Add(_latestConnection);
                _latestConnection.PLCSymbolChanged += new PLCSymbolChangedEventHandler(PLCConnection_PLCSymbolChanged);
            }
            result = _latestConnection.CreatePLCChannel(symbolName, notification, cycleTime);
            if (result != null)
            {
                _channelsByNameAndCycleTime.Add(key, result);
            }
            return result;
        }

        public void Dispose()
        {
            foreach (PLCConnection connection in _connections)
            {
                connection.Dispose();
            }
        }

        public List<string> GetAllRegisteredPLCSymbols()
        {
            List<string> result = new List<string>();
            result.AddRange(_channelsByName.Keys);

            string[] part;
            foreach (string key in _channelsByNameAndCycleTime.Keys)
            {
                part = key.Split(';');
                if (!result.Contains(part[0]))
                {
                    result.Add(part[0]);
                }
            }
            return result;
        }

        public IPLCChannel GetChannel(string symbolName)
        {
            PLCChannel result = null;

            symbolName = symbolName.ToUpperInvariant();

            if (_channelsByName.ContainsKey(symbolName))
            {
                result = _channelsByName[symbolName];
            }
            return result;
        }

        public IPLCChannel GetChannel(string symbolName, int cycleTime)
        {
            PLCChannel result = null;

            symbolName = symbolName.ToUpperInvariant();

            string key = symbolName + ";" + cycleTime;

            if (_channelsByNameAndCycleTime.ContainsKey(key))
            {
                result = _channelsByNameAndCycleTime[key];
            }
            return result;
        }

        public void RecreateInterface()
        {
            foreach (PLCConnection connection in _connections)
            {
                connection.RecreateInterface();
            }
        }

        public void RefreshInterface()
        {
            foreach (PLCConnection connection in _connections)
            {
                connection.RefreshInterface();
            }
        }

        public bool Startup(uint waitTimeout = 0)
        {
            _latestConnection = new PLCConnection(_netID, _port, _cycleTime, waitTimeout);
            _connections.Add(_latestConnection);

            _latestConnection.PLCStateChanged += new PLCConnection.PLCStateChangedDelegate(PLCConnection_PLCStateChanged);
            OnPLCStateChanged(_latestConnection.State);
            _latestConnection.PLCSymbolChanged += new PLCSymbolChangedEventHandler(PLCConnection_PLCSymbolChanged);

            return _latestConnection.State != PLCState.Disconnected;
        }

        #endregion

        #region Event Handlers
        private void PLCConnection_PLCSymbolChanged(object sender, PLCSymbolChangedEventArgs e)
        {
            OnPLCSymbolChanged(e.SymbolName, e.NewValue, e.TimeStamp);
        }

        private void PLCConnection_PLCStateChanged(PLCState state)
        {
            OnPLCStateChanged(state);
        }
        #endregion
    }
}
