using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.Services
{
    public static class SharedHttpClient
    {
        private static readonly Lazy<HttpClient> _instance = new Lazy<HttpClient>(() =>
        {
            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(10),
                MaxConnectionsPerServer = 10, // Increase from default 2
                EnableMultipleHttp2Connections = true
            };

            return new HttpClient(handler)
            {
                BaseAddress = new Uri(Properties.Settings.Default.ApiUrl),
                Timeout = TimeSpan.FromSeconds(120),
                DefaultRequestVersion = new Version(2, 0)
            };
        });

        public static HttpClient Instance => _instance.Value;
    }
}
