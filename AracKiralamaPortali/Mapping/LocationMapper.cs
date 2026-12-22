using AracKiralamaPortali.Models;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Mapping
{
    public static class LocationMapper
    {
        public static Location ToEntity(LocationModel model)
        {
            return new Location
            {
                Name = model.Name.Trim(), City = model.City.Trim(), Address = model.Address, Phone = model.Phone, IsActive = model.IsActive
            };
        }

        public static LocationModel ToViewModel(Location location)
        {
            return new LocationModel
            {
                Id = location.Id, Name = location.Name, City = location.City, Address = location.Address, Phone = location.Phone, IsActive = location.IsActive
            };
        }

        public static void MapToEntity(LocationModel model, Location location)
        {
            location.Name = model.Name.Trim();
            location.City = model.City.Trim();
            location.Address = model.Address;
            location.Phone = model.Phone;
            location.IsActive = model.IsActive;
        }
    }
}
