using Microsoft.AspNetCore.Mvc;
using ShopCore.Core.DTO;
using ShopCore.Core.ServiceContracts.CategoryService;

namespace ShopCore.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryServiceAdder _categoryServiceAdder;
        private readonly ICategoryServiceGetter _categoryServiceGetter;
        private readonly ICategoryServiceDeleter _categoryServiceDeleter;
        private readonly ICategoryServiceUpdater _categoryServiceUpdater;
        public CategoryController(ICategoryServiceAdder categoryServiceAdder,
         ICategoryServiceGetter categoryServiceGetter,
         ICategoryServiceDeleter categoryServiceDeleter,
         ICategoryServiceUpdater categoryServiceUpdater)
        {
            _categoryServiceAdder = categoryServiceAdder;
            _categoryServiceGetter = categoryServiceGetter;
            _categoryServiceDeleter = categoryServiceDeleter;
            _categoryServiceUpdater = categoryServiceUpdater;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategory() 
        {
            var Categories = await _categoryServiceGetter.GetAllCategoriesAsync();
            return Ok(Categories);
        }
        [HttpGet("{categoryId:int}")]
        public async Task<IActionResult> GetCategoryById(int categoryId) 
        {
            if(categoryId <= 0) 
            {
                return BadRequest();
            }
            var product = await _categoryServiceGetter.GetCategoryByIdAsync(categoryId);
            if (product == null) { return NotFound(); }
            return Ok(product);
        }
        [HttpPost]
        public async Task<IActionResult> AddCategory(AddCategoryDTO addCategoryDTO) 
        {
            if(addCategoryDTO == null) 
            {
                return BadRequest();
            }        
            bool result = await _categoryServiceAdder.CategoryServiceAdderAsync(addCategoryDTO);
            if(result == false) {return BadRequest();}
            return Created();
        }
        [HttpDelete("{categoryId:int}")]
        public async Task<IActionResult> DeleteCategory(int categoryId) 
        {
            if (categoryId <= 0)
            {
                return BadRequest();
            }
            bool result = await _categoryServiceDeleter.DeleteCategoryAsync(categoryId);
            if (result == false) {return NotFound();}
            return NoContent();
        }
        [HttpPut("{categoryId:int}")]
        public async Task<IActionResult> UpdateCategory(int categoryId,CategoryUpdateDTO categoryUpdate)  
        {
            if (categoryId <= 0)
            {
                return BadRequest();
            }
            if (categoryUpdate == null) { return BadRequest(); }
             bool result = await _categoryServiceUpdater.UpdateCategoryService(categoryId,categoryUpdate);
            if (result == false) { return NotFound(); }
            return NoContent();
        }

    }
}
