using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.Services
{
   public class NetworkService
   {
        public static string GetMacAddress()
        {
            var nic = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n =>
                    n.OperationalStatus == OperationalStatus.Up &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                    !n.Description.ToLower().Contains("virtual") &&
                    !n.Description.ToLower().Contains("vmware") &&
                    !n.Description.ToLower().Contains("hyper-v"))
                .OrderByDescending(n => n.Speed)
                .FirstOrDefault();

            if (nic == null)
                return "UNKNOWN";

            return string.Join(":",
                nic.GetPhysicalAddress()
                   .GetAddressBytes()
                   .Select(b => b.ToString("X2")));
        }
   }
}
