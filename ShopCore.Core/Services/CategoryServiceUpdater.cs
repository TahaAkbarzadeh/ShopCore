using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Core.ServiceContracts.CategoryService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.Services
{
    public class CategoryServiceUpdater : ICategoryServiceUpdater
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryServiceUpdater(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<bool> UpdateCategoryService(int id, CategoryUpdateDTO categoryUpdateDTO)
        {
            if (id <= 0) { throw new ArgumentOutOfRangeException(nameof(id)); }
            Category? category = await _categoryRepository.GetCategoryByIdAsync(id);
            if (category == null) { return false; }
            category.CategoryName = categoryUpdateDTO.CategoryName;
            category.CategoryDescription = categoryUpdateDTO.CategoryDescription;
            return await _categoryRepository.UpdateCategoryAsync(category);


        }
    }
}
