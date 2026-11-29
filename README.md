# KiralaGit — Araç Kiralama Portalı (Ara Sınav Sürümü)

İnternet Programcılığı I dersi proje ödevi — **Araç Kiralama Portalı** (öğrenci no son rakamı: 2).
Bu sürüm sadece ara sınav iş paketlerini içerir.

| İş paketi | Nerede |
|---|---|
| Veritabanı tasarımı | `Models/`, `Data/AppDbContext.cs` |
| Model ve ViewModeller | `Models/`, `ViewModels/` |
| Veritabanı bağlantısı ve Migration | `appsettings.json`, `Program.cs`, `Add-Migration` / `Update-Database` |
| Repository yapısı | `Repositories/` (GenericRepository + tabloya özel repository'ler) |
| Yönetici paneli tasarımı | `Areas/Admin/Views/Shared/_AdminLayout.cshtml`, `wwwroot/css/admin.css` |
| Cookie bazlı oturum ve yetkilendirme | `Program.cs` (AddAuthentication().AddCookie), `Controllers/AccountController.cs`, `[Authorize(Roles = "Admin")]` |
| Yönetici sayfaları | `Areas/Admin/Controllers/` (Rezervasyon, Araç, Marka, Sınıf, Şube, Kullanıcı) |
| AJAX | `wwwroot/js/admin.js` (fiyat/müsaitlik hesabı, rezervasyon durumu, aktif/pasif) |

## Kurulum

1. `AracKiralamaPortali.sln` dosyasını Visual Studio 2022 ile açın.
2. `appsettings.json` bağlantı cümlesini kontrol edin.
3. Package Manager Console: `Add-Migration Ilk` ardından `Update-Database`
4. F5.

| Yetki | Kullanıcı adı | Şifre |
|---|---|---|
| Admin | `yonetici` | `Yonetici123` |
| Müşteri | `mehmet` | `Musteri123` (yönetim paneline giremez) |
