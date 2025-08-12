using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalAxos_ValeriaSoto.Services
{
    public interface IPicturePickerService
    {
        Task<ImageSource> PickImageFromGalleryAsync();
    }
}
