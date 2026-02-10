using MyNewApp.Converters;
using MyNewApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design;
using MyNewApp.Services;

namespace MyNewApp.ViewModels.Base
{
    public abstract class BaseViewModel : ObservableObject, INotifyPropertyChanged
    {
        protected static ApiService Api { get; private set; }
        protected readonly string ApiEndpoint;
        protected readonly string ApiToken;

        public static void Initialize(ApiService api)
        {
            Api = api ?? throw new ArgumentNullException(nameof(api));
        }

        protected BaseViewModel()
        {
            ApiEndpoint = Properties.Settings.Default.ApiUrl;
            ApiToken = Properties.Settings.Default.AccessToken;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
        }

        protected async Task<List<T>> GetListFromApiAsync<T>(
             string endpoint,
             object queryParams = null)
        {
            try
            {
                dynamic result = await Api.GetListFromEndpointAsync(endpoint, queryParams);

                if (result.success)
                {
                    var expandoList = result.data as List<ExpandoObject>;
                    return ModelMapper.ToModelList<T>(expandoList);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load {endpoint}: {ex.Message}");
            }
            return new List<T>();
        }

    }
}
