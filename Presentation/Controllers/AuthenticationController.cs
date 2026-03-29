using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstracion;
using Shared.DTos.AuthenticationDTos;
using Shared.DTos.IdentityModuleDTos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class AuthenticationController(IServiceManger _serviceManger) : ApiBaseController
    {
        [HttpPost("Login")]
        public async Task<ActionResult<UserDTo>> Login(LoginDTo loginDTo)
        {
            var User = await _serviceManger.AuthenticationService.LoginAsync(loginDTo);
            return Ok(User);
        }
        [HttpPost("Register")]
        public async Task<ActionResult<UserDTo>> Register(RegisterDTo registerDTo)
        {
            var User = await _serviceManger.AuthenticationService.RegisterAsync(registerDTo);
            return Ok(User);
        }
        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var Result = await _serviceManger.AuthenticationService.CheckEmailAsync(email);
            return Ok(Result);
        }
        [Authorize]
        [HttpGet("CurrentUser")]
        public async Task<ActionResult<UserDTo>> GetCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var AppUser = await _serviceManger.AuthenticationService.GetCurrentUserAsync(email!);
            return Ok(AppUser);
        }


        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgetPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var sent = await _serviceManger.AuthenticationService.SendForgetPasswordEmailAsync(dto);

            if (!sent)
                return NotFound(new { message = "User not found or email not sent." });

            return Ok(new { message = "Reset password link has been sent to your email." });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _serviceManger.AuthenticationService.ResetPasswordAsync(dto);

            if (!result.Success)
                return BadRequest(new { errors = result.Errors });

            return Ok(new { message = "Password reset successfully." });
        }
    }
}
