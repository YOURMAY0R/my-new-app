using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.Services
{
    using Microsoft.Win32;
    using Newtonsoft.Json;
    using System.ComponentModel;
    using System.Dynamic;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Net.Http.Json;
    using System.Text.Json;
    using System.Threading.Tasks;
    using MyNewApp.Constants;
    using MyNewApp.Converters;
    using MyNewApp.Models;
    using MyNewApp.Properties;
    using SystemFilesManagementInterface.Models;

    public interface ILoginService
    {
        Task<LoginResult> LoginAsync(string username, string password);
        Task<Auth> DeveloperLoginAsync(string username, string password);
        Task<TwoFactorSetupResponse> Get2FAEnrollmentAsync(string otpToken);

    }

    public class LoginService : ILoginService
    {
        private readonly ApiService _apiActions;

        public LoginService(ApiService apiActions)
        {
            _apiActions = apiActions;
        }

        public async Task<TwoFactorSetupResponse> Get2FAEnrollmentAsync(string otpToken)
        {
            using var client = new HttpClient();
            client.BaseAddress = new Uri(Settings.Default.ApiUrl.TrimEnd('/') + "/");

            // DO NOT send Bearer token — user is not authenticated yet
            client.DefaultRequestHeaders.Authorization = null;

            var response = await client.PostAsJsonAsync("admin/enable-2fa", new
            {
                otp_token = otpToken
            });

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<TwoFactorSetupResponse>();
        }

        public async Task<LoginResult> LoginAsync(string username, string password)
        {
            var data = new
            {
                username,
                password,
                software = Settings.Default.Software,
                version = Settings.Default.Version,
                secret = Settings.Default.SecretKey,
                terminal_number = Settings.Default.TerminalNumber,
                mac_address = NetworkService.GetMacAddress()
            };

            var response = await _apiActions.LoginAsync(data);

            if (response == null || string.IsNullOrEmpty(response.OtpToken))
                return new LoginResult { Success = false };

            return new LoginResult
            {
                Success = true,
                TwoFactorEnabled = response.TwoFactorEnabled,
                OtpToken = response.OtpToken,
                MustChangePassword = response.MustChangePassword
            };
        }

        public async Task<Auth> DeveloperLoginAsync(string username, string password)
        {
            var data = new { username = username, password = password };
            dynamic response = await _apiActions.PostToEndpointAsync(data, "admin/developer-login");

            if (!response?.success)
            {

            }

            var expandoObj = response.data as ExpandoObject;
            Auth auth = ModelMapper.ToModel<Auth>(expandoObj);

            return auth;
        }

        public async Task<bool> DeveloperSessionAsync(string token)
        {
            var data = new {};
            Properties.Settings.Default.AccessToken = token;
            Properties.Settings.Default.Save();

            dynamic response = await _apiActions.PostToEndpointAsync(data, "admin/developer-session");

            Properties.Settings.Default.AccessToken = null;
            Properties.Settings.Default.Save();

            return response?.success;
        }
    }
}
