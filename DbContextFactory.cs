namespace StudentManager.Api
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Lấy cấu hình từ file appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            // Thiết lập DbContextOptionsBuilder
            var builder = new DbContextOptionsBuilder<AppDbContext>();

            // Lấy chuỗi kết nối từ configuration
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // Sử dụng SQL Server với chuỗi kết nối đã lấy
            builder.UseSqlServer(connectionString);

            // Trả về một instance của AppDbContext
            return new AppDbContext(builder.Options);
        }
    }
}
