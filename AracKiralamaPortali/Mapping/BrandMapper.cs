using AracKiralamaPortali.Models;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Mapping
{
    public static class BrandMapper
    {
        public static Brand ToEntity(BrandModel model)
        {
            return new Brand { Name = model.Name.Trim(), IsActive = model.IsActive };
        }

        public static BrandModel ToViewModel(Brand brand)
        {
            return new BrandModel { Id = brand.Id, Name = brand.Name, IsActive = brand.IsActive };
        }

        public static void MapToEntity(BrandModel model, Brand brand)
        {
            brand.Name = model.Name.Trim();
            brand.IsActive = model.IsActive;
        }
    }
}
