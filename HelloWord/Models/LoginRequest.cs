namespace HelloWord.Models
{
    public class LoginRequest
    {

        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        // Thông báo client gửi password đã băm sẵn bằng gì (optional)
        // "none" (mặc định, nghĩa là gửi plain), "md5", "base64"
        public string? ClientHash { get; set; }
    }
}
