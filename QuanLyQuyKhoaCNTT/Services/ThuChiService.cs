using QuanLyQuyKhoaCNTT.Data;
using QuanLyQuyKhoaCNTT.Models;
using Microsoft.EntityFrameworkCore;

namespace QuanLyQuyKhoaCNTT.Services
{
    public class ThuChiService
    {
        private readonly AppDbContext _context;

        public ThuChiService(AppDbContext context)
        {
            _context = context;
        }

        // Lấy tất cả giao dịch
        public async Task<List<ThuChi>> GetAllThuChiAsync()
        {
            return await _context.ThuChis
                .Include(t => t.NguoiTao)
                .Include(t => t.NguoiDuyet)
                .OrderByDescending(t => t.NgayGiaoDich)
                .ToListAsync();
        }

        // Lấy giao dịch theo trạng thái
        public async Task<List<ThuChi>> GetThuChiByStatusAsync(string trangThai)
        {
            return await _context.ThuChis
                .Include(t => t.NguoiTao)
                .Include(t => t.NguoiDuyet)
                .Where(t => t.TrangThai == trangThai)
                .OrderByDescending(t => t.NgayGiaoDich)
                .ToListAsync();
        }

        // Lấy giao dịch của user
        public async Task<List<ThuChi>> GetThuChiByUserAsync(int userId)
        {
            return await _context.ThuChis
                .Include(t => t.NguoiTao)
                .Include(t => t.NguoiDuyet)
                .Where(t => t.NguoiTaoId == userId)
                .OrderByDescending(t => t.NgayGiaoDich)
                .ToListAsync();
        }

        // Thêm giao dịch thu
        public async Task<(bool Success, string Message)> AddThuAsync(decimal soTien, string noiDung, string ghiChu, int nguoiTaoId)
        {
            try
            {
                var thu = new ThuChi
                {
                    LoaiGiaoDich = "Thu",
                    SoTien = soTien,
                    NoiDung = noiDung,
                    GhiChu = ghiChu,
                    NgayGiaoDich = DateTime.Now,
                    TrangThai = "Đã duyệt", // Thu tự động duyệt
                    NguoiTaoId = nguoiTaoId,
                    NguoiDuyetId = nguoiTaoId,
                    NgayDuyet = DateTime.Now
                };

                _context.ThuChis.Add(thu);
                await _context.SaveChangesAsync();

                // Cập nhật quỹ
                await UpdateQuyAsync(soTien, true);

                return (true, "Thêm khoản thu thành công!");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}");
            }
        }

        // Thêm giao dịch chi (cần duyệt)
        public async Task<(bool Success, string Message)> AddChiAsync(decimal soTien, string noiDung, string ghiChu, int nguoiTaoId)
        {
            try
            {
                var chi = new ThuChi
                {
                    LoaiGiaoDich = "Chi",
                    SoTien = soTien,
                    NoiDung = noiDung,
                    GhiChu = ghiChu,
                    NgayGiaoDich = DateTime.Now,
                    TrangThai = "Chờ duyệt", // Chi cần chờ duyệt
                    NguoiTaoId = nguoiTaoId
                };

                _context.ThuChis.Add(chi);
                await _context.SaveChangesAsync();

                return (true, "Gửi yêu cầu chi tiền thành công! Chờ admin duyệt.");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}");
            }
        }

        // Duyệt giao dịch chi
        public async Task<(bool Success, string Message)> ApproveChiAsync(int thuChiId, int nguoiDuyetId, bool approve)
        {
            try
            {
                var thuChi = await _context.ThuChis.FindAsync(thuChiId);
                if (thuChi == null)
                {
                    return (false, "Không tìm thấy giao dịch!");
                }

                if (thuChi.TrangThai != "Chờ duyệt")
                {
                    return (false, "Giao dịch đã được xử lý!");
                }

                thuChi.TrangThai = approve ? "Đã duyệt" : "Từ chối";
                thuChi.NguoiDuyetId = nguoiDuyetId;
                thuChi.NgayDuyet = DateTime.Now;

                await _context.SaveChangesAsync();

                // Nếu duyệt, cập nhật quỹ
                if (approve)
                {
                    await UpdateQuyAsync(thuChi.SoTien, false);
                }

                return (true, approve ? "Đã duyệt giao dịch!" : "Đã từ chối giao dịch!");
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}");
            }
        }

        // Cập nhật quỹ
        private async Task UpdateQuyAsync(decimal soTien, bool isThu)
        {
            var quy = await _context.QuanLyQuys.FirstOrDefaultAsync();
            if (quy != null)
            {
                quy.SoDuHienTai += isThu ? soTien : -soTien;
                quy.NgayCapNhat = DateTime.Now;
                await _context.SaveChangesAsync();
            }
        }

        // Lấy thông tin quỹ
        public async Task<QuanLyQuy> GetQuyInfoAsync()
        {
            return await _context.QuanLyQuys.FirstOrDefaultAsync();
        }

        // Thống kê theo tháng
        public async Task<(decimal TongThu, decimal TongChi)> GetThongKeThangAsync(int month, int year)
        {
            var thuChis = await _context.ThuChis
                .Where(t => t.NgayGiaoDich.Month == month &&
                           t.NgayGiaoDich.Year == year &&
                           t.TrangThai == "Đã duyệt")
                .ToListAsync();

            var tongThu = thuChis.Where(t => t.LoaiGiaoDich == "Thu").Sum(t => t.SoTien);
            var tongChi = thuChis.Where(t => t.LoaiGiaoDich == "Chi").Sum(t => t.SoTien);

            return (tongThu, tongChi);
        }
    }
}