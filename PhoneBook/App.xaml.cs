using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PhoneBook.Data;
using PhoneBook.Services;
using PhoneBook.ViewModels;
using PhoneBook.Views;

namespace PhoneBook
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            // Singleton: один экземпляр NavigationService хранит состояние навигации всего приложения
            services.AddSingleton<INavigationService, NavigationService>();

            // Singleton: хранит коллекцию контактов — данные живут всё время работы приложения
            services.AddSingleton<ContactsRepository>();

            // Transient: новый контекст БД на каждый запрос; соединение со строкой подключения к SQLite
            services.AddDbContext<PhoneBookDbContext>(options =>
                options.UseSqlite("Data Source=PhoneBookDB_Ханов_2307Г2.db"),
                ServiceLifetime.Transient);

            // Transient: каждый NavigateTo<T>() создаёт свежий экземпляр VM;
            // данные берутся из ContactsRepository, поэтому коллекция не теряется при навигации
            services.AddTransient<ContactsListViewModel>();
            services.AddTransient<ContactEditViewModel>();
            services.AddTransient<AboutViewModel>();

            // Singleton: Shell и его VM живут всё время работы приложения
            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<MainWindow>(sp =>
            {
                var window = new MainWindow();
                // DataContext назначается здесь — MainWindow не знает о DI-контейнере
                window.DataContext = sp.GetRequiredService<MainWindowViewModel>();
                return window;
            });

            var provider = services.BuildServiceProvider();

            // Получаем Singleton-окно и показываем его; NavigateTo<ContactsListViewModel> уже вызван в MainWindowViewModel
            provider.GetRequiredService<MainWindow>().Show();
        }
    }
}
