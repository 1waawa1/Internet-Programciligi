# KiralaGit — Araç Kiralama Portalı (Final Sürümü)

İnternet Programcılığı I dersi proje ödevi — **Araç Kiralama Portalı** (öğrenci no son rakamı: 2).

ASP.NET Core MVC (.NET 8), Entity Framework Core (Code-First), SQL Server, Repository deseni,
ASP.NET Core Identity (cookie tabanlı oturum + rol yönetimi), AJAX (jQuery) ve SignalR.

## Özellikler

**Müşteri arayüzü:** şube + tarih ile müsait araç arama; sınıf, marka, yakıt, vites filtreleri ve fiyat sıralama;
araç detayında AJAX ile anlık fiyat/müsaitlik hesabı (7+ günde %10 indirim); rezervasyon; Rezervasyonlarım (AJAX iptal);
üyelik (ehliyet bilgisiyle), hesabım, bilgileri düzenleme, şifre değiştirme; rezervasyon durumu değişince anlık bildirim (SignalR).

**Yönetim paneli (`/Admin`):** özet (bekleyen, kirada, aylık ciro, bugünkü teslimler); SignalR canlı akış, çevrimiçi sayısı, duyuru;
rezervasyonlar (durum filtresi, arama, AJAX durum değiştirme); araçlar (fotoğraf yükleme, AJAX aktif/pasif);
markalar, araç sınıfları, şubeler; kullanıcılar (rol atama, AJAX engelleme); roller.

## Kurulum

1. `AracKiralamaPortali.sln` dosyasını Visual Studio 2022 ile açın.
2. `appsettings.json` içindeki bağlantı cümlesini kontrol edin (varsayılan LocalDB; SQL Server Express için `Server=.\SQLEXPRESS`).
3. Package Manager Console:
   ```
   Add-Migration Ilk
   Update-Database
   ```
4. F5. İlk çalıştırmada roller, kullanıcılar, 7 marka, 5 sınıf, 5 şube, 10 araç ve örnek rezervasyonlar eklenir.

| Rol | Kullanıcı adı | Şifre |
|---|---|---|
| Admin | `yonetici` | `Yonetici123` |
| Müşteri | `mehmet` | `Musteri123` |
