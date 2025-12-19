using QuanLyQuyKhoaCNTT.ViewModels;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.Views
{
    public partial class ForgotPasswordPage : ContentPage
    {
        public ForgotPasswordPage()
        {
            InitializeComponent();

            var authService = Application.Current.Handler.MauiContext.Services.GetService<AuthService>();
            BindingContext = new ForgotPasswordViewModel(authService);
        }
    }
}