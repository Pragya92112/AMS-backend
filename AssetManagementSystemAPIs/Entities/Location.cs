namespace AssetManagementSystemAPIs.Entities
{
    public class Location
    {
        public int ID { get; set; }
        public string LocationCode { get; set; }
        public string LocationName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Floor { get; set; }
        public bool IsActive { get; set; }
    }
}


//pragya