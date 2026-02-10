using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SystemFilesManagementInterface.Models
{
    public class LicenseModel
    {
        [JsonPropertyName("secret")]
        public string Secret { get; set; }
    }
}
