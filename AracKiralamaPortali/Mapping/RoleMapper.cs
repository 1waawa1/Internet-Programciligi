using AracKiralamaPortali.Models;
using AracKiralamaPortali.ViewModels;
using Microsoft.AspNetCore.Identity;

namespace AracKiralamaPortali.Mapping
{
    public static class RoleMapper
    {
        public static RoleModel ToViewModel(IdentityRole role, int userCount)
        {
            return new RoleModel { Id = role.Id, Name = role.Name, UserCount = userCount };
        }

        public static RoleModel ToViewModel(IdentityRole role)
        {
            return new RoleModel { Id = role.Id, Name = role.Name };
        }

        public static IdentityRole ToEntity(RoleModel model)
        {
            return new IdentityRole(model.Name.Trim());
        }

        public static RoleCheckModel ToRoleCheckModel(IdentityRole role, bool isSelected)
        {
            return new RoleCheckModel { RoleName = role.Name, IsSelected = isSelected };
        }
    }
}
