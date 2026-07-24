using E_Commerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Infrastructure.Identity.Services
{
    internal class TokenService : ITokenService
    {
        private readonly JwtSettings _jwtSettings;
        public TokenService(IOptions<JwtSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value;
        }


        public string CreateToken(string userId, string email, string userName, IReadOnlyList<string> roles)
        {
            // Claims 
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, userName),
            };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            // signingCredentials [Secret Key, Secret Algo]
            var secKey = _jwtSettings.SecretKey;

            if (string.IsNullOrEmpty(secKey))
                throw new InvalidOperationException("JWT Secret Key Is Missing");

            if (secKey.Length < 32)
                throw new InvalidOperationException("JWT Secret Key Is Short");

            var Key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secKey)); // convert secKey from string to bytes
            var credentials = new SigningCredentials(Key, SecurityAlgorithms.HmacSha256);


            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }

    public class JwtSettings
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationMinutes { get; set; }
    }

}
