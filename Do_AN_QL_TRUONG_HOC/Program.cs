using Do_AN_QL_TRUONG_HOC.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
// Thêm dịch vụ DbContext
// Lấy connection string từ appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Đăng ký dịch vụ DbContext với SQL Server
builder.Services.AddDbContext<QlUniversityContext>(options =>
    options.UseSqlServer(connectionString));
// Add services to the container.
builder.Services.AddControllersWithViews();
// 1. THÊM CẤU HÌNH AUTHENTICATION BẰNG COOKIE
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login"; // Đường dẫn tới trang đăng nhập
        options.AccessDeniedPath = "/Account/AccessDenied"; // Trang báo lỗi khi không có quyền
        options.ExpireTimeSpan = TimeSpan.FromHours(8); // Thời gian sống của phiên đăng nhập
    });
// 1. Thêm dòng này ở phía trên dòng: var app = builder.Build();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(5); // Mã OTP có hiệu lực trong 5 phút
});
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
// 2. GỌI USEAUTHENTICATION TRƯỚC USEAUTHORIZATION
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
// Cấu hình Route cho Areas
app.MapAreaControllerRoute(
    name: "AdminArea",
    areaName: "Admin",
    pattern: "Admin/{controller=Home}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "SinhVienArea",
    areaName: "SinhVien",
    pattern: "SinhVien/{controller=Home}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "GiangVienArea",
    areaName: "GiangVien",
    pattern: "GiangVien/{controller=Home}/{action=Index}/{id?}");

// Route mặc định (cho các Controller không thuộc Area)
// Tìm đoạn này trong Program.cs
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}"); // Thay "Home" thành "Account", "Index" thành "Login"

app.Run();
