using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechnicalAxos_ValeriaSoto.Services
{
    internal class AppInfoService: IAppInfoService
    {
        public string PackageName => Microsoft.Maui.ApplicationModel.AppInfo.PackageName;
    }
}
