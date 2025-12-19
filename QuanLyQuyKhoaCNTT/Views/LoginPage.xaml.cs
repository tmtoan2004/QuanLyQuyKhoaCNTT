using QuanLyQuyKhoaCNTT.ViewModels;

namespace QuanLyQuyKhoaCNTT.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Lấy services từ App
            var authService = IPlatformApplication.Current.Services.GetService<QuanLyQuyKhoaCNTT.Services.AuthService>();
            var databaseService = IPlatformApplication.Current.Services.GetService<QuanLyQuyKhoaCNTT.Services.DatabaseService>();

            BindingContext = new LoginViewModel(authService, databaseService);

            UsernameEntry.Focus();
        }
    }
}