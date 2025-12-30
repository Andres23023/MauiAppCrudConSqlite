using MauiAppCrudSqlite.DataAccess;
using Microsoft.Extensions.Logging;
using MauiAppCrudSqlite.ViewModels;
using MauiAppCrudSqlite.Views;

namespace MauiAppCrudSqlite
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            var dbContext = new EmpleadoDbContext();
            dbContext.Database.EnsureCreated();
            dbContext.Dispose();

            //inyeccion de dependencias en el contexto
            builder.Services.AddDbContext<EmpleadoDbContext>();

            //inyeccion de dependencias en las vistas y viewmodels
            builder.Services.AddTransient<EmpleadoPage>();
            builder.Services.AddTransient<EmpleadoViewModel>();

            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<MainViewModel>();

            Routing.RegisterRoute(nameof(EmpleadoPage), typeof(EmpleadoPage));


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
