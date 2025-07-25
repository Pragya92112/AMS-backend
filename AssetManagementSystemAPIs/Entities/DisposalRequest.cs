using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagementSystemAPIs.Entities
{
    public class DisposalRequest
    {
        [Key]
        public int ID { get; set; }

        // Foreign Keys
        [Required]
        public int FromLocationID { get; set; }
        public int? FromSubLocationID { get; set; }
        [Required]
        public int AssignedUserID { get; set; }
        public int? CategoryID { get; set; }

        [Required]
        [StringLength(100)]
        public string DisposalType { get; set; }

        [Required]
        public DateTime DisposalDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "pending";

        [StringLength(255)]
        public string? ManagementApprovalFilePath { get; set; }

        public string? Remark { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("FromLocationID")]
        public Location FromLocation { get; set; }

        [ForeignKey("FromSubLocationID")]
        public SubLocation? FromSubLocation { get; set; }

        [ForeignKey("AssignedUserID")]
        public TeamMember AssignedUser { get; set; }

        [ForeignKey("CategoryID")]
        public AssetCategory? Category { get; set; }
    }
}

//pragya