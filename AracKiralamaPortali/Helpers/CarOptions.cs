using AracKiralamaPortali.Models;

namespace AracKiralamaPortali.Helpers
{
    // Sabit seçenek listeleri ve rezervasyon durumlarının Türkçe yazımı / renkleri
    public static class CarOptions
    {
        public static readonly string[] FuelTypes = { "Benzin", "Dizel", "Hibrit", "Elektrik" };
        public static readonly string[] Transmissions = { "Manuel", "Otomatik" };

        public static string StatusText(ReservationStatus status) => status switch
        {
            ReservationStatus.Beklemede => "Onay Bekliyor",
            ReservationStatus.Onaylandi => "Onaylandı",
            ReservationStatus.Kirada => "Kirada",
            ReservationStatus.Tamamlandi => "Tamamlandı",
            ReservationStatus.Iptal => "İptal Edildi",
            _ => status.ToString()
        };

        // Bootstrap rozet rengi
        public static string StatusColor(ReservationStatus status) => status switch
        {
            ReservationStatus.Beklemede => "warning text-dark",
            ReservationStatus.Onaylandi => "primary",
            ReservationStatus.Kirada => "info text-dark",
            ReservationStatus.Tamamlandi => "success",
            ReservationStatus.Iptal => "secondary",
            _ => "light"
        };

        public static string ImageOrDefault(string url) => string.IsNullOrEmpty(url) ? "/img/cars/default.svg" : url;
    }
}
