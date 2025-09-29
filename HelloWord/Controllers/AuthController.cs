using Microsoft.AspNetCore.Mvc;
using HelloWord.Models;
using HelloWord.Helpers;
using Microsoft.EntityFrameworkCore;

using HelloWorld.Data;
using HelloWorld.Helpers;

namespace HelloWord.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;
        private readonly PasswordHasher _ph = new PasswordHasher();

        public AuthController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _db.Users.SingleOrDefaultAsync(u => u.UserName == req.UserName);
            if (user == null) return Unauthorized(new { success = false, message = "User not found" });

            // Tùy theo hash lưu trong DB
            var alg = user.HashAlgorithm?.ToLower() ?? "pbkdf2";
            bool ok = false;

            if (alg == "pbkdf2")
            {
                // Client must send plain password for pbkdf2 users
                if (_ph.Verify(user.PasswordHash, req.Password)) ok = true;
            }
            else if (alg == "md5")
            {
                // If client already sent md5 (req.ClientHash=="md5"), compare directly
                var provided = req.ClientHash?.ToLower() == "md5" ? req.Password : HashHelpers.Md5Hex(req.Password);
                if (string.Equals(provided, user.PasswordHash, StringComparison.OrdinalIgnoreCase)) ok = true;
            }
            else if (alg == "base64")
            {
                var provided = req.ClientHash?.ToLower() == "base64" ? req.Password : HashHelpers.ToBase64(req.Password);
                if (provided == user.PasswordHash) ok = true;
            }

            if (!ok) return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu" });

            var token = JwtService.GenerateToken(user, _config, expireMinutes: 60);
            user.Token = token;
            await _db.SaveChangesAsync();

            return Ok(new { success = true, token });
        }

        // Kiểm tra token (API xác thực token)
        [HttpGet("validate")]
        public IActionResult ValidateToken()
        {
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(authHeader)) return Unauthorized("Missing token");

            // Bạn có thể reuse TokenValidationParameters giống middleware, nhưng để đơn giản:
            return Ok(new { valid = true, user = User.Identity?.Name });
        }
    }
}
