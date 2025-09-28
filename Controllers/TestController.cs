using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FileSharingApp.Data;
using FileSharingApp.Models;
using Microsoft.AspNetCore.Identity;

namespace FileSharingApp.Controllers
{
    public class TestController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TestController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var canConnect = await _context.Database.CanConnectAsync();
                ViewBag.CanConnect = canConnect;

                var usersCount = await _userManager.Users.CountAsync();
                ViewBag.UsersCount = usersCount;

                var filesCount = await _context.Files.CountAsync();
                ViewBag.FilesCount = filesCount;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }
    }
}