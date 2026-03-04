using System;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Models
{
    public class ConsignedOrderDetailsModel
    {
        public int totalCount { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int totalPages { get; set; }
        public bool hasPrevious { get; set; }
        public bool hasNext { get; set; }
        public ObservableCollection<Inventory> inventories { get; set; }

    }
    public class Inventory : BindableObject
    {
        public string orderNumber { get; set; }
        public string quiltSerialNumber { get; set; }
        public int quiltStatusId { get; set; }
        public string quiltStatus { get; set; }
        public int customerId { get; set; }
        public string customerName { get; set; }
        public int locationId { get; set; }
        public string location { get; set; }
        public string palletNumber { get; set; }
        public DateTime? shipDate { get; set; }
        public DateTime? receiveDate { get; set; }
        public int totalRecords { get; set; }


        private string _selectedColor = "#444444";
        public string SelectedColor
        {
            get { return _selectedColor; }
            set { _selectedColor = value; OnPropertyChanged(); }
        }

        private bool _seperator = true;
        public bool Seperator
        {
            get { return _seperator; }
            set { _seperator = value; OnPropertyChanged(); }
        }
    }
}
