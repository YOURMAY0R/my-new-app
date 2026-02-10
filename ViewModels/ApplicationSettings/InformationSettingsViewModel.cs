using MyNewApp.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.ViewModels.ApplicationSettings
{
    public class InformationSettingsViewModel : BaseViewModel
    {
        public string LicenseKey { get; set; }
        public string SecretKey { get; set; }
    }
}
