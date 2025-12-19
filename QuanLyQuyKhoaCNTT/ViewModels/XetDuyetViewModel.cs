using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyQuyKhoaCNTT.Services;
using QuanLyQuyKhoaCNTT.Models;
using System.Collections.ObjectModel;

namespace QuanLyQuyKhoaCNTT.ViewModels
{
    public partial class XetDuyetViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly ThuChiService _thuChiService;

        [ObservableProperty]
        private ObservableCollection<XetDuyetDisplay> danhSachChoDuyet = new();

        public XetDuyetViewModel(AuthService authService, ThuChiService thuChiService)
        {
            _authService = authService;
            _thuChiService = thuChiService;
            Title = "Xét duyệt Chi";

            LoadDataAsync();
        }

        [RelayCommand]
        private async Task LoadDataAsync()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                var thuChis = await _thuChiService.GetThuChiByStatusAsync("Chờ duyệt");

                DanhSachChoDuyet.Clear();
                foreach (var item in thuChis.Where(t => t.LoaiGiaoDich == "Chi"))
                {
                    DanhSachChoDuyet.Add(new XetDuyetDisplay
                    {
                        ThuChiId = item.ThuChiId,
                        SoTien = item.SoTien,
                        NoiDung = item.NoiDung,
                        GhiChu = item.GhiChu ?? "",
                        NgayGiaoDich = item.NgayGiaoDich,
                        NguoiTaoName = item.NguoiTao?.FullName ?? "N/A"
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

        [RelayCommand]
        private async Task ApproveAsync(XetDuyetDisplay item)
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Xác nhận",
                $"Bạn có chắc muốn duyệt yêu cầu chi {item.SoTien:N0} VNĐ?",
                "Có",
                "Không");

            if (!confirm) return;

            try
            {
                var userId = _authService.CurrentUser?.UserId ?? 0;
                var (success, message) = await _thuChiService.ApproveChiAsync(item.ThuChiId, userId, true);

                await Application.Current.MainPage.DisplayAlert(
                    success ? "Thành công" : "Lỗi",
                    message,
                    "OK");

                if (success)
                {
                    await LoadDataAsync();
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", $"Đã xảy ra lỗi: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        private async Task RejectAsync(XetDuyetDisplay item)
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Xác nhận",
                $"Bạn có chắc muốn từ chối yêu cầu chi {item.SoTien:N0} VNĐ?",
                "Có",
                "Không");

            if (!confirm) return;

            try
            {
                var userId = _authService.CurrentUser?.UserId ?? 0;
                var (success, message) = await _thuChiService.ApproveChiAsync(item.ThuChiId, userId, false);

                await Application.Current.MainPage.DisplayAlert(
                    success ? "Thành công" : "Lỗi",
                    message,
                    "OK");

                if (success)
                {
                    await LoadDataAsync();
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", $"Đã xảy ra lỗi: {ex.Message}", "OK");
            }
        }
    }

    // Class hỗ trợ hiển thị
    public partial class XetDuyetDisplay : ObservableObject
    {
        public int ThuChiId { get; set; }
        public decimal SoTien { get; set; }
        public string NoiDung { get; set; }
        public string GhiChu { get; set; }
        public DateTime NgayGiaoDich { get; set; }
        public string NguoiTaoName { get; set; }
    }
}