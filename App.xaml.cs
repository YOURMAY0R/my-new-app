using MyNewApp.Helpers;
using MyNewApp.Properties;
using MyNewApp.Services;
using MyNewApp.ViewModels.Base;
using MyNewApp.Views;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms.Design;

namespace MyNewApp
{
    public partial class App : Application
    {
        private ApiService _api;
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            System.Net.ServicePointManager.DefaultConnectionLimit = 100;

            Console.WriteLine($"Connection limit set to: {System.Net.ServicePointManager.DefaultConnectionLimit}");
            // Initialize ApiActions once
            //var api = new ApiActions();
            _api = new ApiService();
            BaseViewModel.Initialize(_api);

            //var pusherService = new Services.PusherService();
            //await pusherService.ConnectAsync();

            Window windowToShow;

            try
            {
                // 🔐 SERVER IS SOURCE OF TRUTH
                dynamic session = await _api.PostToEndpointAsync(null, "session/check");

                // cast ExpandoObject
                var sessionDict = (IDictionary<string, object>)session;

                if (sessionDict.TryGetValue("data", out var dataObj))
                {
                    var dataDict = (IDictionary<string, object>)dataObj;

                    if (dataDict.TryGetValue("logged_in", out var loggedInObj))
                    {
                        bool loggedIn = false;

                        // loggedInObj is JsonElement
                        if (loggedInObj is JsonElement je && je.ValueKind == JsonValueKind.True)
                            loggedIn = true;
                        else if (loggedInObj is JsonElement jeFalse && jeFalse.ValueKind == JsonValueKind.False)
                            loggedIn = false;

                        if (loggedIn)
                        {
                            windowToShow = new MainWindow();
                        }
                        else
                        {
                            windowToShow = new Views.Login.LoginWindow();
                        }
                    }
                    else
                    {
                        windowToShow = new Views.Login.LoginWindow();
                    }
                }
                else
                {
                    windowToShow = new Views.Login.LoginWindow();
                }
            }
            catch
            {
                // Session invalid → clear local token
                Settings.Default.AccessToken = null;
                Settings.Default.Save();

                windowToShow = new Views.Login.LoginWindow();
            }

            // Optional extra startup rules
            if (string.IsNullOrEmpty(Settings.Default.SecretKey))
            {
                windowToShow = new Views.Login.RegisterLicenseWindow();
            }
            else if (SystemHelper.IsSystemJustBooted())
            {
                windowToShow = new Views.Loading.StartupDiagnosticScreen();
            }

            // Simulate loading / init
            await Task.Delay(1500);

            // Show ONLY ONE window
            windowToShow.Show();

            // Close splash
        }

    }
}
