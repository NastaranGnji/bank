using Microsoft.IdentityModel.Tokens;
using SimpleBank.DataLayer.Entities.User;
using SimpleBank.Service.ViewModel;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.Services.Interface
{
    public interface IAuthService
    {
       public LoginResultViewModel Login(string UserName, string Password);
    }

    public class AuthService : IAuthService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IUserService _userService;


        public AuthService(IRepository<User> userRepository, IUserService userService)
        {
            _userRepository = userRepository;
        
            _userService = userService;
        }

   
        public LoginResultViewModel Login(string UserName, string Password)
        {
            var user = _userRepository.Entities.FirstOrDefault(a => a.UserName.ToLower() == UserName.ToLower()
            && a.Password == _userService.HashPassword(Password) && a.IsDelete!=true);

            if (user == null)
                return new LoginResultViewModel { Success = false, Error = "نام کاربری یا رمز عبور اشتباه است" };


            return new LoginResultViewModel { Success = true, Token = GenerateJwtToken(user) };
        }
        private string GenerateJwtToken(User user)
        {
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ThisIsAReallyLongSecretKeyForJwt123456"));
            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken(
                issuer: "http://localhost:5242",   
                claims: new List<Claim>
                {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            
                },
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: signinCredentials
            );


            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
            return tokenString;
        }

      
    }
}
