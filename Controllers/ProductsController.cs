using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmptyWebAppDemo.Controllers
{
    [Route("apis/[controller]/[action]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        [HttpGet("{id}")]
        public string GetProduct(int id, string cat)
        {
            return $"Product info of {id}";
        }

    }
}
