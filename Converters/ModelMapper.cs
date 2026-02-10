using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MyNewApp.Converters
{
    public static class ModelMapper
    {
        public static List<T> ToModelList<T>(List<ExpandoObject> list)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return list
                .Select(item =>
                {
                    // Serialize to System.Text.Json
                    var json = System.Text.Json.JsonSerializer.Serialize(item, options);

                    // Then deserialize back to model
                    return System.Text.Json.JsonSerializer.Deserialize<T>(json, options);
                })
                .ToList();
        }
        public static T ToModel<T>(ExpandoObject expando) where T : class
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            // Serialize the ExpandoObject to JSON
            var json = System.Text.Json.JsonSerializer.Serialize(expando, options);

            // Deserialize JSON back into the target model type
            return System.Text.Json.JsonSerializer.Deserialize<T>(json, options);
        }
    }
}
