namespace AssetManagementSystemAPIs.Entities
{
    public class MenuMaster
    {
        public int ID { get; set; }
        public string MenuName { get; set; }
        public int ParentID { get; set; }
        public string Icon { get; set; }
        public string URL { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }
}


//Ujjwal