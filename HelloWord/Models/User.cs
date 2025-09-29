using System.ComponentModel.DataAnnotations;

namespace HelloWord.Models
{
    public class User
    {
        [Key]
        public int IdUser { get; set; }
        public string UserName { get; set; } = string.Empty;
        // Lưu dạng đã băm (hash) - có thể là pbkdf2/md5/base64 tùy HashAlgorithm
        public string PasswordHash { get; set; } = string.Empty;
        // "pbkdf2" | "md5" | "base64"
        public string HashAlgorithm { get; set; } = "pbkdf2";
        public string? Token { get; set; }
    }
}
