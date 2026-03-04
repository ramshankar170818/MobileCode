using System;
using System.Collections.Generic;
using System.Text;

namespace QuiltsMobileApp.Models
{
    public class JiraModel
    {
        public int id { get; set; }
        public string jiraId { get; set; }
        public string name { get; set; }
    }

    public class JiraSupportRequest
    {
        public string summary { get; set; }
        public string description { get; set; }
        public string issueType { get; set; }
        public string priority { get; set; }
        public string browserUsed { get; set; }
        public string otherBrowser { get; set; }
        public string contact { get; set; }
        public string appMode { get; set; }
        public DateTime date { get; set; }
        public string mobilePlatform { get; set; }
    }

    public class JiraSupportResponse
    {
        public string issueKey { get; set; }
        public bool result { get; set; }
        public string message { get; set; }
    }
}
