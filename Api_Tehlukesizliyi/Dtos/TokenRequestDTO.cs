using System.Security.Claims;

namespace Api_Tehlukesizliyi.Dtos
{
    public class TokenRequestDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
