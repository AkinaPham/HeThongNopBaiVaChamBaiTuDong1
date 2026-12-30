
using Microsoft.EntityFrameworkCore;
using Submission.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình kết nối PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Chua cau hinh ConnectionStrings:DefaultConnection.");
}

// Đăng ký DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

app.MapGet("/", () => "Submission API is running!");

app.Run();
