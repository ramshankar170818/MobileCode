using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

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