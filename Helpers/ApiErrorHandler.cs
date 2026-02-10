using MyNewApp.Services;
using MyNewApp.Views.Shared;
using Flurl.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace MyNewApp.Helpers
{
    public static class ApiErrorHandler
    {
        public static async Task HandleAsync(FlurlHttpException ex, string actionDescription = "Operation")
        {
            try
            {
                var responseText = await ex.GetResponseStringAsync();
                int statusCode = (int)ex.Call.Response.StatusCode;

                if (statusCode == 422)
                {
                    try
                    {
                        var errorResponse = JsonSerializer.Deserialize<Dictionary<string, object>>(responseText);

                        if (errorResponse != null && errorResponse.TryGetValue("errors", out var errorsObj))
                        {
                            var errors = JsonSerializer.Deserialize<Dictionary<string, string[]>>(errorsObj.ToString() ?? "{}");
                            if (errors != null)
                            {
                                var errorMessages = errors
                                    .SelectMany(e => e.Value)
                                    .ToList();

                                var formatted = string.Join("\n• ", errorMessages);

                                await DialogService.ShowErrorAsync("• " + formatted);
                                return;
                            }
                        }
                    }
                    catch
                    {
                        await DialogService.ShowErrorAsync(responseText);
                    }
                }
                else
                {
                    await DialogService.ShowErrorAsync($"{actionDescription} failed ({statusCode}):\n{responseText}");
                }
            }
            catch (Exception innerEx)
            {
                MessageBox.Show(
                    $"Unexpected error while handling response:\n{innerEx.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
    }
}
