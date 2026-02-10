using Newtonsoft.Json.Linq;
using PusherClient;
using System;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;

namespace MyNewApp.Services
{
    public class PusherService
    {
        private static PusherService _instance;
        public static PusherService Instance => _instance ??= new PusherService();

        private Pusher _pusher;
        private Channel _channel;

        private PusherService() { }
        public async Task ConnectAsync()
        {
            // 1️⃣ Initialize Pusher
            _pusher = new Pusher(
                "sample-key", // your Pusher key
                new PusherOptions
                {
                    Cluster = "ap1", // PH cluster
                    Encrypted = true
                }
            );

            await _pusher.ConnectAsync();

            //_channel = await _pusher.SubscribeAsync("branch-transfers");

            //_channel.Bind("branch-transfer-updated", (PusherEvent ev) =>
            //{
            //    var update = JsonSerializer.Deserialize<TransferBranchResponse>(
            //         ev.Data,
            //         new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            //     );
            //    if (update != null)
            //    {
            //        Application.Current.Dispatcher.Invoke(() =>
            //        {
            //            BranchTransferUpdated?.Invoke(update);
            //        });
            //    }
            //});
        }

        public async Task DisconnectAsync()
        {
            if (_channel != null)
            {
                await _pusher.UnsubscribeAsync(_channel.Name);
                _channel = null;
            }

            if (_pusher != null)
            {
                await _pusher.DisconnectAsync();
                _pusher = null;
            }
        }
    }
}
