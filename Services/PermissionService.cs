using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyNewApp.Properties;

namespace MyNewApp.Services
{
    public static class PermissionService
    {
        private static HashSet<string> _permissions = new();

        public static void LoadFromSettings()
        {
            var json = Settings.Default.Permissions;
            if (string.IsNullOrWhiteSpace(json))
                return;

            var list = JsonConvert.DeserializeObject<List<string>>(json);
            _permissions = list?
                .Select(p => p.ToLowerInvariant())
                .ToHashSet() ?? new();
        }

        public static bool Has(string permission)
        {
            return _permissions.Contains(permission.ToLowerInvariant());
        }

        public static bool HasAny(params string[] permissions)
        {
            return permissions.Any(Has);
        }
    }

}
