using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using System;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AddMergePage : ContentPage
    {
        private readonly AddMergePageViewModel _viewModel;
        public AddMergePage(PalletDetailListModel palletlist)
        {
            InitializeComponent();
            BindingContext = _viewModel = new AddMergePageViewModel(Navigation, palletlist);

            if (palletlist != null)
            {
                MasterTypeId = palletlist.quilts[0].masterQuiltTypeId;
            }
            Selectedcount = 0;
        }


        private int Selectedcount { get; set; }
        private int MasterTypeId { get; set; }
        void Checkbox_IsCheckedChanged(object sender, CheckedChangedEventArgs e)
        {
            var checkBox = sender as CheckBox;
            PalletQuiltDataResponseModel model = checkBox.BindingContext as PalletQuiltDataResponseModel;

            if (model.quilts != null)
            {
                if (model.IsCheckboxChecked && model.quilts[0].masterQuiltTypeId != MasterTypeId)
                {
                    model.IsCheckboxChecked = false;
                    _viewModel.Toast.LongAlert("You can only Add/Merge with the same type");
                }
                else
                {
                    foreach (var quilt in model.quilts)
                        quilt.IsCheckboxCheckedNew = model.IsCheckboxChecked;

                    _viewModel.IsSavePalletButtonColorVisible = model.IsCheckboxChecked;
                }
            }
            else
            {
                if (model.IsCheckboxChecked && Convert.ToInt32(model.masterQuiltTypeId) != MasterTypeId)
                {
                    model.IsCheckboxChecked = false;
                    _viewModel.Toast.LongAlert("You can only Add/Merge with the same type");
                }
                else
                {
                    Selectedcount += model.IsCheckboxChecked ? 1 : -1;
                    _viewModel.IsSavePalletButtonColorVisible = Selectedcount > 0;
                }
            }

            if (Selectedcount == 0)
                _viewModel.SelectAndClear = "Select All";

        }

        private void Checkbox_IsCheckedChanged_1(object sender, CheckedChangedEventArgs e)
        {
            var checkBox = (CheckBox)sender;
            Quilt model1 = checkBox.BindingContext as Quilt;

            if (!model1.IsCheckboxCheckedNew)
            {
                UpdateSelectedCount(-1);
                return;
            }
            if (Convert.ToInt32(model1.masterQuiltTypeId) != MasterTypeId)
            {
                model1.IsCheckboxCheckedNew = false;
                _viewModel.Toast.LongAlert("You can only Add/Merge with the same type");
            }
            else
            {
                UpdateSelectedCount(1);
            }
        }
        private void UpdateSelectedCount(int countChange)
        {
            Selectedcount += countChange;
            _viewModel.IsSavePalletButtonColorVisible = Selectedcount > 0;

            if (Selectedcount == 0)
            {
                _viewModel.SelectAndClear = "Select All";
            }
        }

        private void Search_Unfocused(object sender, FocusEventArgs e)
        {
            if (string.IsNullOrEmpty(Search.Text))
            {
                _viewModel.IsQuiltOrPalletAdd = false;
                LblSerialError.IsVisible = false;
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(Search.Text, @"^\s*(([a-zA-Z]{2}\d{6}[aA]\w{4})|([Pp][Ii][Dd][a-zA-Z]\d{5})|([a-zA-Z]{2}\d{6}[aA]\w{4})(\s?,\s?([a-zA-Z]{2}\d{6}[aA]\w{4}|[Pp][Ii][Dd][a-zA-Z]\d{5}))+|([Pp][Ii][Dd][a-zA-Z]\d{5})(\s?,\s?([a-zA-Z]{2}\d{6}[aA]\w{4}|[Pp][Ii][Dd][a-zA-Z]\d{5}))+)\s*$"))
            {
                LblSerialError.Text = "Please Input Correct Serial Number";
                LblSerialError.IsVisible = true;
            }
            else
            {
                _viewModel.IsQuiltOrPalletAdd = true;
                LblSerialError.Text = string.Empty;
                LblSerialError.IsVisible = false;
            }
        }

        private void Search_Focused(object sender, FocusEventArgs e)
        {
            _viewModel.IsQuiltOrPalletAdd = false;
            LblSerialError.IsVisible = false;
        }

        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            LblSerialError.Text = string.Empty;
            LblSerialError.IsVisible = false;
            if (string.IsNullOrEmpty(Search.Text))
            {
                _viewModel.IsQuiltOrPalletAdd = false;
                return;
            }
            if (System.Text.RegularExpressions.Regex.IsMatch(Search.Text, @"^\s*(([a-zA-Z]{2}\d{6}[aA]\w{4})|([Pp][Ii][Dd][a-zA-Z]\d{5})|([a-zA-Z]{2}\d{6}[aA]\w{4})(\s?,\s?([a-zA-Z]{2}\d{6}[aA]\w{4}|[Pp][Ii][Dd][a-zA-Z]\d{5}))+|([Pp][Ii][Dd][a-zA-Z]\d{5})(\s?,\s?([a-zA-Z]{2}\d{6}[aA]\w{4}|[Pp][Ii][Dd][a-zA-Z]\d{5}))+)\s*$"))
            {
                _viewModel.IsQuiltOrPalletAdd = true;
            }
        }

    }

}