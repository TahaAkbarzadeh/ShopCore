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
    internal class CategoryServiceAdder : ICategoryServiceAdder
    {
         private readonly ICategoryRepository _categoryRepository;
        public CategoryServiceAdder(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<bool> CategoryServiceAdderAsync(AddCategoryDTO addCategoryDTO)
        {
            ArgumentNullException.ThrowIfNull(addCategoryDTO);
            Category category = CategoryMapper.AddCategoryToCategory(addCategoryDTO);
            return await _categoryRepository.AddCategoryAsync(category);
        }
    }
}
