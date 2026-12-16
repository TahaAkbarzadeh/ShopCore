using ShopCore.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.ServiceContracts.ProductServices
{
    public interface IProductServiceAdder
    {
        /// <summary>
        /// The Service That Add Product
        /// </summary>
        /// <param name="productCreateDTO">The DTO That By With this Add Product</param>
        /// <returns></returns>
        public Task<bool> AddProductService(ProductCreateDTO productCreateDTO);

    }
}
