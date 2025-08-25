// GroupRole.cs
using System.ComponentModel.DataAnnotations;
using ApplicationRoleManagement.Models;
using ApplicationRoleManagment.Models;


namespace ApplicationRoleManagement.Models.Grouprole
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
