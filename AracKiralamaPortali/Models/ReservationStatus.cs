namespace AracKiralamaPortali.Models
{
    // Rezervasyonun yaşam döngüsü. Veritabanında sayı (int) olarak tutulur.
    public enum ReservationStatus
    {
        Beklemede = 0,     // müşteri oluşturdu, onay bekliyor
        Onaylandi = 1,     // admin onayladı
        Kirada = 2,        // araç müşteriye teslim edildi
        Tamamlandi = 3,    // araç geri teslim alındı
        Iptal = 4          // müşteri ya da admin iptal etti
    }
}
