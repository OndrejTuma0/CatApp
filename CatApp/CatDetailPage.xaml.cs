using CatApp.ViewModels;

namespace CatApp.Views
{
    public partial class CatDetailPage : ContentPage
    {
        public CatDetailPage(CatDetailViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}