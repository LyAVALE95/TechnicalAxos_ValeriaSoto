using NSubstitute;
using TechnicalAxos_ValeriaSoto.Models;
using TechnicalAxos_ValeriaSoto.Services;
using TechnicalAxos_ValeriaSoto.ViewModels;

namespace TechnicalAxos_ValeriaSoto.Test
{
    public class UnitTest_CountryList
    {       
        [Fact]
        public void Constructor_InitializesCountriesWithPlaceholder()
        {
            var countryService = Substitute.For<ICountryService>();
            var networkService = Substitute.For<INetworkService>();
            var appInfoService = Substitute.For<IAppInfoService>();
            appInfoService.PackageName.Returns("Mock.Package.Name");


            var vm = new CountryViewModel(networkService, countryService, appInfoService);

            Assert.Single(vm.Countries);
            Assert.Equal("Please Wait to response...", vm.Countries[0].Name);
        }

        [Fact]
        public async Task LoadCountries_PopulatesCountriesWithData()
        {
            // Arrange
            var countryService = Substitute.For<ICountryService>();
            var networkService = Substitute.For<INetworkService>();
            var appInfoService = Substitute.For<IAppInfoService>();
            appInfoService.PackageName.Returns("Mock.Package.Name");
            networkService.IsConnected.Returns(true);

            var countries = new[]
            {
                new Country(){ name=new Name(){ official="Turkmenistan", common="Turkmenistan"}},
                new Country(){ name=new Name(){ official="Republic of Lithuania", common="Lithuania"}}

            };
            countryService.GetCountriesAll().Returns(Task.FromResult<IEnumerable<Country>>(countries));

            var vm = new CountryViewModel(networkService, countryService, appInfoService);

            await vm.LoadCountries();

            Assert.Equal(2, vm.Countries.Count);
            Assert.Contains(vm.Countries, c => c.Name == "Turkmenistan" && c.Official == "Turkmenistan");
            Assert.Contains(vm.Countries, c => c.Name == "Lithuania");
        }

        [Fact]
        public async Task LoadCountries_SetsPictureFieldToDefaultNullByDefault()
        {
            // Arrange
            var countryService = Substitute.For<ICountryService>();
            var networkService = Substitute.For<INetworkService>();
            var appInfoService = Substitute.For<IAppInfoService>();
            appInfoService.PackageName.Returns("Mock.Package.Name");
            networkService.IsConnected.Returns(true);

            var countries = new[]
            {
                new Country(){ name=new Name(){ official="Bailiwick of Guernsey", common="Guernsey"}},
                new Country(){ name=new Name(){ official="Republic of Mauritius", common="Mauritius"}}

            };
            countryService.GetCountriesAll().Returns(Task.FromResult<IEnumerable<Country>>(countries));

            var vm = new CountryViewModel(networkService, countryService, appInfoService);

            await vm.LoadCountries();

            Assert.Equal(2, vm.Countries.Count);
            Assert.Contains(vm.Countries, c => c.Name == "Guernsey");
            Assert.Contains(vm.Countries, c => c.Official == "Republic of Mauritius");
            Assert.NotNull(vm.Countries?.FirstOrDefault()?.Picture);
        }


    }
}
