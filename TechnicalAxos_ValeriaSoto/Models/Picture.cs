using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalAxos_ValeriaSoto.Models
{
    public class Picture
    {
        public string url { get; set; } = string.Empty;
        public ImageSource ImageSource { get; set; } = ImageSource.FromFile("empty_image.png");
    }
}
