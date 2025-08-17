using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalAxos_ValeriaSoto.Services;
using TechnicalAxos_ValeriaSoto.ViewModels;

namespace TechnicalAxos_ValeriaSoto.Test
{
    public class UnitTest_PictureView
    {
        [Fact]
        public void Constructor_InitializesWithNoDefaultImage()
        {
            var picturePickerService = Substitute.For<IPicturePickerService>();
            var networkService = Substitute.For<INetworkService>();
            var appInfoService = Substitute.For<IAppInfoService>();
            var vm = new PictureViewModel(networkService,picturePickerService, appInfoService);

            Assert.Equal("empty_image", ((FileImageSource)vm.ImageSource).File);
            Assert.NotNull(vm.ImageSource);            
        }
        [Fact]
        public async void Constructor_InitializesWithDefaultImage()
        {
            var picturePickerService = Substitute.For<IPicturePickerService>();
            var networkService = Substitute.For<INetworkService>();
            var appInfoService = Substitute.For<IAppInfoService>();
            var vm = new PictureViewModel(networkService, picturePickerService, appInfoService);
            
            await vm.LoadPreviewPicture();
            Assert.NotNull(vm.ImageSource);            
            Assert.Equal("https://random.dog/af70ad75-24af-4518-bf03-fec4a997004c.jpg", ((UriImageSource)vm.ImageSource).Uri.AbsoluteUri);
        }
            

    }
}
