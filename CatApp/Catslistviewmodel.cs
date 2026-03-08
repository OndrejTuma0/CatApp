using System.Collections.ObjectModel;
using System.Windows.Input;
using CatApp.Models;
using CatApp.Services;

namespace CatApp.ViewModels
{
    public class CatsListViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private readonly CatApiService _catApiService;

        public ObservableCollection<Cat> Cats { get; } = new();

        private bool _isRefreshing;
        public bool IsRefreshing
        {
            get => _isRefreshing;
            set { _isRefreshing = value; OnPropertyChanged(); }
        }

        // api fetch error and info
        private string _statusMessage = string.Empty;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public ICommand RefreshCommand { get; }
        public ICommand AddCatCommand { get; }
        public ICommand FetchFromApiCommand { get; }

        public CatsListViewModel(DatabaseService databaseService, CatApiService catApiService)
        {
            _databaseService = databaseService;
            _catApiService = catApiService;

            RefreshCommand = new Command(async () => await RefreshAsync());
            AddCatCommand = new Command(async () => await Shell.Current.GoToAsync("AddCatPage"));
            FetchFromApiCommand = new Command(async () => await FetchFromApiAsync());
        }

        public async Task LoadCatsAsync()
        {
            IsBusy = true;
            try
            {
                var cats = await _databaseService.GetCatsAsync();
                Cats.Clear();
                foreach (var cat in cats)
                    Cats.Add(cat);

                if (Cats.Count == 0)
                    await FetchFromApiAsync();
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task RefreshAsync()
        {
            IsRefreshing = true;
            await LoadCatsAsync();
            IsRefreshing = false;
        }

        private async Task FetchFromApiAsync()
        {
            IsBusy = true;
            StatusMessage = "Fetching cats from API...";
            try
            {
                var breeds = await _catApiService.GetBreedsAsync();

                if (breeds.Count == 0)
                {
                    StatusMessage = "Could not reach TheCatAPI. Check your API key.";
                    return;
                }

                var cats = breeds.Select(b => b.ToCat()).ToList();
                int saved = await _databaseService.SaveCatsAsync(cats);

                // reload the list from db
                var allCats = await _databaseService.GetCatsAsync();
                Cats.Clear();
                foreach (var cat in allCats)
                    Cats.Add(cat);

                StatusMessage = saved > 0 ? $"Loaded {saved} new breeds!" : "Already up to date.";
                await Task.Delay(2000);
                StatusMessage = string.Empty;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Something went wrong: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task OnCatSelectedAsync(Cat cat)
        {
            if (cat is null) return;
            await Shell.Current.GoToAsync($"CatDetailPage?localId={cat.LocalId}");
        }
    }
}