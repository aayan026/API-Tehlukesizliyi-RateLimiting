using Api_Tehlukesizliyi.Dtos;

namespace Api_Tehlukesizliyi.Services
{
    public interface ITokenService
    {
        string GenerateAccessToken(TokenRequestDTO requestDTO);
        string GenerateRefreshToken();
    }
}
