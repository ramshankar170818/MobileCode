using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Models
{
    public class CompanyModel : BindableObject
    {
        public int id { get; set; }
        public string name { get; set; }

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
    public class OrderModel
    {
        public int orderId { get; set; }
        public string orderNumber { get; set; }
    }

    public class CustomerModel : BindableObject
    {
        public int id { get; set; }
        public string name { get; set; }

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

    public class ShipQuiltLocationPageModel : BindableObject
    {
        public int id { get; set; }
        public string name { get; set; }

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
    public class ShipQuiltCarrierPageModel : BindableObject
    {
        public int id { get; set; }
        public string name { get; set; }
        public object phoneNumber { get; set; }
        public object additionalNotes { get; set; }
        public bool isPreferred { get; set; }
        public int customerId { get; set; }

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
    public class ShipmentEtaResponsePageModel : BindableObject
    {
        public int id { get; set; }
        public string name { get; set; }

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
    public class ShipmentTypeModel : BindableObject
    {
        public int id { get; set; }
        public string name { get; set; }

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

    public class ConsignedCustomerModel : BindableObject
    {
        public int id { get; set; }
        public string customerName { get; set; }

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
