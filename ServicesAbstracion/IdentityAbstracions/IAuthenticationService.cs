using Shared.DTos.AuthenticationDTos;
using Shared.DTos.IdentityModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstracion.IdentityAbstracions
{
    public interface IAuthenticationService
    {
        //Login Take Email and Password Then
        //Return Token ,  Email and DisplayName To Client
        Task<UserDTo> LoginAsync(LoginDTo loginDTo);


        //Register Take Email , Password  , UserName , Display Name And Phone Number Then
        //Return Token , Email and Display Name To Client  
        Task<UserDTo> RegisterAsync(RegisterDTo registerDTo);

        Task<bool> CheckEmailAsync(string email);
        Task<UserDTo> GetCurrentUserAsync(string email);

        Task<bool> SendForgetPasswordEmailAsync(ForgetPasswordDto dto);

        Task<(bool Success, IEnumerable<string> Errors)> ResetPasswordAsync(ResetPasswordDto dto);


    }
}
