using QuanLyQuyKhoaCNTT.Views;

namespace QuanLyQuyKhoaCNTT
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Khởi động từ LoginPage
            MainPage = new NavigationPage(new LoginPage())
            {
                BarBackgroundColor = Color.FromArgb("#0066B3"),
                BarTextColor = Colors.White
            };
        }
    }
}