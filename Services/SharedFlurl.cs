using Flurl.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MyNewApp.Services
{
    public static class SharedFlurl
    {
        private static readonly Lazy<IFlurlClient> _client = new Lazy<IFlurlClient>(() =>
        {
            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(10),
                MaxConnectionsPerServer = 10,
                EnableMultipleHttp2Connections = true
            };

            var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(Properties.Settings.Default.ApiUrl),
                Timeout = TimeSpan.FromSeconds(120),
                DefaultRequestVersion = new Version(2, 0), // Force HTTP/2
                DefaultVersionPolicy = HttpVersionPolicy.RequestVersionOrHigher
            };

            return new FlurlClient(httpClient);
        });

        public static IFlurlClient Client => _client.Value;
    }

}
