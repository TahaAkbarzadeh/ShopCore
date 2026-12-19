using ShopCore.Core.DTO;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Core.ServiceContracts.ProductServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.Services.ProductServices
{
    public class ProductServiceDeleter : IProductServiceDeleter
    {
        public IProductRepository _productRepository;
        public ProductServiceDeleter(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        
        public async Task<bool> DeleteProductService(Guid id)
        {
            if(id == Guid.Empty || id == null) 
            {
                throw new ArgumentNullException("id");
            }   

           return await _productRepository.DeleteProductByIdAsync(id);

        }
    }
}
