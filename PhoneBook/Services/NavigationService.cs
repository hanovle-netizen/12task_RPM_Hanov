using Microsoft.Extensions.DependencyInjection;
using PhoneBook.ViewModels;

namespace PhoneBook.Services
{
    // Singleton-сервис навигации: хранит ссылку на текущий VM и уведомляет Shell об изменениях
    public class NavigationService : ObservableObject, INavigationService
    {
        // IServiceProvider предоставляется DI-контейнером приложения
        private readonly IServiceProvider _serviceProvider;
        private object? _currentViewModel;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        // ContentControl в Shell привязан к этому свойству — при изменении View перерисовывается автоматически
        public object? CurrentViewModel
        {
            get => _currentViewModel;
            private set
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }

        public void NavigateTo<TViewModel>(object? parameter = null)
            where TViewModel : class
        {
            // Transient-VM: каждый вызов создаёт новый экземпляр с чистым состоянием
            var vm = _serviceProvider.GetRequiredService<TViewModel>();

            // Если VM реализует INavigationAware — передаём параметр (например, выбранный контакт)
            if (vm is INavigationAware navigationAware)
                navigationAware.OnNavigatedTo(parameter);

            // Обновляем CurrentViewModel — ContentControl подхватит изменение через DataTemplate
            CurrentViewModel = vm;
        }
    }
}
