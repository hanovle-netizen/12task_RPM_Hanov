using System.Windows.Input;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    // Singleton: живёт всё время работы приложения вместе с Shell-окном
    public class MainWindowViewModel
    {
        // Shell привязывается к NavigationService.CurrentViewModel для отображения ContentControl
        public INavigationService NavigationService { get; }

        public ICommand ShowContactsCommand { get; }
        public ICommand ShowAboutCommand { get; }

        public MainWindowViewModel(INavigationService navigation)
        {
            NavigationService = navigation;

            ShowContactsCommand = new RelayCommand(
                () => navigation.NavigateTo<ContactsListViewModel>());
            ShowAboutCommand = new RelayCommand(
                () => navigation.NavigateTo<AboutViewModel>());

            // Открываем список контактов при старте приложения
            navigation.NavigateTo<ContactsListViewModel>();
        }
    }
}
