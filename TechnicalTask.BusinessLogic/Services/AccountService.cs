using AutoMapper;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.AccountDtos;
using TechnicalTask.BusinessLogic.DTOs.CustomerDtos;
using TechnicalTask.BusinessLogic.Entities.Buiseness;
using TechnicalTask.BusinessLogic.Entities.General;
using TechnicalTask.BusinessLogic.Interfaces.IServices;
using TechnicalTask.BusinessLogic.Interfaces.IUnitOfWorks;
using TechnicalTask.BusinessLogic.Utils;
using Microsoft.Extensions.Configuration;

namespace TechnicalTask.BusinessLogic.Services
{
    /// <summary>
    /// Account Service for MVC Project
    /// Handles user authentication, registration, email confirmation, and password management
    /// </summary>
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IMapper mapper;
        private readonly IUnitOfWork unitOfWork;
        private readonly IEmailService emailService;
        private readonly IConfiguration configuration;

        public AccountService(
            UserManager<ApplicationUser> userManager,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            IEmailService emailService,
            IConfiguration configuration)
        {
            this.userManager = userManager;
            this.mapper = mapper;
            this.unitOfWork = unitOfWork;
            this.emailService = emailService;
            this.configuration = configuration;
        }

        /// <summary>
        /// Authenticates user by email or username and password
        /// Returns ApplicationUser object for MVC session management
        /// </summary>
        public async Task<Result<ApplicationUser>> Login(LoginUserDto loginUserDTO)
        {
            var result = new Result<ApplicationUser>(isFail: false);
            try
            {
                if (string.IsNullOrWhiteSpace(loginUserDTO.UserNameOrEmail))
                    return result.Fail("Email or username is required.");

                // Find user by email or username
                ApplicationUser user = await userManager.FindByEmailAsync(loginUserDTO.UserNameOrEmail);
                user ??= await userManager.FindByNameAsync(loginUserDTO.UserNameOrEmail);

                if (user is null)
                    return result.Fail("Invalid email/username or password.");

                // Check if email is confirmed before password validation
                if (!user.EmailConfirmed)
                    return result.Fail("Please confirm your email address before logging in. Check your email for the confirmation link.");

                // Verify password
                bool isValidPassword = await userManager.CheckPasswordAsync(user, loginUserDTO.Password);
                if (!isValidPassword)
                    return result.Fail("Invalid email/username or password.");

                // Check if account is locked out
                if (await userManager.IsLockedOutAsync(user))
                    return result.Fail("Account is temporarily locked. Please try again later.");

                // Reset failed login attempts on successful login
                await userManager.ResetAccessFailedCountAsync(user);

                return result.Success(message: "Login successful", returnedObj: user);
            }
            catch (Exception ex)
            {
                return result.Fail($"An error occurred during login: {ex.Message}");
            }
        }

        /// <summary>
        /// Registers a new user account
        /// </summary>
        public async Task<Result<ApplicationUser>> RegisterUser(RegisterUserDto registerUserDTO)
        {
            var result = new Result<ApplicationUser>(isFail: false);
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(registerUserDTO.Email))
                    return result.Fail("Email is required.");

                if (string.IsNullOrWhiteSpace(registerUserDTO.Password))
                    return result.Fail("Password is required.");

                // Generate username from email if not provided
                if (string.IsNullOrWhiteSpace(registerUserDTO.UserName))
                {
                    registerUserDTO.UserName = registerUserDTO.Email.Split('@').FirstOrDefault();
                }

                // Check if user already exists
                var existingUser = await userManager.FindByEmailAsync(registerUserDTO.Email);
                if (existingUser != null)
                    return result.Fail("Email is already registered.");

                var existingUsername = await userManager.FindByNameAsync(registerUserDTO.UserName);
                if (existingUsername != null)
                    return result.Fail("Username is already taken.");

                // Create the user
                var applicationUser = mapper.Map<ApplicationUser>(registerUserDTO);
                IdentityResult registerResult = await userManager.CreateAsync(applicationUser, registerUserDTO.Password);

                if (!registerResult.Succeeded)
                {
                    var errorMessages = new StringBuilder();
                    foreach (var error in registerResult.Errors)
                    {
                        errorMessages.AppendLine(error.Description);
                    }
                    return result.Fail($"Registration failed: {errorMessages.ToString()}");
                }

