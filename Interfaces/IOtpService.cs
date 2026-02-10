using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemFilesManagementInterface.Interfaces
{
    public interface IOtpService
    {
        /// <summary>
        /// Verifies the OTP code for a user.
        /// </summary>
        /// <param name="username"></param>
        /// <param name="otpCode"></param>
        /// <returns>True if valid, false otherwise</returns>
        Task<bool> VerifyOtpAsync(string username, string otpCode);
    }

}
