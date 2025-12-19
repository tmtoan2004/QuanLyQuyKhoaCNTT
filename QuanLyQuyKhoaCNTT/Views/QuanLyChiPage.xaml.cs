using QuanLyQuyKhoaCNTT.ViewModels;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.Views
{
    public partial class QuanLyChiPage : ContentPage
    {
        public QuanLyChiPage()
        {
            InitializeComponent();

            var authService = Application.Current.Handler.MauiContext.Services.GetService<AuthService>();
            var thuChiService = Application.Current.Handler.MauiContext.Services.GetService<ThuChiService>();

            BindingContext = new QuanLyChiViewModel(authService, thuChiService);
        }
    }
}