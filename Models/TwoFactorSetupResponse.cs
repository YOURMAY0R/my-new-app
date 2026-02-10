using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SystemFilesManagementInterface.Models
{
    public class TwoFactorSetupResponse
    {
        [JsonPropertyName("secret")]
        public string Secret { get; set; }

        [JsonPropertyName("qr_image")]
        public string QrImage { get; set; }
    }

}
