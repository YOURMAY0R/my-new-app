using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using MyNewApp.Properties;
using SystemFilesManagementInterface.Interfaces;

namespace MyNewApp.Services
{
    public class OtpService : IOtpService
    {
        private readonly HttpClient _httpClient;
        private ApiService _api;
        public OtpService()
        {
            _api = new ApiService();
        }

        public async Task<bool> VerifyOtpAsync(string otpToken, string otp)
        {
            var data = new
            {
                otp_token = otpToken,
                otp = otp
            };

            var result = await _api.VerifyOtpAsync(data);

            if (result == null || string.IsNullOrEmpty(result.AccessToken))
                return false;

            Settings.Default.AccessToken = result.AccessToken;
            Settings.Default.UserId = result.User.Id;

            JsonElement permissionsElement = result.Permissions;

            string permissionsJson = permissionsElement.GetRawText();

            var list = new List<string>();

            using (var doc = JsonDocument.Parse(permissionsJson))
            {
                if (doc.RootElement.ValueKind == JsonValueKind.Object)
                {
                    foreach (var module in doc.RootElement.EnumerateObject())
                    {
                        string moduleName = module.Name;

                        if (module.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var action in module.Value.EnumerateArray())
                            {
                                list.Add($"{action.GetString()} {moduleName}");
                            }
                        }
                    }
                }
            }

            Settings.Default.Permissions = JsonConvert.SerializeObject(list);

            Settings.Default.Save();

            PermissionService.LoadFromSettings();

            return true;
        }


        public class OtpVerifyResponse
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }

            [JsonPropertyName("access_token")]
            public string AccessToken { get; set; }

            [JsonPropertyName("user")]
            public UserDto User { get; set; }

            [JsonPropertyName("permissions")]
            public JsonElement Permissions { get; set; }
        }

        public class UserDto
        {
            public int Id { get; set; }
            public EmployeeDto Employee { get; set; }
        }

        public class EmployeeDto
        {
            public int Id { get; set; }
        }

    }

}
