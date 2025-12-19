using QuanLyQuyKhoaCNTT.ViewModels;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.Views
{
    public partial class XetDuyetPage : ContentPage
    {
        public XetDuyetPage()
        {
            InitializeComponent();

            var authService = Application.Current.Handler.MauiContext.Services.GetService<AuthService>();
            var thuChiService = Application.Current.Handler.MauiContext.Services.GetService<ThuChiService>();

            BindingContext = new XetDuyetViewModel(authService, thuChiService);
        }
    }
}