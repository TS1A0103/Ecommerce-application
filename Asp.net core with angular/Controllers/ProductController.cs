using Asp.net_core_with_angular.Model;
using Asp.net_core_with_angular.Reposetory;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Asp.net_core_with_angular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductReposetory prodt;

        public ProductController(ProductReposetory productRepository)
        {
            this.prodt = productRepository;
        }


        [HttpGet]
        public async Task<IActionResult> ProductList()
        {
            var allProduct = await prodt.getAllProduct();
            return Ok(allProduct);
        }
        
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] Product vm)
        {
            await prodt.SaveProduct(vm);
            return Ok(vm);
        }
    }
}
