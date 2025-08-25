using ApplicationRoleManagement.Data;
using ApplicationRoleManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace ApplicationRoleManagement.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===== LOGIN / LOGOUT =====
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            string adminUser = "admin";
            string adminPass = "password123";

            if (username == adminUser && password == adminPass)
            {
                HttpContext.Session.SetString("AdminUsername", adminUser);
                return RedirectToAction("Groups");
            }

            ViewBag.Message = "Invalid username or password";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("AdminUsername");
            return RedirectToAction("Login");
        }

        // ===== PENDING APPLICATIONS =====
        public IActionResult PendingApplications()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
                return RedirectToAction("Login");

            var pendingApps = _context.Applications
                .Where(a => a.Status == "Pending")
                .ToList();

            return View(pendingApps); // Views/Admin/PendingApplications.cshtml
        }
        // Approve a pending application
        public IActionResult Approve(int id)
        {
            var application = _context.Applications.Find(id);
            if (application != null)
            {
                application.Status = "Approved";
                _context.SaveChanges();
            }
            return RedirectToAction("PendingApplications");
        }

        // Optional: Reject a pending application
        public IActionResult Reject(int id)
        {
            var application = _context.Applications.Find(id);
            if (application != null)
            {
                application.Status = "Rejected";
                _context.SaveChanges();
            }
            return RedirectToAction("PendingApplications");
        }


        // ===== GROUP MANAGEMENT =====
        public IActionResult Groups()
        {
            var groups = _context.ApplicationGroups
                                 .Include(g => g.Applications)
                                 .Include(g => g.Roles)
                                 .ToList();
            return View(groups); // Views/Admin/Groups.cshtml
        }

        public IActionResult CreateGroup() => View(); // Views/Admin/CreateGroup.cshtml

        [HttpPost]
        public IActionResult CreateGroup(string groupName)
        {
            if (string.IsNullOrEmpty(groupName)) return View();
            _context.ApplicationGroups.Add(new ApplicationGroup { Name = groupName });
            _context.SaveChanges();
            return RedirectToAction("Groups");
        }

        [HttpPost]
        public IActionResult DeleteGroup(int id)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
                return RedirectToAction("Login");

            var group = _context.ApplicationGroups.Find(id);
            if (group != null)
            {
                _context.ApplicationGroups.Remove(group);
                _context.SaveChanges();
            }
            return RedirectToAction("Groups");
        }


        // ===== ASSIGN APPROVED APPLICATIONS TO GROUP =====
        // GET: Show all approved applications and let admin assign a group
        // GET: Admin/AssignApplicationsToGroup?groupId=1
        public IActionResult AssignApplicationsToGroup(int groupId)
        {
            var group = _context.ApplicationGroups
                                .Include(g => g.Applications)
                                .FirstOrDefault(g => g.Id == groupId);

            if (group == null)
                return NotFound(); // 404 if group doesn't exist

            var approvedApps = _context.Applications
                                       .Where(a => a.Status == "Approved")
                                       .ToList();

            ViewBag.Group = group;
            ViewBag.Groups = _context.ApplicationGroups.ToList(); // Populate ViewBag.Groups
            return View(approvedApps); // Must have Views/Admin/AssignApplicationsToGroup.cshtml
        }

        [HttpPost]
        public IActionResult AssignGroupToApplications(Dictionary<int, int?> appGroupMapping)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
                return RedirectToAction("Login");

            foreach (var entry in appGroupMapping)
            {
                var appId = entry.Key;
                var newGroupId = entry.Value;

                var application = _context.Applications.Find(appId);
                if (application != null)
                {
                    application.GroupId = newGroupId;
                }
            }
            _context.SaveChanges();

            // Redirect to the groups page or back to the assignment page for the specific group
            return RedirectToAction("Groups");
        }


        // ===== ROLE MANAGEMENT =====
        public IActionResult Roles()
        {
            // Get all roles and all groups (with their roles)
            var roles = _context.Roles.ToList();
            var groups = _context.ApplicationGroups
                                 .Include(g => g.Roles)
                                 .ToList();

            ViewBag.Groups = groups;
            return View(roles); // Views/Admin/Roles.cshtml
        }

        public IActionResult CreateRole() => View(); // Views/Admin/CreateRole.cshtml

        [HttpPost]
        public IActionResult CreateRole(string roleName)
        {
            if (string.IsNullOrEmpty(roleName)) return View();
            _context.Roles.Add(new RoleModel { Name = roleName });
            _context.SaveChanges();
            return RedirectToAction("Roles");
        }

        // ===== ASSIGN ROLES TO GROUP =====
        public IActionResult AssignRolesToGroup(int groupId)
        {
            var group = _context.ApplicationGroups
                                .Include(g => g.Roles)
                                .FirstOrDefault(g => g.Id == groupId);

            var allRoles = _context.Roles.ToList();
            ViewBag.Group = group;
            return View(allRoles); // Views/Admin/AssignRolesToGroup.cshtml
        }

        // GET: Admin/AssignRoles?groupId=1&roleId=1
        [HttpGet]
        public IActionResult AssignRoles(int groupId, int roleId)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUsername")))
                return RedirectToAction("Login");

            var group = _context.ApplicationGroups
                                .Include(g => g.Roles)
                                .FirstOrDefault(g => g.Id == groupId);

            var role = _context.Roles.Find(roleId);

            if (group != null && role != null)
            {
                if (!group.Roles.Contains(role))
                {
                    group.Roles.Add(role);
                    _context.SaveChanges();
                }
            }

            return RedirectToAction("Roles");
        }

        [HttpPost]
        public IActionResult AssignRolesToGroup(int groupId, List<int> roleIds)
        {
            var group = _context.ApplicationGroups
                                .Include(g => g.Roles)
                                .FirstOrDefault(g => g.Id == groupId);

            if (group != null)
            {
                group.Roles.Clear();
                foreach (var roleId in roleIds)
                {
                    var role = _context.Roles.Find(roleId);
                    if (role != null) group.Roles.Add(role);
                }
                _context.SaveChanges();
            }

            return RedirectToAction("Roles"); // Stay on Roles page after assigning
        }
    }
}
