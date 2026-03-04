using System.Text.RegularExpressions;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Behaviours
{
    public class EmailPasswordBehaviour : Behavior<Entry>
    {
        protected override void OnAttachedTo(Entry bindable)
        {
            bindable.TextChanged += PasswordEntryChanged;
            base.OnAttachedTo(bindable);
        }

        private void PasswordEntryChanged(object sender, TextChangedEventArgs e)
        {
            Entry entry = (Entry)sender;
            if (!string.IsNullOrEmpty(entry.Text))
            {
                string pwdRegex = @"^(?=.*\d)(?=.*[a-zA-Z])(?!.*\s).{8,32}$";
                bool isMatched = Regex.IsMatch(entry.Text, pwdRegex);
                if (isMatched)
                {
                    entry.TextColor = Colors.Black;
                }
                else
                {
                    entry.TextColor = Colors.Gray;
                }
            }
        }
        protected override void OnDetachingFrom(Entry bindable)
        {
            bindable.TextChanged -= PasswordEntryChanged;
            base.OnDetachingFrom(bindable);
        }
        public static bool IsValidPassword(string input)
        {

            string pwdRegex = @"^(?=.*\d)(?=.*[a-zA-Z])(?!.*\s).{8,32}$";
            return Regex.IsMatch(input, pwdRegex);
        }

    }
}
