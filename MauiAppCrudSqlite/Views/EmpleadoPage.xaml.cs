using MauiAppCrudSqlite.ViewModels;

namespace MauiAppCrudSqlite.Views;

public partial class EmpleadoPage : ContentPage
{
	public EmpleadoPage(EmpleadoViewModel viewmodel)
	{
		InitializeComponent();
		BindingContext = viewmodel;
	}
}