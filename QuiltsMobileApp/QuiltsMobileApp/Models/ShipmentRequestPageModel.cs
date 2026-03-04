using System;
using System.Collections.Generic;

namespace QuiltsMobileApp.ViewModels
{
    public class ShipmentRequestPageModel
    {
        public int id { get; set; }
        public int orderId { get; set; }
        public string orderNumber { get; set; }
        public int customerGroupId { get; set; }
        public int shipmentTypeId { get; set; }
        public int locationId { get; set; }
        public int shipmentETAId { get; set; }
        public int carrierId { get; set; }
        public string carrierName { get; set; }
        public List<string> inventories { get; set; }
        public string additionalNotes { get; set; }
        public string proNumber { get; set; }
        public string shipmentNumber { get; set; }
        public string airWayBillNo { get; set; }
        public DateTime shippingDate { get; set; }
        public bool ignoreInvalidQuilts { get; set; }
        public bool confirmAssignShip { get; set; }
        public bool confirmCustomerAssign { get; set; }

    }
}

