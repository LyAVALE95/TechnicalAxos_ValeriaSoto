using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TechnicalAxos_ValeriaSoto.Services;

namespace TechnicalAxos_ValeriaSoto.ViewModels
{
    public class BaseViewModel:INotifyPropertyChanged
    {
        public BaseViewModel(INetworkService networkService, IAppInfoService appInfoService)
        {
            _networkService = networkService;

            /*
             * This Base Class is useful to apply the Network and PackageName Configuration over other classes
                Link the Action of Connectivity Changed and PackageName [One Time Binding]
             */
            PackageName = appInfoService.PackageName;
                //Microsoft.Maui.ApplicationModel.AppInfo.PackageName;
            _networkService.ConnectivityChanged += OnConnectivityChanged;
            IsConnected = _networkService.IsConnected;
        }

        #region Variables
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        
        protected INetworkService _networkService;
        #endregion
        #region Properties
        private string _packageName;
        public string PackageName
        {
            get => _packageName;
            private set
            {
                _packageName = value;
                OnPropertyChanged();
            }
        }

        private bool _isConnected;
        public bool IsConnected
        {
            get => _isConnected;
            protected set
            {
                if (_isConnected == value) return;
                _isConnected = value;
                OnPropertyChanged();
            }
        }

        public string IsConnectedLabel => IsConnected? "Connected" : "Please connect to Internet";

        public string ConnectedBackColor => IsConnected ? "#BACC81" : "#CC9381";
        #endregion

        #region Methods
        private void OnConnectivityChanged(object sender, bool connected)
        {
            IsConnected = connected;
        }
        #endregion
    }
}