                // Retrieve the created user
                var createdUser = await userManager.FindByNameAsync(registerUserDTO.UserName);
                return result.Success(message: "User registered successfully", returnedObj: createdUser);
            }
            catch (Exception ex)
            {
                return result.Fail($"An error occurred during registration: {ex.Message}");
            }
        }

        /// <summary>
        /// Registers a new customer with both user account and customer profile
        /// </summary>
        public async Task<Result<ApplicationUser>> RegisterCustomer(RegisterCustomerDto registerCustomerDTO)
        {
            var result = new Result<ApplicationUser>(isFail: false);

            try
            {
                // Register the user first
                var registerUserResult = await RegisterUser(registerCustomerDTO);
                if (registerUserResult.IsFail)
                    return result.Fail(registerUserResult.Message);

                var user = registerUserResult.ReturnedObj;

                // Create customer profile
                Customer customer = mapper.Map<Customer>(registerCustomerDTO);
                customer.Id = user.Id;

                unitOfWork.CustomerRepo.Add(customer);
                await unitOfWork.SaveChangesAsync();

                return result.Success(message: "Customer registered successfully. Please confirm your email.", returnedObj: user);
            }
            catch (Exception ex)
            {
                return result.Fail($"An error occurred during customer registration: {ex.Message}");
            }
        }

        /// <summary>
        /// Confirms user email address using token
        /// </summary>
        public async Task<Result<string>> ConfirmEmail(ConfirmEmailDto confirmEmailDto)
        {
            var result = new Result<string>(isFail: false);
            try
            {
                if (confirmEmailDto.UserId <= 0)
                    return result.Fail("Invalid user ID.");

                if (string.IsNullOrWhiteSpace(confirmEmailDto.Token))
                    return result.Fail("Invalid confirmation token.");

                var user = await userManager.FindByIdAsync(confirmEmailDto.UserId.ToString());
                if (user is null)
                    return result.Fail("User not found.");

                if (user.EmailConfirmed)
                    return result.Success("Email is already confirmed.");

                var identityResult = await userManager.ConfirmEmailAsync(user, confirmEmailDto.Token);
                if (!identityResult.Succeeded)
                {
                    var errors = new StringBuilder();
                    foreach (var error in identityResult.Errors)
                    {
                        errors.AppendLine(error.Description);
                    }
                    return result.Fail($"Email confirmation failed: {errors.ToString()}");
                }

                return result.Success("Email confirmed successfully. You can now login.");
            }
            catch (Exception ex)
            {
                return result.Fail($"An error occurred during email confirmation: {ex.Message}");
            }
        }

        /// <summary>
        /// Initiates password reset by sending reset link to user's email
        /// </summary>
        public async Task<Result<string>> ForgotPassword(ForgotPasswordDto forgotPasswordDto)
        {
            var result = new Result<string>(isFail: false);
            try
            {
                if (string.IsNullOrWhiteSpace(forgotPasswordDto.Email))
                    return result.Fail("Email is required.");

                var user = await userManager.FindByEmailAsync(forgotPasswordDto.Email);
                if (user is null)
                    // Don't reveal if user exists for security reasons
                    return result.Success("If an account exists with this email, a password reset link has been sent.");

                // Generate password reset token
                var token = await userManager.GeneratePasswordResetTokenAsync(user);

                // Build reset link using configuration
                var appUrl = configuration["AppUrl"] ?? "https://localhost:7161";
                var resetLink = $"{appUrl}/Account/ResetPassword?userId={user.Id}&token={Uri.EscapeDataString(token)}";

                var htmlMessage = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif;'>
                        <div style='max-width: 600px; margin: 0 auto;'>
                            <h2 style='color: #333;'>Password Reset Request</h2>
                            <p>Hello {user.UserName},</p>
                            <p>We received a request to reset your password. If you didn't make this request, please ignore this email.</p>
                            <p style='margin: 30px 0;'>
                                <a href='{resetLink}' style='background-color: #d85517; color: white; padding: 10px 20px; text-decoration: none; border-radius: 5px;'>Reset Password</a>
                            </p>
                            <p style='color: #666; font-size: 12px;'>This link will expire in 24 hours.</p>
                            <hr style='border: none; border-top: 1px solid #ddd; margin: 20px 0;'>
                            <p style='color: #999; font-size: 12px;'>© Dorgham Gym. All rights reserved.</p>
                        </div>
                    </body>
                    </html>";

                var emailSent = await emailService.SendEmailAsync(user.Email, "Reset Your Password", htmlMessage);

                if (!emailSent)
                    return result.Fail("Failed to send password reset email. Please try again later.");

                return result.Success("Password reset link has been sent to your email. Please check your inbox.");
            }
            catch (Exception ex)
            {
                return result.Fail($"An error occurred: {ex.Message}");
            }
        }

        /// <summary>
        /// Resets user password using token and new password
        /// </summary>
        public async Task<Result<string>> ResetPassword(ResetPasswordDto resetPasswordDto)
        {
            var result = new Result<string>(isFail: false);
            try
            {
                if (resetPasswordDto.UserId <= 0)
                    return result.Fail("Invalid user ID.");

                if (string.IsNullOrWhiteSpace(resetPasswordDto.Token))
                    return result.Fail("Invalid reset token.");

                if (string.IsNullOrWhiteSpace(resetPasswordDto.NewPassword))
                    return result.Fail("New password is required.");

                var user = await userManager.FindByIdAsync(resetPasswordDto.UserId.ToString());
                if (user is null)
                    return result.Fail("User not found.");

                var identityResult = await userManager.ResetPasswordAsync(user, resetPasswordDto.Token, resetPasswordDto.NewPassword);
                if (!identityResult.Succeeded)
                {
                    var errors = new StringBuilder();
                    foreach (var error in identityResult.Errors)
                    {
                        errors.AppendLine(error.Description);
                    }
                    return result.Fail($"Password reset failed: {errors.ToString()}");
                }

                // Unlock account if it was locked
                if (await userManager.IsLockedOutAsync(user))
                {
                    await userManager.SetLockoutEndDateAsync(user, null);
                }

                return result.Success("Password has been reset successfully. You can now login with your new password.");
            }
            catch (Exception ex)
            {
                return result.Fail($"An error occurred during password reset: {ex.Message}");
            }
        }
    }
}
