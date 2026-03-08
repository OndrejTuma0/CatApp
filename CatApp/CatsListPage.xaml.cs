using CatApp.Models;
using CatApp.ViewModels;

namespace CatApp.Views
{
    public partial class CatsListPage : ContentPage
    {
        private readonly CatsListViewModel _viewModel;

        public CatsListPage(CatsListViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadCatsAsync();
        }

        private async void OnCatSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is not Cat cat) return;
            CatsCollection.SelectedItem = null;
            await _viewModel.OnCatSelectedAsync(cat);
        }
    }
}