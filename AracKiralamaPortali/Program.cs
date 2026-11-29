using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using AracKiralamaPortali.Data;
using AracKiralamaPortali.Repositories;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// ---- Veritabanı bağlantısı (SQL Server) ----
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ---- Cookie bazlı oturum açma (Authentication) ----
// Kullanıcı giriş yapınca bilgileri (Id, kullanıcı adı, rol) şifreli bir cookie'ye yazılır.
// Her istekte bu cookie okunarak kullanıcının kim olduğu ve rolü anlaşılır.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "KiralaGit.Auth";
        options.Cookie.HttpOnly = true;                       // JavaScript cookie'yi okuyamaz
        options.LoginPath = "/Account/Login";                 // Giriş yapmamış kullanıcı buraya
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";   // Admin olmayan kullanıcı buraya
        options.ExpireTimeSpan = TimeSpan.FromDays(7);
        options.SlidingExpiration = true;
    });

// ---- Repository'ler ----
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<BrandRepository>();
builder.Services.AddScoped<SegmentRepository>();
builder.Services.AddScoped<LocationRepository>();
builder.Services.AddScoped<CarRepository>();
builder.Services.AddScoped<ReservationRepository>();

var app = builder.Build();

// ---- Başlangıç verileri ----
using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// 404 gibi hata kodlarında boş sayfa yerine Türkçe bir hata sayfası göster
app.UseStatusCodePagesWithReExecute("/Home/HttpError", "?code={0}");

// Tarih ve sayı biçimleri bilgisayarın diline bakılmaksızın Türkçe olsun (27.11.2026)
var trCulture = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(trCulture),
    SupportedCultures = new List<CultureInfo> { trCulture },
    SupportedUICultures = new List<CultureInfo> { trCulture }
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();   // Önce "kimsin?" (cookie okunur)
app.UseAuthorization();    // Sonra "yetkin var mı?" ([Authorize] kontrolü)

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
