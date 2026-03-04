using System.Collections.ObjectModel;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls;
using Microsoft.Maui;

namespace QuiltsMobileApp.Models
{
    public class QultTypsebyOrderResponse : BindableObject
    {
        public int quiltTypeId { get; set; }
        public string quiltType { get; set; }
        public int totalQuiltsOrdered { get; set; }
        public int quiltsRemaining { get; set; }
        public string partNumber { get; set; }

        private bool _seperator = true;
        public bool Seperator
        {
            get { return _seperator; }
            set
            {
                _seperator = value;
                OnPropertyChanged();
            }
        }
    }
    public class TypeAndLocationResponse
    {
        public ObservableCollection<QultTypsebyOrderResponse> quiltTypeCount { get; set; }
        public ShipToModel shipTo { get; set; }
    }
}
