using Microsoft.EntityFrameworkCore;
using FileSharingApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace FileSharingApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        
        public DbSet<UploadedFile> Files { get; set; }
    }
}