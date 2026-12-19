using ShopCore.Core.DTO;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Core.ServiceContracts.CategoryService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.Services.CategoryServices
{
    public class CategoryServiceDeleter : ICategoryServiceDeleter
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryServiceDeleter(ICategoryRepository categoryRepository) 
        {
            _categoryRepository = categoryRepository;
        }
        public async Task<bool> DeleteCategoryAsync(int Id)
        {
            if (Id <= 0) 
            {
                throw new ArgumentOutOfRangeException("id");
            }
            return await _categoryRepository.DeleteCategoryByIdAsync(Id);
        }
    }
}
