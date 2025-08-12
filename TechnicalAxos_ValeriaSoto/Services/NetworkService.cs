using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalAxos_ValeriaSoto.Services
{
    public class NetworkService : INetworkService
    {
        public bool IsConnected => Connectivity.Current.NetworkAccess==NetworkAccess.Internet;

        public event EventHandler<bool> ConnectivityChanged;

        public NetworkService()
        {
            Connectivity.Current.ConnectivityChanged+= Connectivity_Changed;
        }

        private void Connectivity_Changed(object? sender, ConnectivityChangedEventArgs e)
        {
            var connected = e.NetworkAccess == NetworkAccess.Internet;
            ConnectivityChanged?.Invoke(this, connected);
        }
    }
}
