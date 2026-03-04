using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Behaviours
{
    public class ComparePasswordBehaviour : Behavior<Entry>
    {

        public static readonly BindableProperty TextProperty =
            BindableProperty.Create(
                propertyName: nameof(Text),
                returnType: typeof(string),
                declaringType: typeof(ComparePasswordBehaviour),
                defaultValue: string.Empty,
                defaultBindingMode: BindingMode.TwoWay);

        public string Text
        {
            get
            {
                return (string)GetValue(TextProperty);
            }
            set
            {
                SetValue(TextProperty, value);
            }
        }
        protected override void OnAttachedTo(Entry entry)
        {
            entry.TextChanged += ComparePasswordEntryChanged;
            base.OnAttachedTo(entry);
        }

        private void ComparePasswordEntryChanged(object sender, TextChangedEventArgs e)
        {
            Entry entry = (Entry)sender;
            if (!string.IsNullOrEmpty(Text))
            {
                entry.TextColor = Colors.Black;
            }
        }
        protected override void OnDetachingFrom(Entry bindable)
        {
            bindable.TextChanged -= ComparePasswordEntryChanged;
            base.OnDetachingFrom(bindable);
        }

    }
}
