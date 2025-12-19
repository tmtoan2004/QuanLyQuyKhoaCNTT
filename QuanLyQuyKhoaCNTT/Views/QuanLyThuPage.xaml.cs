using QuanLyQuyKhoaCNTT.ViewModels;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.Views
{
    public partial class QuanLyThuPage : ContentPage
    {
        public QuanLyThuPage()
        {
            InitializeComponent();

            var authService = Application.Current.Handler.MauiContext.Services.GetService<AuthService>();
            var thuChiService = Application.Current.Handler.MauiContext.Services.GetService<ThuChiService>();

            BindingContext = new QuanLyThuViewModel(authService, thuChiService);
        }
    }
}