using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.ViewModels
{
    public partial class QuanLyChiViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly ThuChiService _thuChiService;

        [ObservableProperty]
        private string soTien = string.Empty;

        [ObservableProperty]
        private string noiDung = string.Empty;

        [ObservableProperty]
        private string ghiChu = string.Empty;

        public QuanLyChiViewModel(AuthService authService, ThuChiService thuChiService)
        {
            _authService = authService;
            _thuChiService = thuChiService;
            Title = "Quản lý Chi";
        }

        [RelayCommand]
        private async Task AddChiAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(SoTien) ||
                string.IsNullOrWhiteSpace(NoiDung) ||
                string.IsNullOrWhiteSpace(GhiChu))
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Vui lòng nhập đầy đủ thông tin!", "OK");
                return;
            }

            if (!decimal.TryParse(SoTien, out decimal soTienValue) || soTienValue <= 0)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Số tiền không hợp lệ!", "OK");
                return;
            }

            IsBusy = true;

            try
            {
                var userId = _authService.CurrentUser?.UserId ?? 0;
                var (success, message) = await _thuChiService.AddChiAsync(soTienValue, NoiDung, GhiChu, userId);

                await Application.Current.MainPage.DisplayAlert(
                    success ? "Thành công" : "Lỗi",
                    message,
                    "OK");

                if (success)
                {
                    // Clear form
                    SoTien = string.Empty;
                    NoiDung = string.Empty;
                    GhiChu = string.Empty;
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", $"Đã xảy ra lỗi: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}