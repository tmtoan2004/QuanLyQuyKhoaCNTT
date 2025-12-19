using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuanLyQuyKhoaCNTT.Services;
using System.Collections.ObjectModel;

namespace QuanLyQuyKhoaCNTT.ViewModels
{
    public partial class BaoCaoThongKeViewModel : BaseViewModel
    {
        private readonly ThuChiService _thuChiService;

        [ObservableProperty]
        private ObservableCollection<int> months;

        [ObservableProperty]
        private ObservableCollection<int> years;

        [ObservableProperty]
        private int selectedMonth;

        [ObservableProperty]
        private int selectedYear;

        [ObservableProperty]
        private decimal tongThu;

        [ObservableProperty]
        private decimal tongChi;

        [ObservableProperty]
        private decimal chenhLech;

        [ObservableProperty]
        private string chenhLechColor = "#0066B3";

        [ObservableProperty]
        private decimal soDuQuy;

        public BaoCaoThongKeViewModel(ThuChiService thuChiService)
        {
            _thuChiService = thuChiService;
            Title = "Báo cáo Thống kê";

            // Khởi tạo danh sách tháng
            Months = new ObservableCollection<int>();
            for (int i = 1; i <= 12; i++)
            {
                Months.Add(i);
            }

            // Khởi tạo danh sách năm
            Years = new ObservableCollection<int>();
            int currentYear = DateTime.Now.Year;
            for (int i = currentYear - 5; i <= currentYear + 1; i++)
            {
                Years.Add(i);
            }

            // Mặc định tháng/năm hiện tại
            SelectedMonth = DateTime.Now.Month;
            SelectedYear = DateTime.Now.Year;

            // Load dữ liệu
            LoadBaoCaoAsync();
        }

        [RelayCommand]
        private async Task LoadBaoCaoAsync()
        {
            if (IsBusy) return;
            IsBusy = true;

            try
            {
                // Lấy thống kê theo tháng
                var (tongThu, tongChi) = await _thuChiService.GetThongKeThangAsync(SelectedMonth, SelectedYear);

                TongThu = tongThu;
                TongChi = tongChi;
                ChenhLech = tongThu - tongChi;

                // Màu cho chênh lệch
                ChenhLechColor = ChenhLech >= 0 ? "#28A745" : "#DC3545";

                // Lấy số dư quỹ hiện tại
                var quy = await _thuChiService.GetQuyInfoAsync();
                if (quy != null)
                {
                    SoDuQuy = quy.SoDuHienTai;
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Lỗi", $"Không thể tải báo cáo: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}