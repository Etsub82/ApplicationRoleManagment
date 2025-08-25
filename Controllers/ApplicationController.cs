using ApplicationRoleManagement.Data;
using ApplicationRoleManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationRoleManagement.Controllers
{
    public class ApplicationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Application/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Application/Register
        [HttpPost]
        public IActionResult Register(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                ViewBag.Message = "Application name is required";
                return View();
            }

            // Generate AppId and AppKey
            var appId = Guid.NewGuid().ToString();
            var appKey = Guid.NewGuid().ToString();

            var application = new ApplicationModel
            {
                Name = name,
                AppId = appId,
                AppKey = appKey,
                Status = "Pending"
            };

            _context.Applications.Add(application);
            _context.SaveChanges();

            ViewBag.Message = "Application registered successfully! Pending approval.";
            ViewBag.AppId = appId;
            ViewBag.AppKey = appKey;

            return View();
        }
        public IActionResult Index()
        {
            var applications = _context.Applications.ToList();
            return View(applications);
        }

        // GET: /Application/Pending
        public IActionResult Pending()
        {
            var pendingApps = _context.Applications
                .Where(a => a.Status == "Pending")
                .ToList();
            return View(pendingApps);
        }
    }
}
