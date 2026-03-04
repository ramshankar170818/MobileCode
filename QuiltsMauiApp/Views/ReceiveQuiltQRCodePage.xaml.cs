using QuiltsMobileApp.ViewModels;
using System;
using System.Linq;
using Microsoft.Maui.Controls.Compatibility;
using QuiltsMobileApp.Models;
using Microsoft.Maui.Controls;
namespace QuiltsMobileApp.Views
{
    public partial class ReceiveQuiltQRCodePage : ContentPage
    {
        private readonly ReceiveQuiltQRCodePageViewModel _viewModel;

        public ReceiveQuiltQRCodePage()
        {
            InitializeComponent();
            BindingContext = _viewModel = new ReceiveQuiltQRCodePageViewModel(Navigation);
        }
        void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            string srchitem = Search.Text;
            LblSerialError.Text = string.Empty;
            LblSerialError.IsVisible = false;
            if (!string.IsNullOrEmpty(srchitem))
            {
                if (System.Text.RegularExpressions.Regex.IsMatch(Search.Text, @"^\s*(([a-zA-Z]{2}\d{6}[aA]\w{4})|([Pp][Ii][Dd][a-zA-Z]\d{5})|([a-zA-Z]{2}\d{6}[aA]\w{4})(\s?,\s?([a-zA-Z]{2}\d{6}[aA]\w{4}|[Pp][Ii][Dd][a-zA-Z]\d{5}))+|([Pp][Ii][Dd][a-zA-Z]\d{5})(\s?,\s?([a-zA-Z]{2}\d{6}[aA]\w{4}|[Pp][Ii][Dd][a-zA-Z]\d{5}))+)\s*$"))
                {
                    _viewModel.IsQuiltAdd = true;
                }
            }
            else
            {
                _viewModel.IsQuiltAdd = false;
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            MainThread.BeginInvokeOnMainThread( async () =>
            {
                //await Task.Delay(2000); // Ensure the layout is updated
                //PlusIcon.Padding = new Thickness(12); // Ensure the layout is updated
            }); 
        }


        void Checkbox_IsCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                var _isChecked = _viewModel.QuiltPalletforReceive.Any(x => x.IsCheckboxChecked);
                if (_isChecked)
                {
                    _viewModel.IsReceiveQuilt = true;
                }
                else
                {
                    _viewModel.IsReceiveQuilt = false;
                }

                int _selectedCount = _viewModel.QuiltPalletforReceive.Count(x => x.IsCheckboxChecked);
                var _isAllSelected = _selectedCount == _viewModel.QuiltPalletforReceive.Count();
                if (_isAllSelected)
                {
                    _viewModel.SelectAndClear = "Clear All";
                }
                else
                {
                    _viewModel.SelectAndClear = "Select All";
                }
            }
            catch (Exception)
            {
                /*Ignore*/
            }

        }

        void Search_Unfocused(object sender, FocusEventArgs e)
        {
            string srchitem = Search.Text;
            if (!string.IsNullOrEmpty(srchitem))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(Search.Text, @"^\s*(([a-zA-Z]{2}\d{6}[aA]\w{4})|([Pp][Ii][Dd][a-zA-Z]\d{5})|([a-zA-Z]{2}\d{6}[aA]\w{4})(\s?,\s?([a-zA-Z]{2}\d{6}[aA]\w{4}|[Pp][Ii][Dd][a-zA-Z]\d{5}))+|([Pp][Ii][Dd][a-zA-Z]\d{5})(\s?,\s?([a-zA-Z]{2}\d{6}[aA]\w{4}|[Pp][Ii][Dd][a-zA-Z]\d{5}))+)\s*$"))
                {
                    LblSerialError.Text = "Please Input Correct Serial Number";
                    LblSerialError.IsVisible = true;
                }
                else
                {
                    _viewModel.IsQuiltAdd = true;
                    LblSerialError.Text = string.Empty;
                    LblSerialError.IsVisible = false;
                }
            }
            else
            {
                _viewModel.IsQuiltAdd = false;
                LblSerialError.IsVisible = false;
            }
        }

        void Search_Focused(object sender, FocusEventArgs e)
        {
            _viewModel.IsQuiltAdd = false;
            LblSerialError.IsVisible = false;

        }

        private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {
            try
            {
                var main_stack = (sender as Microsoft.Maui.Controls.Grid).Parent as VerticalStackLayout;
                var stack = main_stack.Children[1] as Microsoft.Maui.Controls.StackLayout;
                var data = e.Parameter as PalletQuiltDataResponseModel;
                if (data.quilts?.Count != 0)
                {
                    stack.IsVisible = !stack.IsVisible;
                    var img = (sender as Microsoft.Maui.Controls.Grid).Children[2] as Image;
                    img.Source = stack.IsVisible ? "minus.png" : "plus.png";
                }
                else
                    return;
            }
            catch (Exception ex)
            {
                
            }
        }
        
    }
}
