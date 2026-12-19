using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.ServiceContracts.CategoryService
{
    public interface ICategoryServiceGetter
    {
        /// <summary>
        /// Returns all categories from the database.
        /// </summary>
        Task<IEnumerable<CategoryResponseDTO>> GetAllCategoriesAsync();

        /// <summary>
        /// Returns a category by its ID.
        /// </summary>
        Task<CategoryResponseDTO?> GetCategoryByIdAsync(int id);
    }
}
