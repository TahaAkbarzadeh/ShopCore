using ShopCore.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.ServiceContracts.CategoryService
{
    public interface ICategoryServiceUpdater
    {
        /// <summary>
        /// Updates an existing category.
        /// </summary>
        /// <param name="id">The category ID.</param>
        /// <param name="categoryDto">The updated category information.</param>
        /// <returns>True if the update succeeds; otherwise, false.</returns>
        public Task<bool> UpdateCategoryService(int id, CategoryUpdateDTO categoryUpdateDTO);
    }
}
