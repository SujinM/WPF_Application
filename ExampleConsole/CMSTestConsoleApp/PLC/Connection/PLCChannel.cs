using CMSTestConsoleApp.PLC.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinCAT.Ads;
using TwinCAT.Ads.TypeSystem;
using log4net;
using log4net.Repository.Hierarchy;
using TwinCAT.TypeSystem;
using System.Net.Sockets;

namespace CMSTestConsoleApp.PLC.Connection
{
    public class PLCChannel : IPLCChannel
    {
        #region Private Fields

        private static ILog _log = LogManager.GetLogger(typeof(PLCChannel));

        private long _timeStamp;
        private int? _notificationHandle = null;
        private int? _readwriteHandle = null;
        private Type _type;
        private TcAdsClient _adsClient;
        private TcAdsSymbolInfo _symbol;
        private int _cycleTime = 1;
        private event PLCSymbolChangedEventHandler _plcSymbolChanged;

        #endregion

        #region Properties

        public TcAdsSymbolInfo Symbol
        {
            get
            {
                return _symbol;
            }
        }

        public object Value
        {
            get; private set;
        }

        public bool WithNotification { get; private set; }


        public int ReadWriteHandle
        {
            get
            {
                if (_readwriteHandle == null)
                {
                    _readwriteHandle = _adsClient.CreateVariableHandle(_symbol.Name);
                }
                return (int)_readwriteHandle;
            }
        }

        #endregion

        #region Events

        public event PLCSymbolChangedEventHandler PLCSymbolChanged
        {
            add
            {
                if(_type != null && (_type.IsPrimitive || _type == typeof(string)))
                {
                    if(_notificationHandle == null)
                    {
                        if(_type == typeof(string))
                        {
                            int[] args = new int[1];
                            args[0] = _symbol.Size;
                            _notificationHandle = _adsClient.AddDeviceNotificationEx(_symbol.Name, AdsTransMode.OnChange,_cycleTime,0,0,_type,args);
                        }
                        else
                        {
                            _notificationHandle = _adsClient.AddDeviceNotificationEx(_symbol.Name, AdsTransMode.OnChange, _cycleTime, 0, 0, _type);
                        }
                    }
                    _plcSymbolChanged += value;
                }
            }

            remove
            {
                _plcSymbolChanged -= value;
                if(_plcSymbolChanged == null && _notificationHandle != null)
                {
                    try
                    {
                        _adsClient.DeleteDeviceNotification((int)_notificationHandle);
                    }
                    catch { }
                    _notificationHandle= null;
                }
            }
        }

        #endregion

        #region Constructor and Methods

        internal PLCChannel(TcAdsClient tcAdsClient, TcAdsSymbolInfo tcAdsSymbolInfo, int cycleTime, bool withNotification)
        {
            this._adsClient = tcAdsClient;
            this._symbol = tcAdsSymbolInfo;
            this._cycleTime = cycleTime;
            WithNotification = withNotification;

            _type = PLCHelper.ConvertAdsType(tcAdsSymbolInfo);
        }

        public void Close()
        {
            if(_notificationHandle != null)
            {
                try
                {
                    _adsClient.DeleteDeviceNotification((int)_notificationHandle);
                }
                catch { }
                _notificationHandle= null;
            }
            if(_readwriteHandle != null)
            {
                try
                {
                    _adsClient.DeleteVariableHandle((int)_readwriteHandle);
                }
                catch { }
                _readwriteHandle= null;
            }
        }

        public object Read()
        {
            try
            {
                if(_type == typeof(string))
                {
                    int[] args = new int[1];
                    args[0] = _symbol.Size;
                    Value = Convert.ChangeType(_adsClient.ReadAny(ReadWriteHandle, _type, args), _type);
                }
                else if(_type == typeof(DateTime)) 
                {
                    AdsStream stream = new AdsStream(4);
                    AdsBinaryReader reader = new AdsBinaryReader(stream);
                    _adsClient.Read(ReadWriteHandle, stream);
                    Value = reader.ReadPlcDATEOnly();
                }
                else if (_type == typeof(TimeSpan))
                {
                    AdsStream stream = new AdsStream(4);
                    AdsBinaryReader reader = new AdsBinaryReader(stream);
                    _adsClient.Read(ReadWriteHandle, stream);
                    Value = reader.ReadPlcTIME();
                }
                else if ( _type != null)
                {
                    if (_type.IsPrimitive)
                    {
                        Value = Convert.ChangeType(_adsClient.ReadAny(ReadWriteHandle, _type), _type);
                    }
                    else
                    {
                        AdsStream adsStream = new AdsStream(_symbol.Size);
                        int byteRead = _adsClient.Read(ReadWriteHandle, adsStream);
                        if(byteRead == _symbol.Size)
                        {
                            Value = adsStream;
                        }
                    }
                }
                return Value;
            }
            catch (Exception ex)
            {
                _log.ErrorFormat("Reading failed for {0}: {1}", _symbol.Name, ex.Message);
                return Value;
            }
        }

        public void Refresh()
        {
            if(Value == null)
            {
                Read();
            }

            if(Value != null)
            {
                OnPLCSymbolChanged(_symbol.Name, Value, _timeStamp);
            }
        }

        public bool Write(object data)
        {
            try
            {
                if (data != null)
                {
                    if (data.GetType() != _type)
                    {
                        data = Convert.ChangeType(data, _type);
                    }

                    if (_type == typeof(string))
                    {
                        int[] args = new int[1];
                        args[0] = _symbol.Size;
                        _adsClient.WriteAny(ReadWriteHandle, data, args);
                    }
                    else if (_type == typeof(DateTime))
                    {
                        AdsStream stream = new AdsStream(4);
                        AdsBinaryWriter writer = new AdsBinaryWriter(stream);
                        writer.WritePlcDATE((DateTime)data);
                        _adsClient.Write(ReadWriteHandle, stream);
                    }
                    else if (_type == typeof(TimeSpan))
                    {
                        AdsStream stream = new AdsStream(4);
                        AdsBinaryWriter writer = new AdsBinaryWriter(stream);
                        writer.WritePlcTIME((TimeSpan)data);
                        _adsClient.Write(ReadWriteHandle, stream);
                    }
                    else
                    {
                        _adsClient.WriteAny(ReadWriteHandle, data);
                    }

                    Read();
                }
            }
            catch (Exception ex)
            {
                _log.ErrorFormat("Writing failed for {0}: {1}", _symbol.Name, ex.Message);
                return false;
            }

            return true;
        }

        private void OnPLCSymbolChanged(string symbol, object data, long timeStamp)
        {
            if (_plcSymbolChanged != null)
            {
                _plcSymbolChanged(this, new PLCSymbolChangedEventArgs(symbol, data, timeStamp));
            }
        }

        public void Dispose()
        {
            if (_notificationHandle != null)
            {
                try
                {
                    _adsClient.DeleteDeviceNotification((int)_notificationHandle);
                }
                catch
                {
                }
                _notificationHandle = null;
            }

            if (_readwriteHandle != null)
            {
                try
                {
                    _adsClient.DeleteVariableHandle((int)_readwriteHandle);
                }
                catch
                {
                    // Handle not registered => nothing to do
                }
                _readwriteHandle = null;
            }
        }

        #endregion

        #region Event Handlers

        private void OnAdsNotificationEx(object sender, AdsNotificationExEventArgs e) 
        {
            Value = e.Value;
            _timeStamp = e.TimeStamp;
            OnPLCSymbolChanged(_symbol.Name, e.Value, e.TimeStamp);
        }
        #endregion
    }
}
