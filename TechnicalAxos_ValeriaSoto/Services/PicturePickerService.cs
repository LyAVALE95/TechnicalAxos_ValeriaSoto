using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalAxos_ValeriaSoto.Services
{
    public class PicturePickerService : IPicturePickerService
    {
        public async Task<ImageSource> PickImageFromGalleryAsync()
        {
            try
            {
                var picture = await MediaPicker.Default.PickPhotoAsync();
                if (picture == null) return null;

                var stream = await picture.OpenReadAsync();
                return ImageSource.FromStream(() => stream);
            }
            catch(Exception ex)
            {
                return null;
            }
        }
    }
}
