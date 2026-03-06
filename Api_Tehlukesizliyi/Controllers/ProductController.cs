using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Tehlukesizliyi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("GetProducts")]
        [Authorize]
        public IActionResult GetProducts()
        {
            var products = new List<string> { "Product 1", "Product 2", "Product 3" };
            return Ok(products);
        }
    }
}
