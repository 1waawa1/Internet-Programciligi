using AracKiralamaPortali.Models;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Mapping
{
    public static class CarMapper
    {
        public static string NormalizePlate(string plate)
        {
            var p = plate.Replace(" ", "").ToUpperInvariant();
            var city = p.Substring(0, 2);
            var letters = new string(p.Substring(2).TakeWhile(char.IsLetter).ToArray());
            var numbers = p.Substring(2 + letters.Length);
            return $"{city} {letters} {numbers}";
        }

        public static void MapToEntity(CarModel model, Car car)
        {
            car.BrandId = model.BrandId.Value;
            car.Model = model.Model.Trim();
            car.Year = model.Year.Value;
            car.Plate = NormalizePlate(model.Plate);
            car.FuelType = model.FuelType;
            car.Transmission = model.Transmission;
            car.SeatCount = model.SeatCount.Value;
            car.DailyPrice = model.DailyPrice.Value;
            car.SegmentId = model.SegmentId.Value;
            car.LocationId = model.LocationId.Value;
            car.Description = model.Description;
            car.IsActive = model.IsActive;
        }

        public static CarModel ToViewModel(Car car)
        {
            return new CarModel
            {
                Id = car.Id, BrandId = car.BrandId, Model = car.Model, Year = car.Year, Plate = car.Plate,
                FuelType = car.FuelType, Transmission = car.Transmission, SeatCount = car.SeatCount,
                DailyPrice = (int)car.DailyPrice, SegmentId = car.SegmentId, LocationId = car.LocationId,
                Description = car.Description, ImageUrl = car.ImageUrl, IsActive = car.IsActive
            };
        }
    }
}
