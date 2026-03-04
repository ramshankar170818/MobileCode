using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using System;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CreatePalletPage : ContentPage
    {
        private readonly CreatePalletPageViewModel _viewModel;

        private int Typeid { get; set; } = 0;
        private int Statusid { get; set; } = 0;
        private int Count { get; set; } = 0;

        public CreatePalletPage()
        {
            InitializeComponent();
            BindingContext = _viewModel = new CreatePalletPageViewModel(Navigation);
        }



        void Checkbox_IsCheckedChanged(System.Object sender, Xamarin.Forms.TappedEventArgs e)
        {
            PalletQuiltDataResponseModel model = (PalletQuiltDataResponseModel)((IntelliAbb.Xamarin.Controls.Checkbox)sender).BindingContext;

            if (model != null)
            {
                if (model.IsCheckboxChecked)
                {
                    if (Typeid == 0 && Statusid == 0)
                    {
                        Typeid = Convert.ToInt32(model.masterQuiltTypeId);
                        Statusid = model.statusId;
                        Count++;
                    }
                    else
                    {
                        if (Typeid == Convert.ToInt32(model.masterQuiltTypeId) && Statusid == Convert.ToInt32(model.statusId))
                        {
                            Count++;
                        }
                        else
                        {
                            _viewModel.Toast.ShortAlert("Select Quilt with same type and status");
                            Count++;
                            model.IsCheckboxChecked = false;
                        }
                    }
                }
                else
                {
                    Count--;
                    if (Count == 0)
                    {
                        Typeid = 0;
                        Statusid = 0;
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
                int selectedCount = _viewModel.QuiltListForCreate.Count(x => x.IsCheckboxChecked);
                bool isAllSelected = selectedCount == _viewModel.QuiltListForCreate.Count();
                if (isAllSelected)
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

    }

}


