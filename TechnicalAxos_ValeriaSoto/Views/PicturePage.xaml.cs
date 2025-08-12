using TechnicalAxos_ValeriaSoto.ViewModels;

namespace TechnicalAxos_ValeriaSoto.Views;

public partial class PicturePage : ContentPage
{
	public PicturePage(PictureViewModel pvm)
	{
		InitializeComponent();
		BindingContext  = pvm;
	}
}