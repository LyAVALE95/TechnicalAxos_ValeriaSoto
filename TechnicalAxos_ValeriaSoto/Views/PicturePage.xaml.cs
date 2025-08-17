using TechnicalAxos_ValeriaSoto.ViewModels;

namespace TechnicalAxos_ValeriaSoto.Views;

public partial class PicturePage : ContentPage
{
	PictureViewModel _pvm;

    public PicturePage(PictureViewModel pvm)
	{
		InitializeComponent();
        _pvm = pvm;
		BindingContext  = pvm;
	}
    protected override async void OnAppearing()
    {
        await _pvm.LoadPreviewPicture();
        base.OnAppearing();
    }
}