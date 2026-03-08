using CatApp.ViewModels;

namespace CatApp.Views
{
    public partial class AddCatPage : ContentPage
    {
        public AddCatPage(AddCatViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}