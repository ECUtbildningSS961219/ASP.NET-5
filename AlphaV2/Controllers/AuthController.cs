using Domain.Models;
using Business.Services;
using Microsoft.AspNetCore.Mvc;
using AlphaV2.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using System.Security.Claims;
using Domain.CommonModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace AlphaV2.Controllers
{
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IMemberService _memberService;
        private readonly IRoleService _roleService;

        public AuthController(
            IAuthService authService, 
            IMemberService memberService,
            IRoleService roleService)
        {
            _authService = authService;
            _memberService = memberService;
            _roleService = roleService;
        }

        [HttpGet]
        public IActionResult AdminLogin(string returnUrl = "/")
        {
            ViewBag.ErrorMessage = null;
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AdminLogin(MemberLoginForm model, string returnUrl = "/")
        {
            ViewBag.ErrorMessage = null;
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Incorrect email or password.";
                return View(model);
            }

            var result = await _authService.LoginAsync(model);
            if (!result.Succeeded)
            {
                ViewBag.ErrorMessage = result.Error;
                return View(model);
            }

            var user = await _memberService.GetMemberByEmailAsync(model.Email);
            if (!user.Succeeded || user.Result == null)
            {
                return View("Error");
            }

            var roles = await _roleService.GetUserRolesAsync(user.Result?.Id ?? string.Empty);
            if (!roles.Succeeded)
            {
                return View("Error");
            }

            if (roles.Result.Contains("Administrator"))
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (roles.Result.Contains("StandardUser"))
            {
                return RedirectToAction("Index", "Home");
            }

            return RedirectToLocal(returnUrl);
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();
            return RedirectToAction("AdminLogin", "Auth");
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            ViewBag.ErrorMessage = "";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignUp(MemberSignUpForm model)
        {
            ViewBag.ErrorMessage = null;

            if (!ModelState.IsValid)
                return View(model);

            var result = await _authService.SignUpAsync(model);

            if (result.Succeeded)
                return RedirectToAction("AdminLogin", "Auth");

            ViewBag.ErrorMessage = result.Error;
            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = "/")
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(MemberLoginForm model, string returnUrl = "/")
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.LoginAsync(model);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Invalid login attempt.");
                return View(model);
            }

            var user = await _memberService.GetMemberByEmailAsync(model.Email);
            if (!user.Succeeded || user.Result == null)
            {
                return View("Error");
            }

            var roles = await _roleService.GetUserRolesAsync(user.Result?.Id ?? string.Empty);
            if (!roles.Succeeded)
            {
                return View("Error");
            }

            if ((roles.Result?.Contains("Administrator") ?? false))
            {
                return RedirectToAction("Index", "Admin");
            }
            else if ((roles.Result?.Contains("StandardUser") ?? false))
            {
                return RedirectToAction("Index", "Home");
            }

            return RedirectToLocal(returnUrl);
        }

        [HttpGet]
        public IActionResult GoogleLogin()
        {
            var properties = new AuthenticationProperties { RedirectUri = Url.Action("GoogleResponse") };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
            
            if (!result.Succeeded)
            {
                TempData["Error"] = "Failed to authenticate with Google.";
                return RedirectToAction("AdminLogin");
            }

            var email = result.Principal?.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "Could not retrieve email from Google account.";
                return RedirectToAction("AdminLogin");
            }

            var firstName = result.Principal?.FindFirst(ClaimTypes.GivenName)?.Value ?? "Google";
            var lastName = result.Principal?.FindFirst(ClaimTypes.Surname)?.Value ?? "User";

            var user = await _memberService.GetMemberByEmailAsync(email);
            
            if (!user.Succeeded || user.Result == null)
            {
                var signUpForm = new MemberSignUpForm
                {
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    Password = Convert.ToBase64String(Guid.NewGuid().ToByteArray()),
                    ConfirmPassword = Convert.ToBase64String(Guid.NewGuid().ToByteArray())
                };

                var registerResult = await _authService.SignUpAsync(signUpForm);
                if (!registerResult.Succeeded)
                {
                    TempData["Error"] = "Failed to register with Google account.";
                    return RedirectToAction("AdminLogin");
                }
            }

            user = await _memberService.GetMemberByEmailAsync(email);
            if (!user.Succeeded || user.Result == null)
            {
                TempData["Error"] = "Failed to retrieve user after Google authentication.";
                return RedirectToAction("AdminLogin");
            }

            await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, result.Principal);

            var roles = await _roleService.GetUserRolesAsync(user.Result.Id);
            if (roles.Succeeded && (roles.Result?.Contains("Administrator") ?? false))
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [AllowAnonymous] 
        public IActionResult ChangePassword()
        {
            ViewBag.ErrorMessage = null;
            ViewBag.SuccessMessage = null;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> ChangePassword(ChangePasswordForm model)
        {
            ViewBag.ErrorMessage = null;
            ViewBag.SuccessMessage = null;

            if (!ModelState.IsValid)
            {
                ViewBag.ErrorMessage = "Please check your input and try again.";
                return View(model);
            }

            var result = await _authService.ChangePasswordAsync(model.Email, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                ViewBag.SuccessMessage = "Password changed successfully. Please log in with your new password.";
                return RedirectToAction("AdminLogin");
            }

            ViewBag.ErrorMessage = result.Error;
            return View(model);
        }
    }
}
