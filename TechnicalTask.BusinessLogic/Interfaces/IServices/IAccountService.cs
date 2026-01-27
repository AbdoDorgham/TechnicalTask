using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnicalTask.BusinessLogic.DTOs.AccountDtos;
using TechnicalTask.BusinessLogic.DTOs.CustomerDtos;
using TechnicalTask.BusinessLogic.Entities.General;
using TechnicalTask.BusinessLogic.Utils;

namespace TechnicalTask.BusinessLogic.Interfaces.IServices
{
    public interface IAccountService
    {
        /// <summary>
        /// Authenticates user and returns the ApplicationUser object (MVC-focused, no JWT)
        /// </summary>
        public Task<Result<ApplicationUser>> Login(LoginUserDto loginUserDTO);

        /// <summary>
        /// Registers a new user account
        /// </summary>
        public Task<Result<ApplicationUser>> RegisterUser(RegisterUserDto registerUserDTO);

        /// <summary>
        /// Registers a new customer with user account and customer profile
        /// </summary>
        public Task<Result<ApplicationUser>> RegisterCustomer(RegisterCustomerDto registerCustomerDTO);

        /// <summary>
        /// Confirms user email address using token
        /// </summary>
        public Task<Result<string>> ConfirmEmail(ConfirmEmailDto confirmEmailDto);

        /// <summary>
        /// Initiates password reset process by sending reset link to email
        /// </summary>
        public Task<Result<string>> ForgotPassword(ForgotPasswordDto forgotPasswordDto);

        /// <summary>
        /// Resets password using token and new password
        /// </summary>
        public Task<Result<string>> ResetPassword(ResetPasswordDto resetPasswordDto);

    }
}
