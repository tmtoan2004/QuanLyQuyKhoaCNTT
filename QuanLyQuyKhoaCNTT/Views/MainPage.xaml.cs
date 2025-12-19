using QuanLyQuyKhoaCNTT.ViewModels;
using QuanLyQuyKhoaCNTT.Services;

namespace QuanLyQuyKhoaCNTT.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            var authService = Application.Current.Handler.MauiContext.Services.GetService<AuthService>();
            var thuChiService = Application.Current.Handler.MauiContext.Services.GetService<ThuChiService>();

            BindingContext = new MainViewModel(authService, thuChiService);
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Refresh data khi quay lại trang
            if (BindingContext is MainViewModel viewModel)
            {
                viewModel.RefreshCommand.Execute(null);
            }
        }
    }
}