using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using System;
using System.Linq;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Views
{
    public partial class CAorLUCreatePalletPage : ContentPage
    {
        private readonly CAorLUCreatePalletPageViewModel _viewModel;

        private int _typeid = 0;
        private int _statusid = 0;
        private int _count = 0;

        public CAorLUCreatePalletPage()
        {
            InitializeComponent();
            BindingContext = _viewModel = new CAorLUCreatePalletPageViewModel(Navigation);

        }

        void Checkbox_IsCheckedChanged(object sender, TappedEventArgs e)
        {
            //PalletQuiltDataResponseModel model = (PalletQuiltDataResponseModel)((IntelliAbb.Xamarin.Controls.Checkbox)sender).BindingContext;
            PalletQuiltDataResponseModel model = null;

            if (model != null)
            {
                if (model.IsCheckboxChecked)
                {
                    if (_typeid == 0 && _statusid == 0)
                    {
                        _typeid = Convert.ToInt32(model.masterQuiltTypeId);
                        _statusid = model.statusId;
                        _count++;
                    }
                    else
                    {
                        if (_typeid == Convert.ToInt32(model.masterQuiltTypeId) && _statusid == Convert.ToInt32(model.statusId))
                        {
                            _count++;
                        }
                        else
                        {
                            _viewModel.Toast.ShortAlert("Select Quilt with same type and status");
                            _count++;
                            model.IsCheckboxChecked = false;
                        }
                    }
                }
                else
                {
                    _count--;
                    if (_count == 0)
                    {
                        _typeid = 0;
                        _statusid = 0;
                    }
                }

            }

            try
            {
                var _isChecked = _viewModel.QuiltListForCreate.Any(x => x.IsCheckboxChecked);
                if (_isChecked)
                {
                    _viewModel.IsCreatePallet = true;
                }
                else
                {
                    _viewModel.IsCreatePallet = false;
                }
            }
            catch (Exception)
            {
                _viewModel.Toast.ShortAlert(Constants.SomethingWentWrong);
            }
        }

        private void Search_Unfocused(object sender, FocusEventArgs e)
        {
            string srchitem = Search.Text;
            if (!string.IsNullOrEmpty(srchitem))
            {
                if (!System.Text.RegularExpressions.Regex.IsMatch(srchitem, @"^(\s*([a-zA-Z]{2}[0-9]{6}[aA]\w{4})\s*|\s*([a-zA-Z]{2}[0-9]{6}[aA]\w{4})(\s?,\s?[a-zA-Z]{2}[0-9]{6}[aA]\w{4})+\s*)$"))
                {
                    LblSerialError.Text = "Please Input Correct Serial Number";
                    LblSerialError.IsVisible = true;
                }
                else
                {
                    _viewModel.IsQuiltsAdd = true;
                    LblSerialError.Text = string.Empty;
                    LblSerialError.IsVisible = false;
                }
            }
            else
            {
                _viewModel.IsQuiltsAdd = false;
                LblSerialError.IsVisible = false;
            }
        }

        private void Search_Focused(object sender, FocusEventArgs e)
        {
            _viewModel.IsQuiltsAdd = false;
            LblSerialError.IsVisible = false;
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            string srchitem = Search.Text;
            LblSerialError.Text = string.Empty;
            LblSerialError.IsVisible = false;
            if (!string.IsNullOrEmpty(srchitem))
            {
                if (System.Text.RegularExpressions.Regex.IsMatch(srchitem, @"^(\s*([a-zA-Z]{2}[0-9]{6}[aA]\w{4})\s*|\s*([a-zA-Z]{2}[0-9]{6}[aA]\w{4})(\s?,\s?[a-zA-Z]{2}[0-9]{6}[aA]\w{4})+\s*)$"))
                {
                    _viewModel.IsQuiltsAdd = true;
                }
            }
            else
            {
                _viewModel.IsQuiltsAdd = false;
            }
        }


        private void SearchQuiltNumber_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (SearchQuiltNumber.Text != null)
            {
                _viewModel.IsCreatePallet = true;

            }
        }
    }
}
