using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using PhoneBook.Models;
using PhoneBook.Services;

namespace PhoneBook.ViewModels
{
    // Transient: новый экземпляр при каждом возврате на экран.
    // Данные хранятся в ContactsRepository (Singleton) — коллекция не теряется при навигации.
    public class ContactsListViewModel : ObservableObject
    {
        private readonly INavigationService _navigation;
        private readonly PhoneBook.Data.PhoneBookDbContext _context;

        // Ссылка на Singleton-коллекцию из репозитория — одна и та же при каждом создании VM
        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set => Set(ref _name, value);
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set => Set(ref _phone, value);
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set => Set(ref _selectedContact, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        // Переход к экрану редактирования с передачей выбранного контакта как параметра
        public ICommand EditContactCommand { get; }

        public ContactsListViewModel(INavigationService navigation, ContactsRepository repository, PhoneBook.Data.PhoneBookDbContext context)
        {
            _navigation = navigation;
            _context    = context;
            Contacts    = repository.Contacts;

            // Загружаем контакты из БД при первом запуске (пока коллекция пуста)
            if (!Contacts.Any())
            {
                foreach (var entity in _context.Contacts.ToList())
                {
                    var contact = new Contact(entity.Name, entity.Phone);
                    contact.Id = entity.Id;
                    Contacts.Add(contact);
                }
            }

            AddCommand    = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);

            // Активна только при выбранном контакте; передаёт его ContactEditViewModel через NavigationService
            EditContactCommand = new RelayCommand(
                () => _navigation.NavigateTo<ContactEditViewModel>(SelectedContact),
                () => SelectedContact != null);
        }

        private void AddContact()
        {
            var contact = new Contact(Name.Trim(), Phone.Trim());

            // Сохраняем в БД; EF заполняет Id после SaveChanges
            var entity = new PhoneBook.Data.Contact { Name = contact.Name, Phone = contact.Phone };
            _context.Contacts.Add(entity);
            _context.SaveChanges();
            contact.Id = entity.Id;

            Contacts.Add(contact);
            Name  = string.Empty;
            Phone = string.Empty;
        }

        private bool CanAddContact() => Contact.Validate(Name, Phone);

        private void DeleteContact(object? parameter)
        {
            var contact = parameter as Contact ?? SelectedContact;
            if (contact == null) return;

            // Удаляем из БД по Id
            var entity = _context.Contacts.Find(contact.Id);
            if (entity != null)
            {
                _context.Contacts.Remove(entity);
                _context.SaveChanges();
            }

            Contacts.Remove(contact);
        }

        private bool CanDeleteContact(object? parameter)
            => (parameter as Contact ?? SelectedContact) != null;
    }
}
