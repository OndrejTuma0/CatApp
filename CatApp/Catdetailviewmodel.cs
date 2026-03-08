using System.Windows.Input;
using CatApp.Models;
using CatApp.Services;

namespace CatApp.ViewModels
{
    [QueryProperty(nameof(LocalId), "localId")]
    public class CatDetailViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;

        private int _localId;
        public int LocalId
        {
            get => _localId;
            set
            {
                _localId = value;
                OnPropertyChanged();
                _ = LoadCatAsync(value);
            }
        }

        private Cat? _cat;
        public Cat? Cat
        {
            get => _cat;
            set { _cat = value; OnPropertyChanged(); }
        }

        public ICommand DeleteCommand { get; }

        public CatDetailViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            DeleteCommand = new Command(async () => await DeleteCatAsync());
        }

        private async Task LoadCatAsync(int localId)
        {
            IsBusy = true;
            try
            {
                Cat = await _databaseService.GetCatAsync(localId);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DeleteCatAsync()
        {
            if (Cat is null) return;

            bool confirmed = await Shell.Current.DisplayAlert(
                "Delete Cat",
                $"Are you sure you want to delete {Cat.Name}?",
                "Delete", "Cancel");

            if (!confirmed) return;

            await _databaseService.DeleteCatAsync(Cat);
            await Shell.Current.GoToAsync("..");
        }
    }
}