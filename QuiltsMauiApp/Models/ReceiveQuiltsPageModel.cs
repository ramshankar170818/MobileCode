using System.Collections.Generic;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Models
{
    public class OrderTypePageModel : BindableObject
    {
        public int id { get; set; }
        public string name { get; set; }
        private bool _seperator = true;
        public bool Seperator
        {
            get { return _seperator; }
            set { _seperator = value; OnPropertyChanged(); }
        }
    }
    public class ReceiveQuiltsRequestPageModel
    {
        public int orderId { get; set; }
        public int customerId { get; set; }
        public int mockPalletId { get; set; }
        public bool sendEmail { get; set; }
        public bool ignoreInvalidQuilts { get; set; }
        public bool receiveAndCreatePallet { get; set; }
        public int protectedCount { get; set; }
        public int autoshipSourceLocationId { get; set; }
        public bool ignoreProtectedShipmentConfirmation { get; set; }
        public List<string> inventories { get; set; }
    }

}
