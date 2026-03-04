using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using System;
using System.Linq;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;
using Grid = Microsoft.Maui.Controls.Grid;

namespace QuiltsMobileApp.Views
{
    public partial class ShipQuiltQRCodePage : ContentPage
    {
        private readonly ShipQuiltQRCodePageViewModel _viewModel;

        public ShipQuiltQRCodePage(Order type = null)
        {
            InitializeComponent();
            BindingContext = _viewModel = new ShipQuiltQRCodePageViewModel(Navigation, type);
        }

        void Checkbox_IsCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            try
            {
                var _isChecked = _viewModel.GetShipQuiltsCollection.Any(x => x.IsCheckboxChecked);
                if (_isChecked)
                {
                    _viewModel.IsShipQuilt = true;
                }
                else
                {
                    _viewModel.IsShipQuilt = false;
                }

                int _selectedCount = _viewModel.GetShipQuiltsCollection.Count(x => x.IsCheckboxChecked);
                var _isAllSelected = _selectedCount == _viewModel.GetShipQuiltsCollection.Count();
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
                var main_stack = (sender as Grid).Parent as VerticalStackLayout;
                var stack = main_stack.Children[1] as VerticalStackLayout;
                var data = e.Parameter as PalletQuiltDataResponseModel;
                if (data?.quilts?.Count != 0)
                {
                    stack.IsVisible = !stack.IsVisible;
                    var img = (sender as Grid).Children[2] as Image;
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
