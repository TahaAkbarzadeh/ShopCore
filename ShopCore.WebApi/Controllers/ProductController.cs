using Microsoft.AspNetCore.Mvc;
using ShopCore.Core.ServiceContracts.ProductServices;
using ShopCore.Core.Services.ProductServices;

namespace ShopCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductServiceGetter _productServiceGetter;

        public ProductController(IProductServiceGetter productServiceGetter)
        {
            _productServiceGetter = productServiceGetter;   
        }


        [HttpGet]
        public async Task <IActionResult> GetAllProducts() 
        {
            var Products = await _productServiceGetter.GetAllProductService();
            return Ok(Products);
        }
    }
}
