using System.Windows.Controls;
using System.Windows.Input;

namespace PhoneBook.Views
{
    public partial class ContactsListView : UserControl
    {
        public ContactsListView()
        {
            InitializeComponent();
        }

        private void PhoneBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
            => PhoneInputHelper.PreviewTextInput(sender, e);

        private void PhoneBox_Pasting(object sender, System.Windows.DataObjectPastingEventArgs e)
            => PhoneInputHelper.Pasting(sender, e);
    }
}
