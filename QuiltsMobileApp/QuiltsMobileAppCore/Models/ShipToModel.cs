namespace QuiltsMobileApp.Models
{

    public class ShipToModel
    {
        public int id { get; set; }
        public int customerId { get; set; }
        public string name { get; set; }
        public int locationTypeId { get; set; }
        public string locationType { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public int stateId { get; set; }
        public string state { get; set; }
        public int countryId { get; set; }
        public string country { get; set; }
        public string zip { get; set; }
        public string phoneNumber { get; set; }
        public LocationPartyModel locationPartyModel { get; set; }
        public object latitude { get; set; }
        public object longitude { get; set; }
        public bool isEpicoreIntegrated { get; set; }

        public string shipToLocation => name + ", " + city + ", " + state;
    }
    public class LocationPartyModel
    {
        public string name { get; set; }
        public string phoneNumber { get; set; }
    }
}
