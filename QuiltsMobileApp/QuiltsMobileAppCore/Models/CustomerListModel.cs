using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Models
{
    public class CustomerListModel : BindableObject
    {
        public string customerNumber { get; set; }
        public int id { get; set; }
        public string name { get; set; }

        private bool _seperator = true;

        public bool Seperator
        {
            get { return _seperator; }
            set { _seperator = value; OnPropertyChanged(); }
        }

    }
}
