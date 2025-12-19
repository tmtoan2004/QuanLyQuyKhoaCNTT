using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.ViewModels
{
    public partial class MainViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly ThuChiService _thuChiService;

        [ObservableProperty]
        private string userFullName = string.Empty;

        [ObservableProperty]
        private string userRole = string.Empty;

        [ObservableProperty]
        private bool isAdmin;

        [ObservableProperty]
        private decimal soDuQuy;

        [ObservableProperty]
        private string tenQuy = string.Empty;

        public MainViewModel(AuthService authService, ThuChiService thuChiService)
        {
            _authService = authService;
            _thuChiService = thuChiService;
            Title = "Trang chủ";

            LoadUserInfoAsync();
        }

        private async void LoadUserInfoAsync()
        {
            if (_authService.CurrentUser != null)
            {
                UserFullName = _authService.CurrentUser.FullName;
                UserRole = _authService.CurrentUser.Role;
                IsAdmin = _authService.IsAdmin();

                var quy = await _thuChiService.GetQuyInfoAsync();
                if (quy != null)
                {
                    SoDuQuy = quy.SoDuHienTai;
                    TenQuy = quy.TenQuy;
                }
            }
        }

        [RelayCommand]
        private async Task GoToQuanLyThuAsync()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new Views.QuanLyThuPage());
        }

        [RelayCommand]
        private async Task GoToQuanLyChiAsync()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new Views.QuanLyChiPage());
        }

        [RelayCommand]
        private async Task GoToBaoCaoThongKeAsync()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new Views.BaoCaoThongKePage());
        }

        [RelayCommand]
        private async Task GoToLichSuThuChiAsync()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new Views.LichSuThuChiPage());
        }

        [RelayCommand]
        private async Task GoToXetDuyetAsync()
        {
            if (!IsAdmin)
            {
                await Application.Current.MainPage.DisplayAlert("Thông báo", "Chỉ Admin mới có quyền xét duyệt!", "OK");
                return;
            }
            await Application.Current.MainPage.Navigation.PushAsync(new Views.XetDuyetPage());
        }

        [RelayCommand]
        private async Task ChangePasswordAsync()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new Views.ChangePasswordPage());
        }

        [RelayCommand]
        private async Task LogoutAsync()
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert("Xác nhận", "Bạn có chắc muốn đăng xuất?", "Có", "Không");

            if (confirm)
            {
                _authService.Logout();
                Application.Current.MainPage = new NavigationPage(new Views.LoginPage());
            }
        }

        [RelayCommand]
        private async Task RefreshAsync()
        {
            LoadUserInfoAsync();
        }
    }
}