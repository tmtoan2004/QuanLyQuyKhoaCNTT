using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using QuanLyQuyKhoaCNTT.Data;
using QuanLyQuyKhoaCNTT.Services;
using QuanLyQuyKhoaCNTT.Views;
using QuanLyQuyKhoaCNTT.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace QuanLyQuyKhoaCNTT
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Đường dẫn database
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "quanliquy.db");

            // Đăng ký DbContext
            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Filename={dbPath}"));

            // Đăng ký Services
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<ThuChiService>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // Khởi tạo database khi app khởi động
            using (var scope = app.Services.CreateScope())
            {
                var dbService = scope.ServiceProvider.GetRequiredService<DatabaseService>();
                dbService.InitializeDatabaseAsync().Wait();
            }

            return app;
        }
    }
}