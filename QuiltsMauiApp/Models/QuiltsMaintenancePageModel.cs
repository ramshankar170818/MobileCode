using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Models
{
    public class QuiltsMaintenancePageModels : BindableObject
    {
        public int id { get; set; }
        public string name { get; set; }
        public bool IsChecked { get; set; }
        public ObservableCollection<SubStatus> subStatus { get; set; }
        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                _isExpanded = value;
                OnPropertyChanged();
            }
        }
    }
    public class SubStatus : BindableObject
    {
        public int id { get; set; }
        public string subName { get; set; }

        private bool _isSubItemChecked = false;
        public bool SubItemChecked
        {
            get { return _isSubItemChecked; }
            set
            {
                _isSubItemChecked = value;
                OnPropertyChanged(nameof(SubItemChecked));
            }
        }
    }

    public class QuiltPalletStatusUpdate
    {
        public List<string> serialNumbers { get; set; }
        public int statusId { get; set; }
    }

}
