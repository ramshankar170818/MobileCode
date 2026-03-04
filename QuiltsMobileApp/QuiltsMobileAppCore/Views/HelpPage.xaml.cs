using QuiltsMobileApp.ViewModels;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Grid = Microsoft.Maui.Controls.Grid;
using StackLayout = Microsoft.Maui.Controls.StackLayout;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class HelpPage : ContentPage
    {
        public HelpPage()
        {
            InitializeComponent();
            BindingContext = new HelpPageViewModel(Navigation);
        }

        protected override void OnAppearing()
        {
            if ((BindingContext as HelpPageViewModel).IsFilePickerOpen)
            {
                (BindingContext as HelpPageViewModel).IsFilePickerOpen = false;
                return;
            }
            base.OnAppearing();
            (BindingContext as HelpPageViewModel).LoadData();
        }

        private void ActionButton_Clicked(object sender, System.EventArgs e)
        {
            var actionPopup = ((((sender as Button).Parent as StackLayout).Parent as Frame).Parent as Grid).Children[1] as ContentView;
            actionPopup.IsVisible = true;
        }

        private void ActionPopup_Tapped(object sender, System.EventArgs e)
        {
            (sender as ContentView).IsVisible = false;
        }

        private void ExpandButton_Clicked(object sender, System.EventArgs e)
        {
            var answerLabel = (((sender as ImageButton).Parent as StackLayout).Children[1] as StackLayout).Children[1] as Label;
            answerLabel.IsVisible = !answerLabel.IsVisible;
        }

        private async void DatePicker_Unfocused(object sender, FocusEventArgs e)
        {
            await Device.InvokeOnMainThreadAsync(() =>
            {
                EntryDatePicker.Text = datePicker.Date.ToString("MM/dd/yyyy");
                (BindingContext as HelpPageViewModel).IssueDate = datePicker.Date;
            });
        }

        private async void TapGestureRecognizer_Tapped(object sender, System.EventArgs e)
        {
            await Device.InvokeOnMainThreadAsync(() =>
            {
                datePicker.Focus();
            });
        }

        private void DropDown_Tapped(object sender, System.EventArgs e)
        {
            var image = sender as Image;
            var id = image.ClassId; 
            switch(id)
            {
                case "IssueTypes":
                    issuePicker.Focus();
                    break;
                case "Severities":
                    severityPicker.Focus();
                    break;
                case "AppModes":
                    appModePicker.Focus();
                    break;
                case "Browsers":
                    browserPicker.Focus();
                    break;
                case "MobilePlatforms":
                    mobilePlatformPicker.Focus();
                    break;
            }
        }
    }
}