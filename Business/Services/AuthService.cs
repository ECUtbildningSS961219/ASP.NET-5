using Data.Entities;
using Domain.CommonModels;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using System.Diagnostics;

namespace Business.Services
{
    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(MemberLoginForm loginForm);
        Task LogoutAsync();
        Task<AuthResult> SignUpAsync(MemberSignUpForm signupForm);
        Task<AuthResult> ChangePasswordAsync(string email, string currentPassword, string newPassword);
    }

    public class AuthService : IAuthService
    {
        private readonly UserManager<MemberEntity> _userManager;
        private readonly SignInManager<MemberEntity> _signInManager;
        private readonly IRoleService _roleService;

        public AuthService(
            UserManager<MemberEntity> userManager,
            SignInManager<MemberEntity> signInManager,
            IRoleService roleService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleService = roleService;
        }

        public async Task<AuthResult> LoginAsync(MemberLoginForm loginForm)
        {
            if (loginForm == null || string.IsNullOrWhiteSpace(loginForm.Email))
            {
                return new AuthResult
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Error = "Email and password are required."
                };
            }

            var user = await _userManager.FindByEmailAsync(loginForm.Email);

            if (user == null)
            {
                return new AuthResult
                {
                    Succeeded = false,
                    StatusCode = 404,
                    Error = "User not found."
                };
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                loginForm.Password,
                loginForm.IsPersistent,
                lockoutOnFailure: false
            );

            return result.Succeeded
                ? new AuthResult { Succeeded = true, StatusCode = 200 }
                : new AuthResult
                {
                    Succeeded = false,
                    StatusCode = 401,
                    Error = "Invalid email or password."
                };
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<AuthResult> SignUpAsync(MemberSignUpForm formData)
        {
            if (formData == null || string.IsNullOrWhiteSpace(formData.Email) || string.IsNullOrWhiteSpace(formData.Password))
            {
                return new AuthResult
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Error = "All required fields must be filled."
                };
            }

            var user = new MemberEntity
            {
                UserName = formData.Email,
                Email = formData.Email,
                FirstName = formData.FirstName,
                LastName = formData.LastName,
                PhoneNumber = formData.Phone
            };

            var result = await _userManager.CreateAsync(user, formData.Password);

            if (result.Succeeded)
            {
                await _roleService.AssignRoleAsync(user.Id, "StandardUser");
                await _signInManager.SignOutAsync();
                return new AuthResult { Succeeded = true, StatusCode = 201 };
            }

            return new AuthResult
            {
                Succeeded = false,
                StatusCode = 500,
                Error = string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }

        public async Task<AuthResult> ChangePasswordAsync(string email, string currentPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                return new AuthResult
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Error = "Email, current password, and new password are required."
                };
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return new AuthResult
                {
                    Succeeded = false,
                    StatusCode = 404,
                    Error = "User not found."
                };
            }

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (result.Succeeded)
            {
                await _signInManager.SignOutAsync(); 
                return new AuthResult { Succeeded = true, StatusCode = 200 };
            }

            return new AuthResult
            {
                Succeeded = false,
                StatusCode = 400,
                Error = string.Join(", ", result.Errors.Select(e => e.Description))
            };
        }
    }
}
