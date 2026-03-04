using System;
using System.Collections.Generic;

namespace QuiltsMobileApp.Models
{
    public class FeedbackResponseModel
    {
        public int totalCount { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int totalPages { get; set; }
        public bool hasPrevious { get; set; }
        public bool hasNext { get; set; }
        public List<Report> reports { get; set; }
    }

    public class Report
    {
        public string customer { get; set; }
        public string location { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public DateTime createdDate { get; set; }
    }
}
