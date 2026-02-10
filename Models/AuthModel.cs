using MyNewApp.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SystemFilesManagementInterface.Models
{
    public class AuthModel
    {
        [JsonPropertyName("guard")]
        public string Guard { get; set; }

        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }

        [JsonPropertyName("user")]
        public User User { get; set; }

        [JsonPropertyName("permissions")]
        public dynamic Permissions { get; set; }

        [JsonPropertyName("otp_required")]
        public bool OtpRequired { get; set; }

        [JsonPropertyName("otp_token")]
        public string OtpToken { get; set; }

        [JsonPropertyName("two_factor_enabled")]
        public bool TwoFactorEnabled { get; set; }

        [JsonPropertyName("must_change_password")]
        public bool MustChangePassword { get; set; }
    }
}
