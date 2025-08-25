using ApplicationRoleManagement.Models;
using ApplicationRoleManagment.Models;
using ApplicationRoleManagment.Views.Groups;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApplicationRoleManagment.Models
{
    public class GroupRole
    {
        public int Id { get; set; }

        public int ApplicationGroupId { get; set; }
        [ForeignKey("ApplicationGroupId")]
        public ApplicationRoleManagement.Models.ApplicationGroup ApplicationGroup { get; set; }

        public int RoleModelId { get; set; }
        [ForeignKey("RoleModelId")]
        public RoleModel RoleModel { get; set; }
    }
}
