using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    // Transient: каждый переход создаёт новый экземпляр — старые данные не накапливаются
    // INavigationAware позволяет NavigationService передать контакт при переходе
    public class ContactEditViewModel : ObservableObject, INavigationAware
    {
        private readonly INavigationService _navigation;
        private readonly PhoneBook.Data.PhoneBookDbContext _context;

        // Контакт, полученный от NavigationService; null! — поле заполняется через OnNavigatedTo
        private Contact _contact = null!;

        // Свойства — прокси к полям модели; изменения сразу отражаются в объекте Contact
        public string EditName
        {
            get => _contact?.Name ?? string.Empty;
            set { if (_contact != null) { _contact.Name = value; OnPropertyChanged(); } }
        }

        public string EditPhone
        {
            get => _contact?.Phone ?? string.Empty;
            set { if (_contact != null) { _contact.Phone = value; OnPropertyChanged(); } }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public ContactEditViewModel(INavigationService navigation, PhoneBook.Data.PhoneBookDbContext context)
        {
            _navigation = navigation;
            _context    = context;

            SaveCommand   = new RelayCommand(SaveContact);
            CancelCommand = new RelayCommand(() => _navigation.NavigateTo<ContactsListViewModel>());
        }

        private void SaveContact()
        {
            if (_contact != null)
            {
                // Обновляем запись в БД по Id контакта
                var entity = _context.Contacts.Find(_contact.Id);
                if (entity != null)
                {
                    entity.Name  = _contact.Name;
                    entity.Phone = _contact.Phone;
                    _context.SaveChanges();
                }
            }
            _navigation.NavigateTo<ContactsListViewModel>();
        }

        // Вызывается NavigationService сразу после создания VM и до отображения View
        public void OnNavigatedTo(object? parameter)
        {
            if (parameter is Contact c)
            {
                _contact = c;
                OnPropertyChanged(nameof(EditName));
                OnPropertyChanged(nameof(EditPhone));
            }
        }
    }
}
