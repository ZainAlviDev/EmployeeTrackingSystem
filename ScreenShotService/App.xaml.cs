using Microsoft.Extensions.Configuration;

using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace ScreenShotService
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            ServiceProvider = serviceCollection.BuildServiceProvider();

            
            var loginWindow = ServiceProvider.GetRequiredService<Login>();
            loginWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
           
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            services.AddSingleton<IConfiguration>(configuration);
          services.AddSingleton<ApiHelper>();
            services.AddTransient<Login>(); 
        }
    }

}
