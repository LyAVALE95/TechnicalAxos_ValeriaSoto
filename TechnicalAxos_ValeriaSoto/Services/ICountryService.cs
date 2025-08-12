using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalAxos_ValeriaSoto.Models;

namespace TechnicalAxos_ValeriaSoto.Services
{
    public interface ICountryService
    {
        Task<IEnumerable<Country>> GetCountriesAll();
    }
}
