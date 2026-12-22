namespace AracKiralamaPortali.Helpers
{
    public static class PriceHelper
    {
        public const int DiscountDays = 7;
        public const decimal DiscountRate = 0.10m;

        public static int DayCount(DateTime start, DateTime end)
        {
            int days = (end.Date - start.Date).Days;
            return days < 1 ? 1 : days;
        }

        public static decimal Total(decimal dailyPrice, DateTime start, DateTime end)
        {
            int days = DayCount(start, end);
            decimal total = dailyPrice * days;
            if (days >= DiscountDays)
                total -= total * DiscountRate;
            return Math.Round(total, 2);
        }

        public static string Tl(this decimal value) => value.ToString("N0", new System.Globalization.CultureInfo("tr-TR")) + " ₺";
    }
}
