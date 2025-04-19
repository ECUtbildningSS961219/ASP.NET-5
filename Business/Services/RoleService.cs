using Domain.CommonModels;
using Microsoft.AspNetCore.Identity;
using Data.Entities;

namespace Business.Services
{
    public interface IRoleService
    {
        Task<ServiceResult> AssignRoleAsync(string userId, string roleName);
        Task<ServiceResult> RemoveRoleAsync(string userId, string roleName);
        Task<ServiceResult<bool>> IsUserInRoleAsync(string userId, string roleName);
        Task<ServiceResult<IEnumerable<string>>> GetUserRolesAsync(string userId);
    }

    public class RoleService : IRoleService
    {
        private readonly UserManager<MemberEntity> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleService(UserManager<MemberEntity> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<ServiceResult> AssignRoleAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ServiceResult.Failure("User not found");
            }

            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }

            var result = await _userManager.AddToRoleAsync(user, roleName);
            return result.Succeeded 
                ? ServiceResult.Success() 
                : ServiceResult.Failure(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        public async Task<ServiceResult> RemoveRoleAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ServiceResult.Failure("User not found");
            }

            var result = await _userManager.RemoveFromRoleAsync(user, roleName);
            return result.Succeeded 
                ? ServiceResult.Success() 
                : ServiceResult.Failure(string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        public async Task<ServiceResult<bool>> IsUserInRoleAsync(string userId, string roleName)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ServiceResult<bool>.Failure("User not found");
            }

            var isInRole = await _userManager.IsInRoleAsync(user, roleName);
            return ServiceResult<bool>.Success(isInRole);
        }

        public async Task<ServiceResult<IEnumerable<string>>> GetUserRolesAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ServiceResult<IEnumerable<string>>.Failure("User not found");
            }

            var roles = await _userManager.GetRolesAsync(user);
            return ServiceResult<IEnumerable<string>>.Success(roles);
        }
    }
} 