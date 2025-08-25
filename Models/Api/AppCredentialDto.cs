using System.ComponentModel.DataAnnotations;

namespace ApplicationRoleManagement.Models.Api
{
    public class AppCredentialDto
    {
        [Required]
        public string AppId { get; set; }
        [Required]
        public string AppKey { get; set; }
    }
}
