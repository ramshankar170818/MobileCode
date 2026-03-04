using System.Collections.Generic;

namespace QuiltsMobileApp.Models
{
    public class FeedbackRequestModel
    {
        public string sortByColumn { get; set; }
        public bool sortAscendingOrder { get; set; }
        public string searchBy { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int companyId { get; set; }
        public List<object> locationIds { get; set; }
        public object startDate { get; set; }
        public object endDate { get; set; }
    }
}
