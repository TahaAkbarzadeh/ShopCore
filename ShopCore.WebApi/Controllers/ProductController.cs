using Microsoft.AspNetCore.Mvc;
using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using ShopCore.Core.ServiceContracts.ProductServices;
using ShopCore.Core.Services.ProductServices;

namespace ShopCore.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductServiceGetter _productServiceGetter;
        private readonly IProductServiceAdder _productServiceAdder;
        private readonly IProductServiceDeleter _productServiceDeleter;
        private readonly IProductServiceUpdater _productServiceUpdater;
        public ProductController(IProductServiceGetter productServiceGetter,
        IProductServiceAdder productServiceAdder
        ,IProductServiceDeleter productServiceDeleter,
        IProductServiceUpdater productServiceUpdater)
        {
            _productServiceGetter = productServiceGetter;   
            _productServiceAdder = productServiceAdder;
            _productServiceDeleter = productServiceDeleter;
            _productServiceUpdater = productServiceUpdater;
        }


        [HttpGet]
        public async Task <IActionResult> GetAllProducts() 
        {
            var Products = await _productServiceGetter.GetAllProductService();
            return Ok(Products);
        }

        [HttpGet("{productId:guid}")]
        public async Task<IActionResult> GetProduct(Guid productId) 
        {
            if (productId == Guid.Empty) 
            {
                return BadRequest();
            }
            var product = await _productServiceGetter.GetProductBtIdAsyncService(productId);
            if (product == null) 
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> AddProduct(ProductCreateDTO productCreateDTO) 
        {
            if (productCreateDTO == null) {
                return BadRequest();
            }
            bool result =  await _productServiceAdder.AddProductService(productCreateDTO);
            if (result == false) 
            {
                return BadRequest();
            }
            return Created();
        }
        [HttpDelete("{productId:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid productId) 
        {
            if (Guid.Equals(productId, Guid.Empty))
            {
                return BadRequest();
            }
            bool result =  await _productServiceDeleter.DeleteProductService(productId);
            if (result == false) 
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpPut("{productId:guid}")]
        public async Task<IActionResult> UpdateProduct(Guid productId,[FromBody]ProductUpdateDTO productUpdateDTO) 
        {
            if (productId == Guid.Empty) 
            {
                return BadRequest(string.Empty);
            }
            if (productUpdateDTO == null) 
            {
                return BadRequest(); 
            }
            ProductResponseDTO productResponse = await _productServiceUpdater.UpdateProductService(productId,productUpdateDTO);
            if (productResponse == null) 
            {
                return NotFound();
            }
            return Ok(productResponse);
        }
    }
}
