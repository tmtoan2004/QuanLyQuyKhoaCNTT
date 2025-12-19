using System.ComponentModel.DataAnnotations;

namespace QuanLyQuyKhoaCNTT.Models
{
    public class QuanLyQuy
    {
        [Key]
        public int QuyId { get; set; }

        [Required]
        [MaxLength(100)]
        public string TenQuy { get; set; }

        [Required]
        public decimal SoDuHienTai { get; set; }

        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        [MaxLength(500)]
        public string MoTa { get; set; }
    }
}