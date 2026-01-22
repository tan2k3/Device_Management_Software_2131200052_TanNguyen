using Device_Management_Software.Services;
var builder = WebApplication.CreateBuilder(args);

// --- THAY ĐỔI 1: Đổi từ RazorPages sang MVC ---
// Add services to the container.
builder.Services.AddControllersWithViews();

// --- THAY ĐỔI 2: Đăng ký Mock Data (Dependency Injection) ---
// Dùng Singleton để giữ dữ liệu trong RAM khi chạy
builder.Services.AddSingleton<IDeviceRepository, MockRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// --- THAY ĐỔI 3: Cấu hình Route cho MVC ---
// Mặc định vào thẳng controller "Devices" thay vì "Home"
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Devices}/{action=Index}/{id?}");

app.Run();