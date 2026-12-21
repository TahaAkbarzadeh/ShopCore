using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.ServiceContracts.ProductServices
{
    public interface IProductServiceGetter
    {
        /// <summary>
        /// Get All Products From DataBase
        /// </summary>
        /// <returns>Return List of ProductResponseDTO Type</returns>
        Task<IEnumerable<ProductResponseDTO?>> GetAllProductService();

        /// <summary>
        /// Returns List Of Product That Is Matched With Searching Context
        /// </summary>
        /// <param name="productName">The Name That We Want Search</param>
        /// <returns>Returns List Of ProductResponseDTO</returns>
        Task<IEnumerable<ProductResponseDTO>> SearchByNameProductService(string productName);

        /// <summary>
        /// Get Product By Id
        /// </summary>
        /// <param name="guid"></param>
        /// <returns></returns>
        Task<ProductResponseDTO> GetProductBtIdAsyncService(Guid guid);
    }
}
