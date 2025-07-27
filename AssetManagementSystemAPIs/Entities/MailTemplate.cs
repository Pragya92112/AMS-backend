namespace AssetManagementSystemAPIs.Entities
{
    public class MailTemplate
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }  
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

//Pragya