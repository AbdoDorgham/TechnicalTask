using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using TechnicalTask.BusinessLogic.DTOs.AccountDtos;
using TechnicalTask.BusinessLogic.DTOs.CustomerDtos;
using TechnicalTask.BusinessLogic.Entities.General;
using TechnicalTask.BusinessLogic.Interfaces.IServices;
using Dorgham_GYM.Helpers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace Dorgham_GYM.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService accountService;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly IEmailService emailService;

        public AccountController(IAccountService accountService, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailService emailService)
        {
            this.accountService = accountService;
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.emailService = emailService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginUserDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await accountService.Login(model);

            if (result.IsFail)
            {
                ModelState.AddModelError("", result.Message);
                return View(model);
            }

            // MVC-focused: Store user info in session
            var user = result.ReturnedObj;

            // Create principal and sign in explicitly using the Identity application scheme to ensure cookie is set
            var principal = await signInManager.CreateUserPrincipalAsync(user);
            var authProps = new AuthenticationProperties { IsPersistent = model.RememberMe, AllowRefresh = true };
            await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principal, authProps);

            HttpContext.Session.SetUserSession(user.Id, user.UserName ?? "", user.Email ?? "");

            TempData["SuccessMessage"] = "Logged in successfully!";

            // Redirect admins to Admin Dashboard
            var roles = await userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterCustomerDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await accountService.RegisterCustomer(model);

            if (result.IsFail)
            {
                ModelState.AddModelError("", result.Message);
                return View(model);
            }

            var user = result.ReturnedObj;
            if (user != null)
            {
                // Generate email confirmation token
                var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                // Encode token for safe URL transmission
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                var confirmationLink = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, token = encodedToken }, protocol: Request.Scheme);

                // Compose email
                var appUrl = Request.Scheme + "://" + Request.Host.Value;
                var htmlMessage = $@"<html><body style='font-family: Arial, sans-serif;'>
                    <div style='max-width:600px;margin:0 auto;'>
                        <h2>Confirm your email</h2>
                        <p>Hi {user.UserName},</p>
                        <p>Thank you for registering. Please confirm your email address by clicking the link below. You will not be able to log in until your email is confirmed.</p>
                        <p style='margin:30px 0;'><a href='{confirmationLink}' style='background-color:#d85517;color:white;padding:10px 20px;text-decoration:none;border-radius:5px;'>Confirm Email</a></p>
                        <hr style='border:none;border-top:1px solid #eee;margin:20px 0;' />
                        <p style='color:#999;font-size:12px;'>If you did not register, you can ignore this email.</p>
                    </div>
                    </body></html>";

                // Send email (fire-and-forget is acceptable but await to ensure delivery attempted)
                await emailService.SendEmailAsync(user.Email, "Confirm your Dorgham Gym account", htmlMessage);

                // For development/testing show confirmation link (remove in production)
                TempData["ConfirmationLink"] = confirmationLink;
            }

            // Redirect to instruction page telling user to check email
            TempData["SuccessMessage"] = "Registration successful! Please check your email to confirm your account.";
            return RedirectToAction("ConfirmEmail");
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(int? userId, string token)
        {
            // If no token provided, show instruction page
            if (string.IsNullOrEmpty(token) || userId == null)
            {
                return View();
            }

            // If user already signed in, simply redirect to Home
            if (User?.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            try
            {
                var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));

                var confirmEmailDto = new ConfirmEmailDto
                {
                    UserId = userId.Value,
                    Token = decodedToken
                };

                var result = await accountService.ConfirmEmail(confirmEmailDto);

                if (result.IsFail)
                {
                    // Show friendly error and provide option to resend confirmation from the view
                    ModelState.AddModelError("", result.Message ?? "Email confirmation failed. The token may be invalid or expired.");
                    return View();
                }

                // Confirmation succeeded. Retrieve the user and sign them in using Identity's SignInManager.
                var user = await userManager.FindByIdAsync(userId.Value.ToString());
                if (user == null)
                {
                    ModelState.AddModelError("", "User not found.");
                    return View();
                }

                // Ensure email is confirmed (defense in depth)
                if (!await userManager.IsEmailConfirmedAsync(user))
                {
                    ModelState.AddModelError("", "Email confirmation did not succeed. Please try again.");
                    return View();
                }

                // Create the principal and sign in explicitly with application scheme
                var principal = await signInManager.CreateUserPrincipalAsync(user);
                var authProps = new AuthenticationProperties { IsPersistent = false, AllowRefresh = true };
                await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principal, authProps);

                // Also keep MVC session info in sync
                HttpContext.Session.SetUserSession(user.Id, user.UserName ?? "", user.Email ?? "");

                TempData["SuccessMessage"] = "Your email has been confirmed. Welcome!";
                return RedirectToAction("Index", "Home");
            }
            catch
            {
                ModelState.AddModelError("", "Invalid confirmation token.");
                return View();
            }
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await accountService.ForgotPassword(model);

            if (result.IsFail)
            {
                ModelState.AddModelError("", result.Message);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return View("ForgotPasswordConfirmation");
        }

        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(int userId, string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                ModelState.AddModelError("", "Invalid reset token.");
                return View();
            }

            var model = new ResetPasswordDto
            {
                UserId = userId,
                Token = token
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await accountService.ResetPassword(model);

            if (result.IsFail)
            {
                ModelState.AddModelError("", result.Message);
                return View(model);
            }

            // After successful reset, auto-login the user and redirect to home
            var user = await userManager.FindByIdAsync(model.UserId.ToString());
            if (user == null)
            {
                ModelState.AddModelError("", "User not found.");
                return View(model);
            }

            // Ensure email is confirmed before login? Not necessary for reset, but optional check
            // Create principal and sign in
            var principal = await signInManager.CreateUserPrincipalAsync(user);
            var authProps = new AuthenticationProperties { IsPersistent = false, AllowRefresh = true };
            await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principal, authProps);
            HttpContext.Session.SetUserSession(user.Id, user.UserName ?? "", user.Email ?? "");

            TempData["SuccessMessage"] = "Password reset successfully! You are now logged in.";
            var roles = await userManager.GetRolesAsync(user);
            if (roles.Contains("Admin"))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });


            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Sign out using Identity sign-in manager and clear session data
            await signInManager.SignOutAsync();
            HttpContext.Session.ClearUserSession();
            TempData["SuccessMessage"] = "Logged out successfully!";
            return RedirectToAction("Index", "Home");
        }
    }
}
