using Microsoft.Extensions.DependencyInjection;
using PhoneBook.ViewModels;

namespace PhoneBook.Services
{
    // Контракт сервиса навигации: переключает экраны внутри Shell
    public interface INavigationService
    {
        object? CurrentViewModel { get; }

        // Получает VM из DI-контейнера и делает его текущим экраном
        void NavigateTo<TViewModel>(object? parameter = null)
            where TViewModel : class;
    }

    // Интерфейс для VM, которые хотят получить параметр при переходе к ним
    public interface INavigationAware
    {
        void OnNavigatedTo(object? parameter);
    }
}
