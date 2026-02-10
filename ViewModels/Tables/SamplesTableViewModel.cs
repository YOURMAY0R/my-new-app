using MyNewApp.Converters;
using MyNewApp.Helpers;
using MyNewApp.Models;
using MyNewApp.Services;
using MyNewApp.ViewModels.Base;
using MyNewApp.Views.Components;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Flurl;
using Flurl.Http;
using Flurl.Util;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MyNewApp.ViewModels.Tables
{
    public partial class SamplesTableViewModel :  ObservableObject, IBaseTableViewModel
    {
        private readonly ApiService api = new ApiService();

        public IRelayCommand FetchSamplesCommand { get; }

        public ObservableCollection<SampleModel> FilteredSamples { get; } = new();   
 
        IEnumerable IBaseTableViewModel.FilteredItems => FilteredSamples;

        public bool IsEmpty => !FilteredSamples.Any();
        public ICommand ResetFiltersCommand => new CommunityToolkit.Mvvm.Input.RelayCommand(ResetFilters);

        private async void ResetFilters()
        {
            SearchText = string.Empty;

            await FetchSamplesAsync();
        }


        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                }
            }
        }
              

        public ICommand SearchCommand => new CommunityToolkit.Mvvm.Input.RelayCommand(() =>
        {
            CurrentPage = 1;
            FetchSamplesCommand.Execute(null);
        });


        public ObservableCollection<PaginationLink> PageLinks { get; set; } = new();
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; } = 1;
        public string PrevPageUrl { get; set; }
        public string NextPageUrl { get; set; }

        [ObservableProperty]
        private SampleModel selectedSample;       

        public SamplesTableViewModel()
        {
            this.api_endpoint = Properties.Settings.Default.ApiUrl;
           
            FetchSamplesCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(async () => await FetchSamplesAsync());

            _ = InitializeAsync();

            FilteredSamples.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(IsEmpty));
            };
        }

        public static async Task<SamplesTableViewModel> CreateAsync()
        {
            var vm = new SamplesTableViewModel();
          
            await vm.InitializeAsync();

            return vm;
        }

        private int _currentCount;
        private int _totalRecords;

        public int CurrentCount
        {
            get => _currentCount;
            set
            {
                if (_currentCount != value)
                {
                    _currentCount = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(RecordCountMessage));
                }
            }
        }
       
        public int TotalRecords
        {
            get => _totalRecords;
            set
            {
                if (_totalRecords != value)
                {
                    _totalRecords = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(RecordCountMessage));
                }
            }
        }

        public string RecordCountMessage => $"Showing {FilteredSamples.Count:N0} out of {TotalRecords:N0} record{(TotalRecords == 1 ? "" : "s")}";

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ObservableCollection<BaseTableColumn> Columns { get; set; } = new()
        {
            new BaseTableColumn { Header = "ID", BindingPath = "Id" },
        };


        public ObservableCollection<FilterOption> FilterOptions { get; set; } = new()
        {
            new FilterOption { Label = "All", Value = "all" },
            new FilterOption { Label = "Active", Value = "active" },
            new FilterOption { Label = "Inactive", Value = "inactive" }
        };


        private string api_endpoint;
        private string branch_code;              

        private async Task InitializeAsync()
        {    
            await FetchSamplesAsync();
        }

        private async Task FetchSamplesAsync()
        {
            IsLoading = true;
            try
            {
                var queryParams = new
                {
                    page = CurrentPage,
                    per_page = 15,
                    paginate = true,
                    search = SearchText,
                };

                string json = JsonSerializer.Serialize(queryParams, new JsonSerializerOptions { WriteIndented = true });
                Console.WriteLine(json);

                dynamic result = await api.GetListFromEndpointAsync("Samples", queryParams);

                if (result.success)
                {
                    if (result.data is PaginatedModel<ExpandoObject> paginated)
                    {
                        TotalPages = paginated.LastPage;
                        CurrentPage = paginated.CurrentPage;
                        TotalRecords = paginated.Total;

                        PageLinks.Clear();
                        foreach (var link in paginated.Links)
                        {
                            PageLinks.Add(new PaginationLink
                            {
                                Url = link.Url,
                                Label = WebUtility.HtmlDecode(link.Label),
                                Active = link.Active
                            });
                        }

                        FilteredSamples.Clear();

                        if (paginated.Data != null)
                        {
                            foreach (var issue in paginated.Data)
                            {
                                SampleModel c = ModelMapper.ToModel<SampleModel>(issue);
                                FilteredSamples.Add(new SampleModel
                                {
                                    Id = c.Id
                                });

                            }
                        }
                    }
                }

                CurrentCount = FilteredSamples.Count;
                IsLoading = false;
            }
            catch (FlurlHttpException ex)
            {
                IsLoading = false;
                var error = await ex.GetResponseStringAsync();
            }
        }

        public ICommand NavigateToPageCommand => new RelayCommand<string>(async (url) =>
        {
            if (string.IsNullOrWhiteSpace(url))
                return;

            try
            {
                var uri = new Uri(url);
                var query = System.Web.HttpUtility.ParseQueryString(uri.Query);
                if (int.TryParse(query.Get("page"), out int page))
                {
                    CurrentPage = page;
                    await FetchSamplesAsync();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to parse URL: {url}\n{ex}");
            }
        });

    }

}
