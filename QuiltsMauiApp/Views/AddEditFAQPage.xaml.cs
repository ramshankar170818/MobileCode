using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AddEditFAQPage : ContentPage
    {
        public AddEditFAQPage(MobileApplicationFAQ FAQ)
        {
            InitializeComponent();
            BindingContext = new AddEditFAQPageViwModel(Navigation, FAQ);
        }
    }
}