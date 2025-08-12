using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using TechnicalAxos_ValeriaSoto.Models;
using static System.Net.WebRequestMethods;

namespace TechnicalAxos_ValeriaSoto.Services
{
    internal class CountryService : ICountryService
    {
        #region Properties
        private readonly HttpClient _httpClient = new HttpClient();
        private Lazy<Task<IEnumerable<Country>>> _lazyCountries;
        private static string URLBase => "https://restcountries.com/v3.1/all?fields=name,capital,flags";
        #endregion

        #region Methods
        public CountryService()
        {
            _lazyCountries = new Lazy<Task<IEnumerable<Country>>>(async () => await LoadCountriesAsync());
        }
        public async Task<IEnumerable<Country>> GetCountriesAll() => await _lazyCountries.Value;

        private async Task<IEnumerable<Country>> LoadCountriesAsync()
        {
            var _listCountries = new List<Country>();
            try
            {
                var response = await _httpClient.GetStringAsync(URLBase);                
                IEnumerable<Country> models = JsonConvert.DeserializeObject<IEnumerable<Country>>(response);
                return _listCountries;
            }
            catch
            {
                return Enumerable.Empty<Country>();
            }
        }
        #endregion
    }
}
