using Api_Tehlukesizliyi.Dtos;
using Api_Tehlukesizliyi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api_Tehlukesizliyi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    { 
        private readonly ITokenService _tokenService;

            public AuthController(ITokenService tokenService)
            {
                _tokenService = tokenService;
        }
        [HttpPost("Login")]
        [EnableRateLimiting("Fixed")]
        public IActionResult Login(TokenRequestDTO requestDTO)
        {
            if (requestDTO.Username == "admin" &&  requestDTO.Password == "admin123")
            {
                var token =_tokenService.GenerateAccessToken(requestDTO);
                return Ok(new { Token = token });
            }
            else
            {
                return Unauthorized();
            }
        }

    }
}
