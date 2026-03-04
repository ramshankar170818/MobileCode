using System.Collections.ObjectModel;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Models
{
    public class PalletPageModel
    {

        public int totalCount { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int totalPages { get; set; }
        public bool hasPrevious { get; set; }
        public bool hasNext { get; set; }
        public ObservableCollection<PalletDetailListModel> pallets { get; set; }


    }

    public class PalletDetailListModel
    {
        public int id { get; set; }
        public string serialNumber { get; set; }
        public string description { get; set; }
        public int palletStatusId { get; set; }
        public string palletStatus { get; set; }
        public int totalQuilts { get; set; }
        public ObservableCollection<QuiltDetailListModel> quilts { get; set; }


    }

    public class QuiltDetailListModel : BindableObject
    {
        public int id { get; set; }
        public string serialNumber { get; set; }
        public int quiltTypeId { get; set; }
        public string quiltType { get; set; }
        public int masterQuiltTypeId { get; set; }
        public string masterQuiltType { get; set; }
        public int quiltStatusId { get; set; }
        public string quiltStatus { get; set; }
        public int palletId { get; set; }
        public string privateToCustomer { get; set; }
        public bool assignedToCustomer { get; set; }
        public object assignedDate { get; set; }
        public int protectedCount { get; set; }
        public string locationName { get; set; }

        private bool _isCheckboxChecked = true;
        public bool IsCheckboxChecked
        {
            get { return _isCheckboxChecked; }
            set
            {
                _isCheckboxChecked = value;
                OnPropertyChanged(nameof(IsCheckboxChecked));
            }
        }
    }

}
