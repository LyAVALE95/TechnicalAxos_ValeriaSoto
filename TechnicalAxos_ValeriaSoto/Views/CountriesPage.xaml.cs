using TechnicalAxos_ValeriaSoto.ViewModels;

namespace TechnicalAxos_ValeriaSoto.Views;

public partial class CountriesPage : ContentPage
{
    CountryViewModel _cvm;

    public CountriesPage(CountryViewModel cvm)
	{
		InitializeComponent();
        _cvm = cvm;
        BindingContext = cvm;        
    }
    protected override async void OnAppearing()
    {
        await _cvm.LoadCountries();
        base.OnAppearing();
    }   
}