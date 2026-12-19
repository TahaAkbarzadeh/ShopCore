using ShopCore.Core.DTO;
using ShopCore.Core.Entities;
using ShopCore.Core.Mapping;
using ShopCore.Core.RepositoryContracts;
using ShopCore.Core.ServiceContracts.ProductServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCore.Core.Services.ProductServices
{
    public class ProductServiceAdder : IProductServiceAdder
    {
        private readonly IProductRepository _productRepository;

        public ProductServiceAdder(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public Task<bool> AddProductService(ProductCreateDTO productCreateDTO)
        {
            if(productCreateDTO is null) 
            {
                throw new ArgumentNullException(nameof(productCreateDTO));
            }
            Product product =  ProductMapper.ProductCreateDTOToProduct(productCreateDTO);
            return _productRepository.AddProductAsync(product);
        }
    }
}
