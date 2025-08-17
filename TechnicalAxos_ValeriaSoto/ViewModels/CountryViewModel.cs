using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TechnicalAxos_ValeriaSoto.Models;
using TechnicalAxos_ValeriaSoto.Services;

namespace TechnicalAxos_ValeriaSoto.ViewModels
{
    public class CountryViewModel:BaseViewModel
    {
        #region Variables
        private readonly ICountryService _IcountryService;
        public ObservableCollection<CountryListItem> Countries { get; } = new ObservableCollection<CountryListItem>();
        public ICommand LoadCountriesCommand { get; }
        #endregion

        public CountryViewModel(INetworkService networkService, ICountryService countryService, IAppInfoService appInfoService)
            : base(networkService, appInfoService)
        {
            _IcountryService = countryService;            
            Countries = new ObservableCollection<CountryListItem>() { new CountryListItem() { Name = "Please Wait to response..." } };
        }       
        public async Task LoadCountries()
        {
            await Task.Run(async () => { await LoadAsync(); });
        }

        #region Methods
        private async Task LoadAsync()
        {
            if (!IsConnected) return;

            var list = await _IcountryService.GetCountriesAll();
            Countries.Clear();
            foreach (var c in list.OrderBy(c => c.name.official))
                Countries.Add(new CountryListItem() { Name = c.name.common, Official = c.name.official, Picture = c.flags.png!=string.Empty? ImageSource.FromUri(new Uri(c.flags.png)) : ImageSource.FromFile("empty_image.png") });            
        }
        #endregion
    }
}
