using Microsoft.Maui.Controls.Platform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TechnicalAxos_ValeriaSoto.Services;

namespace TechnicalAxos_ValeriaSoto.ViewModels
{
    public class PictureViewModel : BaseViewModel
    {
        #region variables
        private readonly IPicturePickerService _picturePickerService;
        public ICommand IPictureCommand { get; }
        #endregion

        public PictureViewModel(INetworkService networkService, IPicturePickerService pictureService, IAppInfoService appInfoService)
            : base(networkService, appInfoService)
        {
            this._picturePickerService = pictureService;            
            IPictureCommand = new Command(async () => await PickImageAsync());
            ImageSource = ImageSource.FromFile("empty_image");
        }

        public async Task LoadPreviewPicture()
        {
            ImageSource = ImageSource.FromUri(new Uri("https://random.dog/af70ad75-24af-4518-bf03-fec4a997004c.jpg"));
        }

        #region Properties
        private ImageSource _imageSource;
        public ImageSource ImageSource
        {
            get => _imageSource;
            set { _imageSource = value; OnPropertyChanged(); }
        }
        #endregion

        #region Methods
        private async Task PickImageAsync()
        {
            var result = await _picturePickerService.PickImageFromGalleryAsync();
            if (result != null)
            {
                ImageSource = result;
            }
            else
            {
                await Application.Current!.MainPage!.DisplayAlert("No Image Selected", "Please, select an image from the gallery.", "Ok");               
            }
        }
        
        #endregion
    }
}
