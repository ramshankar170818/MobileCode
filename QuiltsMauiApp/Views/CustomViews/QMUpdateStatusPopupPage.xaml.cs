using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls.Compatibility;
using RGPopup.Maui.Pages;
using QuiltsMobileAppCore.Helpers;
using StackLayout = Microsoft.Maui.Controls.StackLayout;
using Grid = Microsoft.Maui.Controls.Grid;

namespace QuiltsMobileApp.Views.CustomViews
{
    public partial class QMUpdateStatusPopupPage : PopupPage
    {
        private readonly QuiltsMaintenancePageViewModel _viewModel;
        private readonly ObservableCollection<QuiltsMaintenancePageModels> quiltpalletList;

        public QMUpdateStatusPopupPage(QuiltPalletStatusUpdate quiltPalletStatusUpdate, ObservableCollection<QuiltsMaintenancePageModels> quiltPalletStatusList)
        {
            InitializeComponent();
            BindingContext = _viewModel = new QuiltsMaintenancePageViewModel(Navigation, quiltPalletStatusUpdate);
            quiltpalletList = quiltPalletStatusList;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            quiltpalletList.ForEach(model =>
            {
                model.IsChecked = false;
                model.IsExpanded = false;
                model.subStatus?.ForEach(subStatus => subStatus.SubItemChecked = false);
            });
            _viewModel.QuiltPalletStatusList = quiltpalletList;
        }
        private void TapGestureRecognizer_Tapped(object sender, System.EventArgs e)
        {
            // var parent_stack= (((RadioButton)sender).Parent as Grid).Parent as VerticalStackLayout;
            QuiltsMaintenancePageModels model = (QuiltsMaintenancePageModels)((RadioButton)sender).BindingContext;
            // (parent_stack.Children[1] as VerticalStackLayout).IsVisible = model?.subStatus?.Count > 0 ? true : false;
            var list = _viewModel.QuiltPalletStatusList;
            foreach (var item in list)
            {
                item.IsExpanded = false;
            }
            _viewModel.QuiltPalletStatusList = list;
            if (model.IsChecked && model.id != 7)
            {
                model.IsExpanded = false;
                _viewModel.SelectedStatusId = model.id;
                _viewModel.IsUpdateColor = true;
                _viewModel.IsUpdateStatusEnable = true;
                var subStatusItems = _viewModel.QuiltPalletStatusList
                                    .Where(item1 => item1.subStatus != null)
                                    .SelectMany(item1 => item1.subStatus);

                foreach (var item in subStatusItems)
                {
                    item.SubItemChecked = false;
                }

            }
            else
            {
                model.IsExpanded = true;
                _viewModel.SelectedStatusId = 0;
                _viewModel.IsUpdateColor = false;
                _viewModel.IsUpdateStatusEnable = false;
            }
        }

        private void TapGestureRecognizer_Tapped_1(object sender, System.EventArgs e)
        {
            SubStatus model = (SubStatus)((RadioButton)sender).BindingContext;
            if (model.SubItemChecked)
            {
                _viewModel.SelectedStatusId = model.id;
                _viewModel.IsUpdateColor = true;
                _viewModel.IsUpdateStatusEnable = true;
            }
        }

        private void TapGestureRecognizer_Tapped_2(object sender, System.EventArgs e)
        {
            QuiltsMaintenancePageModels model = (QuiltsMaintenancePageModels)((Grid)sender).BindingContext;
            var list = _viewModel.QuiltPalletStatusList;
            foreach (var item in list)
            {
                item.IsExpanded = false;
            }                            
            _viewModel.QuiltPalletStatusList = list;
            _viewModel.SelectedStatusId = 0;
            _viewModel.IsUpdateColor = false;
            _viewModel.IsUpdateStatusEnable = false;
            if (model.id != 7)
            {
                _viewModel.SelectedStatusId = model.id;
                _viewModel.IsUpdateColor = true;
                _viewModel.IsUpdateStatusEnable = true;
                var subStatusItems = _viewModel.QuiltPalletStatusList
                                    .Where(item1 => item1.subStatus != null)
                                    .SelectMany(item1 => item1.subStatus);

                foreach (var item in subStatusItems)
                {
                    item.SubItemChecked = false;
                }

            }
        }
    }
}
