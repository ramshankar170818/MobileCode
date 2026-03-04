using System;
using System.Collections.Generic;
using System.Text;

namespace QuiltsMobileApp.Models
{
    public class ReceiveShipmentErrorDetails
    {
        public List<ReceiveShipmentErrorModel> ReceiveShipmentErrorModels { get; set; }
        public string ReceiveShipmentErrorType { get; set; }
    }
        
    public class ReceiveShipmentErrorModel
    {
        public string SerialNumber { get; set; }
        public int InventoryStatusId { get; set; }
        public string InventoryStatus { get; set; }
        public string InventoryType { get; set; }
    }

    public enum ReceiveShipmentErrorTypeEnum
    {
        IncorrectSerialNumber = 1,
        IncorrectOrderMapping,
        IncorrectInventoryStatus,
        ConsignedLocationError,
        ReceiveError,
        IncorrectPartNumber,
        SameLocationAsDestination
    }
}
