using AutoMapper;
using DomainLayer.Exceptions;
using DomainLayer.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServicesAbstracion.IdentityAbstracions;
using Shared.DTos.AuthenticationDTos;
using Shared.DTos.IdentityModuleDTos;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Services.IdentityServices
{
    public class AuthenticationService(UserManager<ApplicationUser> _userManager, IConfiguration _configuration) : IAuthenticationService
    {
        public async Task<bool> CheckEmailAsync(string email)
        {
            var User = await _userManager.FindByEmailAsync(email);
            return User is not null;
        }

        public async Task<UserDTo> GetCurrentUserAsync(string email)
        {
            var User = await _userManager.FindByEmailAsync(email) ?? throw new UserNotFoundException(email);
            return new UserDTo()
            {
                DisplayName = User.DisplayName,
                Email = User.Email,
                Token = await CreateTokenAsync(User),
                Role = (List<string>)await _userManager.GetRolesAsync(User)
            };

        }

        public async Task<UserDTo> LoginAsync(LoginDTo loginDTo)
        {
            //Check if email is exists
            var User = await _userManager.FindByEmailAsync(loginDTo.Email) ?? throw new UserNotFoundException(loginDTo.Email);

            //Check Password
            //Return UserDTo
            var IsPasswordValid = await _userManager.CheckPasswordAsync(User, loginDTo.Password);
            if (IsPasswordValid)
            {
                return new UserDTo()
                {
                    DisplayName = User.DisplayName,
                    Email = User.Email,
                    Token = await CreateTokenAsync(User)
                };
            }
            else
            {
                throw new UnauthorizedException();
            }
        }


        public async Task<UserDTo> RegisterAsync(RegisterDTo registerDTo)
        {
            //Mapping RegisterDTo To ApplicationUser
            var User = new ApplicationUser
            {
                DisplayName = registerDTo.DisplayName,
                Email = registerDTo.Email,
                PhoneNumber = registerDTo.PhoneNumber,
                UserName = registerDTo.UserName,
            };
            // Create USer [ApplicationUser]
            var Result = await _userManager.CreateAsync(User, registerDTo.Password);
            if (Result.Succeeded)
            {
                return new UserDTo()
                {
                    DisplayName = User.DisplayName,
                    Email = User.Email,
                    Token = await CreateTokenAsync(User)
                };
            }
            else
            {
                //Throw BadRequest Expceptions
                var Errors = Result.Errors.Select(E => E.Description).ToList();
                throw new BadRequestException(Errors);
            }
        }


        private async Task<string> CreateTokenAsync(ApplicationUser user)
        {
            var Cliams = new List<Claim>()
            {
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name,user.UserName!),
                new(ClaimTypes.NameIdentifier,user.Id)
            };
            var Roles = await _userManager.GetRolesAsync(user);
            foreach (var role in Roles)
                Cliams.Add(new Claim(ClaimTypes.Role, role));
            var SecretKey = _configuration.GetSection("JwtOptions")["SecretKey"];
            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecretKey));
            var Creds = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);
            var Token = new JwtSecurityToken(
                issuer: _configuration["JwtOptions:Issuer"],
                audience: _configuration["JwtOptions:Audience"],
                claims: Cliams,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: Creds
                );
            return new JwtSecurityTokenHandler().WriteToken(Token);
        }


        public async Task<bool> SendForgetPasswordEmailAsync(ForgetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new UserNotFoundException(dto.Email);

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = WebUtility.UrlEncode(token);

            //NOTICE
            // put localhost for frontend in appsettings 
            var resetLink = $"http://localhost:Front-endURL/reset-password?email={dto.Email}&token={encodedToken}";

            await SendEmailAsync(dto.Email, "Reset Password", $"Click the link to reset your password: {resetLink}");

            return true;
        }

        public async Task<(bool Success, IEnumerable<string> Errors)> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                throw new UserNotFoundException(dto.Email);

            var decodedToken = WebUtility.UrlDecode(dto.Token);
            var result = await _userManager.ResetPasswordAsync(user, decodedToken, dto.NewPassword);

            if (result.Succeeded)
                return (true, Enumerable.Empty<string>());
            else
            {
                var Errors = result.Errors.Select(e => e.Description).ToList();
                throw new BadRequestException(Errors);
            }
        }






        private async Task SendEmailAsync(string to, string subject, string body)
        {
            using var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential("loayayad2017@gmail.com", "sljlycgqlkeqrxbi")
            };

            await client.SendMailAsync("loayayad2017@gmail.com", to, subject, body);
        }

    }
}
