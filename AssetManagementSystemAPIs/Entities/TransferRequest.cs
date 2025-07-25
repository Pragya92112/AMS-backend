namespace AssetManagementSystemAPIs.Entities
{
    public class TransferRequest
    {
        public int ID { get; set; }

        // From and To Locations/SubLocations
        public int FromLocationID { get; set; }
        public int? FromSubLocationID { get; set; }
        public int ToLocationID { get; set; }
        public int? ToSubLocationID { get; set; }

        // Assigned and Receiving Users
        public int AssignedUserID { get; set; }
        public int ToUserID { get; set; }

        public int? CategoryID { get; set; }

        public DateTime TransferDate { get; set; }

        public string InvoiceFilePath { get; set; }
        public string ManagementApprovalFilePath { get; set; }

        public string Status { get; set; } // Pending, Approved, Rejected
        public string Remark { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}

//pragya