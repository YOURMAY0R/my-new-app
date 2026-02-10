using MyNewApp.Properties;
using MyNewApp.Services;
using System.Dynamic;
using System.Threading.Tasks;
using System.Windows;
using System.Text.Json;
using System;

namespace MyNewApp.Services
{
    public class LicenseService
    {
        private readonly ApiService _apiActions;

        public LicenseService(ApiService apiActions)
        {
            _apiActions = apiActions;
        }

        public async Task<dynamic> RegisterLicense(string accessPass, string branchCode, string terminalNumber, string softwareKey)
        {
            var data = new
            {
                access_pass = accessPass,
                branch_code = branchCode,
                terminal_number = terminalNumber,
                software_key = softwareKey,
                mac_address = NetworkService.GetMacAddress(),
                version = Settings.Default.Version,
                software = Settings.Default.Software
            };

            try
            {
                dynamic response = await _apiActions.PostToEndpointAsync(data, "admin/register-software");
               
                return response;
            }
            catch
            {
                return new { success = false };
            }
        }
    }
}
