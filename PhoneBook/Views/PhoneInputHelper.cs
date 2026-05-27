using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PhoneBook.Views
{
    // Статические обработчики фильтрации ввода для поля телефона.
    // Фильтрация символов — ответственность View, поэтому живёт в code-behind, а не в ViewModel.
    internal static class PhoneInputHelper
    {
        // Разрешает только цифры; '+' — только когда курсор стоит в позиции 0 (первый символ)
        internal static void PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not TextBox box) return;

            var ch = e.Text;
            var isDigit = ch.Length == 1 && char.IsDigit(ch[0]);
            var isPlus  = ch == "+" && box.SelectionStart == 0;

            e.Handled = !(isDigit || isPlus);
        }

        // Фильтрует вставку из буфера: оставляет только допустимые символы
        internal static void Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is not TextBox box) return;
            if (!e.DataObject.GetDataPresent(typeof(string))) { e.CancelCommand(); return; }

            var text = (string)e.DataObject.GetData(typeof(string));
            var filtered = FilterPhoneInput(text, box.Text, box.SelectionStart);

            if (filtered.Length == 0) { e.CancelCommand(); return; }

            e.DataObject = new DataObject(typeof(string), filtered);
        }

        private static string FilterPhoneInput(string paste, string current, int caretPos)
        {
            var result = new System.Text.StringBuilder();
            foreach (var ch in paste)
            {
                if (char.IsDigit(ch))
                    result.Append(ch);
                else if (ch == '+' && result.Length == 0 && caretPos == 0)
                    result.Append(ch);
            }
            return result.ToString();
        }
    }
}
