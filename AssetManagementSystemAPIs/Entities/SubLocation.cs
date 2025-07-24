namespace AssetManagementSystemAPIs.Entities
{
    public class SubLocation
    {
        public int ID { get; set; }
        public int LocationID { get; set; } // Foreign key to Location
        public string Code { get; set; }
        public string SubLocationName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string Floor { get; set; }
        public bool IsActive { get; set; }
    }
}

//pragya