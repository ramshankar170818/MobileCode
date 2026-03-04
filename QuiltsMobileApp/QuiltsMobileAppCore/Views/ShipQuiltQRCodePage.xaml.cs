using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using System;
using System.Linq;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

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

        void Checkbox_IsCheckedChanged(object sender, TappedEventArgs e)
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

    }
}
