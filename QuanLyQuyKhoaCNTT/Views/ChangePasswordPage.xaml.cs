using QuanLyQuyKhoaCNTT.ViewModels;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.Views
{
    public partial class ChangePasswordPage : ContentPage
    {
        public ChangePasswordPage()
        {
            InitializeComponent();

            var authService = Application.Current.Handler.MauiContext.Services.GetService<AuthService>();
            BindingContext = new ChangePasswordViewModel(authService);
        }
    }
}