using ShopCore.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.ServiceContracts.CategoryService
{
    public interface ICategoryServiceAdder
    {
        /// <summary>
        /// Add CategoryToDatabase
        /// </summary>
        /// <param name="addCategoryDTO"></param>
        /// <returns>If operation be Successful It Would Return true</returns>
        public Task<bool> CategoryServiceAdderAsync(AddCategoryDTO addCategoryDTO);
    }
}
