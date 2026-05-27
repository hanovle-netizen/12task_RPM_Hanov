using System.Collections.ObjectModel;
using PhoneBook.Models;

namespace PhoneBook.Services
{
    // Singleton: единственное хранилище контактов в памяти.
    // Живёт всё время работы приложения — данные не теряются при навигации между экранами.
    public class ContactsRepository
    {
        public ObservableCollection<Contact> Contacts { get; } = new();
    }
}
