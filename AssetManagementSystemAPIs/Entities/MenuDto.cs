namespace AssetManagementSystemAPIs.DTOs
{
    public class MenuDto
    {
        public int ID { get; set; }
        public string MenuName { get; set; }
        public int ParentID { get; set; }
        public string Icon { get; set; }
        public string URL { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public List<MenuDto> Children { get; set; } = new();
    }
}
