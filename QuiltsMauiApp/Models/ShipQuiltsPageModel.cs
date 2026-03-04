using System.Collections.ObjectModel;

namespace QuiltsMobileApp.Models
{
    public class ShipQuiltsPageModel
    {
        public int totalCount { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int totalPages { get; set; }
        public bool hasPrevious { get; set; }
        public bool hasNext { get; set; }
        public ObservableCollection<Order> orders { get; set; }
    }

    public class Order
    {
        public int customerId { get; set; }
        public string customerName { get; set; }
        public string customerNumber { get; set; }
        public int companyId { get; set; }
        public string companyName { get; set; }
        public int orderId { get; set; }
        public string orderNumber { get; set; }
        public int orderTypeId { get; set; }
        public int quiltsAdded { get; set; }
        public int quiltsAssigned { get; set; }
        public int quiltsShipped { get; set; }
        public int quiltsRemaining { get; set; }
        public int quiltsRemainingtoShip => quiltsAdded - quiltsShipped;
        public ShipToModel shipTo { get; set; }

        public bool IsShipmentEnable => quiltsAdded > 0 && quiltsRemainingtoShip >= 0 && quiltsAdded != quiltsShipped;
    }
}
