using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.ViewModels
{
    public partial class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService;
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private bool rememberMe;

        public LoginViewModel(AuthService authService, DatabaseService databaseService)
        {
            _authService = authService;
            _databaseService = databaseService;
            Title = "Đăng nhập";

            InitializeDatabaseAsync();
        }

        private async void InitializeDatabaseAsync()
        {
            await _databaseService.InitializeDatabaseAsync();
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Vui lòng nhập đầy đủ thông tin!", "OK");
                return;
            }

            IsBusy = true;

            try
            {
                var (success, message, user) = await _authService.LoginAsync(Username, Password);

                if (success)
                {
                    await Application.Current.MainPage.DisplayAlert("Thành công", message, "OK");

                    // Chuyển sang trang chính (sẽ cấu hình sau)
                    Application.Current.MainPage = new NavigationPage(new Views.MainPage());
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert("Lỗi", message, "OK");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", $"Đã xảy ra lỗi: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
                Password = string.Empty;
            }
        }

        [RelayCommand]
        private async Task ForgotPasswordAsync()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new Views.ForgotPasswordPage());
        }
    }
}