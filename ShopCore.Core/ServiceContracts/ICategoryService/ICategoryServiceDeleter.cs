using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.ServiceContracts.CategoryService
{
    public interface ICategoryServiceDeleter
    {
        /// <summary>
        /// Delete Category From Database.
        /// </summary>
        /// <param name="Id"></param>
        /// <returns>If Deletes true or False</returns>
        public Task<bool> DeleteCategoryAsync(int Id);
    }
}
