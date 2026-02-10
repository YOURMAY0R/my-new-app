using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.Models
{
    public class LoginResult
    {
        public bool Success { get; set; }
        public bool OtpRequired { get; set; }
        public bool TwoFactorEnabled { get; set; }
        public string OtpToken { get; set; }
        public string Message { get; set; }
        public string ErrorCode { get; set; }
        public bool MustChangePassword { get; set; }
    }

}
