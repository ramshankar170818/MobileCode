using QuiltsMobileApp.ViewModels;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Grid = Microsoft.Maui.Controls.Grid;
using StackLayout = Microsoft.Maui.Controls.StackLayout;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.Controls;
using CommunityToolkit.Maui.Core.Platform;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class HelpPage : ContentPage
    {
        internal HelpPageViewModel ViewModel => BindingContext as HelpPageViewModel;
        public HelpPage()
        {
            try
            {
                InitializeComponent();
                BindingContext = new HelpPageViewModel(Navigation);
                ViewModel.ClosePickerEvent += ClosePicker;
#if IOS
                SummaryEditorPlaceholder.IsVisible = true;            
#endif

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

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
            #if IOS
                if (ViewModel.FeedbackTabIsVisible && ViewModel.SupportTabIsVisible)
                {
                    supportFrame.HeightRequest = 66;
                }
            #endif
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            ClosePicker();
        }

        private void ActionButton_Clicked(object sender, System.EventArgs e)
        {
            var actionPopup = ((((sender as Button).Parent as Grid).Parent as Frame).Parent as Grid).Children[1] as ContentView;
            actionPopup.IsVisible = true;
        }

        private void ActionPopup_Tapped(object sender, System.EventArgs e)
        {
            (sender as ContentView).IsVisible = false;
        }

        private void ExpandButton_Clicked(object sender, System.EventArgs e)
        {
            var model = (sender as ImageButton).CommandParameter as MobileApplicationFAQ;
            model.AnswerIsVisible = !model.AnswerIsVisible;
            // var answerLabel = (((sender as ImageButton).Parent as Grid).Parent as Grid).Children[1] as Label;
            // answerLabel.IsVisible = !answerLabel.IsVisible;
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
            switch (id)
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

        private void CustomEditor_Focused(object sender, FocusEventArgs e)
        {
#if IOS
            SummaryEditorPlaceholder.IsVisible = false;
#endif
        }

        private void CustomEditor_Unfocused(object sender, FocusEventArgs e)
        {
#if IOS
            {
                if (string.IsNullOrWhiteSpace(SummaryEditor.Text))
                {
                    SummaryEditorPlaceholder.IsVisible = true;
                }
                else
                {
                    SummaryEditorPlaceholder.IsVisible = false;
                }
            }
#endif
        }

        private void ClosePicker()
        {
#if IOS
            if (issuePicker.IsFocused)
            {
                issuePicker.Unfocus();
            }
            if (severityPicker.IsFocused)
            {
                severityPicker.Unfocus();
            }
            if (appModePicker.IsFocused)
            {
                appModePicker.Unfocus();
            }
            if (browserPicker.IsFocused)
            {
                browserPicker.Unfocus();
            }
            if (mobilePlatformPicker.IsFocused)
            {
                mobilePlatformPicker.Unfocus();
            }
            if (datePicker.IsFocused)
            {
                datePicker.Unfocus();
            }
             if (contactNumberEntry.IsFocused)
            {
                contactNumberEntry.Unfocus();
            }
#endif
        }

        private void TapGestureRecognizer_Tapped1(object sender, TappedEventArgs e)
        {
            contactNumberEntry.Unfocus();
        }

    }
}