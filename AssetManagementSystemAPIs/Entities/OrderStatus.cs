namespace AssetManagementSystemAPIs.Entities
{
    public class OrderStatus
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
        public int? MailTemplateID { get; set; }  // Nullable foreign key
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

//Pragya