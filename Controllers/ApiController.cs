using ApplicationRoleManagement.Data;
using ApplicationRoleManagement.Models;
using ApplicationRoleManagement.Models.Api;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApplicationRoleManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("getaccess")]
        public async Task<ActionResult<AppAccessDto>> GetAppAccess([FromBody] AppCredentialDto credentials)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new AppAccessDto { IsApproved = false, Message = "Invalid credentials provided." });
            }

            var application = await _context.Applications
                                            .Include(a => a.Group)
                                                .ThenInclude(g => g.Roles)
                                            .FirstOrDefaultAsync(a => a.AppId == credentials.AppId && a.AppKey == credentials.AppKey);

            if (application == null)
            {
                return NotFound(new AppAccessDto { IsApproved = false, Message = "Application not found or invalid credentials." });
            }

            if (application.Status != "Approved")
            {
                return Unauthorized(new AppAccessDto { AppName = application.Name, IsApproved = false, Message = "Application is not approved." });
            }

            var appAccess = new AppAccessDto
            {
                AppName = application.Name,
                IsApproved = true,
                Message = "Access granted."
            };

            if (application.Group != null)
            {
                appAccess.AssignedGroup = new GroupDto
                {
                    Id = application.Group.Id,
                    Name = application.Group.Name,
                    Roles = application.Group.Roles.Select(r => new RoleDto
                    {
                        Id = r.Id,
                        Name = r.Name
                    }).ToList()
                };
            }

            return Ok(appAccess);
        }
    }
}
