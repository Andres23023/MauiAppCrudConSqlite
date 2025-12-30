using MauiAppCrudSqlite.ViewModels;

namespace MauiAppCrudSqlite
{
    public partial class MainPage : ContentPage
    {

        public MainPage(MainViewModel viewmodel)
        {
            InitializeComponent();
            BindingContext = viewmodel;
        }
    }
}
