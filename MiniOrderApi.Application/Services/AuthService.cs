using MiniOrderApi.Application.DTO;
using MiniOrderApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

namespace MiniOrderApi.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unit;
        private readonly IConfiguration _configuration;

        public AuthService(IUnitOfWork unit,
                           IConfiguration configuration)
        {
            _unit = unit;
            _configuration = configuration;
        }

        public async Task<string> Login(LoginDTO dto)
        {
            var users = await _unit.Users.Find(x =>
                x.UserName == dto.Username &&
                x.Password == dto.Password);

            var user = users.FirstOrDefault();

            if (user == null)
                throw new Exception("Invalid Username or Password");

            var key = Encoding.ASCII.GetBytes("ThisIsMyJWTSupernewwSecretKey123567");

            var tokenHandler = new JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(
                new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, user.UserName)
                    }),

                    Expires = DateTime.UtcNow.AddHours(1),

                    SigningCredentials =
                    new SigningCredentials(
                        new SymmetricSecurityKey(key),
                        SecurityAlgorithms.HmacSha256Signature)
                });

            return tokenHandler.WriteToken(token);
        }
    }
}