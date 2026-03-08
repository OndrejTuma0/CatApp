using CatApp.Views;

namespace CatApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("CatDetailPage", typeof(CatDetailPage));
            Routing.RegisterRoute("AddCatPage", typeof(AddCatPage));
        }
    }
}