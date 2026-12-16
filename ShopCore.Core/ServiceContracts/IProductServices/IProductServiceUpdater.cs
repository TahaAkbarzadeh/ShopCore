using ShopCore.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.ServiceContracts.ProductServices
{
    public interface IProductServiceUpdater
    {
        public Task<ProductResponseDTO> UpdateProductService(Guid id, ProductUpdateDTO productUpdateDTO);
    }
}
