using QuanLyQuyKhoaCNTT.ViewModels;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.Views
{
    public partial class BaoCaoThongKePage : ContentPage
    {
        public BaoCaoThongKePage()
        {
            InitializeComponent();

            var thuChiService = Application.Current.Handler.MauiContext.Services.GetService<ThuChiService>();
            BindingContext = new BaoCaoThongKeViewModel(thuChiService);
        }
    }
}