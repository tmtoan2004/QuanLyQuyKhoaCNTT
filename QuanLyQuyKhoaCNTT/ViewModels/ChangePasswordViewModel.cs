using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.ViewModels
{
    public partial class ChangePasswordViewModel : BaseViewModel
    {
        private readonly AuthService _authService;

        [ObservableProperty]
        private string oldPassword = string.Empty;

        [ObservableProperty]
        private string newPassword = string.Empty;

        [ObservableProperty]
        private string confirmPassword = string.Empty;

        public ChangePasswordViewModel(AuthService authService)
        {
            _authService = authService;
            Title = "Đổi mật khẩu";
        }

        [RelayCommand]
        private async Task ChangePasswordAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(OldPassword) ||
                string.IsNullOrWhiteSpace(NewPassword) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Vui lòng nhập đầy đủ thông tin!", "OK");
                return;
            }

            if (NewPassword != ConfirmPassword)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", "Mật khẩu mới không khớp!", "OK");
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
                var username = _authService.CurrentUser?.Username;
                if (string.IsNullOrEmpty(username))
                {
                    await Application.Current.MainPage.DisplayAlert("Lỗi", "Vui lòng đăng nhập lại!", "OK");
                    return;
                }

                var (success, message) = await _authService.ChangePasswordAsync(username, OldPassword, NewPassword);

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
    }
}