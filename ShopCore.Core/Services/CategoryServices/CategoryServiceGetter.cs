using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using ShopCore.Core.Mapping;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Core.ServiceContracts.CategoryService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.Services.CategoryServices
{
    public class CategoryServiceGetter : ICategoryServiceGetter
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryServiceGetter(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;

        }
        public async Task<IEnumerable<CategoryResponseDTO>> GetAllCategoriesAsync()
        {
           IEnumerable<Category> categories = await _categoryRepository.GetAllCategoryAsync();
            return categories.Select(category => CategoryMapper.CategoryToCategoryResponseDTO(category));                                                                             
        }

        public async Task<CategoryResponseDTO?> GetCategoryByIdAsync(int id)
        {
            if(id <= 0) 
            {
                throw new ArgumentOutOfRangeException(nameof(id));
            }
            Category? category =  await _categoryRepository.GetCategoryByIdAsync(id);
            if(category == null) 
            {
                return null;
            }
            return CategoryMapper.CategoryToCategoryResponseDTO(category);
        }
    }
}
