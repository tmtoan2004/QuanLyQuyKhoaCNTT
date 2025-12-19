using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyQuyKhoaCNTT.Models
{
    public class ThuChi
    {
        [Key]
        public int ThuChiId { get; set; }

        [Required]
        [MaxLength(10)]
        public string LoaiGiaoDich { get; set; } // "Thu" hoặc "Chi"

        [Required]
        public decimal SoTien { get; set; }

        [Required]
        [MaxLength(200)]
        public string NoiDung { get; set; }

        [MaxLength(500)]
        public string GhiChu { get; set; }

        public DateTime NgayGiaoDich { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(50)]
        public string TrangThai { get; set; } = "Chờ duyệt"; // "Chờ duyệt", "Đã duyệt", "Từ chối"

        // Foreign Key
        public int NguoiTaoId { get; set; }
        [ForeignKey("NguoiTaoId")]
        public User NguoiTao { get; set; }

        public int? NguoiDuyetId { get; set; }
        [ForeignKey("NguoiDuyetId")]
        public User NguoiDuyet { get; set; }

        public DateTime? NgayDuyet { get; set; }
    }
}