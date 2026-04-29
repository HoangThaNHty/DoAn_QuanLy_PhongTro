using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QLPhongTro.Data;
using QLPhongTro.Models.Entities;
using QLPhongTro.Services.Interfaces;
using QLPhongTro.Services.Implementations;
using Microsoft.AspNetCore.Http.Features;
using QLPhongTro.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình giới hạn Upload
builder.WebHost.ConfigureKestrel(serverOptions => { serverOptions.Limits.MaxRequestBodySize = 100 * 1024 * 1024; });
builder.Services.Configure<FormOptions>(x => { x.ValueLengthLimit = int.MaxValue; x.MultipartBodyLengthLimit = 100 * 1024 * 1024; x.MultipartHeadersLengthLimit = int.MaxValue; });

// --- ĐĂNG KÝ SERVICE ---
builder.Services.AddScoped<IRoomService, RoomService>();
builder.Services.AddHttpClient<IMapService, MapService>();
// MỚI: Đăng ký PaymentService
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddSignalR();

// DB Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Auto Migration
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Database.Migrate();
        Console.WriteLine(">>> Database migrated OK");
    }
    catch (Exception ex)
    {
        Console.WriteLine(">>> ERROR DB: " + ex.Message);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapHub<ChatHub>("/chatHub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();