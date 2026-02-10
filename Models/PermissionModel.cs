using MyNewApp.Constants;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp
{
    public static class PermissionModel
    {
        public static List<string> Permissions { get; set; } = new List<string>();

        public static bool HasPermission(string permission)
        {
            return Permissions.Contains(permission);
        }
    }
}
