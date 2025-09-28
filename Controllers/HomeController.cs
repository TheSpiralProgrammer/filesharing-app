using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FileSharingApp.Data;
using FileSharingApp.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace FileSharingApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(
            ApplicationDbContext context, 
            IWebHostEnvironment environment,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _environment = environment;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var files = await _context.Files
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.UploadDate)
                .ToListAsync();
            
            return View(files);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file, int? expireDays, bool isPublic = false)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file selected");

            if (file.Length > 100 * 1024 * 1024) 
                return BadRequest("File too large");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return Unauthorized("User not found");
            }

            var storageFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
            
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            var filePath = Path.Combine(uploadsPath, storageFileName);
            
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var uploadedFile = new UploadedFile
            {
                OriginalFileName = file.FileName ?? "unknown",
                StorageFileName = storageFileName,
                ContentType = file.ContentType ?? "application/octet-stream",
                Size = file.Length,
                UserId = userId,
                ShareUrl = Guid.NewGuid().ToString(),
                IsPublic = isPublic,
                ExpirationDate = expireDays.HasValue ? DateTime.UtcNow.AddDays(expireDays.Value) : null
            };

            _context.Files.Add(uploadedFile);
            await _context.SaveChangesAsync();

            return RedirectToAction("Dashboard");
        }

        [HttpGet("download/{shareUrl}")]
        public async Task<IActionResult> Download(string shareUrl)
        {
            var file = await _context.Files.FirstOrDefaultAsync(f => f.ShareUrl == shareUrl);
            
            if (file == null)
                return NotFound();

            if (file.ExpirationDate.HasValue && file.ExpirationDate < DateTime.UtcNow)
                return NotFound("File has expired");

            file.DownloadCount++;
            _context.Files.Update(file);
            await _context.SaveChangesAsync();

            var filePath = Path.Combine(_environment.WebRootPath, "uploads", file.StorageFileName);
            if (!System.IO.File.Exists(filePath))
                return NotFound();

            return PhysicalFile(filePath, file.ContentType, file.OriginalFileName);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> DeleteFile(string fileId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var file = await _context.Files.FirstOrDefaultAsync(f => f.Id == fileId && f.UserId == userId);
            
            if (file == null)
                return NotFound();

            var filePath = Path.Combine(_environment.WebRootPath, "uploads", file.StorageFileName);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);

            _context.Files.Remove(file);
            await _context.SaveChangesAsync();

            return RedirectToAction("Dashboard");
        }
    }
}