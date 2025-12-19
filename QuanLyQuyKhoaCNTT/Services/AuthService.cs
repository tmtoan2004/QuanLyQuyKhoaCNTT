using QuanLyQuyKhoaCNTT.Data;
using QuanLyQuyKhoaCNTT.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLyQuyKhoaCNTT.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        public User CurrentUser { get; private set; }

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(bool Success, string Message, User User)> LoginAsync(string username, string password)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

                if (user == null)
                {
                    return (false, "Tên đăng nhập không tồn tại!", null);
                }

                // Kiểm tra mật khẩu
                if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    return (false, "Mật khẩu không chính xác!", null);
                }

                CurrentUser = user;
                return (true, "Đăng nhập thành công!", user);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}", null);
            }
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public bool IsAdmin()
        {
            return CurrentUser?.Role == "Admin";
        }

        public async Task<(bool Success, string Message)> ChangePasswordAsync(string username, string oldPassword, string newPassword)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == username && u.IsActive);

                if (user == null)
                {
                    return (false, "Người dùng không tồn tại!");
                }

                if (!BCrypt.Net.BCrypt.Verify(oldPassword, user.PasswordHash))
                {
                    return (false, "Mật khẩu cũ không chính xác!");
                }

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                await _context.SaveChangesAsync();

                return (true, "Đổi mật khẩu thành công!");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<(bool Success, string Message)> ResetPasswordAsync(string username, string email, string newPassword)
        {
            try
            {
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == username && u.Email == email && u.IsActive);

                if (user == null)
                {
                    return (false, "Thông tin không chính xác!");
                }

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                await _context.SaveChangesAsync();

                return (true, "Đặt lại mật khẩu thành công!");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}");
            }
        }
    }
}