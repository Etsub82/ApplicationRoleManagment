using System.ComponentModel.DataAnnotations;

namespace ApplicationRoleManagement.Models
{
    public class GroupRole
    {
        [Key]
        public int Id { get; set; }
        public int ApplicationGroupId { get; set; }
        public ApplicationGroup ApplicationGroup { get; set; }

        public int RoleId { get; set; }
        public RoleModel Role { get; set; }
    }
}
