using CMSTestConsoleApp.PLC.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace CMSTestConsoleApp.CMS
{
    public class CMSClient
    {
        private IPLCClient _pLCClient;
        private static ILog _log = LogManager.GetLogger(typeof(CMSClient));


        #region Properties

        private CMSState _state;

        public CMSState State
        {
            get { return _state; }
            private set 
            {
                if (_state != value)
                {
                    if(_state == CMSState.Offline && value == CMSState.Online)
                    {
                        _log.InfoFormat("Connection to CMS successfully reestablished");
                    }
                    else if(value == CMSState.Offline)
                    {
                        _log.InfoFormat("Connection to CMS lost or CMS down!");
                    }
                    _state = value;
                    OnCMSStateChanged(_state);
                }               
            }
        }

        private string _version = string.Empty;
        public string Version
        {
            get { return _version; }
            private set { _version = value; }
        }

        #endregion

        #region Constructor and Methods

        public CMSClient(IPLCClient pLCClient)
        {
            this._pLCClient = pLCClient;
        }

        public void Startup()
        {
            _log.InfoFormat("CMS Client: Startup");
            if(_pLCClient != null)
            {
                bool success = _pLCClient.Startup();

                if(success)
                {
                    IPLCChannel initDone = _pLCClient.CreateChannel("MainProgram.InitDone",false);
                    if(initDone != null)
                    {
                        bool initDoneResult = (bool)initDone.Read();
                        if(initDoneResult)
                        {
                            ConnectToPLC();
                            State = CMSState.Online;
                        }
                        else
                        {
                            State = CMSState.Offline;
                            throw new Exception("PLC not initialized");
                        }
                    }
                    else
                    {
                        State = CMSState.Offline;
                        throw new Exception("No CMS PLC found");
                    }
                }
                else
                {
                    State= CMSState.Offline;
                    throw new Exception("PLC Connection failed");
                }
            }
            else
            {
                State = CMSState.Offline;
                throw new Exception("No PLC object");
            }
            _log.InfoFormat("CMS Client: startup finished");
        }

        private void ConnectToPLC()
        {
            try
            {
                IPLCChannel cmsVersion = _pLCClient.CreateChannel("VersionsLegende.Version", false);
                object objVersion = cmsVersion.Read();

                if (objVersion != null && objVersion is string)
                {
                    _version = objVersion.ToString();
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

        #endregion

        #region Event Handler
        public delegate void CMSStateChangedDelegate(CMSState state);

        public event CMSStateChangedDelegate CMSStateChanged = null;
        private void OnCMSStateChanged(CMSState state)
        {
            if (CMSStateChanged != null)
                CMSStateChanged(state);
        } 
        #endregion
    }
}
