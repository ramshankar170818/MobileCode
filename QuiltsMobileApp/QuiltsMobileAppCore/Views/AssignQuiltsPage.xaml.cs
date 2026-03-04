using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AssignQuiltsPage : ContentPage
    {
        private readonly AssignQuiltsPageViewModel _viewModel;
        public AssignQuiltsPage()
        {
            InitializeComponent();
            BindingContext = _viewModel = new AssignQuiltsPageViewModel(Navigation);
        }


        protected override void OnAppearing()
        {
            base.OnDisappearing();
        }

        private void SearchCustomer_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                SearchBar searchBar = (SearchBar)sender;
                string srchitem = searchBar.Text;
                if (!string.IsNullOrEmpty(srchitem))
                {
                    var res = _viewModel.CustomerList.Where(x => x.name.ToLower().Contains(srchitem.ToLower()));
                    _viewModel.CustomerList = new ObservableCollection<CustomerListModel>(res);
                }
                else
                {
                    _viewModel.CustomerList = _viewModel.customerList;
                }
            }
            catch (Exception)
            {
                /*ignore*/
            }
        }
    }
}