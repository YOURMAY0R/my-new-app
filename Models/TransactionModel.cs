using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection.Emit;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.Json;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Globalization;
using System.Windows.Forms;

namespace MyNewApp.Models
{

    public class SampleApiResponse
    {
        public SampleCollection Collection { get; set; }
    }

    public class SampleModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
     
    }

    public class SampleCollection
    {
        [JsonPropertyName("current_page")]
        public int CurrentPage { get; set; }
        [JsonPropertyName("last_page")]
        public int LastPage { get; set; }
        [JsonPropertyName("filters")]
        public System.Text.Json.JsonElement Filters { get; set; }
        public List<SampleModel> Data { get; set; }
    }

}
