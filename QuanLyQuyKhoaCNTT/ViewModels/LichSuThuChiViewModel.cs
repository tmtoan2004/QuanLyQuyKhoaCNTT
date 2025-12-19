using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyQuyKhoaCNTT.Services;
using QuanLyQuyKhoaCNTT.Models;
using System.Collections.ObjectModel;

namespace QuanLyQuyKhoaCNTT.ViewModels
{
    public partial class LichSuThuChiViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly ThuChiService _thuChiService;

        [ObservableProperty]
        private ObservableCollection<ThuChiDisplay> danhSachThuChi = new();

        public LichSuThuChiViewModel(AuthService authService, ThuChiService thuChiService)
        {
            _authService = authService;
            _thuChiService = thuChiService;
            Title = "Lịch sử Thu Chi";

            LoadDataAsync();
        }

        [RelayCommand]
        private async Task LoadDataAsync()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                var userId = _authService.CurrentUser?.UserId ?? 0;
                var isAdmin = _authService.IsAdmin();

                List<ThuChi> thuChis;

                if (isAdmin)
                {
                    // Admin xem tất cả
                    thuChis = await _thuChiService.GetAllThuChiAsync();
                }
                else
                {
                    // User chỉ xem của mình
                    thuChis = await _thuChiService.GetThuChiByUserAsync(userId);
                }

                DanhSachThuChi.Clear();
                foreach (var item in thuChis)
                {
                    DanhSachThuChi.Add(new ThuChiDisplay
                    {
                        ThuChiId = item.ThuChiId,
                        LoaiGiaoDich = item.LoaiGiaoDich,
                        SoTien = item.SoTien,
                        NoiDung = item.NoiDung,
                        GhiChu = item.GhiChu ?? "",
                        NgayGiaoDich = item.NgayGiaoDich,
                        TrangThai = item.TrangThai,
                        TextColor = item.LoaiGiaoDich == "Thu" ? "#28A745" : "#DC3545",
                        BorderColor = item.LoaiGiaoDich == "Thu" ? "#28A745" : "#DC3545",
                        StatusBackgroundColor = item.TrangThai == "Đã duyệt" ? "#28A745" :
                                              item.TrangThai == "Từ chối" ? "#DC3545" : "#FFC107"
                    });
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", $"Không thể tải dữ liệu: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

    // Class hỗ trợ hiển thị
    public partial class ThuChiDisplay : ObservableObject
    {
        public int ThuChiId { get; set; }
        public string LoaiGiaoDich { get; set; }
        public decimal SoTien { get; set; }
        public string NoiDung { get; set; }
        public string GhiChu { get; set; }
        public DateTime NgayGiaoDich { get; set; }
        public string TrangThai { get; set; }
        public string TextColor { get; set; }
        public string BorderColor { get; set; }
        public string StatusBackgroundColor { get; set; }
    }
}