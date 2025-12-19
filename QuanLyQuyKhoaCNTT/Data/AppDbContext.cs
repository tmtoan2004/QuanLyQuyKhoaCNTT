using Microsoft.EntityFrameworkCore;
using QuanLyQuyKhoaCNTT.Models;

namespace QuanLyQuyKhoaCNTT.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<ThuChi> ThuChis { get; set; }
        public DbSet<QuanLyQuy> QuanLyQuys { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data - Tạo tài khoản Admin mặc định
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Username = "admin",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    FullName = "Quản trị viên",
                    Role = "Admin",
                    Email = "admin@humg.edu.vn",
                    CreatedDate = DateTime.Now,
                    IsActive = true
                },
                new User
                {
                    UserId = 2,
                    Username = "user",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("user123"),
                    FullName = "Người dùng",
                    Role = "User",
                    Email = "user@humg.edu.vn",
                    CreatedDate = DateTime.Now,
                    IsActive = true
                }
            );

            // Seed data - Tạo quỹ mặc định
            modelBuilder.Entity<QuanLyQuy>().HasData(
                new QuanLyQuy
                {
                    QuyId = 1,
                    TenQuy = "Quỹ Khoa CNTT",
                    SoDuHienTai = 0,
                    NgayCapNhat = DateTime.Now,
                    MoTa = "Quỹ chính của Khoa Công nghệ thông tin"
                }
            );
        }
    }
}