using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.ViewModels;
using System;
using System.Linq;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using QuiltsMobileApp.Models;

namespace QuiltsMobileApp.Views
{
    public partial class CAorLUShipQuiltQRCodePage : ContentPage
    {
        private readonly CAorLUShipQuiltQRCodeViewModel _viewModel;
        public CAorLUShipQuiltQRCodePage()
        {
            InitializeComponent();
            BindingContext = _viewModel = new CAorLUShipQuiltQRCodeViewModel(Navigation);
        }

        protected async override void OnAppearing()
        {
            base.OnAppearing();
            if (AppStaticData.IsPallet || AppStaticData.IsMockPalletCreated)
            {
                _viewModel.IsQuiltAdd = true;
                await _viewModel.AddQuiltPallet(AppStaticData.PalletSerialnumber);
                AppStaticData.IsPallet = false;
                AppStaticData.IsMockPalletCreated = false;
            }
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
        private int _selectedCount1 { get; set; } = 0;
        private int _selectedCount2 { get; set; } = 0;
        private bool _isAllSelected { get; set; } = false;
        private bool _isChecked { get; set; } = false;

        void Checkbox_IsCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                _isChecked = _viewModel.QuiltPalletforUpdate.Any(x => x.IsCheckboxChecked);
                if (_isChecked)
                {
                    _viewModel.IsShipQuilt = true;
                }
                else
                {
                    _viewModel.IsShipQuilt = false;
                }

                _selectedCount1 = _viewModel.QuiltPalletforUpdate.Count(x => x.IsCheckboxChecked);
                _selectedCount2 = _viewModel.MockPalletforUpdate.Count(x => x.IsCheckboxChecked);
                _isAllSelected = _selectedCount1 + _selectedCount2 == _viewModel.QuiltPalletforUpdate.Count()
                                    + _viewModel.MockPalletforUpdate.Count();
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

        private void Checkbox_IsCheckedChanged_Mock(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                _isChecked = _viewModel.MockPalletforUpdate.Any(x => x.IsCheckboxChecked);
                if (_isChecked)
                {
                    _viewModel.IsShipQuilt = true;
                }
                else
                {
                    _viewModel.IsShipQuilt = false;
                }

                _selectedCount1 = _viewModel.QuiltPalletforUpdate.Count(x => x.IsCheckboxChecked);
                _selectedCount2 = _viewModel.MockPalletforUpdate.Count(x => x.IsCheckboxChecked);
                _isAllSelected = _selectedCount1 + _selectedCount2 == _viewModel.QuiltPalletforUpdate.Count()
                                    + _viewModel.MockPalletforUpdate.Count();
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


         private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {
            try
            {
                var main_stack = (sender as Microsoft.Maui.Controls.Grid).Parent as VerticalStackLayout;
                var stack = main_stack.Children[1] as VerticalStackLayout;
                var data = e.Parameter as PalletQuiltDataResponseModel;
                if (data?.quilts?.Count != 0)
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
