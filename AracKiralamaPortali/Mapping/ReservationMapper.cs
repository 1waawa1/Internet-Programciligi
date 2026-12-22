using AracKiralamaPortali.Models;
using AracKiralamaPortali.ViewModels;
using AracKiralamaPortali.Helpers;

namespace AracKiralamaPortali.Mapping
{
    public static class ReservationMapper
    {
        public static Reservation ToEntity(ReservationModel model, Car car, AppUser user)
        {
            return new Reservation
            {
                CarId = car.Id,
                UserId = user.Id,
                PickupLocationId = model.PickupLocationId.Value,
                ReturnLocationId = model.ReturnLocationId.Value,
                StartDate = model.StartDate.Value.Date,
                EndDate = model.EndDate.Value.Date,
                DayCount = PriceHelper.DayCount(model.StartDate.Value, model.EndDate.Value),
                DailyPrice = car.DailyPrice,
                TotalPrice = PriceHelper.Total(car.DailyPrice, model.StartDate.Value, model.EndDate.Value),
                Note = model.Note,
                Status = ReservationStatus.Beklemede
            };
        }

        public static ReservationModel ToViewModel(Car car, DateTime? start, DateTime? end)
        {
            return new ReservationModel
            {
                CarId = car.Id,
                StartDate = start ?? DateTime.Today.AddDays(1),
                EndDate = end ?? DateTime.Today.AddDays(4),
                PickupLocationId = car.LocationId,
                ReturnLocationId = car.LocationId
            };
        }
    }
}
