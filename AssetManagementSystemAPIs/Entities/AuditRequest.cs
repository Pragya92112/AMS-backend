using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagementSystemAPIs.Entities
{
    public class AuditRequest
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(200)]
        public string AuditName { get; set; }

        // Foreign Keys
        [Required]
        public int LocationID { get; set; }

        public int? SubLocationID { get; set; }

        [Required]
        public int AssignedUserID { get; set; }

        [Required]
        public int ContactUserID { get; set; }

        public int? CategoryID { get; set; }

        [Required]
        public int RoleID { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string Remark { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation Properties (Optional but recommended)
        [ForeignKey(nameof(LocationID))]
        public virtual Location Location { get; set; }

        [ForeignKey(nameof(SubLocationID))]
        public virtual SubLocation SubLocation { get; set; }

        [ForeignKey(nameof(AssignedUserID))]
        public virtual TeamMember AssignedUser { get; set; }

        [ForeignKey(nameof(ContactUserID))]
        public virtual TeamMember ContactUser { get; set; }

        [ForeignKey(nameof(CategoryID))]
        public virtual AssetCategory Category { get; set; }

        [ForeignKey(nameof(RoleID))]
        public virtual Role Role { get; set; }
    }
}

//Pragya