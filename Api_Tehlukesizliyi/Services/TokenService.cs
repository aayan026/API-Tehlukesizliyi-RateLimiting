using Api_Tehlukesizliyi.Dtos;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Api_Tehlukesizliyi.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateAccessToken(TokenRequestDTO requestDTO)
        {
            var jwtAccessToken = new JwtSecurityToken(
                issuer: _configuration["JWT:IsSuer"],
                audience: _configuration["JWT:Audience"],
                claims: new List<Claim> { 
                    new Claim(ClaimTypes.Name,requestDTO.Username)
                },
                expires: DateTime.Now.AddMinutes(2),
                signingCredentials: new SigningCredentials(
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"])
                        ), SecurityAlgorithms.HmacSha256)
                );

            return new JwtSecurityTokenHandler().WriteToken(jwtAccessToken);
        }

        public string GenerateRefreshToken()
         => Guid.NewGuid().ToString().ToLower();
    }
}
