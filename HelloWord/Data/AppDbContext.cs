using Microsoft.EntityFrameworkCore;
using HelloWord.Models;
using System.Collections.Generic;

namespace HelloWorld.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }
        public DbSet<User> Users => Set<User>();
    }

    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            if (db.Users.Any()) return;

            // Tạo một số user demo: 
            // - admin (pbkdf2) password = "123456"
            // - mduser (md5) password = "123456"
            // - b64user (base64) password = "password"
            var ph = new Helpers.PasswordHasher();

            db.Users.AddRange(
                new User
                {
                    UserName = "admin",
                    PasswordHash = ph.Hash("123456"), // pbkdf2
                    HashAlgorithm = "pbkdf2"
                },
                new User
                {
                    UserName = "mduser",
                    PasswordHash = Helpers.HashHelpers.Md5Hex("123456"),
                    HashAlgorithm = "md5"
                },
                new User
                {
                    UserName = "b64user",
                    PasswordHash = Helpers.HashHelpers.ToBase64("password"),
                    HashAlgorithm = "base64"
                }
            );

            db.SaveChanges();
        }
    }
}
