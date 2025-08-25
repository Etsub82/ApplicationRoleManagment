using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ApplicationRoleManagement.Models
{
    public class ApplicationGroup
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public List<ApplicationModel> Applications { get; set; } = new();
        public List<RoleModel> Roles { get; set; } = new();
    }
}
