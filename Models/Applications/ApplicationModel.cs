using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApplicationRoleManagement.Models
{
    public class ApplicationModel
    {
        [Key]
        public int Id { get; set; } // Primary key in DB

        [Required]
        public string Name { get; set; }

        [Required]
        public string AppId { get; set; } // Add this

        [Required]
        public string AppKey { get; set; } // Add this

        public DateTime CreatedAt { get; set; } = DateTime.Now; // Add this

        [Required]
        public string Status { get; set; } // Pending, Approved, etc.

        // ---- Group navigation ----
        public int? GroupId { get; set; } // Nullable if not assigned
        [ForeignKey("GroupId")]
        public virtual ApplicationGroup Group { get; set; }
    }
}
