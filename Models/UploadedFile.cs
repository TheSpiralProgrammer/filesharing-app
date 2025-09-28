using System.ComponentModel.DataAnnotations;

namespace FileSharingApp.Models
{
    public class UploadedFile
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        
        [Required]
        public string OriginalFileName { get; set; } = string.Empty;
        
        [Required]
        public string StorageFileName { get; set; } = string.Empty;
        
        public string ContentType { get; set; } = string.Empty;
        
        public long Size { get; set; }
        
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? ExpirationDate { get; set; }
        
        public int DownloadCount { get; set; }
        
        [Required]
        public string ShareUrl { get; set; } = Guid.NewGuid().ToString();
        
        public bool IsPublic { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
    }
}