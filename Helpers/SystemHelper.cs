using MyNewApp.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.Helpers
{
    public static class SystemHelper
    {
        public static bool IsSystemJustBooted()
        {
            var uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);
            var bootTime = DateTime.Now - uptime;
            string lastDiagnostic = Settings.Default.LastStartupDiagnostic;

            if (string.IsNullOrEmpty(lastDiagnostic))
                return true;

            if (!DateTime.TryParse(lastDiagnostic, out DateTime lastDiagnosticTime))
                return true;

            return lastDiagnosticTime < bootTime;
        }
    }

}
