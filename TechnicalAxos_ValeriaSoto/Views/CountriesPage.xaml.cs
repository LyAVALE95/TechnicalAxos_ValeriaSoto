using TechnicalAxos_ValeriaSoto.ViewModels;

namespace TechnicalAxos_ValeriaSoto.Views;

public partial class CountriesPage : ContentPage
{
	public CountriesPage(CountryViewModel cvm)
	{
		InitializeComponent();
		BindingContext = cvm;
	}
}