using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AssignAndSaveQuiltPage : ContentPage
    {
        public AssignAndSaveQuiltPage(CustomerListModel customerListModel, OrderOpenResponseModel orderdetails, QuiltPalletforAssign quiltPalletforAssign)
        {
            InitializeComponent();
            BindingContext = new AssignAndSaveQuiltViewModel(Navigation, customerListModel, orderdetails, quiltPalletforAssign);
        }
    }
}