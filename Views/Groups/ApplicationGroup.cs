using ApplicationRoleManagement.Models;
using ApplicationRoleManagment.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ApplicationRoleManagment.Views.Groups
{
    public class ApplicationGroup
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        // Applications in this group
        public ICollection<ApplicationModel> Applications { get; set; }

        // Roles assigned to this group
        public ICollection<ApplicationRoleManagement.Models.GroupRole> GroupRoles { get; set; }

        public ICollection<ApplicationRoleManagement.Models.RoleModel> Roles { get; set; }
    }
}
