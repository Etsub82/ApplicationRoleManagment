using System.Collections.Generic;

namespace ApplicationRoleManagement.Models.Api
{
    public class RoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class GroupDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<RoleDto> Roles { get; set; } = new List<RoleDto>();
    }

    public class AppAccessDto
    {
        public string AppName { get; set; }
        public GroupDto? AssignedGroup { get; set; }
        public bool IsApproved { get; set; }
        public string Message { get; set; }
    }
}
