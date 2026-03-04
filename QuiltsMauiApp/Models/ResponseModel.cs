using Newtonsoft.Json;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace QuiltsMobileApp.Models
{
    public class ResponseModel<T>
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("statusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("data")]
        public T Data { get; set; }

        [JsonProperty("errorType")]
        public string ErrorType { get; set; }

        [JsonProperty("exception")]
        public string Exception { get; set; }
    }

    public class ResponseModelNew<T>
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("statusCode")]
        public int StatusCode { get; set; }

        [JsonProperty("data")]
        public ObservableCollection<T> Data { get; set; }

        [JsonProperty("errorType")]
        public string ErrorType { get; set; }

        [JsonProperty("exception")]
        public string Exception { get; set; }

        [JsonProperty("errorDetails")]
        public List<string> ErrorDetails { get; set; }
    }
}
