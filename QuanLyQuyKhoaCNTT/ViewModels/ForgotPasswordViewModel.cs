using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.ViewModels
{
    public partial class ForgotPasswordViewModel : BaseViewModel
    {
        private readonly AuthService _authService;

        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string newPassword = string.Empty;

        [ObservableProperty]
        private string confirmPassword = string.Empty;

        public ForgotPasswordViewModel(AuthService authService)
        {
            _authService = authService;
            Title = "Quên mật khẩu";
        }

        [RelayCommand]
        private async Task ResetPasswordAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(Email) ||
                string.IsNullOrWhiteSpace(NewPassword) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Vui lòng nhập đầy đủ thông tin!", "OK");
                return;
            }

            if (NewPassword != ConfirmPassword)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Mật khẩu xác nhận không khớp!", "OK");
                return;
            }

            if (NewPassword.Length < 6)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Mật khẩu phải có ít nhất 6 ký tự!", "OK");
                return;
            }

            IsBusy = true;

            try
            {
                var (success, message) = await _authService.ResetPasswordAsync(Username, Email, NewPassword);

                if (success)
                {
                    await Application.Current.MainPage.DisplayAlert("Thành công", message, "OK");
                    await Application.Current.MainPage.Navigation.PopAsync();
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
            }
        }

        [RelayCommand]
        private async Task BackToLoginAsync()
        {
            await Application.Current.MainPage.Navigation.PopAsync();
        }
    }
}