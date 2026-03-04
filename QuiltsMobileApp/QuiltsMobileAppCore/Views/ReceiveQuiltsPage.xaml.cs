using QuiltsMobileApp.Models;
using QuiltsMobileApp.ViewModels;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Views
{
    public partial class ReceiveQuiltsPage : ContentPage
    {
        public ReceiveQuiltsPage(List<string> receiveQPlist, ObservableCollection<PalletQuiltDataResponseModel> receiveQPModellist, bool createAndReceive)
        {
            InitializeComponent();
            BindingContext = new ReceiveQuiltsPageViewModel(Navigation, receiveQPlist, receiveQPModellist, createAndReceive);
        }

    }
}