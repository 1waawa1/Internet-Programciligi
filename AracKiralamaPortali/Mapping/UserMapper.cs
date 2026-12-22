using AracKiralamaPortali.Models;
using AracKiralamaPortali.ViewModels;

namespace AracKiralamaPortali.Mapping
{
    public static class UserMapper
    {
        public static AppUser ToEntity(RegisterModel model)
        {
            return new AppUser
            {
                FullName = model.FullName.Trim(),
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                PhoneNumber = model.PhoneNumber.Trim(),
                DriverLicenseNumber = model.DriverLicenseNumber.Trim(),
                LicenseDate = model.LicenseDate
            };
        }

        public static ProfileEditModel ToProfileEditModel(AppUser user)
        {
            return new ProfileEditModel
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                DriverLicenseNumber = user.DriverLicenseNumber,
                LicenseDate = user.LicenseDate
            };
        }

        public static void MapToEntity(ProfileEditModel model, AppUser user)
        {
            user.FullName = model.FullName.Trim();
            user.Email = model.Email.Trim();
            user.PhoneNumber = model.PhoneNumber.Trim();
            user.DriverLicenseNumber = model.DriverLicenseNumber.Trim();
            user.LicenseDate = model.LicenseDate;
        }

        public static UserModel ToViewModel(AppUser user, int reservationCount, bool isLocked, List<string> roles)
        {
            return new UserModel
            {
                Id = user.Id,
                UserName = user.UserName,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Created = user.Created,
                ReservationCount = reservationCount,
                IsLocked = isLocked,
                Roles = roles
            };
        }

        public static UserRoleModel ToUserRoleModel(AppUser user)
        {
            return new UserRoleModel { UserId = user.Id, UserName = user.UserName };
        }
    }
}
