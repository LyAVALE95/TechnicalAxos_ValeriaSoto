using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalAxos_ValeriaSoto.Models
{
    public class CountryListItem
    {
        public required string Name { get; set; }
        public string Official { get; set; } = string.Empty;

        public ImageSource Picture { get; set; } = ImageSource.FromFile("empty_image.png");
    }
}
