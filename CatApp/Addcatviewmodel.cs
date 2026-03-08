using System.Windows.Input;
using CatApp.Models;
using CatApp.Services;

namespace CatApp.ViewModels
{
    public class AddCatViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); ((Command)SaveCommand).ChangeCanExecute(); }
        }

        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        private string _temperament = string.Empty;
        public string Temperament
        {
            get => _temperament;
            set { _temperament = value; OnPropertyChanged(); }
        }

        private string _origin = string.Empty;
        public string Origin
        {
            get => _origin;
            set { _origin = value; OnPropertyChanged(); }
        }

        private string _lifeSpan = string.Empty;
        public string LifeSpan
        {
            get => _lifeSpan;
            set { _lifeSpan = value; OnPropertyChanged(); }
        }

        private string _imageUrl = string.Empty;
        public string ImageUrl
        {
            get => _imageUrl;
            set { _imageUrl = value; OnPropertyChanged(); }
        }

        private string _weightMetric = string.Empty;
        public string WeightMetric
        {
            get => _weightMetric;
            set { _weightMetric = value; OnPropertyChanged(); }
        }

        // default 3 for custom
        private int _intelligence = 3;
        public int Intelligence
        {
            get => _intelligence;
            set { _intelligence = value; OnPropertyChanged(); }
        }

        private int _affectionLevel = 3;
        public int AffectionLevel
        {
            get => _affectionLevel;
            set { _affectionLevel = value; OnPropertyChanged(); }
        }

        private int _energyLevel = 3;
        public int EnergyLevel
        {
            get => _energyLevel;
            set { _energyLevel = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public AddCatViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            SaveCommand = new Command(async () => await SaveCatAsync(), () => !string.IsNullOrWhiteSpace(Name));
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private async Task SaveCatAsync()
        {
            IsBusy = true;
            try
            {
                var cat = new Cat
                {
                    Name = Name.Trim(),
                    Description = Description.Trim(),
                    Temperament = Temperament.Trim(),
                    Origin = Origin.Trim(),
                    LifeSpan = LifeSpan.Trim(),
                    ImageUrl = ImageUrl.Trim(),
                    WeightMetric = WeightMetric.Trim(),
                    Intelligence = Intelligence,
                    AffectionLevel = AffectionLevel,
                    EnergyLevel = EnergyLevel,
                    IsCustom = true,
                    ApiId = $"custom_{Guid.NewGuid():N}"
                };

                await _databaseService.SaveCatAsync(cat);
                await Shell.Current.GoToAsync("..");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}